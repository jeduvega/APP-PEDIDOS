using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class RutaClientesLocalService : IConnectionRutasClientes
    {
        public Task<List<ClientesRutasMovil>> GetClientesRuta(int rutaId, int clienteId)
        {
            throw new NotImplementedException();
        }
    }
}
