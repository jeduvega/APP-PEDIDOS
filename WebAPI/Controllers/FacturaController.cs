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
    public class FacturaController : ApiController
    {
        private readonly BDPlusEntities _db;
        private readonly FacturaWebService _facturaService;
        private readonly ProductosWebService _productoService;

        public FacturaController()
        {
            _db = new BDPlusEntities();
            _facturaService = new FacturaWebService(_db);
            _productoService = new ProductosWebService(_db);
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

        [Route("WebApi/Vendedores/NuevaFactura/{validarExistencia}")]
        [ResponseType(typeof(List<ProductosSinExistencia>))]
        public IHttpActionResult PostFactura([FromBody]PedidoMovil factura, bool validarExistencia)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (validarExistencia)
                {
                    var desglosados = _productoService.DesglosarPedidoMovil(factura.PedidoDetalle);

                    var sinExistencias = _productoService.GetProductStock(desglosados, factura.ParamsEmpresa.BodegaId);

                    if (sinExistencias.Any())
                        return Ok(sinExistencias);
                }

                _facturaService.NuevaFactura(factura);

                return Ok(new List<ProductosSinExistencia>());
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"Error proveniente del equipo nro: {factura.ParamsEmpresa.EquipoId} operado por el vendedor nro: {factura.ParamsEmpresa.VendedorId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }
        }

        [Route("WebApi/Vendedores/ValidarResolucion")]
        [ResponseType(typeof(string))]
        public IHttpActionResult PostValidarResolucion([FromBody]PedidoMovil factura)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var validacion = _facturaService.VerificarResolucion(factura);

                return Ok(validacion);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add($"Error proveniente del equipo nro: {factura.ParamsEmpresa.EquipoId} operado por el vendedor nro: {factura.ParamsEmpresa.VendedorId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }
        }

        #endregion

        #region Get

        //Consulta todos los pedidos del vendedor (Por dia)
        [Route("WebApi/Vendedores/Consulta/Facturas/{vendedorId}/{date}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetPedidos(int vendedorId, DateTime date)
        {
            var clientes = _facturaService.GetFacturasActuales(vendedorId, date);
            return Ok(clientes);
        }

        //Consulta todos los clientes de la ruta especificada
        [Route("WebApi/Vendedores/Consulta/Pedidos/{vendedorId}/{fechaInicial}/{fechaFin}/{clienteId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetFacturasVendedor(int vendedorId, DateTime fechaInicial, DateTime fechaFin, int clienteId, int criterio)
        {
            var facturas = _facturaService.FiltrarFacturasVendedor(vendedorId, fechaInicial, fechaFin, clienteId, criterio);
            return Ok(facturas);
        }

        //Consultar todos los pedidos del vendedor
        [Route("WebApi/Vendedores/Consulta/HistoricoVendedorFactura/{vendedorId}/{equipoId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetHistoricoVendedor(int vendedorId, short equipoId, int criterio)
        {
            var pedidos = _facturaService.GetHistoricoVendedor(vendedorId, equipoId, criterio);
            return Ok(pedidos);
        }

        //Consultar todos los pedidos del vendedor
        [Route("WebApi/Vendedores/Consulta/Factura/SiguienteConsecutivo/{equipoId}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetConsecutivo(short equipoId)
        {
            var consecutivo = _facturaService.GetIdConsecutivo(equipoId);
            return Ok(consecutivo);
        }

        //Consulta todos los clientes de la ruta especificada
        [Route("WebApi/Vendedores/Consulta/HistoricoFacturas/{vendedorId}/{equipoId}/{fechaInicial}/{fechaFin}/{clienteId}/{rutaId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetFacturasVendedor(int vendedorId, short equipoId, DateTime fechaInicial, DateTime fechaFin, int clienteId, short rutaId, int criterio)
        {
            var clientes = _facturaService.FiltrarFacturasVendedor(vendedorId, equipoId, fechaInicial, fechaFin, clienteId, rutaId, criterio);
            return Ok(clientes);
        }
        #endregion
    }
}