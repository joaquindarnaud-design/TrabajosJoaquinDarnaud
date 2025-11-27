using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    public class Cliente
    {

        public int Dni { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Telefono { get; set; }
        public string Email { get; set; }
        public string FechaNacimiento { get; set; }

        public override string ToString()
        {
            return $"{Nombre} {Apellido} (DNI: {Dni})";
        }
    }
}
