using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    public class AccesoDatosException : Exception
    {
        public AccesoDatosException(string mensaje) : base(mensaje) { }
    }

    public class DatosIncompletosException : Exception
    {
        public DatosIncompletosException(string mensaje) : base(mensaje) { }
    }
}
