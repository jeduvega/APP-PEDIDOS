using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Tools;
using SQLite;

namespace Pedidos.ServidorServices
{
    public class ProductoServidorService : IConnectionProductos
    {
        public List<ProductoMovil> ListaProductos { get; set; }

        public async Task<List<ProductoMovil>> GetProductosVendedor(string busqueda, int criterio)
        {
            try
            {
                var url = $"WebApi/Vendedores/Consulta/Productos/{GlobalVar.SucursalId}/{App.LocalData.IdVendedor}/{criterio}/{busqueda}/{App.LocalData.BodegaId}";
                var listaProductos = await HttpService.GetAsyncList<ProductoMovil>(url);
                return listaProductos;
            }
            catch (Exception error)
            {
                throw new Exception(error.Message);
            }
        }

        public async Task<ProductoEspecial> EstudioProducto(int productoId, int? clienteId, short sucursalId, short equipoId)
        {
            var url = string.Empty;

            if (clienteId == null)
            {
                url = $"WebApi/Vendedores/Consulta/ProductoEspecial/{productoId}/{sucursalId}/{equipoId}";
            }
            else
            {
                url = $"WebApi/Vendedores/Consulta/Producto/{productoId}/{clienteId}/{sucursalId}/{equipoId}";
            }
            
            var infoProducto = await HttpService.GetAsync<ProductoEspecial>(url);
            return infoProducto;
        }

        public async Task<ProductoMovil> GetProducto(int productoId, int? clienteId)
        {
            var url = "";

            if (clienteId != null)
            {
                url = $"WebApi/Vendedores/Consulta/InfoProducto/{productoId}/{App.LocalData.SucursalId}/{App.LocalData.IdVendedor}/{App.LocalData.BodegaId}/{App.LocalData.IdEquipo}/{clienteId}";
            }
            else
            {
                url = $"WebApi/Vendedores/Consulta/InfoProductoSinCliente/{productoId}/{App.LocalData.SucursalId}/{App.LocalData.IdVendedor}/{App.LocalData.BodegaId}/{App.LocalData.IdEquipo}";
            }

            var infoProducto = await HttpService.GetAsync<ProductoMovil>(url);
            return infoProducto;
        }

        public async Task<List<ProductoMovil>> GetListaProductos(string busqueda, int criterio, short sucursalId)
        {
            var url = $"WebApi/Vendedores/Consulta/Productos/{GlobalVar.SucursalId}/{App.LocalData.IdVendedor}/{criterio}/{busqueda}";
            var infoProducto = await HttpService.GetAsyncList<ProductoMovil>(url);
            return infoProducto;
        }

        public async Task<string> GetCodigoAlterno(int productoId)
        {
            var url = $"WebApi/Vendedores/Consulta/ProductoCodigoAlterno/{productoId}";
            var codAlternoProducto = await HttpService.GetAsync<string>(url);
            return codAlternoProducto;
        }

        public Task<List<ProductoMovil>> GetProductoCodigoAlterno(string codigoAlterno)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ProductoMovil>> GetResultBusqueda(string busqueda, int criterio, int? clienteId = null)
        {
            var url = "";

            if (clienteId != null)
            {
                url = $"WebApi/Vendedores/Consulta/ProductosABuscar/{App.LocalData.SucursalId}/{App.LocalData.IdVendedor}/{criterio}/{busqueda}/{App.LocalData.BodegaId}/{App.LocalData.IdEquipo}/{clienteId}";
            }
            else
            {
                url = $"WebApi/Vendedores/Consulta/ProductosABuscarSinCliente/{App.LocalData.SucursalId}/{App.LocalData.IdVendedor}/{criterio}/{busqueda}/{App.LocalData.BodegaId}/{App.LocalData.IdEquipo}";
            }
            
            var listaProductos = await HttpService.GetAsyncList<ProductoMovil>(url);
            return listaProductos;
        }

        public async Task<List<SuggestedProducts>> GetSugeridos(int clienteId, short sucursalId)
        {
            var url = $"WebApi/Vendedores/Consulta/ProductosSugeridos/{sucursalId}/{clienteId}/{App.LocalData.BodegaId}";
            var sugeridos = await HttpService.GetAsyncList<SuggestedProducts>(url);
            return sugeridos;
        }

        public async Task<List<ProductosSinExistencia>> GetProductosSinExistencia(List<ProductosSinExistencia> productos)
        {
            var url = $"WebApi/Vendedores/Consulta/ProductosSinExistencia/{App.LocalData.BodegaId}";
            var SinExistencia = await HttpService.PostListAsyncc(url, productos);

            if (SinExistencia.Count == 0) return new List<ProductosSinExistencia>();

            return SinExistencia;
        }
    }
}
