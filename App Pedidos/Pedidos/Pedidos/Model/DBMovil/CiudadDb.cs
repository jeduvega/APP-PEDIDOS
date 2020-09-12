

using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class CiudadDb
    {
        [PrimaryKey]
        public short CiudadId { get; set; }
        public string Descripcion { get; set; }
        public short DepartamentoId { get; set; }
    }
}
