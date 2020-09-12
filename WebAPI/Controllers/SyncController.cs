using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.Combos;
using WebAPI.BaseDeDatos.Tools;
using WebAPI.BaseDeDatos.WebServices;

namespace WebAPI.Controllers
{
    public class SyncController : ApiController
    {
        #region Constructor

        public SyncController()
        {
            _db = new BDPlusEntities();
            _syncService = new SyncWebService(_db);
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;
        private readonly SyncWebService _syncService;

        #endregion

        #region Peticiones

        #region Get (Consultas)

        [Route("WebApi/Vendedores/Sync/GenerarDb")]
        [ResponseType(typeof(bool))]
        public IHttpActionResult SincronizarBd([FromBody]VariablesDelEquipo variables)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _syncService.GenerarDb(variables);
                return Ok(true);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;
                ServerLog.Add(error);
                ServerLog.Add($"El error proviene del equipo nro: {variables.EquipoId} operado por el vendedor nro: {variables.IdVendedor}");
                Log.Add(messageError);

                return Ok(messageError);
            }
        }

        [Route("WebApi/Vendedores/Sync/EnviarMensajePush/{equipo}")]
        [ResponseType(typeof(bool))]
        public IHttpActionResult PushMsgTest([FromBody]string mensaje, short equipo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _syncService.Publicar(mensaje, equipo);
                return Ok(true);
            }
            catch (Exception error)
            {
                var messageError = error.InnerException?.InnerException?.InnerException?.Message ??
                                   error.InnerException?.InnerException?.Message ??
                                   error.InnerException?.Message ?? error.Message;
                ServerLog.Add(error);
                Log.Add(messageError);

                return Ok(messageError);
            }
        }

        //Obtener todos los clientes visitados
        [Route("WebApi/Vendedores/Sync/Clientes/{vendedorId}/{idSucursal}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetClientes(int vendedorId, short idSucursal)
        {
            var clientes = _syncService.GetClientesXVendedor(vendedorId, idSucursal);
            return Ok(clientes);
        }

        //Obtener todas las rutas del vendedor
        [Route("WebApi/Vendedores/Sync/Rutas/{vendedorId}")]
        [ResponseType(typeof(List<RutaMovil>))]
        public IHttpActionResult GetRutas(int vendedorId)
        {
            var rutas = _syncService.GetRutasXVendedor(vendedorId);
            return Ok(rutas);
        }

        //Obtener todas las zonas del vendedor
        [Route("WebApi/Vendedores/Sync/Zonas/{vendedorId}")]
        [ResponseType(typeof(List<ZonaDb>))]
        public IHttpActionResult GetZonasVendedor(int vendedorId)
        {
            var zonas = _syncService.GetZonasVendedor(vendedorId);
            return Ok(zonas);
        }

        //Obtener todas las rutas/clientes del vendedor
        [Route("WebApi/Vendedores/Sync/RutasClientes/{vendedorId}/{sucursalId}")]
        [ResponseType(typeof(List<ClientesRutasMovil>))]
        public IHttpActionResult GetRutasClientes(int vendedorId, short sucursalId)
        {
            var rutas = _syncService.GetClientesRutasXVendedor(vendedorId, sucursalId);
            return Ok(rutas);
        }

        //Obtener todos los productos del vendedor
        [Route("WebApi/Vendedores/Sync/Productos/{idVendedor}/{idSucursal}")]
        [ResponseType(typeof(List<ProductoMovil>))]
        public IHttpActionResult GetProductosVendedor(int idVendedor, short idSucursal)
        {
            //var productos = _syncService.GetProductosVendedor(idVendedor, idSucursal);
            return Ok();
        }

        //Obtener todos los productos alternos
        [Route("WebApi/Vendedores/Sync/ProductosAlternos")]
        [ResponseType(typeof(List<ProductoAlternoMovil>))]
        public IHttpActionResult GetProductosAlternos()
        {
            var productos = _syncService.GetProductosAlternos();
            return Ok(productos);
        }

        //Obtener todos los productos precios
        [Route("WebApi/Vendedores/Sync/ProductosPrecios/{sucursalId}")]
        [ResponseType(typeof(List<ProductosPrecioDb>))]
        public IHttpActionResult GetProductosPrecios(short sucursalId)
        {
            var productosPrecios = _syncService.GetProductosPrecios(sucursalId);
            return Ok(productosPrecios);
        }

        //Obtener todos los productos conjunto
        [Route("WebApi/Vendedores/Sync/ProductosCombo")]
        [ResponseType(typeof(List<ProductoConjuntoDb>))]
        public IHttpActionResult GetProductosConjunto()
        {
            var productos = _syncService.GetProductoConjunto();
            return Ok(productos);
        }

        //Obtener todos los detalles de los conjuntos
        [Route("WebApi/Vendedores/Sync/ProductosComboDetalle")]
        [ResponseType(typeof(List<ProductoConjuntoDetalleDb>))]
        public IHttpActionResult GetConjuntoDetalle()
        {
            var productos = _syncService.GetProductosConjuntoDetalle();
            return Ok(productos);
        }

        //Obtener todos los precios de los combos
        [Route("WebApi/Vendedores/Sync/ProductosComboPrecios")]
        [ResponseType(typeof(List<ProductoConjuntoPreciosDb>))]
        public IHttpActionResult GetConjuntosPrecios()
        {
            var productos = _syncService.GetProductoConjuntoPrecio();
            return Ok(productos);
        }

        //Obtener todos los ivas
        [Route("WebApi/Vendedores/Sync/Ivas")]
        [ResponseType(typeof(List<IvaDb>))]
        public IHttpActionResult GetIvas()
        {
            var ivas = _syncService.GetIvas();
            return Ok(ivas);
        }

        //Obtener todos los motivos moviles
        [Route("WebApi/Vendedores/Sync/Motivos")]
        [ResponseType(typeof(List<MotivoMovil>))]
        public IHttpActionResult GetMotivos()
        {
            var motivos = _syncService.GetMotivosMoviles();
            return Ok(motivos);
        }

        //Obtener todos los ivas
        [Route("WebApi/Vendedores/Sync/Departamentos")]
        [ResponseType(typeof(List<DepartamentoMovil>))]
        public IHttpActionResult GetDptos()
        {
            var dptos = _syncService.GetDepartamentos();
            return Ok(dptos);
        }

        //Obtener todos los ivas
        [Route("WebApi/Vendedores/Sync/Ciudades")]
        [ResponseType(typeof(List<CiudadMovil>))]
        public IHttpActionResult GetCIudades()
        {
            var ciudades = _syncService.GetCiudades();
            return Ok(ciudades);
        }

        //Obtener todos los ivas
        [Route("WebApi/Vendedores/Sync/Barrios")]
        [ResponseType(typeof(List<BarrioMovil>))]
        public IHttpActionResult GetBarrios()
        {
            var barrios = _syncService.GetBarrios();
            return Ok(barrios);
        }

        //Obtener todos los regimenes
        [Route("WebApi/Vendedores/Sync/Regimenes")]
        [ResponseType(typeof(List<RegimenMovil>))]
        public IHttpActionResult GetRegimenes()
        {
            var regimenes = _syncService.GetRegimenes();
            return Ok(regimenes);
        }

        //Obtener todos los tipos de contribuyentes
        [Route("WebApi/Vendedores/Sync/TiposContribuyentes")]
        [ResponseType(typeof(List<ContribuyenteMovil>))]
        public IHttpActionResult GetContribuyentes()
        {
            var tiposContribuyentes = _syncService.GetTContribuyentes();
            return Ok(tiposContribuyentes);
        }

        //Obtener todos los tipos de contribuyentes
        [Route("WebApi/Vendedores/Sync/TiposDocumentos")]
        [ResponseType(typeof(List<TipoDocumentoMovil>))]
        public IHttpActionResult GetTDocumentos()
        {
            var tiposDocumento = _syncService.GetTDocumentos();
            return Ok(tiposDocumento);
        }

        //Obtener todos los canales
        [Route("WebApi/Vendedores/Sync/Canales")]
        [ResponseType(typeof(List<CanalMovil>))]
        public IHttpActionResult GetCanales()
        {
            var canales = _syncService.GetCanales();
            return Ok(canales);
        }

        //Obtener todos los canales excluir
        [Route("WebApi/Vendedores/Sync/CanalesExcluir")]
        [ResponseType(typeof(List<ExcluirCanalMovil>))]
        public IHttpActionResult GetCanalesExcluir()
        {
            var canalesExcluir = _syncService.GetCanalesExcluir();
            return Ok(canalesExcluir);
        }

        //Obtener todos las listas por sucursal
        [Route("WebApi/Vendedores/Sync/ListaPrecios/{sucursalId}")]
        [ResponseType(typeof(List<ListaPreciosMovil>))]
        public IHttpActionResult GetListas(short sucursalId)
        {
            var listas = _syncService.GetListas(sucursalId);
            return Ok(listas);
        }

        //Obtener todos las listas detalles por sucursal
        [Route("WebApi/Vendedores/Sync/ListaPreciosDetalle/{sucursalId}")]
        [ResponseType(typeof(List<ListaPreciosDetalleMovil>))]
        public IHttpActionResult GetListasDetalle(short sucursalId)
        {
            var listasDetalles = _syncService.GetListasDetalle(sucursalId);
            return Ok(listasDetalles);
        }

        //Obtener todos los eventos por sucursal
        [Route("WebApi/Vendedores/Sync/Eventos/{sucursalId}")]
        [ResponseType(typeof(List<EventoDb>))]
        public IHttpActionResult GetEventos(short sucursalId)
        {
            var eventos = _syncService.GetEventos(sucursalId);
            return Ok(eventos);
        }

        //Obtener todos los eventos detalles por sucursal
        [Route("WebApi/Vendedores/Sync/EventosDetalle/{sucursalId}")]
        [ResponseType(typeof(List<EventosDetalleDb>))]
        public IHttpActionResult GetEventosDetalle(short sucursalId)
        {
            var eventosDetalles = _syncService.GetEventosDetalle(sucursalId);
            return Ok(eventosDetalles);
        }


        //Obtener todos los cambios de clientes por sucursal
        [Route("WebApi/Vendedores/Sync/CambiosCliente/{equipoId}/{sucursalId}/{intervalo}")]
        [ResponseType(typeof(List<ClienteMovil>))]
        public IHttpActionResult GetCambiosClientes(short equipoId, short sucursalId, int intervalo)
        {
            var clientes = _syncService.CambiosClientes(equipoId, sucursalId, intervalo);
            return Ok(clientes);
        }

        //Obtener todos los cambios de productos por sucursal
        [Route("WebApi/Vendedores/Sync/CambiosProductos/{equipoId}/{sucursalId}/{intervalo}")]
        [ResponseType(typeof(List<ProductoMovil>))]
        public IHttpActionResult GetCambiosProductos(short equipoId, short sucursalId, int intervalo)
        {
            var productos = _syncService.CambiosProductos(equipoId, sucursalId, intervalo);
            return Ok(productos);
        }

        //Obtener todos los cambios generales
        [Route("WebApi/Vendedores/Sync/CambiosGenerales/{equipoId}")]
        [ResponseType(typeof(List<int>))]
        public IHttpActionResult GetCambiosGenerales(short equipoId)
        {
            var cambiosEquipos = _syncService.CambiosEquipo(equipoId);
            return Ok(cambiosEquipos);
        }

        //Obtener todos los cambios de listas por sucursal
        [Route("WebApi/Vendedores/Sync/CambiosListas/{equipoId}/{sucursalId}/{intervalo}")]
        [ResponseType(typeof(List<ListaPreciosMovil>))]
        public IHttpActionResult GetCambiosListas(short equipoId, short sucursalId, int intervalo)
        {
            var cambiosListas = _syncService.CambiosListas(equipoId, sucursalId, intervalo);
            return Ok(cambiosListas);
        }

        //Obtener todos los cambios de detalles de listas por sucursal
        [Route("WebApi/Vendedores/Sync/CambiosListasDetalles/{equipoId}/{sucursalId}/{intervalo}")]
        [ResponseType(typeof(List<ListaPreciosDetalleMovil>))]
        public IHttpActionResult GetCambiosListasDetalles(short equipoId, short sucursalId, int intervalo)
        {

            var cambiosListasDetalles = _syncService.CambiosListaDetalles(equipoId, intervalo);
            return Ok(cambiosListasDetalles);
        }

        //Obtener todos los cambios de eventos por sucursal
        [Route("WebApi/Vendedores/Sync/CambiosEventos/{equipoId}/{sucursalId}/{intervalo}")]
        [ResponseType(typeof(List<EventoDb>))]
        public IHttpActionResult GetCambiosEventos(short equipoId, short sucursalId, int intervalo)
        {

            var cambiosListas = _syncService.CambiosEventos(equipoId, sucursalId, intervalo);
            return Ok(cambiosListas);
        }

        //Obtener todos los cambios de detalles de eventos por sucursal
        [Route("WebApi/Vendedores/Sync/CambiosEventosDetalles/{equipoId}/{sucursalId}/{intervalo}")]
        [ResponseType(typeof(List<EventosDetalleDb>))]
        public IHttpActionResult GetCambiosEventosDetalles(short equipoId, short sucursalId, int intervalo)
        {

            var cambiosListasDetalles = _syncService.CambiosEventoDetalles(equipoId, intervalo);
            return Ok(cambiosListasDetalles);
        }

        //Obtener todos los clientes visitados
        [Route("WebApi/Vendedores/Sync/CheckExigeOrden/{equipoId}")]
        [ResponseType(typeof(List<bool>))]
        public IHttpActionResult GetClientes(short equipoId)
        {

            var clientes = _syncService.GetExigeOrden(equipoId);
            return Ok(clientes);
        }

        #endregion

        #endregion
    }
}