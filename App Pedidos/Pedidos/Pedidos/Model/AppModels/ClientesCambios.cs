using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ClientesCambios
    {
        public int PersonaId { get; set; }
        public short EquipoId { get; set; }
        public bool Actualizar { get; set; }
        public System.DateTime Fecha { get; set; }
    }
}
