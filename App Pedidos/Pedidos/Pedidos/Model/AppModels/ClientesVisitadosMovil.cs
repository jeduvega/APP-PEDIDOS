using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ClientesVisitadosMovil
    {
        public int Id { get; set; }
        public int IdRuta { get; set; }
        public string IdPedido { get; set; }
        public int IdVendedor { get; set; }
        public int? IdCliente { get; set; }
        public short IdMotivo { get; set; }
        public string NoIdentificacionCliente { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaVisita { get; set; }
        public bool SubidoAServidor { get; set; }
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }
    }
}
