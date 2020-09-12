using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil.Temporal
{
    public class ZPedidoDetalleDb
    {
        [PrimaryKey]
        public int PedidoDetalleId { get; set; }
        public string PedidoId { get; set; }
        public int IdProducto { get; set; }
        public string CodigoAlterno { get; set; }
        public string Descripcion { get; set; }
        public string DescripcionCorta { get; set; }
        public double ImpoConsumo { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double Precio { get; set; }
        public double PrecioPublicoReal { get; set; }
        public double Cantidad { get; set; }
        public double Dc1 { get; set; }
        public double Dc2 { get; set; }
        public double Dc3 { get; set; }
        public double Dc4 { get; set; }
        public double Dc5 { get; set; }
        public double Df1 { get; set; }
        public double Df2 { get; set; }
        public double Df3 { get; set; }
        public double Df4 { get; set; }
        public double Df5 { get; set; }
        public double Total { get; set; }
        public int CanalId { get; set; }
        public int ListaId { get; set; }
        public int EventoId { get; set; }
        public int VendedorId { get; set; }
        public short IvaVentaId { get; set; }
        public short IvaCompraId { get; set; }
        public double ValorIvaVenta { get; set; }
        public double ValorIvaCompra { get; set; }
        public string PrefijoIvaVenta { get; set; }
        public string PrefijoIvaCompra { get; set; }
        public double PrecioVenta { get; set; }
        public double MargenProducto { get; set; }
        public double MargenVenta { get; set; }
        public double MargenLiquidacion { get; set; }
        public bool AplicaPuntos { get; set; }
        public double CantidadDpc { get; set; }
        public double DescuentoProducto { get; set; }
        public bool EsCombo { get; set; }
        public int UsuarioId { get; set; }
        public short EquipoId { get; set; }
        public byte TipoLiquidacionId { get; set; }
        public double Embalaje { get; set; }
        public bool VenderXPeso { get; set; }
        public bool VenderXFraccion { get; set; }
        public bool NoManejaInventario { get; set; }
        public bool TieneLote { get; set; }
        public bool TieneSerial { get; set; }
        public bool EsServicio { get; set; }
        public bool EsProduccion { get; set; }
        public bool EsConcesion { get; set; }
        public bool EsObsequio { get; set; }
        public bool PerteneceAsociacion { get; set; }
        public bool ProductoWeb { get; set; }
        public bool EsBolsa { get; set; }
        public bool EsAlterno { get; set; }
        public bool EsAncheta { get; set; }
        public bool Interno { get; set; }

        //Propiedades para mostrar en la vista
        [Ignore]
        public string MostrarCantidadDetalle => $"Cantidad: {Cantidad:##0}";
        [Ignore]
        public string MostrarTotalDetalle => $"Total: ${Total:##,###,##0}";
        [Ignore]
        public string MostrarPrecioDetalle => $"Precio: ${PrecioVenta:#,###,##0}";
    }
}
