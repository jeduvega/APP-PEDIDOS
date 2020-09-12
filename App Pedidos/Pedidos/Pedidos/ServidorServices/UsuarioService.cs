using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class UsuarioService
    {
        public async Task<List<UsuarioMovil>> GetUsuarios()
        {
            var url = "WebApi/Vendedores/Consulta/Usuarios";
            var usuarios = await HttpService.GetAsyncList<UsuarioMovil>(url);
            return usuarios;
        }
    }
}
