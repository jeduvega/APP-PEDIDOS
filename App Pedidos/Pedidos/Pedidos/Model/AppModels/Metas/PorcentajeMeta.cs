using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Metas
{
    public class PorcentajeMeta
    {
        public int MetaId { get; set; }
        public short ItemId { get; set; }
        public double CantidadMeta { get; set; }
        public double CantidadVendedor { get; set; }
        public double PORCENTAJE { get; set; }
    }
}
