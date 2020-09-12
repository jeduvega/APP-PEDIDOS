using System.Collections.Generic;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Portable.Conexion.Pedidos
{
    public interface IPedidos
    {
        Task RefreshPedidos();
    }
}
