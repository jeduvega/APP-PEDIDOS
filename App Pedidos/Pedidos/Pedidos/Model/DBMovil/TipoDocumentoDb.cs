using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class TipoDocumentoDb
    {
        public short TipoDocumentoId { get; set; }
        public string Descripcion { get; set; }
        public bool Estado { get; set; }
    }
}
