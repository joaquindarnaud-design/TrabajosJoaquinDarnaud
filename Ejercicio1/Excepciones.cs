using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    public class Excepciones
    {
        public class FondosInsuficientesException : Exception
        {
            public FondosInsuficientesException(string m) : base(m) { }
        }

        public class LimiteRetirosExcedidoException : Exception
        {
            public LimiteRetirosExcedidoException(string m) : base(m) { }
        }

        public class DatosInvalidosException : Exception
        {
            public DatosInvalidosException(string m) : base(m) { }
        }
    }
}
