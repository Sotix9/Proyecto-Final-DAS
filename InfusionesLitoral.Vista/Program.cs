using InfusionesLitoral.Controladora;

namespace InfusionesLitoral.Vista;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            BaseDatosControladora.Inicializar();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo conectar con la base de datos:\n" + ex.Message);
            return;
        }
        Application.Run(new FormPrincipal());
    }
}