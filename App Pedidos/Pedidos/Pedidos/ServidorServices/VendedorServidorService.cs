using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class VendedorServidorService
    {
        public async Task<VendedorMovil> GetInfoVendedor(int personaId)
        {
            var url = $"WebApi/Vendedores/Consulta/InformacionVendedor/{personaId}";
            var infoVendedor = await HttpService.GetAsync<VendedorMovil>(url);
            return infoVendedor;
        }
    }
}
