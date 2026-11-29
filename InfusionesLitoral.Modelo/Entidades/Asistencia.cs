using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Modelo.Entidades
{
    public class Asistencia
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }

        public Empleado? Empleado { get; set; }

        // Demora >= 15 min respecto de las 08:00 hs
        public bool TieneDemoraComputable =>
            (HoraEntrada - TimeSpan.FromHours(8)) >= TimeSpan.FromMinutes(15);

        // Horas trabajadas después de las 17:00 hs
        public decimal HorasExtras =>
            HoraSalida > TimeSpan.FromHours(17)
                ? Convert.ToDecimal((HoraSalida - TimeSpan.FromHours(17)).TotalHours)
                : 0m;
    }
}
