using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;

namespace Pedidos.Services
{
    public class ClientesVisitadosService
    {
        public IConnectionClientesVisitados Contexto { get; set; }

        public ClientesVisitadosService(bool servidor)
        {
            Contexto = App.LocalData.Servidor
                ? (IConnectionClientesVisitados)new ClientesVisitadosServidorService()
                : new ClientesVisitadosLocalService();
        }

        public void NuevoRegistro(ClientesVisitadosMovil cvm)
        {
            Contexto.NuevoRegistro(cvm);
        }

        public async Task<List<ClientesVisitadosMovil>> GetClientesVisitados(int criterio)
        {
            return await Task.Run(() => Contexto.GetClientesVisitados(criterio));
        }
    }
}
