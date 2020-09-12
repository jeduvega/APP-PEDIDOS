using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Enums;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ZonaDb
    {
        [PrimaryKey]
        public short ZonaId { get; set; }
        public string Descripcion { get; set; }
    }
}
