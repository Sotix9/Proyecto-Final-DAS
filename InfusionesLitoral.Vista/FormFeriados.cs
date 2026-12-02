using InfusionesLitoral.Controladora;

namespace InfusionesLitoral.Vista;

public class FormFeriados : Form
{
    private readonly FeriadoControladora _feriados = new();

    private readonly DateTimePicker dtpFecha = new();
    private readonly TextBox txtDescripcion = new();
    private readonly Button btnAgregar = new();
    private readonly Button btnEliminar = new();
    private readonly DataGridView dgvFeriados = new();

    public FormFeriados()
    {
        Text = "Feriados";
        ClientSize = new Size(560, 420);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        var lblFecha = new Label { Text = "Fecha:", Location = new Point(15, 18), AutoSize = true };
        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.Location = new Point(15, 38);
        dtpFecha.Size = new Size(120, 23);

        var lblDescripcion = new Label { Text = "Descripción:", Location = new Point(150, 18), AutoSize = true };
        txtDescripcion.Location = new Point(150, 38);
        txtDescripcion.Size = new Size(260, 23);
        txtDescripcion.MaxLength = 100;

        btnAgregar.Text = "Agregar";
        btnAgregar.Location = new Point(425, 36);
        btnAgregar.Size = new Size(120, 28);
        btnAgregar.Click += btnAgregar_Click;

        dgvFeriados.Location = new Point(15, 80);
        dgvFeriados.Size = new Size(530, 280);
        dgvFeriados.ReadOnly = true;
        dgvFeriados.AllowUserToAddRows = false;
        dgvFeriados.AllowUserToDeleteRows = false;
        dgvFeriados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFeriados.MultiSelect = false;
        dgvFeriados.RowHeadersVisible = false;
        dgvFeriados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        btnEliminar.Text = "Eliminar feriado";
        btnEliminar.Location = new Point(15, 372);
        btnEliminar.Size = new Size(140, 30);
        btnEliminar.Click += btnEliminar_Click;

        Controls.AddRange(new Control[]
        {
            lblFecha, dtpFecha, lblDescripcion, txtDescripcion, btnAgregar, dgvFeriados, btnEliminar
        });

        CargarGrilla();
    }

    private void CargarGrilla()
    {
        try
        {
            var lista = _feriados.Listar()
                .Select(f => new { f.Id, Fecha = f.Fecha.ToString("dd/MM/yyyy"), f.Descripcion })
                .ToList();

            dgvFeriados.DataSource = null;
            dgvFeriados.DataSource = lista;

            if (dgvFeriados.Columns.Contains("Id"))
                dgvFeriados.Columns["Id"]!.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        try
        {
            _feriados.Agregar(dtpFecha.Value.Date, txtDescripcion.Text);
            txtDescripcion.Clear();
            CargarGrilla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo agregar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvFeriados.CurrentRow?.Cells["Id"]?.Value is not int id)
        {
            MessageBox.Show("Seleccione un feriado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmar = MessageBox.Show(
            "¿Desea eliminar el feriado seleccionado?\n\nLas liquidaciones ya generadas no se modifican.",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirmar != DialogResult.Yes)
            return;

        try
        {
            _feriados.Eliminar(id);
            CargarGrilla();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}