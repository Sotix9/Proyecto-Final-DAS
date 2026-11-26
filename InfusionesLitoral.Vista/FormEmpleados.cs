using InfusionesLitoral.Controladora;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Vista;

public partial class FormEmpleados : Form
{
    private readonly EmpleadoControladora _controladora = new();
    private readonly AreaControladora _areas = new();
    private readonly RolControladora _roles = new();
    private int? _idSeleccionado;

    public FormEmpleados()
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
            if (dgv.Columns.Contains("Rol"))
                dgv.Columns["Rol"]!.Visible = false;
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"]!.Visible = false;
            if (dgv.Columns.Contains("RolId"))
                dgv.Columns["RolId"]!.Visible = false;
            if (dgv.Columns.Contains("FechaIngreso"))
                dgv.Columns["FechaIngreso"]!.HeaderText = "Fecha de ingreso";
            if (dgv.Columns.Contains("AreaNombre"))
                dgv.Columns["AreaNombre"]!.HeaderText = "Área";
            if (dgv.Columns.Contains("RolNombre"))
                dgv.Columns["RolNombre"]!.HeaderText = "Rol";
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
        numLegajo.Value = 0;
        numDni.Value = 0;
        txtNombre.Clear();
        txtApellido.Clear();
        dtpIngreso.Value = DateTime.Today;
        if (cmbArea.Items.Count > 0)
            cmbArea.SelectedIndex = 0;
        chkActivo.Checked = true;
        chkActivo.Enabled = false;
        btnGuardar.Text = "Agregar";
        dgv.CurrentCell = null;
    }

    private void cmbArea_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbArea.SelectedValue is int areaId)
            cmbRol.DataSource = _roles.Listar(null, areaId);
        else
            cmbRol.DataSource = null;
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => CargarGrilla();

    private void btnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is not Empleado emp)
            return;

        _idSeleccionado = emp.Id;
        numLegajo.Value = emp.Legajo;
        numDni.Value = emp.Dni;
        txtNombre.Text = emp.Nombre;
        txtApellido.Text = emp.Apellido;
        dtpIngreso.Value = emp.FechaIngreso;
        cmbArea.SelectedValue = emp.Rol.AreaId;
        cmbRol.SelectedValue = emp.RolId;
        chkActivo.Checked = emp.Activo;
        chkActivo.Enabled = true;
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

            if (cmbRol.SelectedValue is not int rolId)
            {
                MessageBox.Show("Seleccione un rol.", "Aviso");
                return;
            }

            if (_idSeleccionado is null)
            {
                _controladora.GuardarNuevo(
                    (int)numLegajo.Value,
                    (int)numDni.Value,
                    txtNombre.Text,
                    txtApellido.Text,
                    dtpIngreso.Value,
                    areaId,
                    rolId);
                MessageBox.Show("Empleado agregado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _controladora.Modificar(
                    _idSeleccionado.Value,
                    (int)numLegajo.Value,
                    (int)numDni.Value,
                    txtNombre.Text,
                    txtApellido.Text,
                    dtpIngreso.Value,
                    areaId,
                    rolId,
                    chkActivo.Checked);
                MessageBox.Show("Empleado modificado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show("Seleccione un empleado.", "Aviso");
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
