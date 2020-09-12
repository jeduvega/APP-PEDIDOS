using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class ProductosComboLocalService : IConnectionProductosCombo
    {
        

        public ProductosComboLocalService()
        {
            
        }

        public void GuardarProductosCombo(List<PedidoComboDb> listaProductos)
        {
            UnitOfWorkGlobal.PedidoComboRepository.InsertAll(listaProductos);
        }
        public void BorrarTodo()
        {
            UnitOfWorkGlobal.PedidoComboRepository.DeleteAll();
        }
    }
}
