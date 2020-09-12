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
    public class ClientesVisitadosServidorService : IConnectionClientesVisitados
    {
        public async Task<List<ClientesVisitadosMovil>> GetClientesVisitados(int criterio)
        {
            var url = $"WebApi/Vendedores/Consulta/ClientesVisitados/{App.LocalData.IdVendedor}/{criterio}";
            var listaClientes = await HttpService.GetAsyncList<ClientesVisitadosMovil>(url);
            return listaClientes;
        }

        public async Task<int> NuevoRegistro(ClientesVisitadosMovil nuevoRegistro)
        {
            var url = $"WebApi/Vendedores/Nuevo/ClienteVisitado";
            await HttpService.PostAsync(url, nuevoRegistro);
            return 1;
        }
    }
}
