using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class ClienteNegocio
    {
        private int idCliente;
        private string nombre;
        private string telefono;
        private string email;
        private string direccion;

        public ClienteNegocio() { }

        public ClienteNegocio(int idCliente, string nombre, string telefono, string email, string direccion)
        {
            this.idCliente = idCliente;
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
            this.direccion = direccion;
        }

        public int IdCliente { get { return idCliente; } set { idCliente = value; } }
        public string Nombre { get { return nombre; } set { nombre = value; } }
        public string Telefono { get { return telefono; } set { telefono = value; } }
        public string Email { get { return email; } set { email = value; } }
        public string Direccion { get { return direccion; } set { direccion = value; } }

        public string Insertar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ClienteDatos datos = new ClienteDatos();
            return datos.Insertar(nombre, telefono, email, direccion);
        }

        public string Actualizar()
        {
            string validacion = Validar();
            if (validacion != "") return validacion;

            ClienteDatos datos = new ClienteDatos();
            return datos.Actualizar(idCliente, nombre, telefono, email, direccion);
        }

        public string Eliminar()
        {
            ClienteDatos datos = new ClienteDatos();
            return datos.Eliminar(idCliente);
        }

        public DataTable Consultar()
        {
            ClienteDatos datos = new ClienteDatos();
            return datos.Consultar();
        }

        public DataTable Buscar(string valor)
        {
            ClienteDatos datos = new ClienteDatos();
            return datos.Buscar(valor);
        }

        public string Validar()
        {
            if (string.IsNullOrEmpty(nombre))
                return "El nombre es obligatorio";
            if (string.IsNullOrEmpty(telefono))
                return "El telefono es obligatorio";
            return "";
        }
    }
}
