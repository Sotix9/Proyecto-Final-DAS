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
        btnAreas = new Button();
        btnRoles = new Button();
        btnEmpleados = new Button();
        btnConceptos = new Button();
        btnLiquidaciones = new Button();
        SuspendLayout();
        // 
        // btnAreas
        // 
        btnAreas.Location = new Point(60, 30);
        btnAreas.Name = "btnAreas";
        btnAreas.Size = new Size(240, 40);
        btnAreas.TabIndex = 0;
        btnAreas.Text = "Áreas";
        btnAreas.Click += btnAreas_Click;
        // 
        // btnRoles
        // 
        btnRoles.Location = new Point(60, 85);
        btnRoles.Name = "btnRoles";
        btnRoles.Size = new Size(240, 40);
        btnRoles.TabIndex = 1;
        btnRoles.Text = "Roles";
        btnRoles.Click += btnRoles_Click;
        // 
        // btnEmpleados
        // 
        btnEmpleados.Location = new Point(60, 140);
        btnEmpleados.Name = "btnEmpleados";
        btnEmpleados.Size = new Size(240, 40);
        btnEmpleados.TabIndex = 2;
        btnEmpleados.Text = "Empleados";
        btnEmpleados.Click += btnEmpleados_Click;
        // 
        // btnConceptos
        // 
        btnConceptos.Location = new Point(60, 195);
        btnConceptos.Name = "btnConceptos";
        btnConceptos.Size = new Size(240, 40);
        btnConceptos.TabIndex = 3;
        btnConceptos.Text = "Conceptos salariales";
        btnConceptos.Click += btnConceptos_Click;
        // 
        // btnLiquidaciones
        // 
        btnLiquidaciones.Location = new Point(60, 250);
        btnLiquidaciones.Name = "btnLiquidaciones";
        btnLiquidaciones.Size = new Size(240, 38);
        btnLiquidaciones.TabIndex = 4;
        btnLiquidaciones.Text = "Liquidaciones";
        btnLiquidaciones.UseVisualStyleBackColor = true;
        btnLiquidaciones.Click += btnLiquidaciones_Click;
        // 
        // FormPrincipal
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 322);
        Controls.Add(btnLiquidaciones);
        Controls.Add(btnAreas);
        Controls.Add(btnRoles);
        Controls.Add(btnEmpleados);
        Controls.Add(btnConceptos);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Infusiones del Litoral S.A.";
        ResumeLayout(false);
    }
    private Button btnLiquidaciones;
}
