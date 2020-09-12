using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ClientesVisitadosMovil
    {
        public short IdRuta { get; set; }
        public string IdPedido { get; set; }
        public int IdVendedor { get; set; }
        public int? IdCliente { get; set; }
        public short IdMotivo { get; set; }
        public string NoIdentificacionCliente { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaVisita { get; set; }
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }
    }
}