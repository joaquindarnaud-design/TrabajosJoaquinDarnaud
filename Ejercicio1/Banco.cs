using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    public class Banco : Excepciones
    {
        private readonly RepositorioClientes _clientesRepo;
        private readonly RepositorioCuentas _cuentasRepo;

        public string Nombre { get; set; }

        public Banco()
        {
            _clientesRepo = new RepositorioClientes();
            _cuentasRepo = new RepositorioCuentas();
            Nombre = "Banco Nacional";
        }

        public void CrearCliente(int dni, string nombre, string apellido, int telefono, string email, string fechaNacimiento)
        {
            try
            {
                Cliente nuevo = new Cliente
                {
                    Dni = dni,
                    Nombre = nombre,
                    Apellido = apellido,
                    Telefono = telefono,
                    Email = email,
                    FechaNacimiento = fechaNacimiento
                };

                _clientesRepo.AgregarCliente(nuevo);
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("No se pudo crear el cliente: " + e.Message);
            }
        }

        public Cliente BuscarCliente(int dni)
        {
            var resultado = _clientesRepo.BuscarCliente(dni);
            if (resultado == null)
                throw new DatosInvalidosException("Cliente no encontrado.");
            return resultado;
        }

        public void EliminarCliente(int dni)
        {
            Cliente encontrado = _clientesRepo.BuscarCliente(dni);
            if (encontrado == null)
                throw new DatosInvalidosException("El cliente no existe.");

            _clientesRepo.EliminarCliente(encontrado);
        }

        public void EliminarCuenta(string dni)
        {
            _cuentasRepo.EliminarCuenta(dni);
        }

        public void CrearCuentaAhorros(string numeroCuenta)
        {
            try
            {
                Cliente titular = BuscarCliente(int.Parse(numeroCuenta));
                var cuenta = new CuentaAhorro
                {
                    Codigo = numeroCuenta,
                    Titular = titular
                };
                _cuentasRepo.AgregarCuenta(cuenta);
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("No se pudo crear la cuenta de ahorros: " + e.Message);
            }
        }

        public void CrearCuentaCorriente(string numeroCuenta)
        {
            try
            {
                Cliente titular = BuscarCliente(int.Parse(numeroCuenta));
                var cuenta = new CuentaCorriente
                {
                    Codigo = numeroCuenta,
                    Titular = titular
                };
                _cuentasRepo.AgregarCuenta(cuenta);
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("No se pudo crear la cuenta corriente: " + e.Message);
            }
        }

        public void RealizarDeposito(string numeroCuenta, decimal monto)
        {
            var cuenta = _cuentasRepo.BuscarCuenta(numeroCuenta);
            if (cuenta == null)
                throw new DatosInvalidosException("La cuenta no existe.");

            cuenta.DepositarDinero(monto);
        }

        public void RealizarRetiro(string numeroCuenta, decimal monto)
        {
            var cuenta = _cuentasRepo.BuscarCuenta(numeroCuenta);
            if (cuenta == null)
                throw new DatosInvalidosException("La cuenta no existe.");

            cuenta.RetirarDinero(monto);
        }

        public decimal ConsultarSaldo(string numeroCuenta)
        {
            var cuenta = _cuentasRepo.BuscarCuenta(numeroCuenta);
            if (cuenta == null)
                throw new DatosInvalidosException("La cuenta no existe.");

            return cuenta.ConsultarSaldo();
        }

        public Cuenta ObtenerCuenta(string numeroCuenta)
        {
            return _cuentasRepo.BuscarCuenta(numeroCuenta);
        }

        public List<Cliente> ObtenerTodasLosClientes()
        {
            return _clientesRepo.ObtenerTodasLosClientes();
        }

        public bool BuscarCuentaPorDni(string dni)
        {
            return _cuentasRepo.ExisteCuenta(dni);
        }
    }
}
