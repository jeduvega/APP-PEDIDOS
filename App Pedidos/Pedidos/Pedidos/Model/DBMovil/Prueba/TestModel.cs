using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.DBMovil.Prueba
{
    public class TestModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Texto { get; set; }
        public DateTime Fecha { get; set; }
        public bool Booleano { get; set; }
    }
}
