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
    public class InventarioController : ApiController
    {
        private readonly BDPlusEntities _db;
        private readonly InventarioWebService inventarioService;

        public InventarioController()
        {
            _db = new BDPlusEntities();
            inventarioService = new InventarioWebService(_db);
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

        [Route("WebApi/Inventario/NuevoInventario")]
        public IHttpActionResult PostFactura([FromBody]InventarioDb inventario)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                inventarioService.NuevoInventario(inventario);

                return Ok();
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"Error proveniente del equipo nro: {inventario.ParametrosEmpresa.EquipoId} operado por el vendedor nro: {inventario.ParametrosEmpresa.VendedorId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }
        }

        #endregion

        #region Get
        #endregion
    }
}