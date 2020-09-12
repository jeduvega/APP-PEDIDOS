using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Tools;

namespace Pedidos.Model.AppModels
{
    public class PedidoMovil
    {
        public string PedidoId { get; set; }
        public int Consecutivo { get; set; }
        public int? IdCliente { get; set; }
        public short RutaId { get; set; }
        public int VendedorId { get; set; }
        public short MotivoId { get; set; }
        public bool Procesado { get; set; }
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

        public TipoDeOrden TipoOrden { get; set; }

        //Campos para mostrar en la lista
        public string TotalMostrar => $"$ {TotalPedido.ToString("#,###,##0")}";
        public string Subido => Procesado ? "Subido" : "Local";
    }
}
