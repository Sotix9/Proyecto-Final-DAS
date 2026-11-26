namespace InfusionesLitoral.Modelo.Entidades;

public class Area
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Rol> Roles { get; set; } = new List<Rol>();
}
