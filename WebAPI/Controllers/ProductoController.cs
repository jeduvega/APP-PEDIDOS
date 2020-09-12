using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class ProductoController : ApiController
    {
        #region Constructor

        public ProductoController()
        {
            _db = new BDPlusEntities();
            _productoService = new ProductosWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly ProductosWebService _productoService;

        #endregion

        #region Peticiones

        #region Consultas

        //Consulta productos sin existencia
        [Route("WebApi/Vendedores/Consulta/ProductosSinExistencia/{bodegaId}")]
        public IHttpActionResult PostProductosSinExistencia([FromBody]List<ProductosSinExistencia> productos, short bodegaId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var pSinExistencia = _productoService.GetProductStock(productos, bodegaId);
                return Ok(pSinExistencia);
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
        }

        //Consulta productos sin existencia
        [Route("WebApi/Vendedores/Consulta/ProductosSinExistenciaFacturacion/{bodegaId}")]
        public IHttpActionResult PostProductosSinExistenciaFacturacion([FromBody]List<ProductosSinExistencia> productos, short bodegaId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var pSinExistencia = _productoService.GetProductStockFacturacion(productos, bodegaId);
                return Ok(pSinExistencia);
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
        }

        //Consulta productos sin existencia
        [Route("WebApi/Vendedores/Consulta/ProductosSinExistenciaDesglosados/{bodegaId}")]
        public IHttpActionResult PostProductosSinExistenciaDesglosados([FromBody]List<ProductosSinExistencia> productos, short bodegaId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var pSinExistencia = _productoService.GetProductStockDesglosado(productos, bodegaId);
                return Ok(pSinExistencia);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;

                ServerLog.Add(error);
                throw new Exception(messageError, error);
            }
        }

        //Obtener un producto
        [Route("WebApi/Vendedores/Consulta/ProductoInfo/{productoId}/{sucursalId}/{bodegaId}/{vendedorId}")]
        [ResponseType(typeof(List<ProductoMovil>))]
        public IHttpActionResult GetListaProductos(int productoId, short sucursalId, short bodegaId, int vendedorId)
        {
            var producto = _productoService.GetProducto(productoId, sucursalId, bodegaId, vendedorId);
            return Ok(producto);
        }

        //Obtener el codigo alterno de un producto.
        [Route("WebApi/Vendedores/Consulta/ProductoCodigoAlterno/{productoId}")]
        [ResponseType(typeof(string))]
        public IHttpActionResult GetCodigoAlternoProducto(int productoId)
        {
            var producto = _productoService.GetCodigoAlternoProducto(productoId);
            return Ok(producto);
        }

        //Obtener el o los productos que se buscan desde la app.
        [Route("WebApi/Vendedores/Consulta/ProductosABuscar/{sucursalId}/{vendedorId}/{criterio}/{busqueda}/{bodegaId}/{equipoId}/{clienteId}")]
        [ResponseType(typeof(List<ProductoMovilResumido>))]
        public IHttpActionResult GetBusquedaProducto(short sucursalId, int vendedorId, int criterio, string busqueda, short bodegaId, short equipoId, int? clienteId)
        {
            try
            {
                var producto = _productoService.GetBusqueda(sucursalId, vendedorId, criterio, busqueda, bodegaId, equipoId, clienteId);
                return Ok(producto);
            }
            catch (Exception ex)
            {
                ServerLog.Add(ex);
                throw new Exception($"Error buscando productos con la clave {busqueda}", ex);
            }
        }

        //Obtener el o los productos que se buscan desde la app.
        [Route("WebApi/Vendedores/Consulta/ProductosABuscarSinCliente/{sucursalId}/{vendedorId}/{criterio}/{busqueda}/{bodegaId}/{equipoId}")]
        [ResponseType(typeof(List<ProductoMovilResumido>))]
        public IHttpActionResult GetBusquedaProduct(short sucursalId, int vendedorId, int criterio, string busqueda, short bodegaId, short equipoId)
        {
            try
            {
                var producto = _productoService.GetBusqueda(sucursalId, vendedorId, criterio, busqueda, bodegaId, equipoId);
                return Ok(producto);
            }
            catch (Exception ex)
            {
                ServerLog.Add(ex);
                throw new Exception($"Error buscando productos con la clave {busqueda}", ex);
            }            
        }
        
        //Obtener todos los productos que se buscan desde la app.
        [Route("WebApi/Vendedores/Consulta/TodosLosProductos/{sucursalId}/{vendedorId}/{busqueda}/{bodegaId}/{esCambio}")]
        [ResponseType(typeof(List<ProductoMovil>))]
        public IHttpActionResult GetAllProducts( short sucursalId, int vendedorId, string busqueda, short bodegaId, bool esCambio)
        {
            var productos = _productoService.GetTodosProductos(sucursalId, vendedorId, busqueda, bodegaId, esCambio);
            return Ok(productos);
        }

        //Obtener toda la informacion de un producto que se busca desde la app.
        [Route("WebApi/Vendedores/Consulta/InfoProducto/{productoId}/{sucursalId}/{vendedorId}/{bodegaId}/{equipoId}/{clienteId}")]
        [ResponseType(typeof(ProductoMovil))]
        public IHttpActionResult GetInfoAdicionalProducto(int productoId, short sucursalId, int vendedorId, short bodegaId, short equipoId, int? clienteId)
        {
            var producto = _productoService.GetInfoAdicionalProducto(productoId, sucursalId, vendedorId, bodegaId, equipoId, clienteId);
            return Ok(producto);
        }

        //Obtener toda la informacion de un producto que se busca desde la app sin clienteId.
        [Route("WebApi/Vendedores/Consulta/InfoProductoSinCliente/{productoId}/{sucursalId}/{vendedorId}/{bodegaId}/{equipoId}")]
        [ResponseType(typeof(ProductoMovil))]
        public IHttpActionResult GetInfoAdicionalProducto(int productoId, short sucursalId, int vendedorId, short bodegaId, short equipoId)
        {
            var producto = _productoService.GetInfoAdicionalProducto(productoId, sucursalId, vendedorId, bodegaId, equipoId);
            return Ok(producto);
        }
        
        //Obtener toda la informacion de un producto que se busca desde la app sin clienteId.
        [Route("WebApi/Vendedores/Consulta/InformacionProducto/{productoId}/{sucursalId}/{vendedorId}/{bodegaId}/{esCambio}")]
        [ResponseType(typeof(ProductoMovil))]
        public IHttpActionResult GetInformacionProducto(int productoId, short sucursalId, int vendedorId, short bodegaId, bool esCambio)
        {
            var producto = _productoService.GetInformacionProducto(productoId, sucursalId, vendedorId, bodegaId, esCambio);
            return Ok(producto);
        }


        //Obtener el o los productos que se buscan desde la app.
        [Route("WebApi/Vendedores/Consulta/ProductosSugeridos/{sucursalId}/{clienteId}/{bodegaId}")]
        [ResponseType(typeof(List<SuggestedProducts>))]
        public IHttpActionResult GetProductosSugeridos(short sucursalId, int clienteId, short bodegaId)
        {
            var producto = _productoService.GetSugeridos(sucursalId, clienteId, bodegaId);
            return Ok(producto);
        }
        #endregion

        #endregion
    }
}