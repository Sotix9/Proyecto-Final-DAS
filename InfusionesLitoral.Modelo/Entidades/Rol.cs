namespace InfusionesLitoral.Modelo.Entidades;

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal SueldoBase { get; set; }
    public int AreaId { get; set; }

    public Area Area { get; set; } = null!;
    public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public string AreaNombre => Area?.Nombre ?? string.Empty;
}
