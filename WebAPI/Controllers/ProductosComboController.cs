using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class ProductosComboController : ApiController
    {
        #region Constructor

        public ProductosComboController()
        {
            _db = new BDPlusEntities();
            _pComboService = new ProductosComboWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly ProductosComboWebService _pComboService;

        #endregion

        #region Peticiones

        #region Post/Put

        [Route("WebApi/Vendedores/Nuevo/PedidoCombo")]
        public IHttpActionResult Post([FromBody]List<PedidoComboDb> listaCombo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _pComboService.NuevoProductoCombo(listaCombo);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;
                Log.Add(messageError);
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Obtener informacion de la ruta diaria
        [Route("WebApi/Vendedores/Consulta/ProductosCombo/{productoId}/{sucursalId}")]
        [ResponseType(typeof(List<PedidoComboDb>))]
        public IHttpActionResult GetInfoRutaDiaria(int productoId, short sucursalId)
        {

            var productosCombo = _pComboService.GetProductosCombo(productoId, sucursalId);
            return Ok(productosCombo);
        }



        #endregion

        #endregion
    }
}