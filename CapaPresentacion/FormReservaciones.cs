using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormReservaciones : Form
    {
        private ReservacionNegocio reservacionNegocio = new ReservacionNegocio();
        private int? idSeleccionado = null;

        public FormReservaciones()
        {
            InitializeComponent();
            CargarComboBoxes();
            CargarDatos();
        }

        private void CargarComboBoxes()
        {
            try
            {
                cmbEstado.Items.AddRange(new object[] { "Confirmada", "Pendiente", "Cancelada" });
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
                dgvReservaciones.DataSource = reservacionNegocio.Consultar();
                dgvReservaciones.Columns["IdReservacion"].HeaderText = "ID";
                dgvReservaciones.Columns["IdEvento"].HeaderText = "ID Evento";
                dgvReservaciones.Columns["FechaReservacion"].HeaderText = "Fecha Reservacion";
                dgvReservaciones.Columns["Estado"].HeaderText = "Estado";
                dgvReservaciones.Columns["Notas"].HeaderText = "Notas";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            cmbIdEvento.SelectedIndex = 0;
            dtpFechaReservacion.Value = DateTime.Now;
            cmbEstado.SelectedIndex = 0;
            txtNotas.Clear();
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
            if (string.IsNullOrWhiteSpace(txtNotas.Text))
            {
                MessageBox.Show("Las notas son obligatorias.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNotas.Focus();
                return false;
            }
            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                reservacionNegocio.IdEvento = Convert.ToInt32(cmbIdEvento.SelectedValue);
                reservacionNegocio.Estado = cmbEstado.SelectedItem.ToString();
                reservacionNegocio.Notas = txtNotas.Text.Trim();

                string resultado = reservacionNegocio.Insertar();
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
                reservacionNegocio.IdReservacion = idSeleccionado.Value;
                reservacionNegocio.IdEvento = Convert.ToInt32(cmbIdEvento.SelectedValue);
                reservacionNegocio.Estado = cmbEstado.SelectedItem.ToString();
                reservacionNegocio.Notas = txtNotas.Text.Trim();

                string resultado = reservacionNegocio.Actualizar();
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

            DialogResult resultado = MessageBox.Show("Esta seguro de eliminar esta reservacion?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    reservacionNegocio.IdReservacion = idSeleccionado.Value;
                    string res = reservacionNegocio.Eliminar();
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
                dgvReservaciones.DataSource = reservacionNegocio.Buscar(txtBuscar.Text.Trim());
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

        private void dgvReservaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvReservaciones.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["IdReservacion"].Value);
                cmbIdEvento.SelectedValue = Convert.ToInt32(fila.Cells["IdEvento"].Value);
                cmbEstado.SelectedItem = fila.Cells["Estado"].Value.ToString();
                txtNotas.Text = fila.Cells["Notas"].Value.ToString();
            }
        }
    }
}
