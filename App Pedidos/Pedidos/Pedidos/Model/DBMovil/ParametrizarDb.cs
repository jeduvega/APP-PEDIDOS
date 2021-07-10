using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ParametrizarDb
    {
        [PrimaryKey]
        public int Id { get; set; }
        public int IdVendedor { get; set; }
        public short IdEquipo { get; set; }
        public string NombreUsuario { get; set; }
        public string HostApl { get; set; }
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

        //Datos para el gps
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
    }
}
