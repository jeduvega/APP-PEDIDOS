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
    public class ParametrizarEquipoController : ApiController
    {
        #region Constructor

        public ParametrizarEquipoController()
        {
            _db = new BDPlusEntities();
            _pEquipoService = new ParametrizarEquipoWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly ParametrizarEquipoWebService _pEquipoService;

        #endregion

        #region Peticiones

        #region Get (Consultas)

        //Obtener los parametros del equipo
        [Route("WebApi/Vendedores/Consulta/ParametrosEquipo/{equipoId}")]
        [ResponseType(typeof(ParametrizarCajaMovil))]
        public IHttpActionResult GetParametrosEquipo(short equipoId)
        {
            var parametros = _pEquipoService.GetParametrosEquipo(equipoId);
            return Ok(parametros);
        }
        
        //Obtener los parametros del equipo
        [Route("WebApi/Vendedores/Consulta/VentaMinima/{equipoId}")]
        [ResponseType(typeof(double))]
        public IHttpActionResult GetValorVentaMinimaPedido(short equipoId)
        {
            var valorMinimoPedido = _pEquipoService.GetValorVentaMinimaPedido(equipoId);
            return Ok(valorMinimoPedido);
        }

        //Obtener los parametros del equipo
        [Route("WebApi/Vendedores/Consulta/VentaMinimaFactura/{equipoId}")]
        [ResponseType(typeof(double))]
        public IHttpActionResult GetValorVentaMinimaFactura(short equipoId)
        {
            var valorMinimoFactura = _pEquipoService.GetValorVentaMinimaFactura(equipoId);
            return Ok(valorMinimoFactura);
        }


        //Obtener la resolucion
        [Route("WebApi/Vendedores/Consulta/ResolucioDianEquipo/{equipoId}")]
        [ResponseType(typeof(ResolucionDianDb))]
        public IHttpActionResult GetResolucionEquipo(short equipoId)
        {
            var resolucion = _pEquipoService.GetResolucionEquipo(equipoId);
            return Ok(resolucion);
        }

        //Obtener el nro del equipo por imei
        [Route("WebApi/Vendedores/Consulta/NroEquipoImei/{imeiMovil}")]
        [ResponseType(typeof(short))]
        public IHttpActionResult GetEquipoXImei(string imeiMovil)
        {
            try
            {
                var nroEquipo = _pEquipoService.GetNroEquipoXImei(imeiMovil);
                return Ok(nroEquipo);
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