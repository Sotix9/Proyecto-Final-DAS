using ClosedXML.Excel;
using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora;

public class ResultadoImportacion
{
    public int Importados { get; set; }
    public List<string> Rechazados { get; } = new();
}

public class ImportacionControladora
{
    private readonly EmpleadoControladora _empleados = new();
    private readonly EmpleadoDatos _empleadoDatos = new();
    private readonly AsistenciaDatos _asistencias = new();

    public ResultadoImportacion ImportarEmpleados(string ruta)
    {
        var resultado = new ResultadoImportacion();
        var areas = new AreaControladora().Listar();
        var roles = new RolControladora().Listar();

        // using libera el archivo Excel al terminar la lectura y evita bloqueos de escritura
        using var wb = new XLWorkbook(ruta);
        var hoja = wb.Worksheet("Empleados");

        // Se omite la fila 1 por contener los encabezados de columna
        foreach (var fila in hoja.RowsUsed().Skip(1))
        {
            try
            {
                // Orden esperado en hoja "Empleados": Legajo, DNI, Nombre, Apellido, FechaIngreso, Area, Rol
                int legajo = fila.Cell(1).GetValue<int>();
                int dni = fila.Cell(2).GetValue<int>();
                string nombre = fila.Cell(3).GetValue<string>();
                string apellido = fila.Cell(4).GetValue<string>();
                DateTime ingreso = fila.Cell(5).GetDateTime();
                string nombreArea = fila.Cell(6).GetValue<string>().Trim();
                string nombreRol = fila.Cell(7).GetValue<string>().Trim();
                

                var area = areas.FirstOrDefault(a =>
                        a.Nombre.Equals(nombreArea, StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidOperationException($"No existe el área '{nombreArea}'.");

                // Valida que el rol exista dentro del área resuelta (evita asignar roles de otra área)
                var rol = roles.FirstOrDefault(r =>
                        r.AreaId == area.Id &&
                        r.Nombre.Equals(nombreRol, StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidOperationException(
                        $"No existe el rol '{nombreRol}' en el área '{nombreArea}'.");

                _empleados.GuardarNuevo(legajo, dni, nombre, apellido, ingreso, area.Id, rol.Id);
                resultado.Importados++;
            }
            catch (Exception ex)
            {
                // Registra el rechazo con el número real de fila en Excel y continúa con las siguientes
                resultado.Rechazados.Add($"Fila {fila.RowNumber()}: {ex.Message}");
            }
        }
        return resultado;
    }

    public ResultadoImportacion ImportarAsistencias(string ruta)
    {
        var resultado = new ResultadoImportacion();

        // Diccionario en memoria para resolver Legajo -> Id de empleado en O(1) durante el recorrido
        var porLegajo = _empleadoDatos.Listar().ToDictionary(e => e.Legajo, e => e.Id);

        // HashSet en memoria para detectar duplicados (EmpleadoId, Fecha) tanto contra BD como dentro del mismo Excel
        var existentes = _asistencias.ObtenerClaves();
        var nuevas = new List<Asistencia>();

        using var wb = new XLWorkbook(ruta);
        var hoja = wb.Worksheet("Ingreso");

        // Se omite la fila 1 por contener los encabezados de columna
        foreach (var fila in hoja.RowsUsed().Skip(1))
        {
            try
            {
                // Orden esperado en hoja "Ingreso": Fecha, Legajo, HoraEntrada, HoraSalida
                DateTime fecha = fila.Cell(1).GetDateTime().Date;
                int legajo = fila.Cell(2).GetValue<int>();
                TimeSpan entrada = fila.Cell(3).GetTimeSpan();
                TimeSpan salida = fila.Cell(4).GetTimeSpan();

                if (!porLegajo.TryGetValue(legajo, out int empleadoId))
                    throw new InvalidOperationException($"El legajo {legajo} no existe.");

                if (salida <= entrada)
                    throw new InvalidOperationException("La salida debe ser posterior a la entrada.");

                // HashSet.Add devuelve false si la clave ya estaba en BD o ya entró en una fila previa del archivo
                if (!existentes.Add((empleadoId, fecha)))
                    throw new InvalidOperationException("Ya existe un registro de ese legajo en esa fecha.");

                nuevas.Add(new Asistencia
                {
                    EmpleadoId = empleadoId,
                    Fecha = fecha,
                    HoraEntrada = entrada,
                    HoraSalida = salida
                });
            }
            catch (Exception ex)
            {
                resultado.Rechazados.Add($"Fila {fila.RowNumber()}: {ex.Message}");
            }
        }

        // Inserta en lote solo las filas válidas acumuladas
        if (nuevas.Count > 0)
            _asistencias.AgregarVarias(nuevas);

        resultado.Importados = nuevas.Count;
        return resultado;
    }
}