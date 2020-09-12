using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class PedidoDetalleLocalService
    {
        

        public PedidoDetalleLocalService()
        {
            
        }

        public void RegistrarDetalle(List<PedidoDetalleMovil> detallePedido)
        {
            var pedidoDetalle = detallePedido.Select(x => new PedidoDetalleDb
            {
                PedidoDetalleId = x.PedidoDetalleId,
                PedidoId =x.PedidoId,
                IdProducto = x.IdProducto,
                Descripcion = x.Descripcion,
                Cantidad = x.Cantidad,
                Precio = x.Precio,
                Total = x.Total,
                EsCombo = x.EsCombo
            }).ToList();

            UnitOfWorkGlobal.PedidoDetalleRepository.InsertAll(pedidoDetalle);
        }

        public List<PedidoDetalleMovil> GetAllData()
        {
            var detalles = UnitOfWorkGlobal.PedidoDetalleRepository.Get();

            return detalles.Select( db => new PedidoDetalleMovil
            {
                PedidoDetalleId = db.PedidoDetalleId,
                PedidoId = db.PedidoId.ToString(),
                IdProducto = db.IdProducto,
                Descripcion = db.Descripcion,
                Cantidad = db.Cantidad,
                Precio = db.Precio,
                Total = db.Total,
                EsCombo = db.EsCombo
            }).ToList();
        }

        public async Task<List<PedidoDetalleDb>> GetPedidoDetalle(string idPedido)
        {
            return await Task.Run(() => PedidoDetalleDb(idPedido));
        }

        private List<PedidoDetalleDb> PedidoDetalleDb(string idPedido)
        {
            var detalle = UnitOfWorkGlobal.PedidoDetalleRepository.Get(x => x.PedidoId == idPedido);
            return detalle;
        }

        public void BorrarTodo()
        {
            UnitOfWorkGlobal.PedidoRepository.DeleteAll();
        }
    }
}
