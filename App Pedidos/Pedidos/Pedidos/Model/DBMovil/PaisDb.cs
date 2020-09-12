using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class PaisDb
    {
        [PrimaryKey]
        public short PaisId { get; set; }
        public string Descripcion { get; set; }
    }
}
