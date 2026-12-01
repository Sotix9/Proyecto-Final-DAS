using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class AsistenciaDatos
{
    public HashSet<(int EmpleadoId, DateTime Fecha)> ObtenerClaves()
    {
        using var db = new InfusionesDbContext();
        return db.Asistencias.AsNoTracking()
            .Select(a => new { a.EmpleadoId, a.Fecha })
            .AsEnumerable()
            .Select(a => (a.EmpleadoId, a.Fecha.Date))
            .ToHashSet();
    }

    public void AgregarVarias(List<Asistencia> lista)
    {
        using var db = new InfusionesDbContext();
        using var tx = db.Database.BeginTransaction();
        db.Asistencias.AddRange(lista);
        db.SaveChanges();
        tx.Commit();
    }
}