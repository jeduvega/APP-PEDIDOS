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
    public class UsuarioController : ApiController
    {
        #region Constructor

        public UsuarioController()
        {
            _db = new BDPlusEntities();
            _userService = new UserWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly UserWebService _userService;

        #endregion

        #region Peticiones

        #region Consultas (Get)

        //Obtener los usuarios para la app
        [Route("WebApi/Vendedores/Consulta/Usuarios")]
        [ResponseType(typeof(List<UsuarioMovil>))]
        public IHttpActionResult GetUsuarios()
        {
            try
            {
                var usuarios = _userService.GetUsuarios();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                ServerLog.Add(ex);
                return Ok(ex.Message);
            }
        }

        #endregion

        #endregion
    }
}