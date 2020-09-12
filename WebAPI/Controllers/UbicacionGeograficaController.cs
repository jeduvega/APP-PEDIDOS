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
    public class UbicacionGeograficaController : ApiController
    {
        private readonly BDPlusEntities _db;
        private readonly UbicacionWebService _ubicacionService;

        public UbicacionGeograficaController()
        {
            _db = new BDPlusEntities();
            _ubicacionService = new UbicacionWebService(_db);
        }

        #region Post/Put

        //Guardar nuevos registros de ubicacion
        [Route("WebApi/Vendedores/Nuevo/Ubicacion/UbicacionGeografica/{equipoId}")]
        public IHttpActionResult PostUbicacion([FromBody]List<UbicacionGeograficaDb> ubicaciones, short equipoId)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _ubicacionService.InsertarUbicacion(ubicaciones, equipoId);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;
                Log.Add(messageError);
                ServerLog.Add($"Error proveniente del equipo nro: {equipoId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Guardar nuevos registros de ubicacion
        [Route("WebApi/Vendedores/Nuevo/Ubicacion/UltimaUbicacion")]
        public IHttpActionResult PostUbicacion([FromBody]UltimaPosicionDb ultimaPosition)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                //_ubicacionService.InsertarUltimaUbicacion(ultimaPosition);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"El error proviene del equipo nro: {ultimaPosition.EquipoId} operado por el vendedor nro: {ultimaPosition.VendedorId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Guardar nuevos registros de estados GPS
        [Route("WebApi/Vendedores/Nuevo/Ubicacion/StatusGps/{vendedorId}")]
        public IHttpActionResult PostEstadosGps([FromBody]List<GpsVendedor> estadosGps, int vendedorId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _ubicacionService.InsertarStatusGps(estadosGps, vendedorId);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"Error proveniente del vendedor nro: {vendedorId}");
                ServerLog.Add(error);
                
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Guardar nuevo registro de estado GPS
        [Route("WebApi/Vendedores/Nuevo/Ubicacion/StatusGpsVendedor/{vendedorId}")]
        public IHttpActionResult PostEstadosGps([FromBody]GpsVendedor estadoGps, int vendedorId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _ubicacionService.InsertaStatusGps(estadoGps, vendedorId);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;


                ServerLog.Add($"Error proveniente del vendedor nro: {vendedorId} con el equipo nro: {estadoGps.EquipoId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Actualizar el estado gps en la tabla de localizacion actual
        [Route("WebApi/Vendedores/Ubicacion/ActualizarEstadoGps")]
        public IHttpActionResult PostActualizarEstadoGps([FromBody]GpsVendedor estadoGps)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _ubicacionService.ActualizarEstadoGps(estadoGps);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"Error proveniente del vendedor nro: {estadoGps.VendedorId} con el equipo nro: {estadoGps.EquipoId}"); ;
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Actualizar la fecha y el nro documento del ultimo pedido en la localizacion actual
        [Route("WebApi/Vendedores/Ubicacion/ActualizarUltimoPedido")]
        public IHttpActionResult PostActualizarUltimoPedido([FromBody]PedidoMovil pedido)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _ubicacionService.ActualizarUltimoPedido(pedido);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;


                ServerLog.Add($"Error proveniente del vendedor nro: {pedido.VendedorId} con el equipo nro: {pedido.IdEquipo}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        //Obtener las localizaciones de un vendedor especifico
        [Route("WebApi/Vendedores/Consulta/Localizacion/{vendedorId}")]
        [ResponseType(typeof(List<UbicacionGeograficaDb>))]
        public IHttpActionResult GetLocations(int vendedorId)
        {
            var locations = _ubicacionService.GetServerLocations(vendedorId);
            return Ok(locations);
        }

        #endregion
    }
}