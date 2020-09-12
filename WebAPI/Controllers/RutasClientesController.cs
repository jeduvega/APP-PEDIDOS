using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class RutasClientesController
    {
        #region Constructor

        public RutasClientesController()
        {
            var db = new BDPlusEntities();
            _syncService = new SyncWebService(db);
        }

        #endregion

        #region Variables

        private readonly SyncWebService _syncService;

        #endregion

        #region Peticiones

        #endregion
    }
}