using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ProductoAlternoMovil
    {
        public string CodigoAlterno { get; set; }
        public int ProductoId { get; set; }
        public int? ProductoAlternoId { get; set; }
    }
}