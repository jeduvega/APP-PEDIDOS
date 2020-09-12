using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class ZClienteLocalService
    {
        

        public ZClienteLocalService()
        {
            
        }

        public void GuardarZ(ZClienteDb clienteZ)
        {
            //var clienteZ = EntityConverterMovil.ClienteMovilToClienteZ(cliente);
            UnitOfWorkGlobal.ZClienteRepository.Insert(clienteZ);
        }

        public void ActualizarZ(ZClienteDb cliente)
        {
            //var clienteZ = EntityConverterMovil.ClienteMovilToClienteZ(cliente);
            UnitOfWorkGlobal.ZClienteRepository.Update(cliente);
        }

        public ZClienteDb GetCliente()
        {
            var clientePendiente = UnitOfWorkGlobal.ZClienteRepository.Get();

            return !clientePendiente.Any() ? null : clientePendiente[0];

            //var cPendiente = EntityConverterMovil.ClienteZToClienteMovil(clientePendiente);
        }

        public void EliminarTodo()
        {
            UnitOfWorkGlobal.ZClienteRepository.DeleteAll();
        }
    }
}
