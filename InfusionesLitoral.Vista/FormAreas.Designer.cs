namespace InfusionesLitoral.Vista;

partial class FormAreas
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView dgv = null!;
    private TextBox txtBuscar = null!;
    private Button btnBuscar = null!;
    private TextBox txtNombre = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnEliminar = null!;
    private Label lblBuscar = null!;
    private Label lblNombre = null!;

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
        txtNombre = new TextBox();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        lblBuscar = new Label();
        lblNombre = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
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
        dgv.Size = new Size(520, 250);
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
        // txtNombre
        // 
        txtNombre.Location = new Point(90, 322);
        txtNombre.MaxLength = 60;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(300, 23);
        txtNombre.TabIndex = 5;
        // 
        // btnNuevo
        // 
        btnNuevo.Location = new Point(20, 365);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.TabIndex = 6;
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;
        // 
        // btnGuardar
        // 
        btnGuardar.Location = new Point(130, 365);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.TabIndex = 7;
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;
        // 
        // btnEliminar
        // 
        btnEliminar.Location = new Point(240, 365);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(100, 30);
        btnEliminar.TabIndex = 8;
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
        // lblNombre
        // 
        lblNombre.Location = new Point(20, 325);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(64, 23);
        lblNombre.TabIndex = 4;
        lblNombre.Text = "Nombre";
        // 
        // FormAreas
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(560, 420);
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(dgv);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(btnEliminar);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormAreas";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Áreas";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
