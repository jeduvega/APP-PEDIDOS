using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ProductoAlternoDb
    {
        [PrimaryKey]
        public string CodigoAlterno { get; set; }
        public int ProductoId { get; set; }
        public bool Principal { get; set; }
        public int? ProductoAlternoId { get; set; }
    }
}
