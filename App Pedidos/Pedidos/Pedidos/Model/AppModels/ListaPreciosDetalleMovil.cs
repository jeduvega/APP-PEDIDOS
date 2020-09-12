namespace Pedidos.Model.AppModels
{
    public class ListaPreciosDetalleMovil
    {
        public short ListaId { get; set; }
        public int ProductoId { get; set; }
        public string Descripcion { get; set; }
        public double PrecioLista { get; set; }
    }
}
