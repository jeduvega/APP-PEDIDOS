using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Metas;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class MetasDiariasServidorService
    {
        public async Task<MetasDiariasMovil> GetMetasDiarias(int vendedorId, int criterio)
        {
            var url = $"WebApi/Vendedores/Consulta/MetasDiariasVendedor/{vendedorId}/{criterio}";
            var metas = await HttpService.GetAsync<MetasDiariasMovil>(url);
            return metas;
        }
    }
}
