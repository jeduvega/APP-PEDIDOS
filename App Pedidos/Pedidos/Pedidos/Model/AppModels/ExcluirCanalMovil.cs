using Pedidos.Model.AppModels.Enums;

namespace Pedidos.Model.AppModels
{
    public class ExcluirCanalMovil
    {
        public short CanalId { get; set; }
        public CategoriaCanal CategoriaCanal { get; set; }
        public int CategoriaId { get; set; }
    }
}
