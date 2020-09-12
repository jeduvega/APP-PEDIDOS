using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class DepartamentoDb
    {
        [PrimaryKey]
        public short DepartamentoId { get; set; }
        public string Descripcion { get; set; }
        public short PaisId { get; set; }
    }
}
