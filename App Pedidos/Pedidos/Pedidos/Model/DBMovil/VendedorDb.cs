using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class VendedorDb
    {
        [PrimaryKey]
        public int PersonaId { get; set; }
        public string NoIdentificacion { get; set; }
        public string NombreCompleto { get; set; }
    }
}
