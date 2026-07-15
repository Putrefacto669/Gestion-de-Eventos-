using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormEventos : Form
    {
        private EventoNegocio eventoNegocio = new EventoNegocio();
        private int? idSeleccionado = null;

        public FormEventos()
        {
            InitializeComponent();
            CargarComboBoxes();
            CargarDatos();
        }

        private void CargarComboBoxes()
        {
            try
            {
                cmbTipoEvento.Items.AddRange(new object[] { "Boda", "Cumpleanos", "Graduacion", "Empresarial" });
                cmbTipoEvento.SelectedIndex = 0;

                cmbEstado.Items.AddRange(new object[] { "Programado", "En Curso", "Finalizado", "Cancelado" });
                cmbEstado.SelectedIndex = 0;

                ClienteNegocio clienteNegocio = new ClienteNegocio();
                var clientes = clienteNegocio.Consultar();
                cmbIdCliente.DataSource = clientes;
                cmbIdCliente.DisplayMember = "Nombre";
                cmbIdCliente.ValueMember = "IdCliente";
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
                dgvEventos.DataSource = eventoNegocio.Consultar();
                dgvEventos.Columns["IdEvento"].HeaderText = "ID";
                dgvEventos.Columns["TipoEvento"].HeaderText = "Tipo";
                dgvEventos.Columns["FechaEvento"].HeaderText = "Fecha";
                dgvEventos.Columns["HoraInicio"].HeaderText = "Hora Inicio";
                dgvEventos.Columns["HoraFin"].HeaderText = "Hora Fin";
                dgvEventos.Columns["Lugar"].HeaderText = "Lugar";
                dgvEventos.Columns["Descripcion"].HeaderText = "Descripcion";
                dgvEventos.Columns["Estado"].HeaderText = "Estado";
                dgvEventos.Columns["IdCliente"].HeaderText = "ID Cliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            cmbTipoEvento.SelectedIndex = 0;
            dtpFechaEvento.Value = DateTime.Now;
            txtHoraInicio.Clear();
            txtHoraFin.Clear();
            txtLugar.Clear();
            txtDescripcion.Clear();
            cmbEstado.SelectedIndex = 0;
            cmbIdCliente.SelectedIndex = 0;
            txtBuscar.Clear();
            idSeleccionado = null;
            cmbTipoEvento.Focus();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtHoraInicio.Text))
            {
                MessageBox.Show("La hora de inicio es obligatoria.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoraInicio.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtHoraFin.Text))
            {
                MessageBox.Show("La hora de fin es obligatoria.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoraFin.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLugar.Text))
            {
                MessageBox.Show("El lugar es obligatorio.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLugar.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("La descripcion es obligatoria.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return false;
            }
            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                eventoNegocio.IdCliente = Convert.ToInt32(cmbIdCliente.SelectedValue);
                eventoNegocio.TipoEvento = cmbTipoEvento.SelectedItem.ToString();
                eventoNegocio.FechaEvento = dtpFechaEvento.Value.Date;
                eventoNegocio.HoraInicio = txtHoraInicio.Text.Trim();
                eventoNegocio.HoraFin = txtHoraFin.Text.Trim();
                eventoNegocio.Lugar = txtLugar.Text.Trim();
                eventoNegocio.Descripcion = txtDescripcion.Text.Trim();
                eventoNegocio.Estado = cmbEstado.SelectedItem.ToString();

                string resultado = eventoNegocio.Insertar();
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
                eventoNegocio.IdEvento = idSeleccionado.Value;
                eventoNegocio.IdCliente = Convert.ToInt32(cmbIdCliente.SelectedValue);
                eventoNegocio.TipoEvento = cmbTipoEvento.SelectedItem.ToString();
                eventoNegocio.FechaEvento = dtpFechaEvento.Value.Date;
                eventoNegocio.HoraInicio = txtHoraInicio.Text.Trim();
                eventoNegocio.HoraFin = txtHoraFin.Text.Trim();
                eventoNegocio.Lugar = txtLugar.Text.Trim();
                eventoNegocio.Descripcion = txtDescripcion.Text.Trim();
                eventoNegocio.Estado = cmbEstado.SelectedItem.ToString();

                string resultado = eventoNegocio.Actualizar();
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

            DialogResult resultado = MessageBox.Show("Esta seguro de eliminar este evento?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    eventoNegocio.IdEvento = idSeleccionado.Value;
                    string res = eventoNegocio.Eliminar();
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
                dgvEventos.DataSource = eventoNegocio.Buscar(txtBuscar.Text.Trim());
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

        private void dgvEventos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEventos.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["IdEvento"].Value);
                cmbTipoEvento.SelectedItem = fila.Cells["TipoEvento"].Value.ToString();
                dtpFechaEvento.Value = Convert.ToDateTime(fila.Cells["FechaEvento"].Value);
                txtHoraInicio.Text = fila.Cells["HoraInicio"].Value.ToString();
                txtHoraFin.Text = fila.Cells["HoraFin"].Value.ToString();
                txtLugar.Text = fila.Cells["Lugar"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                cmbEstado.SelectedItem = fila.Cells["Estado"].Value.ToString();
                cmbIdCliente.SelectedValue = Convert.ToInt32(fila.Cells["IdCliente"].Value);
            }
        }
    }
}
