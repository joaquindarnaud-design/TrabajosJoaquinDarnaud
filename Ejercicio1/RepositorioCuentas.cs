using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ejercicio1.Excepciones;

namespace Ejercicio1
{
    public class RepositorioCuentas
    {
        private readonly List<Cuenta> _baseCuentas = new();

        public void AgregarCuenta(Cuenta c)
        {
            if (c == null)
                throw new DatosInvalidosException("Cuenta inválida.");

            if (string.IsNullOrWhiteSpace(c.Codigo))
                throw new DatosInvalidosException("Código de cuenta vacío.");

            if (ExisteCuenta(c.Codigo))
                throw new DatosInvalidosException("El código ya está en uso.");

            _baseCuentas.Add(c);
        }

        public Cuenta BuscarCuenta(string codigo)
        {
            return _baseCuentas.FirstOrDefault(x => x.Codigo == codigo);
        }

        public bool ExisteCuenta(string codigo)
        {
            return _baseCuentas.Any(x => x.Codigo == codigo);
        }

        public void EliminarCuenta(string codigo)
        {
            var cuenta = BuscarCuenta(codigo);

            if (cuenta == null)
                return;

            if (cuenta.Saldo > 0)
                throw new DatosInvalidosException("La cuenta aún tiene saldo, no puede eliminarse.");

            _baseCuentas.Remove(cuenta);
        }

        public List<Cuenta> ObtenerTodasLasCuentas()
        {
            return new List<Cuenta>(_baseCuentas);
        }
    }
}
