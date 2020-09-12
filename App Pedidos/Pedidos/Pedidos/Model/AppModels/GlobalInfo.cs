using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class GlobalInfo
    {
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
    }
}
