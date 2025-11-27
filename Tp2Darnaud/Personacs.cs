using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    public class Persona
    {
        public int Id { get; set; }  
        public string Nombre { get; set; } = string.Empty;
        public int Edad { get; set; }           
        public string Telefono { get; set; } = string.Empty;

        public override string ToString() => $"{Id}: {Nombre} - {Edad} años - {Telefono}";
    }
}
