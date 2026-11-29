using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Modelo.Entidades
{
    public enum TipoDetalleLiquidacion
    {
        SueldoBase = 1,
        Adicional = 2,
        HoraExtra50 = 3,
        HoraExtra100 = 4,
        Deduccion = 5,
        DescuentoDemora = 6
    }

    public class LiquidacionDetalle
    {
        public int Id { get; set; }
        public int LiquidacionId { get; set; }
        public int? ConceptoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public TipoDetalleLiquidacion Tipo { get; set; }
        public decimal Importe { get; set; }

        public Liquidacion? Liquidacion { get; set; }
        public Concepto? Concepto { get; set; }
    }
}
