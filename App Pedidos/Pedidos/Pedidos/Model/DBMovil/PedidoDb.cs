using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class PedidoDb
    {
        [PrimaryKey]
        public string PedidoId { get; set; }
        public int Consecutivo { get; set; }
        public int? IdCliente { get; set; }
        public short RutaId { get; set; }
        public short MotivoId { get; set; }
        public bool Procesado { get; set; }
        public string NombreCliente { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaPedido { get; set; }
        public double TotalPedido { get; set; }
        public short IdEquipo { get; set; }
        public short EmpresaId { get; set; }
        public short BodegaId { get; set; }
        public short CentroDeCostoId { get; set; }
        public double TotalUtilidad { get; set; }
        public int UsuarioId { get; set; }
        public double TotalIva { get; set; }
        public string NoIdentificacionCliente { get; set; }
    }
}
