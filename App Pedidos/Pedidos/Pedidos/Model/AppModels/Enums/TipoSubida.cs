using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Enums
{
    public enum TipoSubida : byte
    {
        Pedido = 1,
        Cliente = 2,
        ClienteVisitado = 3,
        Saltado = 4
    }
}
