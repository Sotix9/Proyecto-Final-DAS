namespace InfusionesLitoral.Vista;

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

    private void btnLiquidaciones_Click(object sender, EventArgs e)
    {
        using var frm = new FormLiquidaciones();
        frm.ShowDialog(this);
    }
}
