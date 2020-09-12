using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ParametrizarCajaMovil
    {
        public short EquipoId { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
        public bool ExigeOrden { get; set; }
        public short TiempoActualizacionGps { get; set; }
        public double ValorMinimoPedido { get; set; }
        public double ValorMinimoFactura { get; set; }
        public bool VenderConCanal { get; set; }
        public bool VenderConLista { get; set; }
        public string MensajeFactura { get; set; }
        public string MensajePieFactura { get; set; }
        public string MensajeRemision { get; set; }
        public string MensajePieRemision { get; set; }
    }
}