using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;

namespace Pedidos.Services
{
    public class MotivoService
    {
        public IConnectionMotivo Conexion { get; set; }

        public MotivoService(bool servidor)
        {
            Conexion = servidor
                ? (IConnectionMotivo)new MotivoServidorService()
                : new MotivoLocalService();
        }

        public async Task<List<MotivoMovil>> GetMotivos()
        {
            return await Task.Run(() => Conexion.GetMotivos());
        }
    }
}
