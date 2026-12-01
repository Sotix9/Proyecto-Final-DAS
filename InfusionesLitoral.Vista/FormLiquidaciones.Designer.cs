namespace InfusionesLitoral.Vista
{
    partial class FormLiquidaciones
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbEmpleado = new ComboBox();
            dgvDetalles = new DataGridView();
            btnLiquidar = new Button();
            btnEliminar = new Button();
            dgvLiquidaciones = new DataGridView();
            lblEmpleado = new Label();
            lblPeriodo = new Label();
            lblConceptos = new Label();
            lblHistorial = new Label();
            lblDetalle = new Label();
            clbConceptos = new CheckedListBox();
            numMes = new NumericUpDown();
            numAnio = new NumericUpDown();
            btnLiquidarTodos = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            SuspendLayout();
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(78, 391);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(548, 23);
            cmbEmpleado.TabIndex = 0;
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(646, 425);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(487, 254);
            dgvDetalles.TabIndex = 1;
            // 
            // btnLiquidar
            // 
            btnLiquidar.Location = new Point(116, 639);
            btnLiquidar.Name = "btnLiquidar";
            btnLiquidar.Size = new Size(137, 35);
            btnLiquidar.TabIndex = 2;
            btnLiquidar.Text = "Liquidar Sueldo";
            btnLiquidar.UseVisualStyleBackColor = true;
            btnLiquidar.Click += btnLiquidar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(317, 620);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(137, 34);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvLiquidaciones
            // 
            dgvLiquidaciones.AllowUserToAddRows = false;
            dgvLiquidaciones.AllowUserToDeleteRows = false;
            dgvLiquidaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiquidaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLiquidaciones.Location = new Point(12, 66);
            dgvLiquidaciones.MultiSelect = false;
            dgvLiquidaciones.Name = "dgvLiquidaciones";
            dgvLiquidaciones.ReadOnly = true;
            dgvLiquidaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLiquidaciones.Size = new Size(1121, 295);
            dgvLiquidaciones.TabIndex = 4;
            dgvLiquidaciones.SelectionChanged += dgvLiquidaciones_SelectionChanged;
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(12, 394);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(60, 15);
            lblEmpleado.TabIndex = 5;
            lblEmpleado.Text = "Empleado";
            // 
            // lblPeriodo
            // 
            lblPeriodo.AutoSize = true;
            lblPeriodo.Location = new Point(12, 440);
            lblPeriodo.Name = "lblPeriodo";
            lblPeriodo.Size = new Size(114, 15);
            lblPeriodo.TabIndex = 6;
            lblPeriodo.Text = "Periodo (Mes / Año)";
            // 
            // lblConceptos
            // 
            lblConceptos.AutoSize = true;
            lblConceptos.Location = new Point(12, 518);
            lblConceptos.Name = "lblConceptos";
            lblConceptos.Size = new Size(241, 15);
            lblConceptos.TabIndex = 7;
            lblConceptos.Text = "Conceptos activos a aplicar en la liquidación";
            // 
            // lblHistorial
            // 
            lblHistorial.AutoSize = true;
            lblHistorial.Location = new Point(489, 27);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(137, 15);
            lblHistorial.TabIndex = 8;
            lblHistorial.Text = "Liquidaciones generadas";
            lblHistorial.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(646, 391);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(331, 15);
            lblDetalle.TabIndex = 9;
            lblDetalle.Text = "Detalle de conceptos aplicados en la liquidación seleccionada";
            // 
            // clbConceptos
            // 
            clbConceptos.CheckOnClick = true;
            clbConceptos.FormattingEnabled = true;
            clbConceptos.Location = new Point(12, 545);
            clbConceptos.Name = "clbConceptos";
            clbConceptos.Size = new Size(614, 22);
            clbConceptos.TabIndex = 10;
            // 
            // numMes
            // 
            numMes.Location = new Point(141, 438);
            numMes.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numMes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMes.Name = "numMes";
            numMes.Size = new Size(68, 23);
            numMes.TabIndex = 11;
            numMes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numAnio
            // 
            numAnio.Location = new Point(215, 438);
            numAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(93, 23);
            numAnio.TabIndex = 12;
            numAnio.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // btnLiquidarTodos
            // 
            btnLiquidarTodos.Location = new Point(116, 592);
            btnLiquidarTodos.Name = "btnLiquidarTodos";
            btnLiquidarTodos.Size = new Size(137, 35);
            btnLiquidarTodos.TabIndex = 13;
            btnLiquidarTodos.Text = "Liquidar todos";
            btnLiquidarTodos.UseVisualStyleBackColor = true;
            btnLiquidarTodos.Click += btnLiquidarTodos_Click;
            // 
            // FormLiquidaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1153, 705);
            Controls.Add(btnLiquidarTodos);
            Controls.Add(numAnio);
            Controls.Add(numMes);
            Controls.Add(clbConceptos);
            Controls.Add(lblDetalle);
            Controls.Add(lblHistorial);
            Controls.Add(lblConceptos);
            Controls.Add(lblPeriodo);
            Controls.Add(lblEmpleado);
            Controls.Add(dgvLiquidaciones);
            Controls.Add(btnEliminar);
            Controls.Add(btnLiquidar);
            Controls.Add(dgvDetalles);
            Controls.Add(cmbEmpleado);
            Name = "FormLiquidaciones";
            Text = "FormLiquidaciones";
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMes).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbEmpleado;
        private DataGridView dgvDetalles;
        private Button btnLiquidar;
        private Button btnEliminar;
        private DataGridView dgvLiquidaciones;
        private Label lblEmpleado;
        private Label lblPeriodo;
        private Label lblConceptos;
        private Label lblHistorial;
        private Label lblDetalle;
        private CheckedListBox clbConceptos;
        private NumericUpDown numMes;
        private NumericUpDown numAnio;
        private Button btnLiquidarTodos;
    }
}