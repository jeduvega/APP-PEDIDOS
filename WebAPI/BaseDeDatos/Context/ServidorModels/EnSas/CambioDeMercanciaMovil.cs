using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.EnSas
{
    public class CambioDeMercanciaMovil
    {
        public string CambioId { get; set; }
        public int Consecutivo { get; set; }
        public int? ClienteId { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaCambio { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaDeSitema { get; set; }
        public ParamsEmpresa DatosEmpresariales { get; set; }
        public bool Procesada { get; set; }
        public ICollection<CambioDeMercanciaDetalleMovil> EntradasSalidas { get; set; }
    }
}