namespace InfusionesLitoral.Modelo.Entidades;

public class Area
{
    // Clave primaria
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    // Relacion 1 área -> N roles
    public ICollection<Rol> Roles { get; set; } = new List<Rol>();
}
