using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ParametrizarCajaMovil
    {
        public int Id { get; set; }
        public short EquipoId { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
        public bool ExigeOrden { get; set; }
        public short TiempoActualizacionGps { get; set; }
        public double ValorMinimoPedido { get; set; }
        public double ValorMinimoFactura { get; set; }
    }
}
