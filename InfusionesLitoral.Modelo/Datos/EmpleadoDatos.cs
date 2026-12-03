using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos;

public class EmpleadoDatos
{
    public List<Empleado> Listar(string? filtro = null)
    {
        using var db = new InfusionesDbContext();
        // Carga Rol y Area en la misma consulta para el uso de propiedades calculadas (AreaNombre, RolNombre, SueldoBase)
        IQueryable<Empleado> query = db.Empleados
            .AsNoTracking()
            .Include(e => e.Rol)
            .ThenInclude(r => r.Area);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim();
            query = query.Where(e =>
                e.Nombre.Contains(f) ||
                e.Apellido.Contains(f) ||
                e.Legajo.ToString().Contains(f) ||
                e.Dni.ToString().Contains(f));
        }

        return query.OrderBy(e => e.Legajo).ToList();
    }

    public Empleado? ObtenerPorId(int id)
    {
        using var db = new InfusionesDbContext();
        return db.Empleados.AsNoTracking().FirstOrDefault(e => e.Id == id);
    }

    public bool ExisteLegajo(int legajo, int? excluirId = null)
    {
        using var db = new InfusionesDbContext();
        return db.Empleados.Any(e =>
            e.Legajo == legajo && (!excluirId.HasValue || e.Id != excluirId.Value));
    }

    public bool ExisteDni(int dni, int? excluirId = null)
    {
        using var db = new InfusionesDbContext();
        return db.Empleados.Any(e =>
            e.Dni == dni && (!excluirId.HasValue || e.Id != excluirId.Value));
    }

    public void Agregar(Empleado empleado)
    {
        using var db = new InfusionesDbContext();
        db.Empleados.Add(empleado);
        db.SaveChanges();
    }

    public void Modificar(Empleado empleado)
    {
        using var db = new InfusionesDbContext();
        var existente = db.Empleados.FirstOrDefault(e => e.Id == empleado.Id)
            ?? throw new InvalidOperationException("El empleado no existe.");

        existente.Legajo = empleado.Legajo;
        existente.Dni = empleado.Dni;
        existente.Nombre = empleado.Nombre;
        existente.Apellido = empleado.Apellido;
        existente.FechaIngreso = empleado.FechaIngreso;
        existente.RolId = empleado.RolId;
        existente.Activo = empleado.Activo;
        db.SaveChanges();
    }

    public void BajaLogica(int id)
    {
        using var db = new InfusionesDbContext();
        var empleado = db.Empleados.FirstOrDefault(e => e.Id == id)
            ?? throw new InvalidOperationException("El empleado no existe.");

        // Desactiva el empleado para conservar su historial en asistencias y liquidaciones
        empleado.Activo = false;
        db.SaveChanges();
    }
}
