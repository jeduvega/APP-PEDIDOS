using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Tools
{
    public class ParamsEmpresa
    {
        public short EmpresaId { get; set; }
        public short CentroDeCostoId { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public int VendedorId { get; set; }
        public int EquipoId { get; set; }

        public static ParamsEmpresa GetParams()
        {
            return new ParamsEmpresa
            {
                VendedorId = App.LocalData.IdVendedor,
                BodegaId = App.LocalData.BodegaId,
                SucursalId = App.LocalData.SucursalId,
                EmpresaId = App.LocalData.EmpresaId,
                CentroDeCostoId = App.LocalData.CentroDeCostoId,
                EquipoId = App.LocalData.IdEquipo
            };
        }
    }
}
