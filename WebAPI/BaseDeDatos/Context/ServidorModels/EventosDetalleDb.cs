using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class EventosDetalleDb
    {
        public int EventoId { get; set; }
        public int ProductoId { get; set; }
        public string CodigoAlterno { get; set; }
        public double Margen { get; set; }
        public double PrecioEvento { get; set; }
        public double DescuentoAdicional { get; set; }
        public double DescuentoTotal { get; set; }
        public byte TipoLiquidacionId { get; set; }
        public DateTime Fecha { get; set; }
        public double Descuento { get; set; }
    }
}