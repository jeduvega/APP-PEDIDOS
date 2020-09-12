using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil.InformacionVendedorGps
{
    public class GpsVendedor
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int VendedorId { get; set; }
        public short EquipoId { get; set; }
        public bool GpsEncendido { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
