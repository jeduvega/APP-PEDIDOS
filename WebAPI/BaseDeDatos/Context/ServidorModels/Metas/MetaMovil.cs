using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.Metas
{
    public class MetaMovil
    {
        public int MetaId { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public short TipoCtegoria { get; set; }
        public short TipoMeta { get; set; }
        public double Bono { get; set; }
        public double Items { get; set; }
        public double Completado { get; set; }
        public double CompletadoPedido { get; set; }
        public ICollection<ItemsMetaMovil> ItemsMeta { get; set; }
    }
}