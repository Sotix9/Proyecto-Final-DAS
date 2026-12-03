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

            // Solo se liquidan empleados activos para evitar generar recibos de bajas
            var empleado = _empleados.Listar().FirstOrDefault(e => e.Id == empleadoId && e.Activo)
                ?? throw new InvalidOperationException("El empleado no existe o está inactivo.");

            // Impide duplicar una liquidación ya emitida para el mismo empleado y período
            if (_datos.ExistePeriodo(empleadoId, anio, mes))
                throw new InvalidOperationException("Ya existe una liquidación para ese empleado y período.");

            var liquidacion = Armar(empleado, anio, mes, conceptosIdsSeleccionados);
            _datos.Agregar(liquidacion);
            return liquidacion;
        }

        public (int Liquidadas, List<string> Omitidas) LiquidarPeriodo(int anio, int mes, IEnumerable<int> conceptosIds)
        {
            ValidarPeriodo(anio, mes);

            // Se materializa la lista para evitar enumerarla múltiples veces por cada empleado
            var ids = conceptosIds.ToList();
            var nuevas = new List<Liquidacion>();
            var omitidas = new List<string>();

            foreach (var emp in _empleados.Listar().Where(e => e.Activo))
            {
                // En liquidación masiva se omiten los ya liquidados en el período en vez de abortar todo el lote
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
            // Bases convencionales: 30 días mensuales para jornada diaria y 200 horas para valor hora normal
            decimal remuneracionDiaria = sueldoBase / 30m;
            decimal valorHoraNormal = sueldoBase / 200m;

            var asistencias = _datos.ObtenerAsistenciasPeriodo(empleado.Id, anio, mes);
            var feriados = _datos.ObtenerFeriadosPeriodo(anio, mes);

            int diasDemora = 0;
            decimal horasExtrasHabiles = 0m;
            decimal horasExtrasFindeOFeriado = 0m;

            foreach (var asistencia in asistencias)
            {
                // Contador para días con demora
                if (asistencia.TieneDemoraComputable)
                    diasDemora++;

                bool esFinDeSemanaOFeriado =
                    asistencia.Fecha.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
                    feriados.Contains(asistencia.Fecha.Date);

                if (esFinDeSemanaOFeriado)
                    // Acumulador de horas extras trabajadas en fines de semana o feriados
                    horasExtrasFindeOFeriado += asistencia.HorasTrabajadas;
                else
                    // Acumulador de horas extras hábiles
                    horasExtrasHabiles += asistencia.HorasDespuesDeJornada;
            }

            // Cada día con demora computable descuenta el 10% de una remuneración diaria
            decimal totalDescuentosDemora = Math.Round(diasDemora * (remuneracionDiaria * 0.10m), 2);
            // A cada hora extra se le añade el 50% del valor de la hora normal
            decimal montoExtras50 = Math.Round(horasExtrasHabiles * (valorHoraNormal * 1.50m), 2);
            // A cada hora extra en fines de semana o feriados se le añade el 100% del valor de la hora normal
            decimal montoExtras100 = Math.Round(horasExtrasFindeOFeriado * (valorHoraNormal * 2.00m), 2);
            decimal totalHorasExtras = montoExtras50 + montoExtras100;

            // HashSet evita sumar dos veces el mismo concepto si viene repetido en la selección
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

            // Solo se agregan líneas de detalle cuando el importe resultante es mayor a cero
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
            // Neto final: haberes remunerativos/adicionales/extras menos deducciones y descuentos por demora
            liquidacion.SueldoNeto = sueldoBase + totalAdicionales + totalHorasExtras - totalDeducciones - totalDescuentosDemora;

            return liquidacion;
        }
    }
}