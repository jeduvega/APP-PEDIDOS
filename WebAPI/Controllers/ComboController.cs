using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels.Combos;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class ComboController : ApiController
    {
        #region Constructor

        public ComboController()
        {
            _db = new BDPlusEntities();
            _comboService = new ComboWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly ComboWebService _comboService;

        #endregion

        #region Peticiones

        //Get
        [Route("WebApi/Vendedores/Consulta/Combos/{idVendedor}")]
        [ResponseType(typeof(AppCombos))]
        public IHttpActionResult GetAppCombos(int idVendedor)
        {
            var combos = _comboService.GetAppCombos(idVendedor);
            return Ok(combos);
        }

        #endregion
    }
}