using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels.Combos;
using Pedidos.ServidorServices;

namespace Pedidos.Services
{
    public class ComboService
    {
        public IConnectionCombos Conexion { get; set; }

        public ComboService(bool servidor)
        {
            Conexion = servidor
                ? (IConnectionCombos)new ComboServidorService()
                : new ComboLocalService();
        }

        public async Task<AppCombos> GetAppCombos(int idVendedor)
        {
            return await Task.Run(() => Conexion.GetAppCombos(idVendedor));
        }
    }
}
