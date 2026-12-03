namespace InfusionesLitoral.Modelo.Entidades;

public class Empleado
{
    public int Id { get; set; } // Clave primaria
    public int Legajo { get; set; }
    public int Dni { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public int RolId { get; set; } // Clave foranea
    public bool Activo { get; set; } = true;

    // Propiedad de navegación hacia Rol (null! porque EF la completa al cargar o guardar)
    public Rol Rol { get; set; } = null!;

    // Propiedades calculadas de solo lectura (get sin set)
    public string AreaNombre => Rol?.Area?.Nombre ?? string.Empty;
    public string RolNombre => Rol?.Nombre ?? string.Empty;
    public decimal SueldoBase => Rol?.SueldoBase ?? 0;
}
