using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora;

public class EmpleadoControladora
{
    private readonly EmpleadoDatos _datos = new();
    private readonly RolDatos _roles = new();

    public List<Empleado> Listar(string? filtro = null) => _datos.Listar(filtro);

    public Empleado? Obtener(int id) => _datos.ObtenerPorId(id);

    public void GuardarNuevo(int legajo, int dni, string nombre, string apellido,
        DateTime fechaIngreso, int areaId, int rolId)
    {
        Validar(legajo, dni, nombre, apellido, fechaIngreso, areaId, rolId);

        if (_datos.ExisteLegajo(legajo))
            throw new InvalidOperationException("Ya existe un empleado con ese legajo.");

        if (_datos.ExisteDni(dni))
            throw new InvalidOperationException("Ya existe un empleado con ese DNI.");

        _datos.Agregar(new Empleado
        {
            Legajo = legajo,
            Dni = dni,
            Nombre = nombre.Trim(),
            Apellido = apellido.Trim(),
            FechaIngreso = fechaIngreso.Date,
            RolId = rolId,
            Activo = true
        });
    }

    public void Modificar(int id, int legajo, int dni, string nombre, string apellido,
        DateTime fechaIngreso, int areaId, int rolId, bool activo)
    {
        Validar(legajo, dni, nombre, apellido, fechaIngreso, areaId, rolId);

        if (_datos.ExisteLegajo(legajo, id))
            throw new InvalidOperationException("Ya existe otro empleado con ese legajo.");

        if (_datos.ExisteDni(dni, id))
            throw new InvalidOperationException("Ya existe otro empleado con ese DNI.");

        _datos.Modificar(new Empleado
        {
            Id = id,
            Legajo = legajo,
            Dni = dni,
            Nombre = nombre.Trim(),
            Apellido = apellido.Trim(),
            FechaIngreso = fechaIngreso.Date,
            RolId = rolId,
            Activo = activo
        });
    }

    // Baja lógica para mantener la trazabilidad en asistencias y liquidaciones históricas
    public void DarDeBaja(int id) => _datos.BajaLogica(id);

    private void Validar(int legajo, int dni, string nombre, string apellido,
        DateTime fechaIngreso, int areaId, int rolId)
    {
        if (legajo <= 0)
            throw new InvalidOperationException("El legajo debe ser mayor a cero.");

        if (dni < 1000000 || dni > 99999999)
            throw new InvalidOperationException("El DNI no es válido.");

        if (string.IsNullOrWhiteSpace(nombre))
            throw new InvalidOperationException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(apellido))
            throw new InvalidOperationException("El apellido es obligatorio.");

        if (nombre.Trim().Length > 60 || apellido.Trim().Length > 60)
            throw new InvalidOperationException("El nombre y el apellido no pueden superar los 60 caracteres.");

        if (fechaIngreso.Date > DateTime.Today)
            throw new InvalidOperationException("La fecha de ingreso no puede ser futura.");

        // Asegura consistencia jerárquica entre el área elegida y el rol asignado
        var rol = _roles.ObtenerPorId(rolId)
            ?? throw new InvalidOperationException("Debe seleccionar un rol válido.");

        if (rol.AreaId != areaId)
            throw new InvalidOperationException("El rol seleccionado no pertenece al área.");
    }
}
