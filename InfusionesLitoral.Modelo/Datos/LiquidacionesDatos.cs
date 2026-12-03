using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InfusionesLitoral.Modelo.Entidades;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Modelo.Datos
{
    public class LiquidacionDatos
    {
        public List<Liquidacion> Listar(int? anio = null, int? mes = null, string? filtroEmpleado = null)
        {
            using var db = new InfusionesDbContext();
            // Incluye Empleado y Rol para mostrar datos del trabajador sin consultas adicionales
            IQueryable<Liquidacion> query = db.Liquidaciones
                .AsNoTracking()
                .Include(l => l.Empleado)
                .ThenInclude(e => e!.Rol);

            if (anio.HasValue)
                query = query.Where(l => l.Anio == anio.Value);

            if (mes.HasValue)
                query = query.Where(l => l.Mes == mes.Value);

            if (!string.IsNullOrWhiteSpace(filtroEmpleado))
            {
                var f = filtroEmpleado.Trim();
                query = query.Where(l =>
                    l.Empleado != null && (
                        l.Empleado.Nombre.Contains(f) ||
                        l.Empleado.Apellido.Contains(f) ||
                        l.Empleado.Legajo.ToString().Contains(f)));
            }

            // Muestra primero los períodos más recientes y ordena por legajo dentro de cada período
            return query
                .OrderByDescending(l => l.Anio)
                .ThenByDescending(l => l.Mes)
                .ThenBy(l => l.Empleado!.Legajo)
                .ToList();
        }

        public Liquidacion? ObtenerConDetalle(int id)
        {
            using var db = new InfusionesDbContext();
            // Carga jerarquía completa (Empleado -> Rol -> Area) y líneas de Detalles para el recibo/vista
            return db.Liquidaciones
                .AsNoTracking()
                .Include(l => l.Empleado)
                .ThenInclude(e => e!.Rol)
                .ThenInclude(r => r!.Area)
                .Include(l => l.Detalles)
                .FirstOrDefault(l => l.Id == id);
        }

        public bool ExistePeriodo(int empleadoId, int anio, int mes)
        {
            using var db = new InfusionesDbContext();
            return db.Liquidaciones.Any(l =>
                l.EmpleadoId == empleadoId && l.Anio == anio && l.Mes == mes);
        }

        public List<Asistencia> ObtenerAsistenciasPeriodo(int empleadoId, int anio, int mes)
        {
            using var db = new InfusionesDbContext();
            return db.Asistencias
                .AsNoTracking()
                .Where(a => a.EmpleadoId == empleadoId &&
                            a.Fecha.Year == anio &&
                            a.Fecha.Month == mes)
                .ToList();
        }

        public HashSet<DateTime> ObtenerFeriadosPeriodo(int anio, int mes)
        {
            using var db = new InfusionesDbContext();
            // Proyecta fechas normalizadas a .Date en un HashSet para consultar feriados en O(1) al calcular extras
            return db.Feriados
                .AsNoTracking()
                .Where(f => f.Fecha.Year == anio && f.Fecha.Month == mes)
                .Select(f => f.Fecha.Date)
                .ToHashSet();
        }

        public void Agregar(Liquidacion liquidacion)
        {
            using var db = new InfusionesDbContext();
            // EF inserta la liquidación y sus Detalles en cascada al guardar
            db.Liquidaciones.Add(liquidacion);
            db.SaveChanges();
        }

        public void AgregarVarias(List<Liquidacion> liquidaciones)
        {
            using var db = new InfusionesDbContext();
            using var tx = db.Database.BeginTransaction();
            db.Liquidaciones.AddRange(liquidaciones);
            db.SaveChanges();
            tx.Commit();
        }
    }
}
