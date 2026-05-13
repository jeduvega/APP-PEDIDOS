using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class CargueMercanciasController : ApiController
    {
        private readonly BDPlusEntities _db;
        private readonly CargueMercanciaWebService _cargueMercanciaService;
        public CargueMercanciasController()
        {
            _db = new BDPlusEntities();
            _cargueMercanciaService = new CargueMercanciaWebService(_db);
        }

        //Obtener el siguiente cliente disponible
        [Route("WebApi/CargueMercancias/Consulta/ClientesCargue/{conductorId}/{noDocumento}")]
        [ResponseType(typeof(List<ClientesCargueMercancias>))]
        public IHttpActionResult GetClientes(int conductorId, string noDocumento)
        {
            var clientes = _cargueMercanciaService.GetClientesCargueMercanciaByConductor(conductorId, noDocumento);
            return Ok(clientes);
        }

        //Obtener el siguiente cliente disponible
        [Route("WebApi/CargueMercancias/Consulta/Cargue/{conductorId}/{appDate}")]
        [ResponseType(typeof(List<CargueMercancias>))]
        public IHttpActionResult GetCargues(int conductorId, long? appDate)
        {
            var clientes = _cargueMercanciaService.GetCargueMercanciaByConductorAsync(conductorId, new DateTime(appDate ?? DateTime.Now.Ticks, DateTimeKind.Local));
            return Ok(clientes);
        }
    }
}