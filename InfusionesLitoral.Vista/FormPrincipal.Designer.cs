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
        btnImportarEmpleados = new Button();
        btnImportarAsistencias = new Button();
        btnFeriados = new Button();
        SuspendLayout();
        // 
        // btnAreas
        // 
        btnAreas.FlatStyle = FlatStyle.Flat;
        btnAreas.Font = new Font("Trebuchet MS", 13F);
        btnAreas.Location = new Point(85, 30);
        btnAreas.Name = "btnAreas";
        btnAreas.Size = new Size(240, 46);
        btnAreas.TabIndex = 0;
        btnAreas.Text = "Áreas";
        btnAreas.Click += btnAreas_Click;
        // 
        // btnRoles
        // 
        btnRoles.FlatStyle = FlatStyle.Flat;
        btnRoles.Font = new Font("Trebuchet MS", 13F);
        btnRoles.Location = new Point(85, 100);
        btnRoles.Name = "btnRoles";
        btnRoles.Size = new Size(240, 46);
        btnRoles.TabIndex = 1;
        btnRoles.Text = "Roles";
        btnRoles.Click += btnRoles_Click;
        // 
        // btnEmpleados
        // 
        btnEmpleados.FlatStyle = FlatStyle.Flat;
        btnEmpleados.Font = new Font("Trebuchet MS", 13F);
        btnEmpleados.Location = new Point(85, 170);
        btnEmpleados.Name = "btnEmpleados";
        btnEmpleados.Size = new Size(240, 46);
        btnEmpleados.TabIndex = 2;
        btnEmpleados.Text = "Empleados";
        btnEmpleados.Click += btnEmpleados_Click;
        // 
        // btnConceptos
        // 
        btnConceptos.FlatStyle = FlatStyle.Flat;
        btnConceptos.Font = new Font("Trebuchet MS", 13F);
        btnConceptos.Location = new Point(85, 240);
        btnConceptos.Name = "btnConceptos";
        btnConceptos.Size = new Size(240, 46);
        btnConceptos.TabIndex = 3;
        btnConceptos.Text = "Conceptos salariales";
        btnConceptos.Click += btnConceptos_Click;
        // 
        // btnLiquidaciones
        // 
        btnLiquidaciones.FlatStyle = FlatStyle.Flat;
        btnLiquidaciones.Font = new Font("Trebuchet MS", 13F);
        btnLiquidaciones.Location = new Point(85, 310);
        btnLiquidaciones.Name = "btnLiquidaciones";
        btnLiquidaciones.Size = new Size(240, 46);
        btnLiquidaciones.TabIndex = 4;
        btnLiquidaciones.Text = "Liquidaciones";
        btnLiquidaciones.UseVisualStyleBackColor = true;
        btnLiquidaciones.Click += btnLiquidaciones_Click;
        // 
        // btnImportarEmpleados
        // 
        btnImportarEmpleados.FlatStyle = FlatStyle.Flat;
        btnImportarEmpleados.Font = new Font("Trebuchet MS", 13F);
        btnImportarEmpleados.Location = new Point(85, 380);
        btnImportarEmpleados.Name = "btnImportarEmpleados";
        btnImportarEmpleados.Size = new Size(240, 46);
        btnImportarEmpleados.TabIndex = 5;
        btnImportarEmpleados.Text = "Importar empleados";
        btnImportarEmpleados.UseVisualStyleBackColor = true;
        btnImportarEmpleados.Click += btnImportarEmpleados_Click;
        // 
        // btnImportarAsistencias
        // 
        btnImportarAsistencias.FlatStyle = FlatStyle.Flat;
        btnImportarAsistencias.Font = new Font("Trebuchet MS", 13F);
        btnImportarAsistencias.Location = new Point(85, 450);
        btnImportarAsistencias.Name = "btnImportarAsistencias";
        btnImportarAsistencias.Size = new Size(240, 46);
        btnImportarAsistencias.TabIndex = 6;
        btnImportarAsistencias.Text = "Importar asistencias";
        btnImportarAsistencias.UseVisualStyleBackColor = true;
        btnImportarAsistencias.Click += btnImportarAsistencias_Click;
        // 
        // btnFeriados
        // 
        btnFeriados.FlatStyle = FlatStyle.Flat;
        btnFeriados.Font = new Font("Trebuchet MS", 13F);
        btnFeriados.Location = new Point(85, 520);
        btnFeriados.Name = "btnFeriados";
        btnFeriados.Size = new Size(240, 46);
        btnFeriados.TabIndex = 7;
        btnFeriados.Text = "Feriados";
        btnFeriados.UseVisualStyleBackColor = true;
        btnFeriados.Click += btnFeriados_Click;
        // 
        // FormPrincipal
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(414, 598);
        Controls.Add(btnImportarAsistencias);
        Controls.Add(btnFeriados);
        Controls.Add(btnImportarEmpleados);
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
    private Button btnImportarEmpleados;
    private Button btnImportarAsistencias;
    private Button btnFeriados;
}
