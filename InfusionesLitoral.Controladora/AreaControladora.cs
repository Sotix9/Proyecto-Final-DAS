using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora;

public class AreaControladora
{
    private readonly AreaDatos _datos = new();

    public List<Area> Listar(string? filtro = null) => _datos.Listar(filtro);

    public Area? Obtener(int id) => _datos.ObtenerPorId(id);

    public void GuardarNueva(string nombre)
    {
        Validar(nombre);

        if (_datos.ExisteNombre(nombre.Trim()))
            throw new InvalidOperationException("Ya existe un área con ese nombre.");

        _datos.Agregar(new Area { Nombre = nombre.Trim() });
    }

    public void Modificar(int id, string nombre)
    {
        Validar(nombre);

        if (_datos.ExisteNombre(nombre.Trim(), id))
            throw new InvalidOperationException("Ya existe otra área con ese nombre.");

        _datos.Modificar(new Area { Id = id, Nombre = nombre.Trim() });
    }

    public void Eliminar(int id)
    {
        // Valida que el área a eliminar no deje roles sueltos sin asociar
        if (_datos.TieneRoles(id))
            throw new InvalidOperationException("El área tiene roles asociados. Elimine primero los roles.");

        _datos.Eliminar(id);
    }

    private static void Validar(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new InvalidOperationException("El nombre del área es obligatorio.");

        if (nombre.Trim().Length > 60)
            throw new InvalidOperationException("El nombre del área no puede superar los 60 caracteres.");
    }
}
