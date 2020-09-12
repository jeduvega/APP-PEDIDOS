using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ResolucionDianDb
    {
        public int ResolucionId { get; set; }
        public string NoResolucion { get; set; }
        public DateTime FechaResolucion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int NumeroIni { get; set; }
        public int NumeroFin { get; set; }
        public string Prefijo { get; set; }
        public string Resolucion { get; set; }
        public short EquipoId { get; set; }
    }
}