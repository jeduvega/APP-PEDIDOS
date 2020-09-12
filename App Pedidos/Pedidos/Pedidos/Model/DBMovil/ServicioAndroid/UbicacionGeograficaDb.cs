using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil.ServicioAndroid
{
    public class UbicacionGeograficaDb
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int VendedorId { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public DateTime FechaRegistro { get; set; }
        public short EquipoId { get; set; }
    }
}
