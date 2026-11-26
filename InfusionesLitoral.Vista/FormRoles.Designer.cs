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
        components = new System.ComponentModel.Container();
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
        dgv.Size = new Size(720, 250);
        dgv.SelectionChanged += dgv_SelectionChanged;

        lblArea.Location = new Point(20, 325);
        lblArea.Text = "Área";
        cmbArea.DisplayMember = "Nombre";
        cmbArea.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArea.Location = new Point(70, 322);
        cmbArea.Size = new Size(200, 23);
        cmbArea.ValueMember = "Id";

        lblNombre.Location = new Point(290, 325);
        lblNombre.Text = "Rol";
        txtNombre.Location = new Point(325, 322);
        txtNombre.MaxLength = 60;
        txtNombre.Size = new Size(190, 23);

        lblSueldo.Location = new Point(535, 325);
        lblSueldo.Text = "Sueldo base";
        numSueldo.DecimalPlaces = 2;
        numSueldo.Location = new Point(615, 322);
        numSueldo.Maximum = 100000000;
        numSueldo.Size = new Size(125, 23);
        numSueldo.ThousandsSeparator = true;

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
        ClientSize = new Size(760, 420);
        Controls.AddRange(new Control[]
        {
            lblBuscar, txtBuscar, btnBuscar, dgv,
            lblArea, cmbArea, lblNombre, txtNombre, lblSueldo, numSueldo,
            btnNuevo, btnGuardar, btnEliminar
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Roles";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSueldo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
