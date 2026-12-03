using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Modelo.Datos;

public static class DatosIniciales
{
    public static void Cargar(InfusionesDbContext db)
    {
        // Si ya existen datos en 'Areas' o 'Roles', los mantiene sin modificar o sobreescribirlos
        if (db.Areas.Any() || db.Roles.Any())
            return;

        // Creación de áreas manual
        db.Areas.AddRange(
            CrearArea("Producción",
                ("Operario", 900000m), ("Supervisora", 1300000m)),
            CrearArea("Administración",
                ("Analista", 1100000m)),
            CrearArea("Logística",
                ("Operario", 850000m), ("Supervisora", 1250000m)),
            CrearArea("Mantenimiento",
                ("Técnico", 1000000m)),
            CrearArea("Control de calidad",
                ("Inspectora", 1000000m), ("Supervisora", 1300000m)));

        db.SaveChanges();
    }

    private static Area CrearArea(string nombre, params (string Rol, decimal Sueldo)[] roles)
    {
        var area = new Area { Nombre = nombre };
        // Al agregar a area.Roles dentro del mismo DbContext, EF resuelve la FK AreaId al guardar
        foreach (var (rol, sueldo) in roles)
            area.Roles.Add(new Rol { Nombre = rol, SueldoBase = sueldo });
        return area;
    }
}