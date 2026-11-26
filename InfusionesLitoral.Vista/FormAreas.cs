using InfusionesLitoral.Controladora;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Vista;

public partial class FormAreas : Form
{
    private readonly AreaControladora _controladora = new();
    private int? _idSeleccionado;

    public FormAreas()
    {
        InitializeComponent();
        CargarGrilla();
    }

    private void CargarGrilla()
    {
        try
        {
            dgv.DataSource = null;
            dgv.DataSource = _controladora.Listar(txtBuscar.Text);
            if (dgv.Columns.Contains("Roles"))
                dgv.Columns["Roles"]!.Visible = false;
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"]!.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        LimpiarCampos();
    }

    private void LimpiarCampos()
    {
        _idSeleccionado = null;
        txtNombre.Clear();
        btnGuardar.Text = "Agregar";
        dgv.CurrentCell = null;
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => CargarGrilla();

    private void btnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is not Area a)
            return;

        _idSeleccionado = a.Id;
        txtNombre.Text = a.Nombre;
        btnGuardar.Text = "Modificar";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_idSeleccionado is null)
            {
                _controladora.GuardarNueva(txtNombre.Text);
                MessageBox.Show("Área agregada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _controladora.Modificar(_idSeleccionado.Value, txtNombre.Text);
                MessageBox.Show("Área modificada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            CargarGrilla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (_idSeleccionado is null)
        {
            MessageBox.Show("Seleccione un área.", "Aviso");
            return;
        }

        if (MessageBox.Show("¿Eliminar el área?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _controladora.Eliminar(_idSeleccionado.Value);
            CargarGrilla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
