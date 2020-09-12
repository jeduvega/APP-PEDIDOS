using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class VariablesDelEquipo
    {
        public int IdVendedor { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
        public short EquipoId { get; set; }
    }
}