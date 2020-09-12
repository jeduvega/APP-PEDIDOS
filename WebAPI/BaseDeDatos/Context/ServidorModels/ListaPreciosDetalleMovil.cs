using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ListaPreciosDetalleMovil
    {
        public short ListaId { get; set; }
        public int ProductoId { get; set; }
        public string Descripcion { get; set; }
        public double PrecioLista { get; set; }
    }
}