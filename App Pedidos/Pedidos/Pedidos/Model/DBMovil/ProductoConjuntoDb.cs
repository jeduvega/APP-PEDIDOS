using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ProductoConjuntoDb
    {
        [PrimaryKey]
        public int ProductoId { get; set; }
        public byte TipoConjunto { get; set; }
    }
}
