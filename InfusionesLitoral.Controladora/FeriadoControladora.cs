using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora;

public class FeriadoControladora
{
    private readonly FeriadoDatos _datos = new();

    public List<Feriado> Listar(int? anio = null) => _datos.Listar(anio);

    public void Agregar(DateTime fecha, string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new InvalidOperationException("La descripción del feriado es obligatoria.");

        if (descripcion.Trim().Length > 100)
            throw new InvalidOperationException("La descripción no puede superar los 100 caracteres.");

        if (fecha.Year < 2000 || fecha.Year > 2100)
            throw new InvalidOperationException("La fecha ingresada no es válida.");

        if (_datos.ExisteFecha(fecha))
            throw new InvalidOperationException("Ya existe un feriado cargado en esa fecha.");

        _datos.Agregar(new Feriado { Fecha = fecha.Date, Descripcion = descripcion.Trim() });
    }

    public void Eliminar(int id) => _datos.Eliminar(id);
}