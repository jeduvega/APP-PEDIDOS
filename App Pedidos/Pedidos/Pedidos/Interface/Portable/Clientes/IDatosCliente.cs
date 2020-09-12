using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Portable.Clientes
{
    public interface IDatosCliente
    {
        ClienteMovil NuevoCliente { get; set; }
    }
}
