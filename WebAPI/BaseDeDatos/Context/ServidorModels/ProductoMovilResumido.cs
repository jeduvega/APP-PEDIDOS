using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ProductoMovilResumido
    {
        public int IdProducto { get; set; }
        public string DescripcionLarga { get; set; }
        public double Existencias { get; set; }
        public double PrecioPublico1 { get; set; }
        public string NombreProveedor { get; set; }

        //Propiedades para mostrar en la vista
        public string MostrarExistencias => $"Exist.: {Existencias:##0}";
        public string MostrarPrecio => $"${PrecioPublico1:#,###,##0}";
        public string ShowProductName => DescripcionLarga.ToUpper();
    }
}