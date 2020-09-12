using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class PedidoDetalleWebService
    {
        #region Constructor

        public PedidoDetalleWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos
        #endregion
    }
}