using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ProductoConjuntoPreciosMovil
    {
        public int ProductoId { get; set; }
        public short SucursalId { get; set; }
        public byte Id { get; set; }
        public int ProductoConjuntoId { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioVenta { get; set; }
        public double PrecioConjunto { get; set; }
    }
}
