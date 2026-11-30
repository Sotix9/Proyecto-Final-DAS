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
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Location = new Point(20, 55);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(860, 250);
        dgv.TabIndex = 3;
        dgv.SelectionChanged += dgv_SelectionChanged;
        // 
        // txtBuscar
        // 
        txtBuscar.Location = new Point(75, 17);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(280, 23);
        txtBuscar.TabIndex = 1;
        // 
        // btnBuscar
        // 
        btnBuscar.Location = new Point(370, 16);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(90, 25);
        btnBuscar.TabIndex = 2;
        btnBuscar.Text = "Buscar";
        btnBuscar.Click += btnBuscar_Click;
        // 
        // numLegajo
        // 
        numLegajo.Location = new Point(80, 322);
        numLegajo.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
        numLegajo.Name = "numLegajo";
        numLegajo.Size = new Size(100, 23);
        numLegajo.TabIndex = 5;
        // 
        // numDni
        // 
        numDni.Location = new Point(240, 323);
        numDni.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
        numDni.Name = "numDni";
        numDni.Size = new Size(110, 23);
        numDni.TabIndex = 7;
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(430, 322);
        txtNombre.MaxLength = 60;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(170, 23);
        txtNombre.TabIndex = 9;
        // 
        // txtApellido
        // 
        txtApellido.Location = new Point(685, 322);
        txtApellido.MaxLength = 60;
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(195, 23);
        txtApellido.TabIndex = 11;
        // 
        // dtpIngreso
        // 
        dtpIngreso.Format = DateTimePickerFormat.Short;
        dtpIngreso.Location = new Point(80, 362);
        dtpIngreso.Name = "dtpIngreso";
        dtpIngreso.Size = new Size(110, 23);
        dtpIngreso.TabIndex = 13;
        // 
        // cmbArea
        // 
        cmbArea.DisplayMember = "Nombre";
        cmbArea.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArea.Location = new Point(250, 362);
        cmbArea.Name = "cmbArea";
        cmbArea.Size = new Size(170, 23);
        cmbArea.TabIndex = 15;
        cmbArea.ValueMember = "Id";
        cmbArea.SelectedIndexChanged += cmbArea_SelectedIndexChanged;
        // 
        // cmbRol
        // 
        cmbRol.DisplayMember = "Nombre";
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Location = new Point(475, 362);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(170, 23);
        cmbRol.TabIndex = 17;
        cmbRol.ValueMember = "Id";
        // 
        // chkActivo
        // 
        chkActivo.Checked = true;
        chkActivo.CheckState = CheckState.Checked;
        chkActivo.Location = new Point(670, 364);
        chkActivo.Name = "chkActivo";
        chkActivo.Size = new Size(104, 24);
        chkActivo.TabIndex = 18;
        chkActivo.Text = "Activo";
        // 
        // btnNuevo
        // 
        btnNuevo.Location = new Point(20, 420);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.TabIndex = 19;
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;
        // 
        // btnGuardar
        // 
        btnGuardar.Location = new Point(130, 420);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.TabIndex = 20;
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;
        // 
        // btnBaja
        // 
        btnBaja.Location = new Point(240, 420);
        btnBaja.Name = "btnBaja";
        btnBaja.Size = new Size(120, 30);
        btnBaja.TabIndex = 21;
        btnBaja.Text = "Baja lógica";
        btnBaja.Click += btnBaja_Click;
        // 
        // lblBuscar
        // 
        lblBuscar.Location = new Point(20, 20);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(50, 23);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "Buscar";
        // 
        // lblLegajo
        // 
        lblLegajo.Location = new Point(20, 325);
        lblLegajo.Name = "lblLegajo";
        lblLegajo.Size = new Size(54, 23);
        lblLegajo.TabIndex = 4;
        lblLegajo.Text = "Legajo";
        // 
        // lblDni
        // 
        lblDni.Location = new Point(200, 325);
        lblDni.Name = "lblDni";
        lblDni.Size = new Size(30, 23);
        lblDni.TabIndex = 6;
        lblDni.Text = "DNI";
        // 
        // lblNombre
        // 
        lblNombre.Location = new Point(370, 325);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(54, 23);
        lblNombre.TabIndex = 8;
        lblNombre.Text = "Nombre";
        // 
        // lblApellido
        // 
        lblApellido.Location = new Point(620, 325);
        lblApellido.Name = "lblApellido";
        lblApellido.Size = new Size(59, 23);
        lblApellido.TabIndex = 10;
        lblApellido.Text = "Apellido";
        // 
        // lblIngreso
        // 
        lblIngreso.Location = new Point(20, 365);
        lblIngreso.Name = "lblIngreso";
        lblIngreso.Size = new Size(54, 23);
        lblIngreso.TabIndex = 12;
        lblIngreso.Text = "Ingreso";
        // 
        // lblArea
        // 
        lblArea.Location = new Point(210, 365);
        lblArea.Name = "lblArea";
        lblArea.Size = new Size(34, 23);
        lblArea.TabIndex = 14;
        lblArea.Text = "Área";
        // 
        // lblRol
        // 
        lblRol.Location = new Point(440, 365);
        lblRol.Name = "lblRol";
        lblRol.Size = new Size(29, 23);
        lblRol.TabIndex = 16;
        lblRol.Text = "Rol";
        // 
        // FormEmpleados
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 470);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(dgv);
        Controls.Add(lblLegajo);
        Controls.Add(numLegajo);
        Controls.Add(lblDni);
        Controls.Add(numDni);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(lblApellido);
        Controls.Add(txtApellido);
        Controls.Add(lblIngreso);
        Controls.Add(dtpIngreso);
        Controls.Add(lblArea);
        Controls.Add(cmbArea);
        Controls.Add(lblRol);
        Controls.Add(cmbRol);
        Controls.Add(chkActivo);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnBaja);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormEmpleados";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Empleados";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numLegajo).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDni).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
