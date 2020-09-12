using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class PedidoDetalleServidorService
    {
        public async Task<List<PedidoDetalleMovil>> CargarDetalle(int vendedorId, int pedidoId, int rutaId = 0, int criterio = 0)
        {
            var url = $"/WebApi/Vendedores/Consulta/PedidoDetalles/{vendedorId}/{pedidoId}/{rutaId}/{criterio}";
            var listaPedidos = await HttpService.GetAsyncList<PedidoDetalleMovil>(url);
            return listaPedidos;
        }

        public async void RegistrarDetalle(List<PedidoDetalleMovil> detalle)
        {
            //var lista = AppHelper.ConsecutivoDetalle(detalle);

            var url = "/WebApi/Vendedores/Nuevo/PedidoDetalle";
            await HttpService.PostAsync(url, detalle);
        }
    }
}
