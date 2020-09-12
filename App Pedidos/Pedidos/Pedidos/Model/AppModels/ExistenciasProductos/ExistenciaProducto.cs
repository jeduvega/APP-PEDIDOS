using Pedidos.Model.DBMovil.Temporal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.ExistenciasProductos
{
    public class ExistenciaProducto
    {
        public int ProductoId { get; set; }
        public double Cantidad { get; set; }
        public bool EsCombo { get; set; }
    }
}
