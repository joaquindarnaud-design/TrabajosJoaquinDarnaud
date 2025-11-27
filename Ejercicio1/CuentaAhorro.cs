using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ejercicio1.Excepciones;

namespace Ejercicio1
{
    public class CuentaAhorro : Cuenta
    {
        public override void RetirarDinero(decimal monto)
        {
            if (monto <= 0)
                throw new DatosInvalidosException("El retiro debe ser positivo.");

            if (monto > Saldo)
                throw new FondosInsuficientesException("Saldo insuficiente.");

            Saldo -= monto;
        }

        public override string ObtenerTipoCuenta()
        {
            return "Cuenta de Ahorro";
        }
    }
}
