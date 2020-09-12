using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionRutasClientes
    {
        //void NuevoClienteRuta(ClientesRutasMovil nuevoRegistro); 
        Task<List<ClientesRutasMovil>> GetClientesRuta(int rutaId, int clienteId);
    }
}
