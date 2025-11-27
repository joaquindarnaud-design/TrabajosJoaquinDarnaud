using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Paquete
    {
        public string Nombre { get; set; }
        public decimal TarifaBase { get; set; }   
        public bool Premium { get; set; }        
        public bool Silver { get; set; }        
        public List<Canal> CanalesIncluidos { get; set; } = new List<Canal>();

        public decimal ObtenerTarifaFinal()
        {
            if (Premium) return TarifaBase * 1.20m;
            if (Silver) return TarifaBase * 1.15m;
            return TarifaBase;
        }

        public override string ToString()
        {
            string tipo = Premium ? "Premium" : (Silver ? "Silver" : "Basico");
            return $"{Nombre} ({tipo}) — Precio final: ${ObtenerTarifaFinal():N2}";
        }
    }
}
