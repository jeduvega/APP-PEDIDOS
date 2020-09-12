using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class ProductosBodegaDb
    {
        public int ProductoId { get; set; }
        public short BodegaId { get; set; }
        public double Existencia { get; set; }
    }
}
