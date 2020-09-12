using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class PedidoMovil
    {
        public string PedidoId { get; set; }
        public int Consecutivo { get; set; }
        public int? IdCliente { get; set; }
        public short RutaId { get; set; }
        public int VendedorId { get; set; }
        public short? MotivoId { get; set; }
        public bool Procesada { get; set; }
        public string NombreCliente { get; set; }
        public string Observacion { get; set; }
        public double TotalPedido { get; set; }
        public short IdEquipo { get; set; }
        public short EmpresaId { get; set; }
        public short BodegaId { get; set; }
        public short CentroDeCostoId { get; set; }
        public double TotalUtilidad { get; set; }
        public int UsuarioId { get; set; }
        public double TotalIva { get; set; }
        public string NoIdentificacionCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public List<PedidoDetalleMovil> PedidoDetalle { get; set; }
        public ParamsEmpresa ParamsEmpresa { get; set; }
        public ClientesVisitadosMovil Visitado { get; set; }

        public ICollection<FacturaTipoPago> TiposDePago { get; set; }

        public TipoDeOrden TipoOrden { get; set; }

        //Propiedades facturacion
        public string Resolucion { get; set; }
        public short TotalPuntos { get; set; }
        public double TotalCredito { get; set; }
        public double TotalCancelado { get; set; }
    }
}