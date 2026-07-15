using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class EventoNegocio
    {
        private int idEvento;
        private int idCliente;
        private string tipoEvento;
        private DateTime fechaEvento;
        private string horaInicio;
        private string horaFin;
        private string lugar;
        private string descripcion;
        private string estado;

        public EventoNegocio() { }

        public EventoNegocio(int idEvento, int idCliente, string tipoEvento, DateTime fechaEvento,
            string horaInicio, string horaFin, string lugar, string descripcion, string estado)
        {
            this.idEvento = idEvento;
            this.idCliente = idCliente;
            this.tipoEvento = tipoEvento;
            this.fechaEvento = fechaEvento;
            this.horaInicio = horaInicio;
            this.horaFin = horaFin;
            this.lugar = lugar;
            this.descripcion = descripcion;
            this.estado = estado;
        }

        public int IdEvento { get { return idEvento; } set { idEvento = value; } }
        public int IdCliente { get { return idCliente; } set { idCliente = value; } }
        public string TipoEvento { get { return tipoEvento; } set { tipoEvento = value; } }
        public DateTime FechaEvento { get { return fechaEvento; } set { fechaEvento = value; } }
        public string HoraInicio { get { return horaInicio; } set { horaInicio = value; } }
        public string HoraFin { get { return horaFin; } set { horaFin = value; } }
        public string Lugar { get { return lugar; } set { lugar = value; } }
        public string Descripcion { get { return descripcion; } set { descripcion = value; } }
        public string Estado { get { return estado; } set { estado = value; } }

        public string Insertar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            EventoDatos datos = new EventoDatos();
            return datos.Insertar(idCliente, tipoEvento, fechaEvento, horaInicio, horaFin, lugar, descripcion, estado);
        }

        public string Actualizar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            EventoDatos datos = new EventoDatos();
            return datos.Actualizar(idEvento, idCliente, tipoEvento, fechaEvento, horaInicio, horaFin, lugar, descripcion, estado);
        }

        public string Eliminar()
        {
            EventoDatos datos = new EventoDatos();
            return datos.Eliminar(idEvento);
        }

        public DataTable Consultar()
        {
            EventoDatos datos = new EventoDatos();
            return datos.Consultar();
        }

        public DataTable Buscar(string valor)
        {
            EventoDatos datos = new EventoDatos();
            return datos.Buscar(valor);
        }

        public string Validar()
        {
            if (idCliente <= 0)
                return "El cliente es obligatorio";
            if (string.IsNullOrEmpty(tipoEvento))
                return "El tipo de evento es obligatorio";
            if (fechaEvento < DateTime.Today)
                return "La fecha del evento no puede ser en el pasado";
            if (string.IsNullOrEmpty(lugar))
                return "El lugar es obligatorio";
            return "";
        }
    }
}
