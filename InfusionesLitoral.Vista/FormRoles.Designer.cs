namespace InfusionesLitoral.Vista;

partial class FormRoles
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView dgv = null!;
    private TextBox txtBuscar = null!;
    private Button btnBuscar = null!;
    private ComboBox cmbArea = null!;
    private TextBox txtNombre = null!;
    private NumericUpDown numSueldo = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnEliminar = null!;
    private Label lblBuscar = null!;
    private Label lblArea = null!;
    private Label lblNombre = null!;
    private Label lblSueldo = null!;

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
        cmbArea = new ComboBox();
        txtNombre = new TextBox();
        numSueldo = new NumericUpDown();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        lblBuscar = new Label();
        lblArea = new Label();
        lblNombre = new Label();
        lblSueldo = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSueldo).BeginInit();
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
        dgv.Size = new Size(720, 250);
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
        // cmbArea
        // 
        cmbArea.DisplayMember = "Nombre";
        cmbArea.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArea.Location = new Point(70, 322);
        cmbArea.Name = "cmbArea";
        cmbArea.Size = new Size(200, 23);
        cmbArea.TabIndex = 5;
        cmbArea.ValueMember = "Id";
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(325, 322);
        txtNombre.MaxLength = 60;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(190, 23);
        txtNombre.TabIndex = 7;
        // 
        // numSueldo
        // 
        numSueldo.DecimalPlaces = 2;
        numSueldo.Location = new Point(615, 322);
        numSueldo.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numSueldo.Name = "numSueldo";
        numSueldo.Size = new Size(125, 23);
        numSueldo.TabIndex = 9;
        numSueldo.ThousandsSeparator = true;
        // 
        // btnNuevo
        // 
        btnNuevo.Location = new Point(20, 365);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.TabIndex = 10;
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;
        // 
        // btnGuardar
        // 
        btnGuardar.Location = new Point(130, 365);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.TabIndex = 11;
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;
        // 
        // btnEliminar
        // 
        btnEliminar.Location = new Point(240, 365);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(100, 30);
        btnEliminar.TabIndex = 12;
        btnEliminar.Text = "Eliminar";
        btnEliminar.Click += btnEliminar_Click;
        // 
        // lblBuscar
        // 
        lblBuscar.Location = new Point(20, 20);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(50, 23);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "Buscar";
        // 
        // lblArea
        // 
        lblArea.Location = new Point(20, 325);
        lblArea.Name = "lblArea";
        lblArea.Size = new Size(44, 23);
        lblArea.TabIndex = 4;
        lblArea.Text = "Área";
        // 
        // lblNombre
        // 
        lblNombre.Location = new Point(290, 325);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(29, 23);
        lblNombre.TabIndex = 6;
        lblNombre.Text = "Rol";
        // 
        // lblSueldo
        // 
        lblSueldo.Location = new Point(535, 325);
        lblSueldo.Name = "lblSueldo";
        lblSueldo.Size = new Size(74, 23);
        lblSueldo.TabIndex = 8;
        lblSueldo.Text = "Sueldo base";
        // 
        // FormRoles
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 420);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(dgv);
        Controls.Add(lblArea);
        Controls.Add(cmbArea);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(lblSueldo);
        Controls.Add(numSueldo);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnEliminar);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormRoles";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Roles";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSueldo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
