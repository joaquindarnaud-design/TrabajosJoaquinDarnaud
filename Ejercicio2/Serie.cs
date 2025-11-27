using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Serie
    {
        public string Titulo { get; set; }
        public int Temporadas { get; set; }
        public List<Episodio> Episodios { get; set; } = new List<Episodio>();
        public double Puntaje { get; set; }   
        public string Genero { get; set; }
        public string Director { get; set; }

        public override string ToString()
        {
            return $"{Titulo} — Temp: {Temporadas} — Puntaje: {Puntaje}";
        }
    }
}
