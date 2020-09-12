using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ProductoEspecial
    {
        public int ProductoId { get; set; }
        public double ImpoConsumo { get; set; }
        public double MargenProducto { get; set; }
        public double MargenLiquidacion { get; set; }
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
        public double Caracterisitica { get; set; }
        public string NoRemision { get; set; }
        public string NoApartado { get; set; }
        public int CanalId { get; set; }
        public int ListaId { get; set; }
        public int EventoId { get; set; }
        public byte IvaVentaId { get; set; }
        public double IvaVentaValor { get; set; }
        public string IvaVenta { get; set; }
        public byte IvaCompraId { get; set; }
        public double IvaCompraValor { get; set; }
        public string IvaCompra { get; set; }
    }
}