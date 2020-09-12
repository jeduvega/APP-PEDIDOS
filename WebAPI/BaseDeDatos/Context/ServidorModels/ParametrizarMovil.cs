using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ParametrizarMovil
    {
        public int Id { get; set; }
        public int IdVendedor { get; set; }
        public short IdBodega { get; set; }
        public short IdEquipo { get; set; }
        public short IdEquipoDestino { get; set; }
        public string NombreUsuario { get; set; }
        public bool VenderNegativos { get; set; }
        public string HostApl { get; set; }
        public string HostLocal { get; set; }
        public string Password { get; set; }
        public bool RecordarPassword { get; set; }
        public bool Servidor { get; set; }
    }
}