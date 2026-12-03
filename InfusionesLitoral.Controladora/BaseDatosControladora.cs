using InfusionesLitoral.Modelo.Datos;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Controladora;

public static class BaseDatosControladora
{
    public static void Inicializar()
    {
        using var db = new InfusionesDbContext();
        // Aplica migraciones pendientes al arrancar para dejar el esquema actualizado en entornos nuevos
        db.Database.Migrate();
        DatosIniciales.Cargar(db);
    }
}