using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels.Metas;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class MetasDiariasController : ApiController
    {
        #region Constructor

        public MetasDiariasController()
        {
            _db = new BDPlusEntities();
            _metaDiariaService = new MetasDiariasWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly MetasDiariasWebService _metaDiariaService;

        #endregion

        #region Peticiones

        #region Post/Put
        #endregion

        #region Get (Consultas)

        //Obtener el cliente especificado por un id
        [Route("WebApi/Vendedores/Consulta/MetasDiariasVendedor/{vendedorId}/{criterio}")]
        [ResponseType(typeof(MetasDiariasMovil))]
        public IHttpActionResult GetMetasVendedor(int vendedorId, int criterio)
        {
            var metas = _metaDiariaService.GetMetasVendedor(vendedorId, criterio);
            return Ok(metas);
        }

        #endregion

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}