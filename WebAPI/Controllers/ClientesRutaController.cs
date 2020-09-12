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
    public class ClientesRutaController : ApiController
    {
        #region Constructor

        public ClientesRutaController()
        {
            _db = new BDPlusEntities();
            _clientesRutasService = new RutaClientesWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly RutaClientesWebService _clientesRutasService;

        #endregion

        #region Peticiones

        #region Post/Put (Inserciones y actualizaciones) 

        [Route("WebApi/Vendedores/Nuevo/ClienteRuta")]
        public IHttpActionResult PostClienteRuta(ClientesRutasMovil clienteRuta)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _clientesRutasService.NuevoClienteRuta(clienteRuta);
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

        #endregion

        #region Get (Consultas)

        //Obtener el siguiente cliente disponible
        [Route("WebApi/Vendedores/Consulta/ClientesRutass/{rutaId}/{clienteId}")]
        [ResponseType(typeof(List<ClientesRutasMovil>))]
        public IHttpActionResult GetClientes(int rutaId, int clienteId)
        {
            var clientes = _clientesRutasService.GetClienteSiguiente(rutaId, clienteId);
            return Ok(clientes);
        }

        #endregion

        #endregion
    }
}