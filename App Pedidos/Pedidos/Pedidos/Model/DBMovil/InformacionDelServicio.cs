using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class InformacionDelServicio
    {
        [PrimaryKey]
        public int Id { get; set; }
        public int VendedorId { get; set; }
        public short EquipoId { get; set; }
    }
}
