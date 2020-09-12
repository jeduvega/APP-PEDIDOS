using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class ProductosPrecioDb
    {
        public int ProductoId { get; set; }
        public short SucursalId { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoConDescuento { get; set; }
        public double Flete { get; set; }
        public double Descargue { get; set; }
        public double PrecioCostoNeto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double Utilidad1 { get; set; }
        public double Utilidad2 { get; set; }
        public double Utilidad3 { get; set; }
        public double Utilidad4 { get; set; }
        public double Cantidad1 { get; set; }
        public double Cantidad2 { get; set; }
        public double Cantidad3 { get; set; }
        public double Cantidad4 { get; set; }
        public double PrecioVenta1 { get; set; }
        public double PrecioVenta2 { get; set; }
        public double PrecioVenta3 { get; set; }
        public double PrecioVenta4 { get; set; }
        public double PrecioPublico1 { get; set; }
        public double PrecioPublico2 { get; set; }
        public double PrecioPublico3 { get; set; }
        public double PrecioPublico4 { get; set; }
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
        public bool AplicaDf { get; set; }
    }
}
