using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class VendedorDb
    {
        public int PersonaId { get; set; }
        public string NoIdentificacion { get; set; }
        public string NombreCompleto { get; set; }
    }
}