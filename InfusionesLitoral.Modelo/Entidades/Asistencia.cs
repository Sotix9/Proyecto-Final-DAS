using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Modelo.Entidades
{
    public class Asistencia
    {
        public int Id { get; set; } // Clave primaria
        public int EmpleadoId { get; set; } // Clave Foránea
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }

        public Empleado? Empleado { get; set; }

        // Demora >= 15 min respecto de las 08:00 hs
        public bool TieneDemoraComputable =>
            (HoraEntrada - TimeSpan.FromHours(8)) >= TimeSpan.FromMinutes(15);

        // Total de horas trabajadas en el día (salida - entrada)
        public decimal HorasTrabajadas =>
            HoraSalida > HoraEntrada
                ? (decimal)(HoraSalida - HoraEntrada).Ticks / TimeSpan.TicksPerHour
                : 0m;

        // Horas trabajadas después de las 17:00 hs (extras de un día hábil)
        public decimal HorasDespuesDeJornada =>
            HoraSalida > TimeSpan.FromHours(17)
                ? (decimal)(HoraSalida - TimeSpan.FromHours(17)).Ticks / TimeSpan.TicksPerHour
                : 0m;
    }
}
