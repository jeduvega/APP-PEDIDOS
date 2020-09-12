using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Enums
{
    public enum TipoConsulta : byte
    {
        TotalClientes = 1,
        ClientesVisitados = 2,
        ClientesPendientes = 3,
    }
}
