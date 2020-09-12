using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class TipoContribuyenteDb
    {
        [PrimaryKey]
        public short TipoContribuyenteId { get; set; }
        public string Descripcion { get; set; }
        public byte RegimenId { get; set; }
        public bool Estado { get; set; }
    }
}
