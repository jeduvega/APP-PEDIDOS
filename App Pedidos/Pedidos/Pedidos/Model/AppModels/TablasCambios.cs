using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Enums;

namespace Pedidos.Model.AppModels
{
    public class TablasCambios
    {
        public TipoTabla TipoTablaId { get; set; }
        public bool Actualizar { get; set; }
        public DateTime Fecha { get; set; }
    }
}
