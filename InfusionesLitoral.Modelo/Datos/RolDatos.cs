using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class RolDatos
{
    public List<Rol> Listar(string? filtro = null, int? areaId = null)
    {
        using var db = new InfusionesDbContext();
        // Incluye Area para filtrar/ordenar por nombre de área y exponer AreaNombre en la entidad
        IQueryable<Rol> query = db.Roles.AsNoTracking().Include(r => r.Area);

        if (areaId.HasValue)
            query = query.Where(r => r.AreaId == areaId.Value);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim();
            query = query.Where(r => r.Nombre.Contains(f) || r.Area.Nombre.Contains(f));
        }

        return query.OrderBy(r => r.Area.Nombre).ThenBy(r => r.Nombre).ToList();
    }

    public Rol? ObtenerPorId(int id)
    {
        using var db = new InfusionesDbContext();
        return db.Roles.AsNoTracking().FirstOrDefault(r => r.Id == id);
    }

    public bool ExisteNombre(string nombre, int areaId, int? excluirId = null)
    {
        using var db = new InfusionesDbContext();
        // La unicidad del nombre se evalúa dentro del mismo AreaId; excluirId ignora el propio rol al editar
        return db.Roles.Any(r =>
            r.Nombre == nombre && r.AreaId == areaId && (!excluirId.HasValue || r.Id != excluirId.Value));
    }

    public void Agregar(Rol rol)
    {
        using var db = new InfusionesDbContext();
        db.Roles.Add(rol);
        db.SaveChanges();
    }

    public void Modificar(Rol rol)
    {
        using var db = new InfusionesDbContext();
        var existente = db.Roles.FirstOrDefault(r => r.Id == rol.Id)
            ?? throw new InvalidOperationException("El rol no existe.");

        existente.Nombre = rol.Nombre;
        existente.SueldoBase = rol.SueldoBase;
        existente.AreaId = rol.AreaId;
        db.SaveChanges();
    }

    public bool TieneEmpleados(int id)
    {
        using var db = new InfusionesDbContext();
        return db.Empleados.Any(e => e.RolId == id);
    }

    public void Eliminar(int id)
    {
        using var db = new InfusionesDbContext();
        var rol = db.Roles.FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException("El rol no existe.");

        // Segunda defensa exacta a TieneEmpleados() en caso de llamada directa a Eliminar()
        if (db.Empleados.Any(e => e.RolId == id))
            throw new InvalidOperationException("No se puede eliminar: el rol tiene empleados asignados.");

        db.Roles.Remove(rol);
        db.SaveChanges();
    }
}
