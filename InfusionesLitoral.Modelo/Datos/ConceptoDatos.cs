using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class ConceptoDatos
{
    public List<Concepto> Listar(string? filtro = null)
    {
        using var db = new InfusionesDbContext();
        var query = db.Conceptos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim();
            query = query.Where(c => c.Descripcion.Contains(f));
        }

        // Agrupa visualmente por tipo (Adicional / Deducción) y ordena alfabéticamente dentro de cada uno
        return query.OrderBy(c => c.Tipo).ThenBy(c => c.Descripcion).ToList();
    }

    public Concepto? ObtenerPorId(int id)
    {
        using var db = new InfusionesDbContext();
        return db.Conceptos.AsNoTracking().FirstOrDefault(c => c.Id == id);
    }

    public bool ExisteDescripcion(string descripcion, int? excluirId = null)
    {
        using var db = new InfusionesDbContext();
        // Al editar un concepto, excluirId permite conservar su propia descripción sin falso duplicado
        return db.Conceptos.Any(c =>
            c.Descripcion == descripcion && (!excluirId.HasValue || c.Id != excluirId.Value));
    }

    public void Agregar(Concepto concepto)
    {
        using var db = new InfusionesDbContext();
        db.Conceptos.Add(concepto);
        db.SaveChanges();
    }

    public void Modificar(Concepto concepto)
    {
        using var db = new InfusionesDbContext();
        var existente = db.Conceptos.FirstOrDefault(c => c.Id == concepto.Id)
            ?? throw new InvalidOperationException("El concepto no existe.");

        existente.Descripcion = concepto.Descripcion;
        existente.Tipo = concepto.Tipo;
        existente.Importe = concepto.Importe;
        existente.Activo = concepto.Activo;
        db.SaveChanges();
    }

    public void BajaLogica(int id)
    {
        using var db = new InfusionesDbContext();
        var concepto = db.Conceptos.FirstOrDefault(c => c.Id == id)
            ?? throw new InvalidOperationException("El concepto no existe.");

        // Desactiva el registro en vez de borrarlo para no romper referencias en liquidaciones históricas
        concepto.Activo = false;
        db.SaveChanges();
    }
}
