using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class EventoDb
    {
        [PrimaryKey]
        public int EventoId { get; set; }
        public string Descripcion { get; set; }
        public System.DateTime FechaIni { get; set; }
        public string HoraIni { get; set; }
        public System.DateTime HoraI { get; set; }
        public System.DateTime FechaFin { get; set; }
        public string HoraFin { get; set; }
        public System.DateTime HoraF { get; set; }
        public bool Lun { get; set; }
        public bool Mar { get; set; }
        public bool Mie { get; set; }
        public bool Jue { get; set; }
        public bool Vie { get; set; }
        public bool Sab { get; set; }
        public bool Dom { get; set; }
        public short SucursalId { get; set; }
    }
}
