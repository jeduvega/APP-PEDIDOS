using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class BarrioMovil
    {
        public short BarrioId { get; set; }
        public string Descripcion { get; set; }
        public short CiudadId { get; set; }
    }
}