using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class WebServiceFactory
    {
        public WebServiceFactory()
        {
            _database = new BDPlusEntities();
        }

        #region Variables

        private readonly BDPlusEntities _database;

        #endregion

        #region propiedades privadas

        private ClienteWebService _clienteService;
        private PedidoWebService _pedidoService;

        #endregion

        #region propiedades publicas

        public ClienteWebService ClienteService => _clienteService ?? (_clienteService = new ClienteWebService(_database));
        public PedidoWebService PedidoService => _pedidoService ?? (_pedidoService = new PedidoWebService(_database));

        #endregion
    }
}