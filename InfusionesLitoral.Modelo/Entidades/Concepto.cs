namespace InfusionesLitoral.Modelo.Entidades;

public enum TipoConcepto
{
    Adicional = 1,
    Deduccion = 2
}

public class Concepto
{
    public int Id { get; set; } // Clave primaria
    public string Descripcion { get; set; } = string.Empty;
    public TipoConcepto Tipo { get; set; }
    public decimal Importe { get; set; }
    public bool Activo { get; set; } = true;
}
