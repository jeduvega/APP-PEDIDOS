using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Helpers.CustomExceptions
{
    class EmptyListException : Exception
    {
        public EmptyListException() { }

        public EmptyListException(string mensaje) : base(mensaje)
        {
            
        }

        public EmptyListException(string mensaje, Exception inner) : base(mensaje, inner)
        {
            
        }
    }
}
