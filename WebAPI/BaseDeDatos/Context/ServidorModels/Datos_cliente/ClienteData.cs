using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.Datos_cliente
{
    public class ClienteData
    {
        public string TipoDocumento { get; set; }
        public string Departamento { get; set; }
        public string Ciudad { get; set; }
        public string Barrio { get; set; }
        public string Regimen { get; set; }
        public string TipoContribuyente { get; set; }
    }
}