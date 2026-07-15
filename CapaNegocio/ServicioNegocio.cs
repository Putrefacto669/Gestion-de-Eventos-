using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class ServicioNegocio
    {
        private int idServicio;
        private string nombreServicio;
        private string descripcion;
        private decimal precio;

        public ServicioNegocio() { }

        public ServicioNegocio(int idServicio, string nombreServicio, string descripcion, decimal precio)
        {
            this.idServicio = idServicio;
            this.nombreServicio = nombreServicio;
            this.descripcion = descripcion;
            this.precio = precio;
        }

        public int IdServicio { get { return idServicio; } set { idServicio = value; } }
        public string NombreServicio { get { return nombreServicio; } set { nombreServicio = value; } }
        public string Descripcion { get { return descripcion; } set { descripcion = value; } }
        public decimal Precio { get { return precio; } set { precio = value; } }

        public string Insertar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ServicioDatos datos = new ServicioDatos();
            return datos.Insertar(nombreServicio, descripcion, precio);
        }

        public string Actualizar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ServicioDatos datos = new ServicioDatos();
            return datos.Actualizar(idServicio, nombreServicio, descripcion, precio);
        }

        public string Eliminar()
        {
            ServicioDatos datos = new ServicioDatos();
            return datos.Eliminar(idServicio);
        }

        public DataTable Consultar()
        {
            ServicioDatos datos = new ServicioDatos();
            return datos.Consultar();
        }

        public DataTable Buscar(string valor)
        {
            ServicioDatos datos = new ServicioDatos();
            return datos.Buscar(valor);
        }

        public string Validar()
        {
            if (string.IsNullOrEmpty(nombreServicio))
                return "El nombre del servicio es obligatorio";
            if (precio <= 0)
                return "El precio debe ser mayor a 0";
            return "";
        }
    }
}
