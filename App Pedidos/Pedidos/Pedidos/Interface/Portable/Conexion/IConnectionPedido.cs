using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionPedido
    {
        Task<List<ProductosSinExistencia>> RegistrarPedido(PedidoMovil pedido);
        Task<List<PedidoMovil>> CargarPedidos(int vendedorId,int criterio = 0, DateTime date = default);
        Task<PedidoMovil> CargarPedido(int vendedorId, int pedidoId);
        Task<List<PedidoMovil>> GetPedidosCliente(int clienteId);
        Task<bool> VerificarSalidaServidor(string pedidoId);
    }
}
