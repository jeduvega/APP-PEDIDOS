using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class EmpresaDb
    {
        public short EmpresaId { get; set; }
        public short RegimenId { get; set; }
        public string RegimenDescripcion { get; set; }
        public string Descripcion { get; set; }
        public string Nit { get; set; }
        public string RevisorFiscal { get; set; }
        public string RepresentanteLegal { get; set; }
        public string Propietario { get; set; }
        public short DigitoChequeo { get; set; }
        public string NombreComercial { get; set; }
        public string Direccion { get; set; }
    }
}