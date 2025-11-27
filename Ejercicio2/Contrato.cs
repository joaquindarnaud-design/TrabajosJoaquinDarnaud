using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Contrato
    {
        public Cliente Cliente { get; set; }
        public Paquete Paquete { get; set; }

        public override string ToString()
        {
            return $"{Cliente.Nombre} {Cliente.Apellido} - {Paquete.Nombre} - ${Paquete.ObtenerTarifaFinal():N2}";
        }
    }
}
