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

        using var wb = new XLWorkbook(ruta);
        var hoja = wb.Worksheet("Empleados");

        foreach (var fila in hoja.RowsUsed().Skip(1))
        {
            try
            {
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
                resultado.Rechazados.Add($"Fila {fila.RowNumber()}: {ex.Message}");
            }
        }
        return resultado;
    }

    public ResultadoImportacion ImportarAsistencias(string ruta)
    {
        var resultado = new ResultadoImportacion();
        var porLegajo = _empleadoDatos.Listar().ToDictionary(e => e.Legajo, e => e.Id);
        var existentes = _asistencias.ObtenerClaves();
        var nuevas = new List<Asistencia>();

        using var wb = new XLWorkbook(ruta);
        var hoja = wb.Worksheet("Ingreso");

        foreach (var fila in hoja.RowsUsed().Skip(1))
        {
            try
            {
                DateTime fecha = fila.Cell(1).GetDateTime().Date;
                int legajo = fila.Cell(2).GetValue<int>();
                TimeSpan entrada = fila.Cell(3).GetTimeSpan();
                TimeSpan salida = fila.Cell(4).GetTimeSpan();

                if (!porLegajo.TryGetValue(legajo, out int empleadoId))
                    throw new InvalidOperationException($"El legajo {legajo} no existe.");

                if (salida <= entrada)
                    throw new InvalidOperationException("La salida debe ser posterior a la entrada.");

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

        if (nuevas.Count > 0)
            _asistencias.AgregarVarias(nuevas);

        resultado.Importados = nuevas.Count;
        return resultado;
    }
}