namespace InfusionesLitoral.Vista;

partial class FormEmpleados
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView dgv = null!;
    private TextBox txtBuscar = null!;
    private Button btnBuscar = null!;
    private NumericUpDown numLegajo = null!;
    private NumericUpDown numDni = null!;
    private TextBox txtNombre = null!;
    private TextBox txtApellido = null!;
    private DateTimePicker dtpIngreso = null!;
    private ComboBox cmbArea = null!;
    private ComboBox cmbRol = null!;
    private CheckBox chkActivo = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnBaja = null!;
    private Label lblBuscar = null!;
    private Label lblLegajo = null!;
    private Label lblDni = null!;
    private Label lblNombre = null!;
    private Label lblApellido = null!;
    private Label lblIngreso = null!;
    private Label lblArea = null!;
    private Label lblRol = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        dgv = new DataGridView();
        txtBuscar = new TextBox();
        btnBuscar = new Button();
        numLegajo = new NumericUpDown();
        numDni = new NumericUpDown();
        txtNombre = new TextBox();
        txtApellido = new TextBox();
        dtpIngreso = new DateTimePicker();
        cmbArea = new ComboBox();
        cmbRol = new ComboBox();
        chkActivo = new CheckBox();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnBaja = new Button();
        lblBuscar = new Label();
        lblLegajo = new Label();
        lblDni = new Label();
        lblNombre = new Label();
        lblApellido = new Label();
        lblIngreso = new Label();
        lblArea = new Label();
        lblRol = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numLegajo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDni).BeginInit();
        SuspendLayout();

        lblBuscar.Location = new Point(20, 20);
        lblBuscar.Size = new Size(50, 23);
        lblBuscar.Text = "Buscar";

        txtBuscar.Location = new Point(75, 17);
        txtBuscar.Size = new Size(280, 23);

        btnBuscar.Location = new Point(370, 16);
        btnBuscar.Size = new Size(90, 25);
        btnBuscar.Text = "Buscar";
        btnBuscar.Click += btnBuscar_Click;

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Location = new Point(20, 55);
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(860, 250);
        dgv.SelectionChanged += dgv_SelectionChanged;

        lblLegajo.Location = new Point(20, 325);
        lblLegajo.Text = "Legajo";
        numLegajo.Location = new Point(80, 322);
        numLegajo.Maximum = 99999;
        numLegajo.Size = new Size(100, 23);

        lblDni.Location = new Point(200, 325);
        lblDni.Text = "DNI";
        numDni.Location = new Point(240, 322);
        numDni.Maximum = 99999999;
        numDni.Size = new Size(110, 23);

        lblNombre.Location = new Point(370, 325);
        lblNombre.Text = "Nombre";
        txtNombre.Location = new Point(430, 322);
        txtNombre.MaxLength = 60;
        txtNombre.Size = new Size(170, 23);

        lblApellido.Location = new Point(620, 325);
        lblApellido.Text = "Apellido";
        txtApellido.Location = new Point(685, 322);
        txtApellido.MaxLength = 60;
        txtApellido.Size = new Size(195, 23);

        lblIngreso.Location = new Point(20, 365);
        lblIngreso.Text = "Ingreso";
        dtpIngreso.Format = DateTimePickerFormat.Short;
        dtpIngreso.Location = new Point(80, 362);
        dtpIngreso.Size = new Size(110, 23);

        lblArea.Location = new Point(210, 365);
        lblArea.Text = "Área";
        cmbArea.DisplayMember = "Nombre";
        cmbArea.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArea.Location = new Point(250, 362);
        cmbArea.Size = new Size(170, 23);
        cmbArea.ValueMember = "Id";
        cmbArea.SelectedIndexChanged += cmbArea_SelectedIndexChanged;

        lblRol.Location = new Point(440, 365);
        lblRol.Text = "Rol";
        cmbRol.DisplayMember = "Nombre";
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Location = new Point(475, 362);
        cmbRol.Size = new Size(170, 23);
        cmbRol.ValueMember = "Id";

        chkActivo.Location = new Point(670, 364);
        chkActivo.Text = "Activo";
        chkActivo.Checked = true;

        btnNuevo.Location = new Point(20, 420);
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Location = new Point(130, 420);
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;

        btnBaja.Location = new Point(240, 420);
        btnBaja.Size = new Size(120, 30);
        btnBaja.Text = "Baja lógica";
        btnBaja.Click += btnBaja_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 470);
        Controls.AddRange(new Control[]
        {
            lblBuscar, txtBuscar, btnBuscar, dgv,
            lblLegajo, numLegajo, lblDni, numDni, lblNombre, txtNombre, lblApellido, txtApellido,
            lblIngreso, dtpIngreso, lblArea, cmbArea, lblRol, cmbRol, chkActivo,
            btnNuevo, btnGuardar, btnBaja
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Empleados";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numLegajo).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDni).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
