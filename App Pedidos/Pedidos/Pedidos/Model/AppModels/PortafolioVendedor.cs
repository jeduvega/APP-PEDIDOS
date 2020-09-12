using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels
{
    public class PortafolioVendedor
    {
        public int VendedorId { get; set; }
        public byte EmpresaId { get; set; }
        public byte TipoCategoriaId { get; set; }
        public int Valor { get; set; } //Id del valor de la categoria
    }
}
