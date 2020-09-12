using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ListaPreciosMovil
    {
        public short ListaId { get; set; }
        public string Descripcion { get; set; }
        public byte Estado { get; set; }
        public bool LimitarLista { get; set; }
        public bool ImprimirSinIva { get; set; }
    }
}