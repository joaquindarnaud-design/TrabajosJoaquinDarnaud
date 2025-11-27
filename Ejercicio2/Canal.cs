using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Canal
    {
        public string Titulo { get; set; }
        public List<Serie> Contenido { get; set; } = new List<Serie>();

        public override string ToString()
        {
            return $"{Titulo} - {Contenido.Count} series";
        }
    }
}
