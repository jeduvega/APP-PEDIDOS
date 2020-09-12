using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Helpers.Herramientas
{
    public static class Formateador
    {
        public static string FormatearIdPedido(short idEquipo, int idPedido)
        {
            var sufijo = "PE";
            var formatoEquipo = $"{idEquipo:000}";
            var formatoPedido = $"{idPedido:00000000}";

            var formato = sufijo + formatoEquipo + formatoPedido;
            return formato;
        }
    }
}
