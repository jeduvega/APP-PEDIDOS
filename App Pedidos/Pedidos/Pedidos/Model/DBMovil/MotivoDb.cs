using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil
{
    public class MotivoDb
    {
        public short MotivoId { get; set; }
        public string Descripcion { get; set; }
        public byte Estado { get; set; }
    }
}
