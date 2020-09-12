using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class UsuarioApp
    {
        public int VendedorId { get; set; }
        public string NombreUsuario { get; set; }
        public short AutenticacionMovil { get; set; }
    }
}
