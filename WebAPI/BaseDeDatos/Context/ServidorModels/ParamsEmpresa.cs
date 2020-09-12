using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ParamsEmpresa
    {
        public byte EmpresaId { get; set; }
        public short CentroDeCostoId { get; set; }
        public short BodegaId { get; set; }
        public int VendedorId { get; set; }
        public short SucursalId { get; set; }
        public short EquipoId { get; set; }
    }
}