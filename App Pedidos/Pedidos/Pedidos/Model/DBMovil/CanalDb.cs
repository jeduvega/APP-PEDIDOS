using Pedidos.Model.AppModels;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class CanalDb
    {
        [PrimaryKey]
        public short CanalId { get; set; }
        public bool EntregaPuntos { get; set; }
        public string Descripcion { get; set; }
        public TipoCanal Tipo { get; set; }
        public double Valor { get; set; }
        public bool Redondeo { get; set; }
        public bool Habilitado { get; set; }
    }
}
