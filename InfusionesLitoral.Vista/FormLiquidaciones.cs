using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InfusionesLitoral.Controladora;
using InfusionesLitoral.Modelo.Entidades;

namespace InfusionesLitoral.Vista
{
    public partial class FormLiquidaciones : Form
    {
        private readonly LiquidacionControladora _liquidaciones = new();
        private readonly EmpleadoControladora _empleados = new();
        private readonly ConceptoControladora _conceptos = new();

        public FormLiquidaciones()
        {
            InitializeComponent();
            numAnio.Value = DateTime.Today.Year;
            numMes.Value = DateTime.Today.Month;
            CargarCombosYConceptos();
            CargarGrillaLiquidaciones();
        }

        private void CargarCombosYConceptos()
        {
            try
            {
                var empleadosActivos = _empleados.Listar()
                    .Where(e => e.Activo)
                    .Select(e => new
                    {
                        e.Id,
                        Texto = $"{e.Legajo} - {e.Apellido}, {e.Nombre} ({e.RolNombre} - ${e.SueldoBase:N2})"
                    })
                    .ToList();

                cmbEmpleado.DisplayMember = "Texto";
                cmbEmpleado.ValueMember = "Id";
                cmbEmpleado.DataSource = empleadosActivos;

                clbConceptos.Items.Clear();
                var conceptosActivos = _conceptos.Listar().Where(c => c.Activo).ToList();
                foreach (var c in conceptosActivos)
                {
                    clbConceptos.Items.Add(new ConceptoItem(c), false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CargarGrillaLiquidaciones()
        {
            try
            {
                var lista = _liquidaciones.Listar()
                    .Select(l => new
                    {
                        l.Id,
                        Periodo = $"{l.Mes:00}/{l.Anio}",
                        Legajo = l.Empleado?.Legajo ?? 0,
                        Empleado = l.Empleado is null ? "" : $"{l.Empleado.Apellido}, {l.Empleado.Nombre}",
                        l.SueldoBase,
                        l.TotalAdicionales,
                        l.TotalHorasExtras,
                        l.TotalDeducciones,
                        l.TotalDescuentosDemora,
                        l.SueldoNeto
                    })
                    .ToList();

                dgvLiquidaciones.DataSource = null;
                dgvLiquidaciones.DataSource = lista;

                if (dgvLiquidaciones.Columns.Contains("Id"))
                    dgvLiquidaciones.Columns["Id"]!.Visible = false;

                dgvDetalles.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLiquidar_Click(object? sender, EventArgs e)
        {
            if (cmbEmpleado.SelectedValue is not int empleadoId)
            {
                MessageBox.Show("Seleccione un empleado activo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var conceptosIds = clbConceptos.CheckedItems
                    .OfType<ConceptoItem>()
                    .Select(item => item.Concepto.Id)
                    .ToList();

                var resultado = _liquidaciones.CalcularYGuardar(
                    empleadoId,
                    (int)numAnio.Value,
                    (int)numMes.Value,
                    conceptosIds);

                MessageBox.Show(
                    $"Liquidación generada correctamente.\nSueldo Neto: ${resultado.SueldoNeto:N2}",
                    "Liquidación Exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                for (int i = 0; i < clbConceptos.Items.Count; i++)
                    clbConceptos.SetItemChecked(i, false);

                CargarGrillaLiquidaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al liquidar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvLiquidaciones_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLiquidaciones.CurrentRow?.Cells["Id"]?.Value is not int liquidacionId)
                return;

            try
            {
                var liq = _liquidaciones.ObtenerConDetalle(liquidacionId);
                if (liq is null)
                    return;

                dgvDetalles.DataSource = liq.Detalles
                    .Select(d => new
                    {
                        d.Descripcion,
                        Tipo = d.Tipo.ToString(),
                        d.Importe
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvLiquidaciones.CurrentRow?.Cells["Id"]?.Value is not int liquidacionId)
            {
                MessageBox.Show("Seleccione una liquidación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmar = MessageBox.Show(
                "¿Desea eliminar la liquidación seleccionada para volver a probar?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            try
            {
                _liquidaciones.Eliminar(liquidacionId);
                CargarGrillaLiquidaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class ConceptoItem(Concepto concepto)
        {
            public Concepto Concepto { get; } = concepto;
            public override string ToString()
            {
                string signo = Concepto.Tipo == TipoConcepto.Adicional ? "+" : "-";
                return $"[{Concepto.Tipo}] {Concepto.Descripcion} ({signo}${Concepto.Importe:N2})";
            }
        }

        private void btnLiquidarTodos_Click(object sender, EventArgs e)
        {
            try
            {
                var ids = clbConceptos.CheckedItems
                    .OfType<ConceptoItem>()
                    .Select(i => i.Concepto.Id)
                    .ToList();

                var (liquidadas, omitidas) = _liquidaciones.LiquidarPeriodo(
                    (int)numAnio.Value, (int)numMes.Value, ids);

                string msg = $"Liquidaciones generadas: {liquidadas}";
                if (omitidas.Count > 0)
                    msg += $"\nOmitidas: {omitidas.Count}\n" + string.Join("\n", omitidas);

                MessageBox.Show(msg, "Liquidación del período",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                for (int i = 0; i < clbConceptos.Items.Count; i++)
                    clbConceptos.SetItemChecked(i, false);

                CargarGrillaLiquidaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al liquidar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
