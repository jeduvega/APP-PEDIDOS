using System;
using System.Collections.Generic;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ClientesCargueMercancias
    {
        public int ClienteId { get; set; }
        public DateTime? Fecha { get; set; }
        public string NoDocumentoFactura { get; set; }
        public string NoDocumentoCargue { get; set; }
        public string NoPedido { get; set; }
        public ClienteMovil Cliente { get; set; }
        public int CantidadClientes { get; set; }
        public PedidoMovil Pedido { get; set; }
    }
}