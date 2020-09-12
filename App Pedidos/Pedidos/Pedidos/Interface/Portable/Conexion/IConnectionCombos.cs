using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Combos;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionCombos
    {
        Task<AppCombos> GetAppCombos(int idVendedor);
    }
}
