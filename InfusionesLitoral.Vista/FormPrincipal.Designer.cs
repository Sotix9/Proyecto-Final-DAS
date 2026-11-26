namespace InfusionesLitoral.Vista;

partial class FormPrincipal
{
    private System.ComponentModel.IContainer components = null!;
    private Button btnAreas = null!;
    private Button btnRoles = null!;
    private Button btnEmpleados = null!;
    private Button btnConceptos = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        btnAreas = new Button();
        btnRoles = new Button();
        btnEmpleados = new Button();
        btnConceptos = new Button();
        SuspendLayout();

        btnAreas.Location = new Point(60, 30);
        btnAreas.Size = new Size(240, 40);
        btnAreas.Text = "Áreas";
        btnAreas.Click += btnAreas_Click;

        btnRoles.Location = new Point(60, 85);
        btnRoles.Size = new Size(240, 40);
        btnRoles.Text = "Roles";
        btnRoles.Click += btnRoles_Click;

        btnEmpleados.Location = new Point(60, 140);
        btnEmpleados.Size = new Size(240, 40);
        btnEmpleados.Text = "Empleados";
        btnEmpleados.Click += btnEmpleados_Click;

        btnConceptos.Location = new Point(60, 195);
        btnConceptos.Size = new Size(240, 40);
        btnConceptos.Text = "Conceptos salariales";
        btnConceptos.Click += btnConceptos_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 265);
        Controls.AddRange(new Control[]
        {
            btnAreas, btnRoles, btnEmpleados, btnConceptos
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Infusiones del Litoral S.A.";
        ResumeLayout(false);
    }
}
