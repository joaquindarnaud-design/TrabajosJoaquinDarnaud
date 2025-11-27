using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ejercicio1.Excepciones;

namespace Ejercicio1
{
    public class RepositorioClientes
    {
        private readonly List<Cliente> _almacenClientes = new();

        public void AgregarCliente(Cliente c)
        {
            if (c == null)
                throw new DatosInvalidosException("El cliente es inválido.");

            if (ExisteCliente(c.Dni))
                throw new DatosInvalidosException("Ya existe un cliente con ese DNI.");

            _almacenClientes.Add(c);
        }

        public Cliente BuscarCliente(int dni)
        {
            return _almacenClientes.FirstOrDefault(x => x.Dni == dni);
        }

        public bool ExisteCliente(int dni)
        {
            return _almacenClientes.Any(x => x.Dni == dni);
        }

        public void EliminarCliente(Cliente c)
        {
            if (c != null)
                _almacenClientes.Remove(c);
        }

        public List<Cliente> ObtenerTodasLosClientes()
        {
            return new List<Cliente>(_almacenClientes);
        }
    }
}
