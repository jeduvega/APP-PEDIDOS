using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.ServidorServices;
using Pedidos.Tools;

namespace Pedidos.Services
{
    public class ClientesRutaService
    {
        public IConnectionRutasClientes Contexto { get; set; }

        public ClientesRutaService(bool servidor)
        {
            Contexto = App.LocalData.Servidor
                ? (IConnectionRutasClientes)new RutaClientesServidorService()
                : new RutaClientesLocalService(); ;
        }

        public Task<List<ClientesRutasMovil>> GetClientesRuta(int rutaId, int clienteId)
        {
            return Task.Run(() => Contexto.GetClientesRuta(rutaId, clienteId));
        }
    }
}
