using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil.Temporal;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionProductos
    {
        List<ProductoMovil> ListaProductos { get; set; }

        Task<List<ProductoMovil>> GetListaProductos(string busqueda, int criterio, short sucursalId);
        Task<List<ProductoMovil>> GetProductoCodigoAlterno(string codigoAlterno);

        Task<List<ProductoMovil>> GetResultBusqueda(string busqueda, int criterio, int? clienteId);

        Task<ProductoEspecial> EstudioProducto(int productoId , int? clienteId, short sucursalId, short equipoId);

        Task<ProductoMovil> GetProducto(int productoId, int? clienteId);

        Task<string> GetCodigoAlterno(int productoId);
        Task<List<SuggestedProducts>> GetSugeridos(int clienteId, short sucusalId);
        Task<List<ProductosSinExistencia>> GetProductosSinExistencia(List<ProductosSinExistencia> productos);
    }
}
