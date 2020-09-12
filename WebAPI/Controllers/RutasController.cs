using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using Newtonsoft.Json;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class RutasController : ApiController
    {
        #region Constructor

        public RutasController()
        {
            _db = new BDPlusEntities();
            _rutasService = new RutaWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly RutaWebService _rutasService;

        #endregion

        #region Peticiones

        #region Get (Consultas)

        //Obtener informacion de la ruta diaria
        [Route("WebApi/Vendedores/Consulta/RutaDiaria/{vendedorId}/{actualDay}")]
        [ResponseType(typeof(List<RutaMovil>))]
        public IHttpActionResult GetInfoRutaDiaria(int vendedorId, int actualDay)
        {
            var rutaDIaria = _rutasService.GetRutaDiaria(vendedorId, actualDay);
            return Ok(rutaDIaria);
        }

        //Obtener todas las rutas del vendedor
        [Route("WebApi/Vendedores/Consulta/RutasVendedor/{vendedorId}/{criterio}/{sucursalId}")]
        [ResponseType(typeof(List<RutaMovil>))]
        public IHttpActionResult GetRutasVendedor(int vendedorId, int criterio, short sucursalId)
        {
            var rutas = _rutasService.GetRutas(vendedorId, criterio, sucursalId);
            return Ok(rutas);
        }

        //Obtener todas las rutas del vendedor
        [Route("WebApi/Vendedores/Consulta/InfoRutaZona/{rutaId}")]
        [ResponseType(typeof(Tuple<string, string>))]
        public IHttpActionResult GetInfoRutaZona(short rutaId)
        {
            var ruta = _rutasService.GetInfoRutaZona(rutaId);
            return Ok(ruta);
        }

        #endregion

        #endregion
    }
}