using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class ClientesVisitadoController : ApiController
    {
        #region Constructor

        public ClientesVisitadoController()
        {
            _db = new BDPlusEntities();
            _clienteService = new ClientesVisitadosWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly ClientesVisitadosWebService _clienteService;

        #endregion

        #region Peticiones

        #region Post/Put

        [Route("WebApi/Vendedores/Nuevo/ClienteVisitado")]
        public IHttpActionResult PostVisitado([FromBody] ClientesVisitadosMovil clientesVisitados)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _clienteService.NuevoRegistro(clientesVisitados);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"Error proveniente del vendedor nro: {clientesVisitados.IdVendedor}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        [Route("WebApi/Vendedores/SubirDatos/ClienteNoVisitado")]
        public IHttpActionResult PostNoVisitado([FromBody] ClientesVisitadosMovil clientesNoVisitados)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _clienteService.NuevoRegistro(clientesNoVisitados);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"\nError proveniente del vendedor nro: {clientesNoVisitados.IdVendedor}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }

            return Ok();
        }

        #endregion

        #endregion
    }
}