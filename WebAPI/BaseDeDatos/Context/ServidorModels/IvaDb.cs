using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class IvaDb
    {
        public byte IvaId { get; set; }
        public string Descripcion { get; set; }
        public string Prefijo { get; set; }
        public byte Valor { get; set; }
        public byte TipoIva { get; set; }
        public byte Estado { get; set; }
    }
}