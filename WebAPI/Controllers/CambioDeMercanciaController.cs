using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.EnSas;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class CambioDeMercanciaController : ApiController
    {
        #region Constructor

        public CambioDeMercanciaController()
        {
            _db = new BDPlusEntities();
            _cambioDeMercanciaService = new CambioDeMercanciaWebService(_db);
            _productoService = new ProductosWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly CambioDeMercanciaWebService _cambioDeMercanciaService;
        private readonly ProductosWebService _productoService;

        #endregion

        #region Peticiones

        #region Post/Put

        //registrar nuevo cambio
        [Route("WebApi/Vendedores/NuevoCambio/{validarExistencia}")]
        [ResponseType(typeof(List<ProductosSinExistencia>))]
        public IHttpActionResult PostNuevoCambioDeMercancia([FromBody]CambioDeMercanciaMovil cambioDeMercancia, bool validarExistencia)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (validarExistencia)
                {
                    var desglosados = _productoService.DesglosarPedidoMovil(cambioDeMercancia.EntradasSalidas.Where(x => x.TipoCambio == TipoCambio.Salida).ToList());

                    var sinExistencias = _productoService.GetProductStock(desglosados, cambioDeMercancia.DatosEmpresariales.BodegaId);

                    if (sinExistencias.Any())
                        return Ok(sinExistencias);
                }

                _cambioDeMercanciaService.NuevoCambio(cambioDeMercancia);

                return Ok(new List<ProductosSinExistencia>());
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;
                Log.Add(messageError);
                ServerLog.Add(error);
                ServerLog.Add($"El error proviene del equipo nro: {cambioDeMercancia.DatosEmpresariales.EquipoId} operado por el vendedor nro: {cambioDeMercancia.DatosEmpresariales.VendedorId}");
                throw new Exception(messageError, error);
            }
        }

        #endregion

        #region Get

        //Retorna el siguiente id de la ensa
        [Route("WebApi/Vendedores/Consulta/ConsecutivoCambio")]
        [ResponseType(typeof(int))]
        public IHttpActionResult GetConsecutivoCambio()
        {
            try
            {
                var consecutivo = _cambioDeMercanciaService.GetNextIdCambio();
                return Ok(consecutivo);
            }
            catch (Exception ex)
            {
                ServerLog.Add(ex);
                throw new Exception(ex.Message, ex);
            }            
        }

        //Obtiene los cambios de mercancia de un equipo
        [Route("WebApi/Vendedores/Consulta/CambiosDeMercanciaEquipo/{equipoId}/{fechaApp}")]
        [ResponseType(typeof(List<CambioDeMercanciaMovil>))]
        public IHttpActionResult GetCambiosDeMercanciaMovil(short equipoId, string fechaApp)
        {
            try
            {
                var cambios = _cambioDeMercanciaService.GetListaDeCambiosEquipo(equipoId, fechaApp.ToDateTime());
                return Ok(cambios);
            }
            catch (Exception ex)
            {
                ServerLog.Add(ex);
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion

        #endregion

    }
}