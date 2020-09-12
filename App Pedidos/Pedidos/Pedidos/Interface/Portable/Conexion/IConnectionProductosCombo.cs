using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionProductosCombo
    {
        void GuardarProductosCombo(List<PedidoComboDb> listaProductos);
    }
}
