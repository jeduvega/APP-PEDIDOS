using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class UsuarioMovil
    {
        public int UsuarioId { get; set; }
        public string Contrasena { get; set; }
        public string NombreUsuario { get; set; }
        public string ContrasenaNew { get; set; }

    }
}