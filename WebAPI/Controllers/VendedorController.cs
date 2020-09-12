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
    public class VendedorController : ApiController
    {
        #region Constructor

        public VendedorController()
        {
            _db = new BDPlusEntities();
            _vendedorService = new VendedorWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly VendedorWebService _vendedorService;

        #endregion

        #region Peticiones

        #region Consultas (Get)

        //Obtener los usuarios para la app
        [Route("WebApi/Vendedores/Consulta/Vendedor/{vendedorId}")]
        [ResponseType(typeof(List<VendedorDb>))]
        public IHttpActionResult GetVendedor(int vendedorId)
        {
            try
            {
                var vendedor = _vendedorService.GetInfoVendedor(vendedorId);
                return Ok(vendedor);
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