using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.Context.ServidorModels
{
    public class PortafolioVendedor
    {
        public int VendedorId { get; set; }
        public byte EmpresaId { get; set; }
        public Categorias TipoCategoriaId { get; set; }
        public int Valor { get; set; } //Id del valor de la categoria
    }
}