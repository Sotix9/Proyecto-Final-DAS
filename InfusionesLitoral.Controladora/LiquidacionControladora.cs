using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora
{
    public class LiquidacionControladora
    {
        private readonly LiquidacionDatos _datos = new();
        private readonly EmpleadoDatos _empleados = new();
        private readonly ConceptoDatos _conceptos = new();

        public List<Liquidacion> Listar(int? anio = null, int? mes = null, string? filtroEmpleado = null) =>
            _datos.Listar(anio, mes, filtroEmpleado);

        public Liquidacion? ObtenerConDetalle(int id) => _datos.ObtenerConDetalle(id);

        public void Eliminar(int id) => _datos.Eliminar(id);

        private static void ValidarPeriodo(int anio, int mes)
        {
            if (anio < 2000 || anio > 2100)
                throw new InvalidOperationException("El año ingresado no es válido.");

            if (mes is < 1 or > 12)
                throw new InvalidOperationException("El mes debe estar entre 1 y 12.");
        }

        public Liquidacion CalcularYGuardar(
            int empleadoId,
            int anio,
            int mes,
            IEnumerable<int> conceptosIdsSeleccionados)
        {
            ValidarPeriodo(anio, mes);

            var empleado = _empleados.Listar().FirstOrDefault(e => e.Id == empleadoId && e.Activo)
                ?? throw new InvalidOperationException("El empleado no existe o está inactivo.");

            if (_datos.ExistePeriodo(empleadoId, anio, mes))
                throw new InvalidOperationException("Ya existe una liquidación para ese empleado y período.");

            var liquidacion = Armar(empleado, anio, mes, conceptosIdsSeleccionados);
            _datos.Agregar(liquidacion);
            return liquidacion;
        }

        public (int Liquidadas, List<string> Omitidas) LiquidarPeriodo(
            int anio, int mes, IEnumerable<int> conceptosIds)
        {
            ValidarPeriodo(anio, mes);

            var ids = conceptosIds.ToList();
            var nuevas = new List<Liquidacion>();
            var omitidas = new List<string>();

            foreach (var emp in _empleados.Listar().Where(e => e.Activo))
            {
                if (_datos.ExistePeriodo(emp.Id, anio, mes))
                {
                    omitidas.Add($"{emp.Legajo} - {emp.Apellido}: ya liquidado en {mes:00}/{anio}.");
                    continue;
                }
                nuevas.Add(Armar(emp, anio, mes, ids));
            }

            if (nuevas.Count > 0)
                _datos.AgregarVarias(nuevas);

            return (nuevas.Count, omitidas);
        }

        private Liquidacion Armar(
            Empleado empleado,
            int anio,
            int mes,
            IEnumerable<int> conceptosIdsSeleccionados)
        {
            decimal sueldoBase = empleado.SueldoBase;
            decimal remuneracionDiaria = sueldoBase / 30m;
            decimal valorHoraNormal = sueldoBase / 200m;

            var asistencias = _datos.ObtenerAsistenciasPeriodo(empleado.Id, anio, mes);
            var feriados = _datos.ObtenerFeriadosPeriodo(anio, mes);

            int diasDemora = 0;
            decimal horasExtrasHabiles = 0m;
            decimal horasExtrasFindeOFeriado = 0m;

            foreach (var asistencia in asistencias)
            {
                if (asistencia.TieneDemoraComputable)
                    diasDemora++;

                bool esFinDeSemanaOFeriado =
                    asistencia.Fecha.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
                    feriados.Contains(asistencia.Fecha.Date);

                // los sabados, domingos y feriados todas las horas trabajadas son extras al 100%
                // para los dias habiles son extras las horas posteriores a las 17:00 (al 50%)
                if (esFinDeSemanaOFeriado)
                    horasExtrasFindeOFeriado += asistencia.HorasTrabajadas;
                else
                    horasExtrasHabiles += asistencia.HorasDespuesDeJornada;
            }

            decimal totalDescuentosDemora = Math.Round(diasDemora * (remuneracionDiaria * 0.10m), 2);
            decimal montoExtras50 = Math.Round(horasExtrasHabiles * (valorHoraNormal * 1.50m), 2);
            decimal montoExtras100 = Math.Round(horasExtrasFindeOFeriado * (valorHoraNormal * 2.00m), 2);
            decimal totalHorasExtras = montoExtras50 + montoExtras100;

            var idsElegidos = conceptosIdsSeleccionados.Distinct().ToHashSet();
            var conceptosActivos = _conceptos.Listar()
                .Where(c => c.Activo && idsElegidos.Contains(c.Id))
                .ToList();

            decimal totalAdicionales = 0m;
            decimal totalDeducciones = 0m;

            var liquidacion = new Liquidacion
            {
                EmpleadoId = empleado.Id,
                Anio = anio,
                Mes = mes,
                FechaLiquidacion = DateTime.Today,
                SueldoBase = sueldoBase,
                TotalDescuentosDemora = totalDescuentosDemora,
                TotalHorasExtras = totalHorasExtras
            };

            liquidacion.Detalles.Add(new LiquidacionDetalle
            {
                Descripcion = "Sueldo básico",
                Tipo = TipoDetalleLiquidacion.SueldoBase,
                Importe = sueldoBase
            });

            foreach (var concepto in conceptosActivos)
            {
                if (concepto.Tipo == TipoConcepto.Adicional)
                {
                    totalAdicionales += concepto.Importe;
                    liquidacion.Detalles.Add(new LiquidacionDetalle
                    {
                        ConceptoId = concepto.Id,
                        Descripcion = concepto.Descripcion,
                        Tipo = TipoDetalleLiquidacion.Adicional,
                        Importe = concepto.Importe
                    });
                }
                else if (concepto.Tipo == TipoConcepto.Deduccion)
                {
                    totalDeducciones += concepto.Importe;
                    liquidacion.Detalles.Add(new LiquidacionDetalle
                    {
                        ConceptoId = concepto.Id,
                        Descripcion = concepto.Descripcion,
                        Tipo = TipoDetalleLiquidacion.Deduccion,
                        Importe = concepto.Importe
                    });
                }
            }

            if (montoExtras50 > 0m)
            {
                liquidacion.Detalles.Add(new LiquidacionDetalle
                {
                    Descripcion = $"Horas extras 50% ({horasExtrasHabiles:0.##} hs)",
                    Tipo = TipoDetalleLiquidacion.HoraExtra50,
                    Importe = montoExtras50
                });
            }

            if (montoExtras100 > 0m)
            {
                liquidacion.Detalles.Add(new LiquidacionDetalle
                {
                    Descripcion = $"Horas extras 100% ({horasExtrasFindeOFeriado:0.##} hs)",
                    Tipo = TipoDetalleLiquidacion.HoraExtra100,
                    Importe = montoExtras100
                });
            }

            if (totalDescuentosDemora > 0m)
            {
                liquidacion.Detalles.Add(new LiquidacionDetalle
                {
                    Descripcion = $"Descuento por demoras ({diasDemora} días)",
                    Tipo = TipoDetalleLiquidacion.DescuentoDemora,
                    Importe = totalDescuentosDemora
                });
            }

            liquidacion.TotalAdicionales = totalAdicionales;
            liquidacion.TotalDeducciones = totalDeducciones;
            liquidacion.SueldoNeto = sueldoBase + totalAdicionales + totalHorasExtras - totalDeducciones - totalDescuentosDemora;

            return liquidacion;
        }
    }
}