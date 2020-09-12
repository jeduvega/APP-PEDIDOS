using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ProductoAlternoMovil
    {
        public string CodigoAlterno { get; set; }
        public int ProductoId { get; set; }
        public int? ProductoAlternoId { get; set; }
    }
}
