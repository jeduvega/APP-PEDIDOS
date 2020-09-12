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
    public class PedidoController : ApiController
    {
        private readonly BDPlusEntities _db;
        private PedidoWebService _pedidoService;
        private ProductosWebService _productoService;

        public PedidoController()
        {
            _db = new BDPlusEntities();
            _pedidoService = new PedidoWebService(_db);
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

        [Route("WebApi/Vendedores/Nuevo/Pedido/{validarExistencia}")]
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
                    var pedidoService = new PedidoWebService(context);
                    var productoService = new ProductosWebService(context);

                    if (!productoService.IsActiveVendedor(pedido.VendedorId))
                        throw new Exception("El vendedor esta inactivo, no puede realizar pedidos!");
                    
                    if (validarExistencia)
                    {
                        var desglosados = productoService.DesglosarPedidoMovil(pedido.PedidoDetalle);
                        var sinExistencias = productoService.GetProductStock(desglosados, pedido.ParamsEmpresa.BodegaId);

                        if (sinExistencias.Any()) return Ok(sinExistencias);
                    }

                    pedidoService.NuevoPedido(pedido);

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
        [Route("WebApi/Vendedores/Consulta/Pedidos/{vendedorId}/{date}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetPedidos(int vendedorId, DateTime date)
        {
            var clientes = _pedidoService.GetPedidosActuales(vendedorId, date);
            return Ok(clientes);
        }

        //Consultar la informacion del pedido especificado
        [Route("WebApi/Vendedores/Consulta/PedidosCliente/{vendedorId}/{pedidoId}/{clienteId}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetPedido(int vendedorId, int rutaId, int clienteId)
        {
            var clientes = _pedidoService.GetPedido(vendedorId, rutaId, clienteId);
            return Ok(clientes);
        }

        //Consultar todos los pedidos del vendedor
        [Route("WebApi/Vendedores/Consulta/HistoricoVendedor/{vendedorId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetHistoricoVendedor(int vendedorId, int criterio)
        {
            var pedidos = _pedidoService.GetHistoricoVendedor(vendedorId, criterio);
            return Ok(pedidos);
        }

        //Consultar todos los pedidos del vendedor
        [Route("WebApi/Vendedores/Consulta/Pedido/SiguienteConsecutivo/{equipoId}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetConsecutivo(short equipoId)
        {
            var consecutivo = _pedidoService.GetIdConsecutivo(equipoId);
            return Ok(consecutivo);
        }

        //Consulta todos los clientes de la ruta especificada
        [Route("WebApi/Vendedores/Consulta/Pedidos/{vendedorId}/{fechaInicial}/{fechaFin}/{clienteId}/{rutaId}/{criterio}")]
        [ResponseType(typeof(List<PedidoMovil>))]
        public IHttpActionResult GetPedidosVendedor(int vendedorId, DateTime fechaInicial, DateTime fechaFin, int clienteId, short rutaId, int criterio)
        {
            var clientes = _pedidoService.FiltrarPedidosVendedor(vendedorId, fechaInicial, fechaFin, clienteId, rutaId, criterio);
            return Ok(clientes);
        }

        //Verifica si el pedido esta en el servidor
        [Route("WebApi/Vendedores/Consulta/VerificarPedido/{pedidoId}")]
        [ResponseType(typeof(bool))]
        public IHttpActionResult GetVerificarPedido(string pedidoId)
        {
            var existePedido = _pedidoService.VerificarPedido(pedidoId);
            return Ok(existePedido);
        }

        #endregion


    }
}