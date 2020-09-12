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
    public class MotivoController : ApiController
    {
        #region Constructor

        public MotivoController()
        {
            _db = new BDPlusEntities();
            _motivoService = new MotivoWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly MotivoWebService _motivoService;

        #endregion

        #region Peticiones

        #region Post/Put
        #endregion

        #region Consultas (Get)

        //Obtener los motivos
        [Route("WebApi/Vendedores/Consulta/Motivos")]
        [ResponseType(typeof(List<MotivoMovil>))]
        public IHttpActionResult GetMotivos()
        {
            var motivos = _motivoService.GetMotivos();
            return Ok(motivos);
        }

        #endregion

        #endregion
    }
}