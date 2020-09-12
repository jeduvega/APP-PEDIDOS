using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Metas
{
    public class ItemsMetaMovil
    {
        public int MetaId { get; set; }
        public int ItemId { get; set; }
        public string Descripcion { get; set; }
        public double Cantidad { get; set; }
        public double CantidadVendedor { get; set; }
        public double CantidadVendedorPedido { get; set; }
        public double Porcentaje { get; set; }
        public double PorcentajePedido { get; set; }
    }
}
