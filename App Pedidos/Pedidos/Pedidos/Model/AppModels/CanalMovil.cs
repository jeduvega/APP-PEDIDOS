using Pedidos.Model.AppModels.Enums;

namespace Pedidos.Model.AppModels
{
    public class CanalMovil
    {
        public short CanalId { get; set; }
        public string Descripcion { get; set; }
        public TipoCanal Tipo { get; set; }
        public double Valor { get; set; }
        public bool Redondeo { get; set; }
        public bool EntregaPuntos { get; set; }
    }
}
