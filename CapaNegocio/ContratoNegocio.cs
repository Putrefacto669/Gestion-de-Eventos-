using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class ContratoNegocio
    {
        private int idContrato;
        private int idEvento;
        private decimal montoTotal;
        private DateTime fechaContrato;
        private string estado;
        private string condiciones;

        public ContratoNegocio() { }

        public ContratoNegocio(int idContrato, int idEvento, decimal montoTotal, DateTime fechaContrato, string estado, string condiciones)
        {
            this.idContrato = idContrato;
            this.idEvento = idEvento;
            this.montoTotal = montoTotal;
            this.fechaContrato = fechaContrato;
            this.estado = estado;
            this.condiciones = condiciones;
        }

        public int IdContrato { get { return idContrato; } set { idContrato = value; } }
        public int IdEvento { get { return idEvento; } set { idEvento = value; } }
        public decimal MontoTotal { get { return montoTotal; } set { montoTotal = value; } }
        public DateTime FechaContrato { get { return fechaContrato; } set { fechaContrato = value; } }
        public string Estado { get { return estado; } set { estado = value; } }
        public string Condiciones { get { return condiciones; } set { condiciones = value; } }

        public string Insertar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ContratoDatos datos = new ContratoDatos();
            return datos.Insertar(idEvento, montoTotal, estado, condiciones);
        }

        public string Actualizar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ContratoDatos datos = new ContratoDatos();
            return datos.Actualizar(idContrato, idEvento, montoTotal, estado, condiciones);
        }

        public string Eliminar()
        {
            ContratoDatos datos = new ContratoDatos();
            return datos.Eliminar(idContrato);
        }

        public DataTable Consultar()
        {
            ContratoDatos datos = new ContratoDatos();
            return datos.Consultar();
        }

        public DataTable Buscar(string valor)
        {
            ContratoDatos datos = new ContratoDatos();
            return datos.Buscar(valor);
        }

        public string Validar()
        {
            if (idEvento <= 0)
                return "El evento es obligatorio";
            if (montoTotal <= 0)
                return "El monto total debe ser mayor a 0";
            if (string.IsNullOrEmpty(condiciones))
                return "Las condiciones son obligatorias";
            return "";
        }
    }
}
