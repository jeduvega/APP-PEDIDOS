using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ProductoEspecial
    {
        public int ProductoId { get; set; }
        public double ImpoConsumo { get; set; }
        public double MargenProducto { get; set; }
        public double MargenVenta { get; set; }
        public double DescuentoProducto { get; set; }
        public double CantidadEntrada { get; set; }
        public double CantidadSalida { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double PrecioPublico { get; set; }
        public double PrecioPublicoReal { get; set; }
        public double PrecioVenta { get; set; }
        public double CantidadDpc { get; set; }
        public double BasePuntos { get; set; }
        public bool NoPuntos { get; set; }
        public bool AplicaPuntos { get; set; }
        public double Caracterisitica { get; set; }
        public string NoRemision { get; set; }
        public string NoApartado { get; set; }
        public int CanalId { get; set; }
        public int ListaId { get; set; }
        public int EventoId { get; set; }
        public double IvaVentaId { get; set; }
        public double IvaVentaValor { get; set; }
        public string IvaVenta { get; set; }
        public double IvaCompraId { get; set; }
        public double IvaCompraValor { get; set; }
        public string IvaCompra { get; set; }
        public double MargenLiquidacion { get; set; }
        public byte TipoLiquidacionId { get; set; }
    }
}
