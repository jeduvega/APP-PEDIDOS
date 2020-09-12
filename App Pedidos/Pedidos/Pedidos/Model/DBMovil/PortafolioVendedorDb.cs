using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class PortafolioVendedorDb
    {
        public int VendedorId { get; set; }
        public short EmpresaId { get; set; }
        public short Tipo { get; set; }
        public int Valor { get; set; }
    }
}
