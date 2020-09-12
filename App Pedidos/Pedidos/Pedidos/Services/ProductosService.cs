using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.Services
{
    public class ProductosService
    {
        public IConnectionProductos Conexion { get; set; }

        public ProductosService(bool servidor)
        {
            Conexion = servidor
                ? (IConnectionProductos)new ProductoServidorService()
                : new ProductosLocalService();
        }

        public async Task<List<ProductoMovil>> CargarProductos(string busqueda, int criterio)
        {
            //return await Task.Run(() => Conexion.GetListaProductos(busqueda, criterio));
            return null;
        }

        public async Task<ProductoEspecial> EstudioProducto(int productoId, int? clienteId, short sucursalId, short equipoId)
        {
            return await Task.Run(() => Conexion.EstudioProducto(productoId, clienteId, sucursalId, equipoId));
        }

        public async Task<ProductoMovil> GetProducto(int productoId, int? clienteId)
        {
            return await Task.Run(() => Conexion.GetProducto(productoId, clienteId));
        }

        public async Task<string> GetCodigoAlterno(int productoId)
        {
            return await Task.Run(() => Conexion.GetCodigoAlterno(productoId));
        }

        public async Task<List<ProductoMovil>> GetResultBusqueda(string busqueda, int criterio, int? clienteId)
        {
            return await Task.Run(() => Conexion.GetResultBusqueda(busqueda, criterio, clienteId));
        }

        public async Task<List<SuggestedProducts>> GetSugeridos(int clienteId, short sucursalId)
        {
            return await Task.Run(() => Conexion.GetSugeridos(clienteId, sucursalId));
        }

        public async Task<List<ProductosSinExistencia>> GetProductosSinExistencia(List<ProductosSinExistencia> productos)
        {
            return await Task.Run(() => Conexion.GetProductosSinExistencia(productos));
        }
    }
}
