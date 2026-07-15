using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class ReservacionNegocio
    {
        private int idReservacion;
        private int idEvento;
        private DateTime fechaReservacion;
        private string estado;
        private string notas;

        public ReservacionNegocio() { }

        public ReservacionNegocio(int idReservacion, int idEvento, DateTime fechaReservacion, string estado, string notas)
        {
            this.idReservacion = idReservacion;
            this.idEvento = idEvento;
            this.fechaReservacion = fechaReservacion;
            this.estado = estado;
            this.notas = notas;
        }

        public int IdReservacion { get { return idReservacion; } set { idReservacion = value; } }
        public int IdEvento { get { return idEvento; } set { idEvento = value; } }
        public DateTime FechaReservacion { get { return fechaReservacion; } set { fechaReservacion = value; } }
        public string Estado { get { return estado; } set { estado = value; } }
        public string Notas { get { return notas; } set { notas = value; } }

        public string Insertar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ReservacionDatos datos = new ReservacionDatos();
            return datos.Insertar(idEvento, estado, notas);
        }

        public string Actualizar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ReservacionDatos datos = new ReservacionDatos();
            return datos.Actualizar(idReservacion, idEvento, estado, notas);
        }

        public string Eliminar()
        {
            ReservacionDatos datos = new ReservacionDatos();
            return datos.Eliminar(idReservacion);
        }

        public DataTable Consultar()
        {
            ReservacionDatos datos = new ReservacionDatos();
            return datos.Consultar();
        }

        public DataTable Buscar(string valor)
        {
            ReservacionDatos datos = new ReservacionDatos();
            return datos.Buscar(valor);
        }

        public string Validar()
        {
            if (idEvento <= 0)
                return "El evento es obligatorio";
            if (string.IsNullOrEmpty(estado))
                return "El estado es obligatorio";
            return "";
        }
    }
}
