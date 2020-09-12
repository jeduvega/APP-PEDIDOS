using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.EnSas
{
    public class CambioDeMercanciaDetalleMovil
    {
        public int CambioDetalleId { get; set; }
        public string CambioId { get; set; }
        public int ProductoId { get; set; }
        public string CodigoAlterno { get; set; }
        public string DescripcionLarga { get; set; }
        public double Embalaje { get; set; }
        public double Unidades { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double PrecioPublico { get; set; }
        public TipoCambio TipoCambio { get; set; }
    }
}