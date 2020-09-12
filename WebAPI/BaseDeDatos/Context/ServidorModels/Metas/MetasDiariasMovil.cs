using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.Metas
{
    public class MetasDiariasMovil
    {
        public List<MetaMovil> MetaDiaria { get; set; }
        public List<ItemsMetaMovil> ItemMeta { get; set; }
    }
}