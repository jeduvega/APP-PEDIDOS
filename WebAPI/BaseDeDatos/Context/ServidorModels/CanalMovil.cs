using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class CanalMovil
    {
        public short CanalId { get; set; }
        public string Descripcion { get; set; }
        public byte Tipo { get; set; }
        public double Valor { get; set; }
        public bool Redondeo { get; set; }
        public bool EntregaPuntos { get; set; }
    }
}