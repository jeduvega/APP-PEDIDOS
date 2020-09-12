using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class ZPedidoLocalService
    {
        

        public ZPedidoLocalService()
        {
            
        }
        
        public void RegistrarPedidodZ(ZPedidoDb pedidoZ)
        {
            UnitOfWorkGlobal.ZPedidoRepository.Insert(pedidoZ);
        }

        public void ActualizarPedidoZ(ZPedidoDb pedidoZ)
        {
            UnitOfWorkGlobal.ZPedidoRepository.Update(pedidoZ);
        }

        public void ActualizarClientePedidoZ(int? idCliente, string noIdentificacion)
        {
            var zActual = UnitOfWorkGlobal.ZPedidoRepository.GetFirst(x => x.IdVendedor > 0);
            if (zActual == null) return;
            zActual.IdCliente = idCliente;
            zActual.NoIdentificacionCliente = noIdentificacion;
            UnitOfWorkGlobal.ZPedidoRepository.Update(zActual);
        }

        public void ActualizarObservacionPedidoZ(string observacion)
        {
            var zActual = UnitOfWorkGlobal.ZPedidoRepository.GetFirst(x => x.IdVendedor > 0);
            if (zActual == null) return;
            zActual.Observacion = observacion;
            UnitOfWorkGlobal.ZPedidoRepository.Update(zActual);
        }

        public void ActualizarFechaPedidoZ(DateTime fecha)
        {
            var zActual = UnitOfWorkGlobal.ZPedidoRepository.GetFirst(x => x.IdVendedor > 0);
            if (zActual == null) return;
            zActual.FechaPedido = fecha;
            UnitOfWorkGlobal.ZPedidoRepository.Update(zActual);
        }

        public void ActualizarMotivoPedidoZ(short idMotivo)
        {
            var zActual = UnitOfWorkGlobal.ZPedidoRepository.GetFirst(x => x.IdVendedor > 0);
            if (zActual == null) return;
            zActual.MotivoId = idMotivo;
            UnitOfWorkGlobal.ZPedidoRepository.Update(zActual);
        }

        public ZPedidoDb GetPedidoZ()
        {
            var pedidoZ = UnitOfWorkGlobal.ZPedidoRepository.GetFirst(x => x.IdVendedor > 0);
            return pedidoZ;
        }

        public void DeleteAllData()
        {
            UnitOfWorkGlobal.ZPedidoRepository.DeleteAll();
        }
    }
}
