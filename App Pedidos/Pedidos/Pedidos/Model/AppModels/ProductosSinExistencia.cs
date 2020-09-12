using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ProductosSinExistencia
    {
        public int ProductoId { get; set; }
        public int ProductoComboId { get; set; }
        public string Descripcion { get; set; }
        public string DescripcionCombo { get; set; }
        public double Cantidad { get; set; }
        public double Existencia { get; set; }
        public bool EsCombo { get; set; }

        //Propiedades para la vista
        public string MostrarCantidad => $"{Cantidad}";
        public string MostrarExistencia => $"{Existencia}";
        public string ShowProductName => Descripcion.ToUpper();
        public string ShowProductComboName => DescripcionCombo != null ? DescripcionCombo.ToUpper() : string.Empty;
    }
}
