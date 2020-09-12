using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.Metas
{
    public class InfoMeta
    {
        public int MetaId { get; set; }
        public int VENDEDORID { get; set; }
        public int TIPOMETA { get; set; }
        public int TIPOUNIDAD { get; set; }
        public int TIPOCATEGORIA { get; set; }
        public short ItemId { get; set; }
        public string Descripcion { get; set; }
        public double CantidadMeta { get; set; }
        public double CantidadVendedor { get; set; }
        public double PORCENTAJE { get; set; }
        public double PCalculado => (CantidadVendedor * 100) / CantidadMeta;
    }
}