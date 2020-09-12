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
    public class RemisionController : ApiController
    {
        private readonly BDPlusEntities _db;
        private RemisionWebService _remisionService;
        private ProductosWebService _productoService;

        public RemisionController()
        {
            _db = new BDPlusEntities();
            _remisionService = new RemisionWebService(_db);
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

        [Route("WebApi/Vendedores/NuevaRemision/{validarExistencia}")]
        [ResponseType(typeof(List<ProductosSinExistencia>))]
        public IHttpActionResult PostPedido([FromBody]PedidoMovil pedido, bool validarExistencia)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                using (var context = new BDPlusEntities())
                {
                    var remisionService = new RemisionWebService(context);
                    var productoService = new ProductosWebService(context);

                    if (validarExistencia)
                    {
                        var desglosados = productoService.DesglosarPedidoMovil(pedido.PedidoDetalle);
                        var sinExistencias = productoService.GetProductStock(desglosados, pedido.ParamsEmpresa.BodegaId);

                        if (sinExistencias.Any()) return Ok(sinExistencias);
                    }

                    remisionService.NuevaRemision(pedido);

                    return Ok(new List<ProductosSinExistencia>());
                }
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;


                ServerLog.Add($"\nError proveniente del equipo nro: {pedido.ParamsEmpresa.EquipoId} operado por el vendedor nro: {pedido.VendedorId}");
                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }
        }

        #endregion

        #region Get

        //Consulta todos los pedidos del vendedor (Por dia)
        [Route("WebApi/Vendedores/Consulta/Remisiones/{vendedorId}/{date}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetPedidos(int vendedorId, DateTime date)
        {
            var clientes = _remisionService.GetRemisionesActuales(vendedorId, date);
            return Ok(clientes);
        }

        //Consultar la informacion del pedido especificado
        [Route("WebApi/Vendedores/Consulta/RemisionesCliente/{vendedorId}/{pedidoId}/{clienteId}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetPedido(int vendedorId, int rutaId, int clienteId)
        {
            var clientes = _remisionService.GetRemision(vendedorId, rutaId, clienteId);
            return Ok(clientes);
        }

        //Consultar todos los pedidos del vendedor
        [Route("WebApi/Vendedores/Consulta/HistoricoVendedorRemision/{vendedorId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetHistoricoVendedor(int vendedorId, int criterio)
        {
            var pedidos = _remisionService.GetHistoricoVendedor(vendedorId, criterio);
            return Ok(pedidos);
        }

        //Consultar todos los pedidos del vendedor
        [Route("WebApi/Vendedores/Consulta/Remision/SiguienteConsecutivo/{equipoId}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetConsecutivo(short equipoId)
        {
            var consecutivo = _remisionService.GetIdConsecutivo(equipoId);
            return Ok(consecutivo);
        }

        //Consulta todos los clientes de la ruta especificada
        [Route("WebApi/Vendedores/Consulta/Remisiones/{vendedorId}/{fechaInicial}/{fechaFin}/{clienteId}/{rutaId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetRemisionesVendedor(int vendedorId, DateTime fechaInicial, DateTime fechaFin, int clienteId, short rutaId, int criterio)
        {
            var clientes = _remisionService.FiltrarRemisionesVendedor(vendedorId, fechaInicial, fechaFin, clienteId, rutaId, criterio);
            return Ok(clientes);
        }

        //Verifica si el pedido esta en el servidor
        [Route("WebApi/Vendedores/Consulta/VerificarRemision/{pedidoId}")]
        [ResponseType(typeof(bool))]
        public IHttpActionResult GetVerificarPedido(string pedidoId)
        {
            var existePedido = _remisionService.VerificarRemision(pedidoId);
            return Ok(existePedido);
        }

        #endregion
    }
}