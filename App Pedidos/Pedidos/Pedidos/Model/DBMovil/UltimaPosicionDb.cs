using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class UltimaPosicionDb
    {
        [PrimaryKey]
        public int VendedorId { get; set; }
        public DateTime Fecha { get; set; }
        public short EquipoId { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public DateTime? FechaUltimoPedido { get; set; }
        public string NoDocumentoUltimoPedido { get; set; }
    }
}
