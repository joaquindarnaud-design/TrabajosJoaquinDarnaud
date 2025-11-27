using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    public abstract class Cuenta : Excepciones
    {
        public Cliente Titular { get; set; }
        public string Codigo { get; set; }
        public decimal Saldo { get; set; } = 0;

        public virtual void DepositarDinero(decimal monto)
        {
            if (monto <= 0)
                throw new DatosInvalidosException("El depósito debe ser mayor a cero.");

            Saldo += monto;
        }

        public abstract void RetirarDinero(decimal monto);

        public virtual decimal ConsultarSaldo()
        {
            return Saldo;
        }

        public abstract string ObtenerTipoCuenta();
    }
}
