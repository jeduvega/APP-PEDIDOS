using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class GeneralInfoController : ApiController
    {
        #region Constructor

        public GeneralInfoController()
        {
            _db = new BDPlusEntities();
            _gInfoService = new GeneralInfoWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly GeneralInfoWebService _gInfoService;

        #endregion

        #region Peticiones

        #region Post/Put
        #endregion

        #region Get

        //Obtener todos los clientes visitados
        [Route("WebApi/Vendedores/Equipo/DatosGlobales/{equipodId}/{vendedorId}")]
        [ResponseType(typeof(GlobalInfo))]
        public IHttpActionResult GetClientesVisitados(short equipoId, int vendedorId)
        {
            try
            {
                var infoEquipo = _gInfoService.GetGlobalInfo(equipoId, vendedorId);
                return Ok(infoEquipo);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        #endregion

        #endregion
    }
}