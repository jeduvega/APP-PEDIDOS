using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Interface.Android
{
    public interface ISecurity
    {
        string Encriptar(string cadena);
        string Desencriptar(string cadena);
    }
}
