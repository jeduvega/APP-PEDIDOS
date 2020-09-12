using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ProductosSinExistencia
    {
        public int ProductoId { get; set; }
        public string Descripcion { get; set; }
        public int ProductoComboId { get; set; }
        public string DescripcionCombo { get; set; }
        public double Cantidad { get; set; }
        public double Existencia { get; set; }
        public bool EsCombo { get; set; }
        public bool Revisado { get; set; }
    }
}