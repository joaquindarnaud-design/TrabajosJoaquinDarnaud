using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class RepositorioCable
    {
        public List<Cliente> Clientes { get; } = new List<Cliente>();
        public List<Paquete> Paquetes { get; } = new List<Paquete>();
        public List<Contrato> Contratos { get; } = new List<Contrato>();

        public decimal CalcularIngresosMensuales()
        {
            return Contratos.Sum(ct => ct.Paquete.ObtenerTarifaFinal());
        }

        public Paquete ObtenerPaqueteTop()
        {
            return Contratos
                .GroupBy(c => c.Paquete)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();
        }

        public List<Serie> FiltrarSeriesPorPuntaje(double umbral)
        {
            return Paquetes
                .SelectMany(p => p.CanalesIncluidos)
                .SelectMany(ch => ch.Contenido)
                .Where(s => s.Puntaje > umbral)
                .ToList();
        }
    }
}
