using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class GpsVendedor
    {
        public int VendedorId { get; set; }
        public short EquipoId { get; set; }
        public bool GpsEncendido { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}