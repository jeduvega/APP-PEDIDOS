using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.DBMovil;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    class ProductoComboServidorService : IConnectionProductosCombo
    {
        public async void GuardarProductosCombo(List<PedidoComboDb> listaProductos)
        {
            var url = $"/WebApi/Vendedores/Nuevo/PedidoCombo";
            await HttpService.PostAsync(url, listaProductos);
        }

        public async Task<List<PedidoComboDb>> ConsultarProductosCombo(int productoId)
        {
            var url = $"WebApi/Vendedores/Consulta/ProductosCombo/{productoId}/{App.LocalData.SucursalId}";
            var productosCombo = await HttpService.GetAsyncList<PedidoComboDb>(url);
            return productosCombo;
        }
    }
}
