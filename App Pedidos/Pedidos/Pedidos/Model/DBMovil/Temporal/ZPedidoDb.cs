using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Helpers.Herramientas;
using Pedidos.Sqlite;
using Pedidos.Tools;
using SQLite;

namespace Pedidos.Model.DBMovil.Temporal
{
    public class ZPedidoDb
    {
        [PrimaryKey]
        public string PedidoId { get; set; }
        public int Consecutivo { get; set; }
        public int? IdCliente { get; set; }
        public int IdVendedor { get; set; }
        public short IdEquipo { get; set; }
        public short RutaId { get; set; }
        public short MotivoId { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaPedido { get; set; }
        public double Total { get; set; }
        public short EmpresaId { get; set; }
        public short BodegaId { get; set; }
        public short CentroDeCostoId { get; set; }
        public int UsuarioId { get; set; }
        public string NoIdentificacionCliente { get; set; }

        public static ZPedidoDb NuevoPedidoZ(int currentId)
        {
            var nuevo = new ZPedidoDb
            {
                PedidoId = Formateador.FormatearIdPedido(App.LocalData.IdEquipo, currentId),
                Consecutivo = currentId,
                IdCliente = null,
                IdVendedor = App.LocalData.IdVendedor,
                IdEquipo = App.LocalData.IdEquipo,
                RutaId = GlobalVar.Ruta != null ? GlobalVar.Ruta.RutaId : (short)0,
                FechaPedido = DateTime.Now.Date,
                Observacion = "",
                MotivoId = 0,
                EmpresaId = App.LocalData.EmpresaId,
                CentroDeCostoId = App.LocalData.CentroDeCostoId,
                BodegaId = App.LocalData.BodegaId,
                UsuarioId = App.LocalData.IdVendedor,
                NoIdentificacionCliente = "",
                Total = 0
            };

            return nuevo;
        }
    }
}
