using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class PedidoServidorService : IConnectionPedido
    {
        public async Task<List<ProductosSinExistencia>> RegistrarPedido(PedidoMovil pedido)
        {
            var url = $"WebApi/Vendedores/Nuevo/Pedido/{true}";
            var respuesta = await HttpService.PostPedidoAsync(url, pedido);
            return respuesta;
        }

        public async Task<List<PedidoMovil>> CargarPedidos(int vendedorId, int criterio = 0, DateTime date = default)
        {
            var url = $"WebApi/Vendedores/Consulta/Pedidos/{vendedorId}/{criterio}";
            var listaPedidos = await HttpService.GetAsyncList<PedidoMovil>(url);
            return listaPedidos;
        }

        public async Task<List<PedidoMovil>> GetPedido(int vendedorId, int rutaId, int clienteId)
        {
            var url = $"WebApi/Vendedores/Consulta/PedidosCliente/{vendedorId}/{rutaId}/{clienteId}";
            var pedido = await HttpService.GetAsyncList<PedidoMovil>(url);
            return pedido;
        }

        public async Task<List<PedidoMovil>> GetHistoricoVendedor(int vendedorId, int criterio)
        {
            var url = $"WebApi/Vendedores/Consulta/HistoricoVendedor/{vendedorId}/{criterio}";
            var pedidos = await HttpService.GetAsyncList<PedidoMovil>(url);
            return pedidos;
        }

        //Obtienes el siguiente id para nuevos registros
        public async Task<int> GetNextId(short equipoId)
        {
            var url = $"WebApi/Vendedores/Consulta/Pedido/SiguienteConsecutivo/{equipoId}";
            var id = await HttpService.GetAsync<int>(url);
            return id;
        }
        
        //Obtienes el siguiente id para nuevos registros
        public async Task<List<PedidoMovil>> GetPedidoFiltrados(DateTime fechaInicial, DateTime fechaFin, int clienteId, short rutaId, int criterio)
        {
            var url = $"WebApi/Vendedores/Consulta/Pedidos/{App.LocalData.IdVendedor}/{fechaInicial.ToString("yyyy-MM-dd")}/{fechaFin.ToString("yyyy-MM-dd")}/{clienteId}/{rutaId}/{criterio}";
            var pedidosFiltrados = await HttpService.GetAsyncList<PedidoMovil>(url);
            return pedidosFiltrados;
        }

        public async Task<bool> VerificarSalidaServidor(string pedidoId)
        {
            var url = $"WebApi/Vendedores/Consulta/VerificarPedido/{pedidoId}";
            return await HttpService.GetAsyncBool(url);
        }
        

        public Task<List<PedidoMovil>> GetPedidosCliente(int clienteId)
        {
            throw new NotImplementedException();
        }
        
        public Task<PedidoMovil> CargarPedido(int vendedorId, int pedidoId)
        {
            throw new NotImplementedException();
        }
    }
}
