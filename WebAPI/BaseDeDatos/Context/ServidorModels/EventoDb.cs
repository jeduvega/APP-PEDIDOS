using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class EventoDb
    {
        public int EventoId { get; set; }
        public string Descripcion { get; set; }
        public System.DateTime FechaIni { get; set; }
        public System.TimeSpan HoraIni { get; set; }
        public System.DateTime FechaFin { get; set; }
        public System.TimeSpan HoraFin { get; set; }
        public bool Lun { get; set; }
        public bool Mar { get; set; }
        public bool Mie { get; set; }
        public bool Jue { get; set; }
        public bool Vie { get; set; }
        public bool Sab { get; set; }
        public bool Dom { get; set; }
        public short SucursalId { get; set; }
    }
}