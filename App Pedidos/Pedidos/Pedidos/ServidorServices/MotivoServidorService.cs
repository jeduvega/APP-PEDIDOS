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
    public class MotivoServidorService : IConnectionMotivo
    {
        public async Task<List<MotivoMovil>> GetMotivos()
        {
            var url = "WebApi/Vendedores/Consulta/Motivos";
            var motivos = await HttpService.GetAsyncList<MotivoMovil>(url);
            return motivos;
        }
    }
}
