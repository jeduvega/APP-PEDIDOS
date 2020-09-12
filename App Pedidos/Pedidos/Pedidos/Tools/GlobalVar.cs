using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Tools
{
    public static class GlobalVar
    {
        public static short SucursalId { get; set; }
        public static short EmpresaId { get; set; }
        public static short CentroDeCostoId { get; set; }
        public static short BodegaId { get; set; }
        public static RutaMovil Ruta { get; set; }
        public static List<ClientesRutasMovil> ClientesDiarios { get; set; } 
        public static short DiaActual { get; set; }
        public static bool PermisoConfig { get; set; }
        public static string AuthHeaderValue { get; set; }
        public static string Imei { get; set; }
    }
}
