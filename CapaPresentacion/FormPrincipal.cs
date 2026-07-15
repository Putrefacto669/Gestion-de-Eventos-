using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes form = new FormClientes();
            form.ShowDialog();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            FormServicios form = new FormServicios();
            form.ShowDialog();
        }

        private void btnEventos_Click(object sender, EventArgs e)
        {
            FormEventos form = new FormEventos();
            form.ShowDialog();
        }

        private void btnReservaciones_Click(object sender, EventArgs e)
        {
            FormReservaciones form = new FormReservaciones();
            form.ShowDialog();
        }

        private void btnContratos_Click(object sender, EventArgs e)
        {
            FormContratos form = new FormContratos();
            form.ShowDialog();
        }
    }
}
