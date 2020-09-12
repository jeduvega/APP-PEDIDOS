using Pedidos.Model.AppModels.Enums;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ExcluirCanalDb
    {
        public short CanalId { get; set; }
        public CategoriaCanal CategoriaCanal { get; set; }
        public int CategoriaId { get; set; }
    }
}
