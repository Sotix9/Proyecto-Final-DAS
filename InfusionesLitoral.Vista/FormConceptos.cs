using InfusionesLitoral.Controladora;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Vista;

public partial class FormConceptos : Form
{
    private readonly ConceptoControladora _controladora = new();
    private int? _idSeleccionado;

    public FormConceptos()
    {
        InitializeComponent();
        cmbTipo.DataSource = Enum.GetValues(typeof(TipoConcepto));
        CargarGrilla();
    }

    private void CargarGrilla()
    {
        try
        {
            dgv.DataSource = null;
            dgv.DataSource = _controladora.Listar(txtBuscar.Text);
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"]!.Visible = false;
            if (dgv.Columns.Contains("Descripcion"))
                dgv.Columns["Descripcion"]!.HeaderText = "Descripción";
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
        txtDescripcion.Clear();
        cmbTipo.SelectedIndex = 0;
        numImporte.Value = 0;
        chkActivo.Checked = true;
        chkActivo.Enabled = false;
        btnGuardar.Text = "Agregar";
        dgv.CurrentCell = null;
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => CargarGrilla();

    private void btnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is not Concepto c)
            return;

        _idSeleccionado = c.Id;
        txtDescripcion.Text = c.Descripcion;
        cmbTipo.SelectedItem = c.Tipo;
        numImporte.Value = c.Importe;
        chkActivo.Checked = c.Activo;
        chkActivo.Enabled = true;
        btnGuardar.Text = "Modificar";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var tipo = (TipoConcepto)cmbTipo.SelectedItem!;

            if (_idSeleccionado is null)
            {
                _controladora.GuardarNuevo(txtDescripcion.Text, tipo, numImporte.Value);
                MessageBox.Show("Concepto agregado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _controladora.Modificar(
                    _idSeleccionado.Value,
                    txtDescripcion.Text,
                    tipo,
                    numImporte.Value,
                    chkActivo.Checked);
                MessageBox.Show("Concepto modificado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            CargarGrilla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnBaja_Click(object? sender, EventArgs e)
    {
        if (_idSeleccionado is null)
        {
            MessageBox.Show("Seleccione un concepto.", "Aviso");
            return;
        }

        try
        {
            _controladora.DarDeBaja(_idSeleccionado.Value);
            CargarGrilla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
