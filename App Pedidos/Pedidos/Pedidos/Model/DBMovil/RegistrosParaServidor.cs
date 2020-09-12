using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Enums;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class RegistrosParaServidor
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NoRegistro { get; set; }
        public DateTime FechaRegistro { get; set; }
        public TipoSubida TipoSubida { get; set; }
        public bool Procesado { get; set; }
    }
}
