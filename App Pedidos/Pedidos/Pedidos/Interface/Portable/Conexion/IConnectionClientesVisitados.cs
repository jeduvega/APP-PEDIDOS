using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionClientesVisitados
    {
        Task<int> NuevoRegistro(ClientesVisitadosMovil nuevoRegistro);

        Task<List<ClientesVisitadosMovil>> GetClientesVisitados(int criterio);
    }
}
