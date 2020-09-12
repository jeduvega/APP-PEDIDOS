using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.GenerarBd
{
    public class VariablesDelEquipo
    {
        public int IdVendedor { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
        public short EquipoId { get; set; }

        public static VariablesDelEquipo GetInstance()
        {
            return new VariablesDelEquipo
            {
                IdVendedor = App.LocalData.IdVendedor,
                SucursalId = App.LocalData.SucursalId,
                BodegaId = App.LocalData.BodegaId,
                CentroDeCostoId = App.LocalData.CentroDeCostoId,
                EmpresaId = App.LocalData.EmpresaId,
                EquipoId = App.LocalData.IdEquipo
            };
        }
    }
}
