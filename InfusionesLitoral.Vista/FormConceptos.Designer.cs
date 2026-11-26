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
        components = new System.ComponentModel.Container();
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
        dgv.Size = new Size(740, 250);
        dgv.SelectionChanged += dgv_SelectionChanged;

        lblDescripcion.Location = new Point(20, 325);
        lblDescripcion.Text = "Descripción";
        txtDescripcion.Location = new Point(100, 322);
        txtDescripcion.MaxLength = 80;
        txtDescripcion.Size = new Size(220, 23);

        lblTipo.Location = new Point(340, 325);
        lblTipo.Text = "Tipo";
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.Location = new Point(380, 322);
        cmbTipo.Size = new Size(110, 23);

        lblImporte.Location = new Point(510, 325);
        lblImporte.Text = "Importe";
        numImporte.DecimalPlaces = 2;
        numImporte.Location = new Point(570, 322);
        numImporte.Maximum = 100000000;
        numImporte.Size = new Size(110, 23);
        numImporte.ThousandsSeparator = true;

        chkActivo.Location = new Point(695, 324);
        chkActivo.Size = new Size(65, 19);
        chkActivo.Text = "Activo";
        chkActivo.Checked = true;

        btnNuevo.Location = new Point(20, 365);
        btnNuevo.Size = new Size(100, 30);
        btnNuevo.Text = "Nuevo";
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Location = new Point(130, 365);
        btnGuardar.Size = new Size(100, 30);
        btnGuardar.Text = "Agregar";
        btnGuardar.Click += btnGuardar_Click;

        btnBaja.Location = new Point(240, 365);
        btnBaja.Size = new Size(120, 30);
        btnBaja.Text = "Baja lógica";
        btnBaja.Click += btnBaja_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(780, 420);
        Controls.AddRange(new Control[]
        {
            lblBuscar, txtBuscar, btnBuscar, dgv,
            lblDescripcion, txtDescripcion, lblTipo, cmbTipo, lblImporte, numImporte, chkActivo,
            btnNuevo, btnGuardar, btnBaja
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Conceptos salariales";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ((System.ComponentModel.ISupportInitialize)numImporte).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
