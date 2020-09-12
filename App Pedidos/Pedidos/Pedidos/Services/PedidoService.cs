using System.Collections.Generic;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;

namespace Pedidos.Services
{
    public class PedidoService
    {
        public IConnectionPedido Contexto { get; set; }

        public PedidoService(bool servidor)
        {
            Contexto = servidor
                ? (IConnectionPedido)new PedidoServidorService()
                : new PedidoLocalService(); ;
        }

        public async Task<List<ProductosSinExistencia>> RegistrarPedido(PedidoMovil pedido)
        {
            return await Contexto.RegistrarPedido(pedido);
        }

        public Task<List<PedidoMovil>> CargarPedidos(int vendedorId, int criterio)
        {
            return Contexto.CargarPedidos(vendedorId, criterio);
        }

        public Task<List<PedidoMovil>> GetPedidosCliente(int clienteId)
        {
            return Contexto.GetPedidosCliente(clienteId);
        }

        public Task<bool> VerificarSalidaServidor(string pedidoId)
        {
            return Contexto.VerificarSalidaServidor(pedidoId);
        }
        
    }
}
