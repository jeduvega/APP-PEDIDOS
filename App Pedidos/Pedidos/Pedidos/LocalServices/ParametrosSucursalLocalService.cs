using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.LocalServices
{
    public class ParametrosSucursalLocalService
    {
        

        public ParametrosSucursalLocalService()
        {
            
        }

        public ParametrosSucursal GetParametrosSucursal(short sucursalId)
        {
            return UnitOfWorkGlobal.ParametrosSucursalRepository.GetFirst(x => x.SucursalId == sucursalId);
        }
    }
}
