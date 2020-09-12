using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class BarrioDb
    {
        [PrimaryKey]
        public short BarrioId { get; set; }
        public string Descripcion { get; set; }
        public short CiudadId { get; set; }
    }
}
