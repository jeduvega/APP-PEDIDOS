using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Datos_cliente;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class ClienteController : ApiController
    {
        #region Constructor

        public ClienteController()
        {
            _db = new BDPlusEntities();
            _clienteService = new ClienteWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly ClienteWebService _clienteService;

        #endregion

        #region Peticiones

        #region Post/Put

        [Route("WebApi/Vendedores/Nuevo/Cliente/{vendedorId}/{rutaId}/{equipoId}")]
        public IHttpActionResult Post([FromBody]ClientesNuevosDb cliente, int vendedorId, short rutaId, short equipoId)
        {
            return BadRequest(ModelState);
            //try
            //{
            //    ServerLog.Add("verificando estado del modelo de servidor");
            //    if (!ModelState.IsValid)
            //    {
            //        return BadRequest(ModelState);
            //    }

            //    ServerLog.Add("ejecutando metodos para insertar nuevo cliente");
            //    _clienteService.NuevoCliente(cliente, vendedorId, rutaId, equipoId);
            //}
            //catch (Exception error)
            //{
            //    var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
            //                       error.InnerException?.InnerException?.Message ??
            //                       error.InnerException?.Message ?? error.Message;

            //    ServerLog.Add($"Error proveniente del equipo nro: {equipoId} operado por el vendedor nro: {vendedorId}");
            //    ServerLog.Add(error);
            //    throw new Exception(messageError, error);
            //}

            //return Ok();
        }

        [Route("WebApi/Vendedores/Nuevo/ClienteMovil/{vendedorId}/{rutaId}/{equipoId}")]
        public IHttpActionResult PostC([FromBody]ClienteMovil c, int vendedorId, short rutaId, short equipoId)
        {
            return BadRequest(ModelState);
            //try
            //{
            //    if (!ModelState.IsValid)
            //    {
            //        return BadRequest(ModelState);
            //    }

            //    _clienteService.NuevoCliente(c, vendedorId, rutaId, equipoId);
            //}
            //catch (Exception error)
            //{
            //    var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
            //                       error.InnerException?.InnerException?.Message ??
            //                       error.InnerException?.Message ?? error.Message;
            //    ServerLog.Add($"Error proveniente del equipo nro: {equipoId} operado por el vendedor nro: {vendedorId}");
            //    ServerLog.Add(error);
            //    throw new Exception(messageError, error);
            //}

            //return Ok();
        }

        #endregion

        #region Get (Consultas)

        //Obtener todos los clientes de la ruta
        [Route("WebApi/Vendedores/Consulta/ClientesRuta/{idVendedor}/{rutaId}/{sucursalId}/{appDate}")]
        [ResponseType(typeof(List<ClientesRutasMovil>))]
        public IHttpActionResult GetClientesRuta(int idVendedor, int rutaId, short sucursalId, long appDate)
        {
            var clientes = _clienteService.GetClientesRuta(idVendedor, rutaId, sucursalId, new DateTime(appDate, DateTimeKind.Local));
            return Ok(clientes);
        }

        //Obtener el cliente que sigue en la ruta, por OrdenId de RutasClientes
        [Route("WebApi/Vendedores/Consulta/ClienteRuta/{idVendedor}/{rutaId}/{sucursalId}/{appDate}")]
        [ResponseType(typeof(ClientesRutasMovil))]
        public IHttpActionResult GetClienteRuta(int idVendedor, int rutaId, short sucursalId, long appDate)
        {
            var clientes = _clienteService.GetSiguienteClienteRuta(idVendedor, rutaId, sucursalId, new DateTime(appDate, DateTimeKind.Local));
            return Ok(clientes);
        }

        //Obtener el primer cliente encontrado de extra rutas
        [Route("WebApi/Vendedores/Consulta/ClienteExtraRuta/{idVendedor}/{rutaId}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetClienteExtraRuta(int idVendedor, int rutaId)
        {
            var clientes = _clienteService.ClienteExtraRuta(idVendedor, rutaId);
            return Ok(clientes);
        }

        //Obtener todos los clientes visitados
        [Route("WebApi/Vendedores/Consulta/ClientesVisitados/{vendedorId}/{criterio}/{appDate}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetClientesVisitados(int vendedorId, int criterio, long appDate)
        {
            var clientes = _clienteService.GetClientesVisitadosDiario(vendedorId, criterio, new DateTime(appDate, DateTimeKind.Local));
            return Ok(clientes);
        }

        //Clientes Visitados
        [Route("WebApi/Vendedores/Consulta/ClientesVisitadosRuta/{rutaId}/{appDate}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetVisitados(short rutaId, long appDate)
        {
            var listaClientes = _clienteService.GetClientesVisitadosServidor(rutaId, new DateTime(appDate, DateTimeKind.Local));
            return Ok(listaClientes);
        }

        //Clientes Pendientes
        [Route("WebApi/Vendedores/Consulta/ClientesPendientes/{rutaId}/{sucursalId}/{vendedorId}/{appDate}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetPendientes(short rutaId, short sucursalId, int vendedorId, long appDate)
        {
            var listaClientes = _clienteService.GetClientesPendientesServidor(rutaId, sucursalId, vendedorId, new DateTime(appDate, DateTimeKind.Local));
            return Ok(listaClientes);
        }

        //Obtener todos los clientes de extra rutas
        [Route("WebApi/Vendedores/Consulta/ClientesExtraRutas/{vendedorId}/{rutaId}/{sucursalId}/{criterio}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetClientesExtraRuta(int vendedorId, int rutaId, short sucursalId, int criterio)
        {
            var clientes = _clienteService.GetClientesExtraRuta(vendedorId, rutaId, sucursalId, criterio);
            return Ok(clientes);
        }

        //Obtener todos los clientes por vendedor
        [Route("WebApi/Vendedores/Consulta/ClientesVendedor/{vendedorId}/{sucursalId}/{criterio}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetClientes(int vendedorId, short sucursalId, int criterio)
        {
            var clientes = _clienteService.GetClientes(vendedorId, sucursalId, criterio);
            return Ok(clientes);
        }

        //Obtener todos los clientes
        [Route("WebApi/Vendedores/Consulta/TodosLosClientesCriterio/{sucursalId}/{criterio}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetAllClientesCriterio(short sucursalId, int criterio)
        {
            try
            {
                var clientes = _clienteService.GetAllClientes(sucursalId, "", criterio);
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                ServerLog.Add($"Error consultando a los clientes por criterio");
                ServerLog.Add(ex);
                throw new Exception("Error consultando a los clientes por criterio", ex);
            }            
        }

        //Obtener todos los clientes
        [Route("WebApi/Vendedores/Consulta/TodosLosClientesBusqueda/{sucursalId}/{busqueda}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetAllClientesBusqueda(short sucursalId, string busqueda)
        {
            try
            {
                var clientes = _clienteService.GetAllClientes(sucursalId, busqueda, 0);
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                ServerLog.Add($"Error consultando a los clientes por búsqueda");
                ServerLog.Add(ex);
                throw new Exception("Error consultando a los clientes por búsqueda", ex);
            }            
        }

        //Obtener la informacion de un cliente
        [Route("WebApi/Vendedores/Consulta/ClienteData/{clienteId}/{sucursalId}")]
        [ResponseType(typeof(ClienteMovil))]
        public IHttpActionResult GetClientes(int? clienteId, short sucursalId)
        {
            var clientes = _clienteService.GetClienteData(clienteId, sucursalId);
            return Ok(clientes);
        }

        //Obtener info de un cliente especifico
        [Route("WebApi/Vendedores/Consulta/Cliente/{clienteId}/{appDate}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetInfoCliente(int clienteId, long appDate)
        {
            var clientes = _clienteService.GetClienteInfo(clienteId, new DateTime(appDate, DateTimeKind.Local));
            return Ok(clientes);
        }

        //Obtener id consecutivo
        [Route("WebApi/Vendedores/Consulta/Cliente/SiguienteConsecutivo")]
        [ResponseType(typeof(int))]
        public IHttpActionResult GetNextId()
        {
            var nextId = _clienteService.GetIdConsecutivo();
            return Ok(nextId);
        }

        //Obtener el conteo de clientes
        [Route("WebApi/Vendedores/Consulta/ConteoClientes/{vendedorId}/{rutaId}/{appDate}")]
        [ResponseType(typeof(List<RutaSeguimiento>))]
        public IHttpActionResult GetConteo(int vendedorId, int rutaId, long appDate)
        {
            var clientes = _clienteService.GetConteo(vendedorId, rutaId, new DateTime(appDate, DateTimeKind.Local));
            return Ok(clientes);
        }

        //Obtener informacion acerca del cliente
        [Route("WebApi/Vendedores/Consulta/ClienteData/{tDocumentoId}/{dptoId}/{ciudadId}/{barrioId}/{regimenId}/{tContribuyenteId}")]
        [ResponseType(typeof(ClienteData))]
        public IHttpActionResult GetClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId, short regimenId, short tContribuyenteId)
        {
            var clienteData = _clienteService.GetClienteData(tDocumentoId, dptoId, ciudadId, barrioId, regimenId, tContribuyenteId);
            return Ok(clienteData);
        }

        //Consultar si exise un cliente o no 
        [Route("WebApi/Vendedores/Consulta/ExisteCliente/{noIdentificacion}")]
        [ResponseType(typeof(bool))]
        public IHttpActionResult GetCheckCliente(string noIdentificacion)
        {
            var result = _clienteService.CheckCliente(noIdentificacion);
            return Ok(result);
        }

        //Consulta el saldo de cartera de un cliente si posee uno y si el cliente maneja cartera
        [Route("WebApi/Vendedores/Consulta/SaldoCartera/{empresaId}/{clienteId}")]
        [ResponseType(typeof(double))]
        public IHttpActionResult GetSaldoCartera(short empresaId, int clienteId)
        {
            var result = _clienteService.GetSaldoCartera(empresaId, clienteId);
            return Ok(result);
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