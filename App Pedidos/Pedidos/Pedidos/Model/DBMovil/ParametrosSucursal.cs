using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class ParametrosSucursal
    {
        [PrimaryKey]
        public int SucursalId { get; set; }
        public short MultiploPrecio1 { get; set; }
        public short MultiploPrecio2 { get; set; }
        public short MultiploPrecio3 { get; set; }
        public short MultiploPrecio4 { get; set; }

    }
}
