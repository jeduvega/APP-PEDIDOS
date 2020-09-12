using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.DescargaCambios
{
    public class TablasCambios
    {
        public TipoTabla TipoTablaId { get; set; }
        public DateTime Fecha { get; set; }
    }
}