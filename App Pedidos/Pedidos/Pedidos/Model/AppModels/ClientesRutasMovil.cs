using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ClientesRutasMovil
    {
        public int ClienteId { get; set; }
        public int RutaId { get; set; }
        public int Orden { get; set; }
        public List<PedidoMovil> PedidosCliente { get; set; }
        public RutaMovil Rutas { get; set; }
        public ClienteMovil Cliente { get; set; }
    }
}
