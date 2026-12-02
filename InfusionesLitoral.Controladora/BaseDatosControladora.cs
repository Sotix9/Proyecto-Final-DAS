using InfusionesLitoral.Modelo.Datos;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.Controladora;

public static class BaseDatosControladora
{
    public static void Inicializar()
    {
        using var db = new InfusionesDbContext();
        db.Database.Migrate();
        DatosIniciales.Cargar(db);
    }
}