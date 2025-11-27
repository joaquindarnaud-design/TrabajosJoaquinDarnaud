using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Episodio
    {
        public string Titulo { get; set; }
        public int DuracionMinutos { get; set; }

        public override string ToString()
        {
            return $"{Titulo} ({DuracionMinutos} min)";
        }
    }
}
