using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class RutaClientesServidorService : IConnectionRutasClientes
    {
        public ClientesRutasMovil ClientesRuta{ get; set; }

        public Task<List<ClientesRutasMovil>> GetClientesRuta(int rutaId, int clienteId)
        {
            try
            {
                var url = $"WebApi/Vendedores/Consulta/ClientesRuta/{rutaId}/{clienteId}";
                return HttpService.GetAsyncList<ClientesRutasMovil>(url);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async void NuevoClienteRuta(ClientesRutasMovil clienteRuta)
        {
            var url = "WebApi/Vendedores/Nuevo/ClienteRuta";
            await HttpService.PostAsync(url, clienteRuta);
        }
    }
}
