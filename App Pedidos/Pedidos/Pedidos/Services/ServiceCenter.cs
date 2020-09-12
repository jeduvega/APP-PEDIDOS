using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Interface.Portable.Conexion.Clientes;
using Pedidos.LocalServices;
using Pedidos.ServidorServices;
using Pedidos.Tools;

namespace Pedidos.Services
{
    public class ServiceCenter<TService> where TService : class
    {
        public ServiceCenter()
        {
            _servidor = App.LocalData.Servidor;

            GetContext();
        }

        #region Variables

        private bool _servidor;

        #endregion

        private static object GetServiceInstance(object context)
        {
            if (typeof(TService) == typeof(ClienteService))
            {
                //return new ClienteService(App.LocalData.Servidor);
            }

            if (typeof(TService) == typeof(ClientesRutaService))
            {
                return new ClientesRutaService(App.LocalData.Servidor);
            }

            if (typeof(TService) == typeof(PedidoService))
            {
                //return new PedidoService(App.LocalData.Servidor);
            }

            if (typeof(TService) == typeof(ProductosService))
            {
                //return new ProductosService(App.LocalData.Servidor);
            }

            if (typeof(TService) == typeof(RutasService))
            {
                //return new RutasService(App.LocalData.Servidor);
            }

            return null;
        }

        public object GetContext()
        {
            object instance;
            object contexto;

            if (typeof(TService) == typeof(ClienteService))
            {
                //contexto = App.LocalData.Servidor
                //? (IConnectionCliente)new ClienteServidorService()
                //: new ClienteLocalService();

                //instance = GetServiceInstance(contexto);
                //return instance;
            }

            if (typeof(TService) == typeof(ClientesRutaService))
            {
                contexto = App.LocalData.Servidor
                ? (IConnectionRutasClientes)new RutaClientesServidorService()
                : new RutaClientesLocalService();

                instance = GetServiceInstance(contexto);
                return instance;
            }

            if (typeof(TService) == typeof(PedidoService))
            {
                contexto = App.LocalData.Servidor
                ? (IConnectionPedido)new PedidoServidorService()
                : new PedidoLocalService();

                instance = GetServiceInstance(contexto);
                return instance;
            }

            if (typeof(TService) == typeof(ProductosService))
            {
                contexto = App.LocalData.Servidor
                ? (IConnectionProductos)new ProductoServidorService()
                : new ProductosLocalService();

                instance = GetServiceInstance(contexto);
                return instance;
            }

            if (typeof(TService) == typeof(RutasService))
            {
                contexto = App.LocalData.Servidor
                ? (IConnectionRutas)new RutasServidorService()
                : new RutasLocalService();

                instance = GetServiceInstance(contexto);
                return instance;
            }

            return null;
        }
    }
}
