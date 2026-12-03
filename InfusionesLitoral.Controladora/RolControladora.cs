using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora;

public class RolControladora
{
    private readonly RolDatos _datos = new();
    private readonly AreaDatos _areas = new();

    public List<Rol> Listar(string? filtro = null, int? areaId = null) => _datos.Listar(filtro, areaId);

    public Rol? Obtener(int id) => _datos.ObtenerPorId(id);

    public void GuardarNuevo(string nombre, decimal sueldoBase, int areaId)
    {
        Validar(nombre, sueldoBase, areaId);

        // El nombre de rol se valida por área para permitir roles homónimos en distintas áreas
        if (_datos.ExisteNombre(nombre.Trim(), areaId))
            throw new InvalidOperationException("Ya existe un rol con ese nombre en el área.");

        _datos.Agregar(new Rol
        {
            Nombre = nombre.Trim(),
            SueldoBase = sueldoBase,
            AreaId = areaId
        });
    }

    public void Modificar(int id, string nombre, decimal sueldoBase, int areaId)
    {
        Validar(nombre, sueldoBase, areaId);

        var actual = _datos.ObtenerPorId(id)
            ?? throw new InvalidOperationException("El rol no existe.");

        // Impide mover el rol a otra área si ya tiene empleados asociados a su jerarquía actual
        if (actual.AreaId != areaId && _datos.TieneEmpleados(id))
            throw new InvalidOperationException(
                "No se puede cambiar el área: el rol tiene empleados asignados.");

        // Excluye el propio Id para permitir guardar sin disparar duplicado sobre sí mismo
        if (_datos.ExisteNombre(nombre.Trim(), areaId, id))
            throw new InvalidOperationException("Ya existe otro rol con ese nombre en el área.");

        _datos.Modificar(new Rol
        {
            Id = id,
            Nombre = nombre.Trim(),
            SueldoBase = sueldoBase,
            AreaId = areaId
        });
    }

    public void Eliminar(int id)
    {
        // Evita eliminar un rol que sigue referenciado por empleados existentes
        if (_datos.TieneEmpleados(id))
            throw new InvalidOperationException("El rol tiene empleados asignados.");

        _datos.Eliminar(id);
    }

    private void Validar(string nombre, decimal sueldoBase, int areaId)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new InvalidOperationException("El nombre del rol es obligatorio.");

        if (nombre.Trim().Length > 60)
            throw new InvalidOperationException("El nombre del rol no puede superar los 60 caracteres.");

        if (sueldoBase <= 0)
            throw new InvalidOperationException("El sueldo base debe ser mayor a cero.");

        if (_areas.ObtenerPorId(areaId) is null)
            throw new InvalidOperationException("Debe seleccionar un área válida.");
    }
}
