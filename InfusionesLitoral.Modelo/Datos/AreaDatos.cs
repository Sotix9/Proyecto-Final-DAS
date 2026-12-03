using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class AreaDatos
{
    public List<Area> Listar(string? filtro = null)
    {
        using var db = new InfusionesDbContext();
        // AsNoTracking evita seguimiento de cambios en entidades de solo lectura
        var query = db.Areas.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim();
            query = query.Where(a => a.Nombre.Contains(f));
        }

        return query.OrderBy(a => a.Nombre).ToList();
    }

    public Area? ObtenerPorId(int id)
    {
        using var db = new InfusionesDbContext();
        return db.Areas.AsNoTracking().FirstOrDefault(a => a.Id == id);
    }

    public bool ExisteNombre(string nombre, int? excluirId = null)
    {
        using var db = new InfusionesDbContext();
        return db.Areas.Any(a =>
            a.Nombre == nombre && (!excluirId.HasValue || a.Id != excluirId.Value));
    }

    public void Agregar(Area area)
    {
        using var db = new InfusionesDbContext();
        db.Areas.Add(area);
        db.SaveChanges();
    }

    public void Modificar(Area area)
    {
        using var db = new InfusionesDbContext();
        var existente = db.Areas.FirstOrDefault(a => a.Id == area.Id)
            ?? throw new InvalidOperationException("El área no existe.");

        existente.Nombre = area.Nombre;
        db.SaveChanges();
    }

    public bool TieneRoles(int id)
    {
        using var db = new InfusionesDbContext();
        return db.Roles.Any(r => r.AreaId == id);
    }

    public void Eliminar(int id)
    {
        using var db = new InfusionesDbContext();
        var area = db.Areas.FirstOrDefault(a => a.Id == id)
            ?? throw new InvalidOperationException("El área no existe.");

        // Segunda defensa exacta a TieneRoles() en caso de llamada directa a Eliminar(), manteniendo seguridad e integridad de los datos
        if (db.Roles.Any(r => r.AreaId == id))
            throw new InvalidOperationException("No se puede eliminar: el área tiene roles asociados.");

        db.Areas.Remove(area);
        db.SaveChanges();
    }
}
