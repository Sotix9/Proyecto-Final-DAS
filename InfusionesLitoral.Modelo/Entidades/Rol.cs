namespace InfusionesLitoral.Modelo.Entidades;

public class Rol
{
    public int Id { get; set; } // Clave primaria
    public string Nombre { get; set; } = string.Empty;
    public decimal SueldoBase { get; set; }
    public int AreaId { get; set; } // Clave foranea

    // Propiedad de navegación hacia 'Area'
    public Area Area { get; set; } = null!; 

    // Relacion 1 Rol -> N empleados
    public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    // Propiedad calculada de solo lectura (get sin set) que expone el nombre del area, manejando valores nulos 
    public string AreaNombre => Area?.Nombre ?? string.Empty;
}
