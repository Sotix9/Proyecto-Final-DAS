using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class FeriadoDatos
{
    public List<Feriado> Listar(int? anio = null)
    {
        using var db = new InfusionesDbContext();
        var query = db.Feriados.AsNoTracking().AsQueryable();

        if (anio.HasValue)
            query = query.Where(f => f.Fecha.Year == anio.Value);

        return query.OrderBy(f => f.Fecha).ToList();
    }

    public bool ExisteFecha(DateTime fecha)
    {
        using var db = new InfusionesDbContext();
        // Normaliza a medianoche para comparar el día calendario sin importar la hora de entrada
        var dia = fecha.Date;
        return db.Feriados.Any(f => f.Fecha == dia);
    }

    public void Agregar(Feriado feriado)
    {
        using var db = new InfusionesDbContext();
        db.Feriados.Add(feriado);
        db.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var db = new InfusionesDbContext();
        var feriado = db.Feriados.FirstOrDefault(f => f.Id == id)
            ?? throw new InvalidOperationException("El feriado no existe.");

        db.Feriados.Remove(feriado);
        db.SaveChanges();
    }
}