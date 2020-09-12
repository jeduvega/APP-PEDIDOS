using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class RutaDb
    {
        [PrimaryKey]
        public short RutaId { get; set; }
        public string Descripcion { get; set; }
        public short SucursalId { get; set; }
        public short VendedorId { get; set; }
        public short ZonaId { get; set; }
        public string ZonaDescripcion { get; set; }
        public bool Lunes { get; set; }
        public bool Martes { get; set; }
        public bool Miercoles { get; set; }
        public bool Jueves { get; set; }
        public bool Viernes { get; set; }
        public bool Sabado { get; set; }
        public bool Domingo { get; set; }
    }
}
