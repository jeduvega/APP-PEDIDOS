using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class FacturaTipoPago
    {
        public string FacturaId { get; set; }
        public int TipoPagoId { get; set; }
        public double Valor { get; set; }
    }
}