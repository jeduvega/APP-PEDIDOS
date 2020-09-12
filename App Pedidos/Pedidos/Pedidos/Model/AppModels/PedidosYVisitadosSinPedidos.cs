using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.DBMovil;

namespace Pedidos.Model.AppModels
{
    public class PedidosYVisitadosSinPedidos
    {
        public IEnumerable<PedidoMovil> Pedidos { get; set; }
        public IEnumerable<ClientesVisitadosDb> VisitadosSinPedidos { get; set; }
    }
}
