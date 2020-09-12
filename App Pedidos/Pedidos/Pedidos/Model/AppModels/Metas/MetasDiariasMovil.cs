using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Metas
{
    public class MetasDiariasMovil
    {
        public List<MetaMovil> MetaDiaria { get; set; }
        public List<ItemsMetaMovil> ItemMeta { get; set; }
    }
}
