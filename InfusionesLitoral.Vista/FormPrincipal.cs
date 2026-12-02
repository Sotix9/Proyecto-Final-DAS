namespace InfusionesLitoral.Vista;
using InfusionesLitoral.Controladora;

public partial class FormPrincipal : Form
{
    public FormPrincipal()
    {
        InitializeComponent();
    }

    private void btnAreas_Click(object? sender, EventArgs e)
    {
        using var frm = new FormAreas();
        frm.ShowDialog(this);
    }

    private void btnRoles_Click(object? sender, EventArgs e)
    {
        using var frm = new FormRoles();
        frm.ShowDialog(this);
    }

    private void btnEmpleados_Click(object? sender, EventArgs e)
    {
        using var frm = new FormEmpleados();
        frm.ShowDialog(this);
    }

    private void btnConceptos_Click(object? sender, EventArgs e)
    {
        using var frm = new FormConceptos();
        frm.ShowDialog(this);
    }

    private void btnFeriados_Click(object? sender, EventArgs e)
    {
        using var frm = new FormFeriados();
        frm.ShowDialog(this);
    }
    private void btnLiquidaciones_Click(object sender, EventArgs e)
    {
        using var frm = new FormLiquidaciones();
        frm.ShowDialog(this);
    }

    private void btnImportarEmpleados_Click(object sender, EventArgs e) => Importar(true);

    private void btnImportarAsistencias_Click(object sender, EventArgs e) => Importar(false);

    private void Importar(bool empleados)
    {
        using var dlg = new OpenFileDialog { Filter = "Excel (*.xlsx)|*.xlsx" };
        if (dlg.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var importador = new ImportacionControladora();
            var res = empleados
                ? importador.ImportarEmpleados(dlg.FileName)
                : importador.ImportarAsistencias(dlg.FileName);

            string msg = $"Importados: {res.Importados}\nRechazados: {res.Rechazados.Count}";
            if (res.Rechazados.Count > 0)
                msg += "\n\n" + string.Join("\n", res.Rechazados.Take(15));

            MessageBox.Show(msg, "Resultado de la importación",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error al importar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}