using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormContratos : Form
    {
        private ContratoNegocio contratoNegocio = new ContratoNegocio();
        private int? idSeleccionado = null;

        public FormContratos()
        {
            InitializeComponent();
            CargarComboBoxes();
            CargarDatos();
        }

        private void CargarComboBoxes()
        {
            try
            {
                cmbEstado.Items.AddRange(new object[] { "Activo", "Finalizado", "Anulado" });
                cmbEstado.SelectedIndex = 0;

                EventoNegocio eventoNegocio = new EventoNegocio();
                var eventos = eventoNegocio.Consultar();
                cmbIdEvento.DataSource = eventos;
                cmbIdEvento.DisplayMember = "TipoEvento";
                cmbIdEvento.ValueMember = "IdEvento";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combo boxes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                dgvContratos.DataSource = contratoNegocio.Consultar();
                dgvContratos.Columns["IdContrato"].HeaderText = "ID";
                dgvContratos.Columns["IdEvento"].HeaderText = "ID Evento";
                dgvContratos.Columns["MontoTotal"].HeaderText = "Monto Total";
                dgvContratos.Columns["FechaContrato"].HeaderText = "Fecha Contrato";
                dgvContratos.Columns["Estado"].HeaderText = "Estado";
                dgvContratos.Columns["Condiciones"].HeaderText = "Condiciones";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            cmbIdEvento.SelectedIndex = 0;
            txtMontoTotal.Clear();
            txtCondiciones.Clear();
            dtpFechaContrato.Value = DateTime.Now;
            cmbEstado.SelectedIndex = 0;
            txtBuscar.Clear();
            idSeleccionado = null;
            cmbIdEvento.Focus();
        }

        private bool ValidarCampos()
        {
            if (cmbIdEvento.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un evento.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbIdEvento.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtMontoTotal.Text))
            {
                MessageBox.Show("El monto total es obligatorio.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoTotal.Focus();
                return false;
            }
            decimal monto;
            if (!decimal.TryParse(txtMontoTotal.Text, out monto))
            {
                MessageBox.Show("El monto total debe ser un valor numerico.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoTotal.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCondiciones.Text))
            {
                MessageBox.Show("Las condiciones son obligatorias.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCondiciones.Focus();
                return false;
            }
            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                contratoNegocio.IdEvento = Convert.ToInt32(cmbIdEvento.SelectedValue);
                contratoNegocio.MontoTotal = decimal.Parse(txtMontoTotal.Text.Trim());
                contratoNegocio.Condiciones = txtCondiciones.Text.Trim();
                contratoNegocio.FechaContrato = dtpFechaContrato.Value.Date;
                contratoNegocio.Estado = cmbEstado.SelectedItem.ToString();

                string resultado = contratoNegocio.Insertar();
                MessageBox.Show(resultado, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un registro para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarCampos()) return;

            try
            {
                contratoNegocio.IdContrato = idSeleccionado.Value;
                contratoNegocio.IdEvento = Convert.ToInt32(cmbIdEvento.SelectedValue);
                contratoNegocio.MontoTotal = decimal.Parse(txtMontoTotal.Text.Trim());
                contratoNegocio.Condiciones = txtCondiciones.Text.Trim();
                contratoNegocio.FechaContrato = dtpFechaContrato.Value.Date;
                contratoNegocio.Estado = cmbEstado.SelectedItem.ToString();

                string resultado = contratoNegocio.Actualizar();
                MessageBox.Show(resultado, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un registro para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show("Esta seguro de eliminar este contrato?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    contratoNegocio.IdContrato = idSeleccionado.Value;
                    string res = contratoNegocio.Eliminar();
                    MessageBox.Show(res, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese un termino de busqueda.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dgvContratos.DataSource = contratoNegocio.Buscar(txtBuscar.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dgvContratos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvContratos.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["IdContrato"].Value);
                cmbIdEvento.SelectedValue = Convert.ToInt32(fila.Cells["IdEvento"].Value);
                txtMontoTotal.Text = fila.Cells["MontoTotal"].Value.ToString();
                dtpFechaContrato.Value = Convert.ToDateTime(fila.Cells["FechaContrato"].Value);
                cmbEstado.SelectedItem = fila.Cells["Estado"].Value.ToString();
                txtCondiciones.Text = fila.Cells["Condiciones"].Value.ToString();
            }
        }
    }
}
