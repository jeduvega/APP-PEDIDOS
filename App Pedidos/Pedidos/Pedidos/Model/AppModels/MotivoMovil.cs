using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class MotivoMovil
    {
        public short MotivoId { get; set; }
        public string Descripcion { get; set; }
        public short EquipoId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaDeSistema { get; set; }
        public byte Estado { get; set; }
        public byte TipoMotivo { get; set; }
        public bool Interno { get; set; }
    }
}
