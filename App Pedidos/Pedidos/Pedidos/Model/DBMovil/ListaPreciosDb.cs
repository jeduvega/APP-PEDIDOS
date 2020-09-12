using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ListaPreciosDb
    {
        [PrimaryKey]
        public short ListaId { get; set; }
        public string Descripcion { get; set; }
        public int SucursalId { get; set; }
        public byte Estado { get; set; }
        public bool LimitarLista { get; set; }
        public bool ImprimirSinIva { get; set; }
    }
}
