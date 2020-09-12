using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Tools;

namespace Pedidos.ServidorServices
{
    public class LoginServidorService
    {
        public async Task<ParametrizarMovil> IniciarSesion(string password)
        {
            var url = $"/WebApi/Vendedores/Consulta/InicioSesion/{password}";
            var sesion = await HttpService.GetAsync<ParametrizarMovil>(url);
            return sesion;
        }
    }
}
