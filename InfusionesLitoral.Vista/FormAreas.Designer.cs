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
        components = new System.ComponentModel.Container();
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
        dgv.Size = new Size(520, 250);
        dgv.SelectionChanged += dgv_SelectionChanged;

        lblNombre.Location = new Point(20, 325);
        lblNombre.Text = "Nombre";
        txtNombre.Location = new Point(90, 322);
        txtNombre.MaxLength = 60;
        txtNombre.Size = new Size(300, 23);

        btnNuevo.Location = new Point(20, 365);
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Location = new Point(130, 365);
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;

        btnEliminar.Location = new Point(240, 365);
        btnEliminar.Size = new Size(100, 30);
        btnEliminar.Text = "Eliminar";
        btnEliminar.Click += btnEliminar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(560, 420);
        Controls.AddRange(new Control[]
        {
            lblBuscar, txtBuscar, btnBuscar, dgv,
            lblNombre, txtNombre,
            btnNuevo, btnGuardar, btnEliminar
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Áreas";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
