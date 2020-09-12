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
    public class EmpresaController : ApiController
    {
        private readonly BDPlusEntities _db;
        private readonly EmpresaWebService _empresaService;

        public EmpresaController()
        {
            _db = new BDPlusEntities();
            _empresaService = new EmpresaWebService(_db);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Post/Put        
        #endregion

        #region Get

        //Consulta todos los pedidos del vendedor (Por dia)
        [Route("WebApi/Vendedores/Consulta/InformacionEmpresa/{empresaId}/{sucursalId}")]
        [ResponseType(typeof(EmpresaDb))]
        public IHttpActionResult GetInformacionEmpresa(short empresaId, short sucursalId)
        {
            var empresa = _empresaService.GetInformacionEmpresa(empresaId, sucursalId);
            return Ok(empresa);
        }

        #endregion

    }
}