namespace InfusionesLitoral.Vista;

partial class FormConceptos
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView dgv = null!;
    private TextBox txtBuscar = null!;
    private Button btnBuscar = null!;
    private TextBox txtDescripcion = null!;
    private ComboBox cmbTipo = null!;
    private NumericUpDown numImporte = null!;
    private CheckBox chkActivo = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnBaja = null!;
    private Label lblBuscar = null!;
    private Label lblDescripcion = null!;
    private Label lblTipo = null!;
    private Label lblImporte = null!;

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
        txtDescripcion = new TextBox();
        cmbTipo = new ComboBox();
        numImporte = new NumericUpDown();
        chkActivo = new CheckBox();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnBaja = new Button();
        lblBuscar = new Label();
        lblDescripcion = new Label();
        lblTipo = new Label();
        lblImporte = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numImporte).BeginInit();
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
        dgv.Size = new Size(740, 250);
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
        // txtDescripcion
        // 
        txtDescripcion.Location = new Point(100, 322);
        txtDescripcion.MaxLength = 80;
        txtDescripcion.Name = "txtDescripcion";
        txtDescripcion.Size = new Size(220, 23);
        txtDescripcion.TabIndex = 5;
        // 
        // cmbTipo
        // 
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.Location = new Point(380, 322);
        cmbTipo.Name = "cmbTipo";
        cmbTipo.Size = new Size(110, 23);
        cmbTipo.TabIndex = 7;
        // 
        // numImporte
        // 
        numImporte.DecimalPlaces = 2;
        numImporte.Location = new Point(570, 322);
        numImporte.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numImporte.Name = "numImporte";
        numImporte.Size = new Size(110, 23);
        numImporte.TabIndex = 9;
        numImporte.ThousandsSeparator = true;
        // 
        // chkActivo
        // 
        chkActivo.Checked = true;
        chkActivo.CheckState = CheckState.Checked;
        chkActivo.Location = new Point(695, 324);
        chkActivo.Name = "chkActivo";
        chkActivo.Size = new Size(65, 19);
        chkActivo.TabIndex = 10;
        chkActivo.Text = "Activo";
        // 
        // btnNuevo
        // 
        btnNuevo.Location = new Point(20, 365);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.TabIndex = 11;
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;
        // 
        // btnGuardar
        // 
        btnGuardar.Location = new Point(130, 365);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.TabIndex = 12;
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;
        // 
        // btnBaja
        // 
        btnBaja.Location = new Point(240, 365);
        btnBaja.Name = "btnBaja";
        btnBaja.Size = new Size(120, 30);
        btnBaja.TabIndex = 13;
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
        // lblDescripcion
        // 
        lblDescripcion.Location = new Point(20, 325);
        lblDescripcion.Name = "lblDescripcion";
        lblDescripcion.Size = new Size(74, 23);
        lblDescripcion.TabIndex = 4;
        lblDescripcion.Text = "Descripción";
        // 
        // lblTipo
        // 
        lblTipo.Location = new Point(340, 325);
        lblTipo.Name = "lblTipo";
        lblTipo.Size = new Size(34, 23);
        lblTipo.TabIndex = 6;
        lblTipo.Text = "Tipo";
        // 
        // lblImporte
        // 
        lblImporte.Location = new Point(510, 325);
        lblImporte.Name = "lblImporte";
        lblImporte.Size = new Size(54, 23);
        lblImporte.TabIndex = 8;
        lblImporte.Text = "Importe";
        // 
        // FormConceptos
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(780, 420);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(dgv);
        Controls.Add(lblDescripcion);
        Controls.Add(txtDescripcion);
        Controls.Add(lblTipo);
        Controls.Add(cmbTipo);
        Controls.Add(lblImporte);
        Controls.Add(numImporte);
        Controls.Add(chkActivo);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnBaja);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormConceptos";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Conceptos salariales";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numImporte).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
