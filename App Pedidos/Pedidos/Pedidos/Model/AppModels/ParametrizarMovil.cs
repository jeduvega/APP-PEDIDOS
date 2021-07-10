using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class ParametrizarMovil
    {
        public int Id { get; set; }
        public int IdVendedor { get; set; }
        public short IdEquipo { get; set; }
        public string NombreDeUsuario { get; set; }
        public string Host { get; set; }
        public string HostLocal { get; set; }
        public string Password { get; set; }
        public bool RecordarPassword { get; set; }
        public string Imei { get; set; }
        public bool Servidor { get; set; }
        public bool Informacion { get; set; }
        public bool ExigeOrden { get; set; }
        public double ValorMinimoPedido { get; set; }
        public double ValorMinimoFactura { get; set; }
        public bool VenderConLista { get; set; }
        public bool VenderConCanal { get; set; }

        //Datos empresariales
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }

        //Datos para GPS
        public short TiempoActualizacionGps { get; set; }

        //Controlar animaciones
        public bool AnimacionInformacionVendedor { get; set; }
        public bool AnimacionPedidos { get; set; }
        public bool AnimacionClientes { get; set; }
        public bool AnimacionRutas { get; set; }
        public bool AnimacionMetas { get; set; }
        public bool AnimacionHistorico { get; set; }
        public bool AnimacionConfiguracion { get; set; }

        //Control de inicio servicios
        public bool GpsServiceStarted { get; set; }

        public static ParametrizarMovil InstanciaInicial()
        {
            var nuevaConfig = new ParametrizarMovil
            {
                Id = 1,
                Servidor = true,
                Informacion = false,
                Host = "",
                HostLocal = "",
                IdVendedor = 0,
                IdEquipo = 0,
                NombreDeUsuario = "",
                Password = "",
                RecordarPassword = false,
                SucursalId = 0,
                CentroDeCostoId = 0,
                BodegaId = 0,
                EmpresaId = 0,
                AnimacionClientes = true,
                AnimacionConfiguracion = true,
                AnimacionHistorico = true,
                AnimacionInformacionVendedor = true,
                AnimacionMetas = true,
                AnimacionPedidos = true,
                AnimacionRutas = true,
                GpsServiceStarted = false,
                ExigeOrden = false,
                TiempoActualizacionGps = 0,
                ValorMinimoFactura = 0,
                ValorMinimoPedido = 0
            };

            return nuevaConfig;
        }
    }
}
