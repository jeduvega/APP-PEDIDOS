using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class UbicacionGeograficaDb
    {
        public int Id { get; set; }
        public int VendedorId { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public DateTime FechaRegistro { get; set; }
        public short EquipoId { get; set; }
    }
}