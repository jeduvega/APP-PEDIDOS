using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class PedidosYVisitadosSinPedidos
    {
        public IEnumerable<PedidoMovil> Pedidos { get; set; }
        public IEnumerable<ClientesVisitadosMovil> VisitadosSinPedidos { get; set; }
    }
}