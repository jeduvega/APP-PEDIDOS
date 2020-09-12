using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.ServidorServices
{
    public class LastLocationServidorService
    {
        public async Task GuardarRegistroServidor(UltimaPosicionDb data)
        {
            var url = $"WebApi/Vendedores/Nuevo/Ubicacion/UltimaUbicacion";
            await HttpService.PostAsync(url, data);
        }

        public async Task ActualizarUltimoPedido(PedidoMovil pedido)
        {
            var url = "WebApi/Vendedores/Ubicacion/ActualizarUltimoPedido";
            await HttpService.PostAsync(url, pedido);
        }
    }
}
