using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class ExcluirCanalMovil
    {
        public short CanalId { get; set; }
        public byte CategoriaCanal { get; set; }
        public int CategoriaId { get; set; }
    }
}