using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ProductoConjuntoDetalleDb
    {
        public int ProductoId { get; set; }
        public byte Id { get; set; }
        public int ProductoConjuntoId { get; set; }
        public double Cantidad { get; set; }
    }
}