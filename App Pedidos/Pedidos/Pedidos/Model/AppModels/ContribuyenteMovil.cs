using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ContribuyenteMovil
    {
        public short TipoContribuyenteId { get; set; }
        public byte RegimenId { get; set; }
        public string Descripcion { get; set; }
    }
}
