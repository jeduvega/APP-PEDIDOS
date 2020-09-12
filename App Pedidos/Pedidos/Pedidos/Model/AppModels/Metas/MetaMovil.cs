using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Metas
{
    public class MetaMovil
    {
        public int MetaId { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public short TipoCtegoria { get; set; }
        public short TipoMeta { get; set; }
        public string TipoMetaDescripcion { get; set; }
        public double Bono { get; set; }
        public double Items { get; set; }
        public double Completado { get; set; }
        public double CompletadoPedido { get; set; }
        public ICollection<ItemsMetaMovil> ItemsMeta { get; set; }
    }
}
