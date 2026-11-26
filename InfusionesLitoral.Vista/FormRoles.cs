using InfusionesLitoral.Controladora;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Vista;

public partial class FormRoles : Form
{
    private readonly RolControladora _controladora = new();
    private readonly AreaControladora _areas = new();
    private int? _idSeleccionado;

    public FormRoles()
    {
        InitializeComponent();
        CargarAreas();
        CargarGrilla();
    }

    private void CargarAreas()
    {
        try
        {
            cmbArea.DataSource = _areas.Listar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CargarGrilla()
    {
        try
        {
            dgv.DataSource = null;
            dgv.DataSource = _controladora.Listar(txtBuscar.Text);
            if (dgv.Columns.Contains("Area"))
                dgv.Columns["Area"]!.Visible = false;
            if (dgv.Columns.Contains("Empleados"))
                dgv.Columns["Empleados"]!.Visible = false;
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"]!.Visible = false;
            if (dgv.Columns.Contains("AreaId"))
                dgv.Columns["AreaId"]!.Visible = false;
            if (dgv.Columns.Contains("AreaNombre"))
                dgv.Columns["AreaNombre"]!.HeaderText = "Área";
            if (dgv.Columns.Contains("SueldoBase"))
                dgv.Columns["SueldoBase"]!.HeaderText = "Sueldo base";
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
        numSueldo.Value = 0;
        if (cmbArea.Items.Count > 0)
            cmbArea.SelectedIndex = 0;
        btnGuardar.Text = "Agregar";
        dgv.CurrentCell = null;
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => CargarGrilla();

    private void btnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is not Rol r)
            return;

        _idSeleccionado = r.Id;
        txtNombre.Text = r.Nombre;
        numSueldo.Value = r.SueldoBase;
        cmbArea.SelectedValue = r.AreaId;
        btnGuardar.Text = "Modificar";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cmbArea.SelectedValue is not int areaId)
            {
                MessageBox.Show("Seleccione un área.", "Aviso");
                return;
            }

            if (_idSeleccionado is null)
            {
                _controladora.GuardarNuevo(txtNombre.Text, numSueldo.Value, areaId);
                MessageBox.Show("Rol agregado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _controladora.Modificar(_idSeleccionado.Value, txtNombre.Text, numSueldo.Value, areaId);
                MessageBox.Show("Rol modificado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show("Seleccione un rol.", "Aviso");
            return;
        }

        if (MessageBox.Show("¿Eliminar el rol?", "Confirmar",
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
