using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class InventarioDetalleDb
    {
        public short InventarioDetalleId { get; set; }
        public int InventarioId { get; set; }
        public int ProductoId { get; set; }
        public string DescripcionProducto { get; set; }
        public string CodigoAlterno { get; set; }
        public double Existencias { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double PrecioPublico { get; set; } 
        public short IvaId { get; set; }
        public double Ajuste { get; set; }
        public double Conteo { get; set; }
        public double ReConteo { get; set; }
        public double ConteoFinal { get; set; }
        public DateTime Fecha { get; set; }
    }
}