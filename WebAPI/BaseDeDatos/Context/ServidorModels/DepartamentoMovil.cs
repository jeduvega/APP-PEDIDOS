using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class DepartamentoMovil
    {
        public short DepartamentoId { get; set; }
        public string Descripcion { get; set; }
        public short PaisId { get; set; }
    }
}