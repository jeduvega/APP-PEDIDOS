using Pedidos.Model.AppModels.Enums;

namespace Pedidos.Model.AppModels
{
    public class ListaPreciosMovil
    {
        public short ListaId { get; set; }
        public string Descripcion { get; set; }
        public bool LimitarLista { get; set; }
        public bool ImprimirSinIva { get; set; }
        public short SucursalId { get; set; }
    }
}
