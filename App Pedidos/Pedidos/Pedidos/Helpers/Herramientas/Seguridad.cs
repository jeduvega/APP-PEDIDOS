using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Helpers.Herramientas
{
    public static class Seguridad
    {
        public static string Codificar(string pass)
        {
            var encriptar = Encoding.Unicode.GetBytes(pass);
            var result = Convert.ToBase64String(encriptar);
            return result;
        }

        public static string Decodificar(string pass)
        {
            var desencriptar = Convert.FromBase64String(pass);
            var result = Encoding.Unicode.GetString(desencriptar, 0, desencriptar.Length);

            return result;
        }
    }
}
