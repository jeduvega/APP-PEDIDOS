using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class GlobalInfo
    {
        public short EquipoId { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
    }
}