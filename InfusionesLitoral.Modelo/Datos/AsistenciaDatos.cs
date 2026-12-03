using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class AsistenciaDatos
{
    public HashSet<(int EmpleadoId, DateTime Fecha)> ObtenerClaves()
    {
        using var db = new InfusionesDbContext();

        // AsNoTracking() a EmpleadoId y Fecha para minimizar datos traídos de SQL;
        // AsEnumerable() fuerza la ejecución en memoria antes de usar .Date y armar la tupla
        // en un HashSet para búsquedas O(1) al validar duplicados en la importación
        return db.Asistencias.AsNoTracking()
            .Select(a => new { a.EmpleadoId, a.Fecha })
            .AsEnumerable()
            .Select(a => (a.EmpleadoId, a.Fecha.Date))
            .ToHashSet();
    }

    public void AgregarVarias(List<Asistencia> lista)
    {
        using var db = new InfusionesDbContext();

        // Abre transacción explícita para insertar todo el lote de forma atómica:
        // si falla a mitad de camino, el Dispose() al salir del using revierte los cambios
        using var tx = db.Database.BeginTransaction();
        db.Asistencias.AddRange(lista);
        db.SaveChanges();
        tx.Commit();
    }
}