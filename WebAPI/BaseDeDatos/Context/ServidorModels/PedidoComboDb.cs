using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class PedidoComboDb
    {
        public short Id { get; set; }
        public string NoPedido { get; set; }
        public int ProductoId { get; set; }
        public int ProductoComboId { get; set; }
        public double ValorIvaVenta { get; set; }
        public double ValorIvaCompra { get; set; }
        public string PrefijoIvaVenta { get; set; }
        public string PrefijoIvaCompra { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double PrecioPublico { get; set; }
        public double Cantidad { get; set; }
    }
}