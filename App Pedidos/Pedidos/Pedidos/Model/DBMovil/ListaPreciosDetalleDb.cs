using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ListaPreciosDetalleDb
    {
        public short ListaId { get; set; }
        public int ProductoId { get; set; }
        public string Descripcion { get; set; }
        public double PrecioLista { get; set; }
    }
}
