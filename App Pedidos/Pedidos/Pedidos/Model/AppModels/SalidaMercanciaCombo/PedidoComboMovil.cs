

namespace Pedidos.Model.AppModels.SalidaMercanciaCombo
{
    public class PedidoComboMovil
    {
        public short Id { get; set; }
        public int NoPedido { get; set; }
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
