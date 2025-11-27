using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ejercicio1.Excepciones;

namespace Ejercicio1
{
    public class CuentaCorriente : Cuenta
    {
        private const decimal LIMITE = 100000m;
        public decimal LimiteCredito { get; set; }

        public CuentaCorriente()
        {
            LimiteCredito = LIMITE;
        }

        public override void RetirarDinero(decimal monto)
        {
            if (monto <= 0)
                throw new DatosInvalidosException("El monto debe ser positivo.");

            decimal disponible = Saldo + LimiteCredito;

            if (monto > disponible)
                throw new FondosInsuficientesException("Fondos insuficientes para esta operación.");

            Saldo -= monto;
        }

        public override string ObtenerTipoCuenta()
        {
            return "Cuenta Corriente";
        }

        public decimal ObtenerSaldoDisponible()
        {
            return Saldo + LimiteCredito;
        }
    }
}
