using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ParametrizarCajaDb
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public short EquipoId { get; set; }
        public short BodegaId { get; set; }
        public short SucursalId { get; set; }
        public short CentroDeCostoId { get; set; }
        public byte EmpresaId { get; set; }
        public bool ExigeOrden { get; set; }
        public short TiempoActualizacionGps { get; set; }
    }
}
