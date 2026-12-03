using InfusionesLitoral.Modelo.Datos;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Controladora;

public class ConceptoControladora
{
    private readonly ConceptoDatos _datos = new();

    public List<Concepto> Listar(string? filtro = null) => _datos.Listar(filtro);

    public Concepto? Obtener(int id) => _datos.ObtenerPorId(id);

    public void GuardarNuevo(string descripcion, TipoConcepto tipo, decimal importe)
    {
        Validar(descripcion, importe);

        if (_datos.ExisteDescripcion(descripcion.Trim()))
            throw new InvalidOperationException("Ya existe un concepto con esa descripción.");

        // Los conceptos nuevos se crean activos por defecto para que estén disponibles en liquidaciones
        _datos.Agregar(new Concepto
        {
            Descripcion = descripcion.Trim(),
            Tipo = tipo,
            Importe = importe,
            Activo = true
        });
    }

    public void Modificar(int id, string descripcion, TipoConcepto tipo, decimal importe, bool activo)
    {
        Validar(descripcion, importe);

        if (_datos.ExisteDescripcion(descripcion.Trim(), id))
            throw new InvalidOperationException("Ya existe otro concepto con esa descripción.");

        _datos.Modificar(new Concepto
        {
            Id = id,
            Descripcion = descripcion.Trim(),
            Tipo = tipo,
            Importe = importe,
            Activo = activo
        });
    }

    // Baja lógica para conservar el historial en liquidaciones ya generadas
    public void DarDeBaja(int id) => _datos.BajaLogica(id);

    private static void Validar(string descripcion, decimal importe)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new InvalidOperationException("La descripción es obligatoria.");

        if (descripcion.Trim().Length > 80)
            throw new InvalidOperationException("La descripción no puede superar los 80 caracteres.");

        if (importe <= 0)
            throw new InvalidOperationException("El importe debe ser mayor a cero.");
    }
}
