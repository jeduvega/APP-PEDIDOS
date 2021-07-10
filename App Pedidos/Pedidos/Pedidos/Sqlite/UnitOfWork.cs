using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.InformacionVendedorGps;
using Pedidos.Model.DBMovil.Prueba;
using Pedidos.Model.DBMovil.ServicioAndroid;
using Pedidos.Model.DBMovil.Temporal;

namespace Pedidos.Sqlite
{
    public class UnitOfWork
    {
        #region Private member variables...

        private static DataAccess<ParametrizarDb> _parametrizarRepository;
        private static DataAccess<VendedorDb> _vendedorRepository;
        private static DataAccess<InicioSesion> _loginRepository;
        private static DataAccess<ClienteDb> _clienteRepository;
        private static DataAccess<PaisDb> _paisRepository;
        private static DataAccess<DepartamentoDb> _departamentoRepository;
        private static DataAccess<CiudadDb> _ciudadRepository;
        private static DataAccess<BarrioDb> _barrioRepository;
        private static DataAccess<TipoContribuyenteDb> _tipoContribuyenteRepository;
        private static DataAccess<RegimenDb> _regimenRepository;
        private static DataAccess<PedidoDb> _pedidoRepository;
        private static DataAccess<PedidoDetalleDb> _pedidoDetalleRepository;
        private static DataAccess<ClientesRutasDb> _clientesRutasRepository;
        private static DataAccess<RutaDb> _rutaRepository;
        private static DataAccess<ProductoDb> _productoRepository;
        private static DataAccess<ProductosPrecioDb> _productosPrecioRepository;
        private static DataAccess<ProductosBodegaDb> _productosBodegaRepository;
        private static DataAccess<PortafolioVendedorDb> _portafolioRepository;
        private static DataAccess<ListaPreciosDb> _listaPreciosRepository;
        private static DataAccess<ListaPreciosDetalleDb> _listaDetallePreciosRepository;
        private static DataAccess<CanalDb> _canalPreciosRepository;
        private static DataAccess<ExcluirCanalDb> _excluirCanalRepository;
        private static DataAccess<IvaDb> _ivaRepository;
        private static DataAccess<EventoDb> _eventosRepository;
        private static DataAccess<EventoDetalleDb> _eventoDetalleRepository;
        private static DataAccess<MotivoDb> _motivoRepository;
        private static DataAccess<GlobalInfoDb> _gInfoRepository;
        private static DataAccess<UsuarioDb> _usuarioRepository;
        private static DataAccess<ParametrizarCajaDb> _pCajaRepository;
        private static DataAccess<ClientesVisitadosDb> _cVisitadosRepository;
        private static DataAccess<ProductoAlternoDb> _productoAlternoRepository;
        private static DataAccess<ProductoConjuntoDb> _productoConjuntoRepository;
        private static DataAccess<ProductoConjuntoDetalleDb> _productoConjuntoDetalleRepository;
        private static DataAccess<ProductoConjuntoPreciosDb> _productoConjuntoPreciosRepository;
        private static DataAccess<PedidoComboDb> _pedidoComboRepository;
        private static DataAccess<RegistrosParaServidor> _registrosParaServidorRepository;
        private static DataAccess<TipoDocumentoDb> _tDocumentoRepository;
        private static DataAccess<ClientesNuevosDb> _cNuevosRepository;
        private static DataAccess<ZonaDb> _zonaRepository;
        private static DataAccess<UbicacionGeograficaDb> _ubicacionRepository;
        private static DataAccess<GpsVendedor> _gpsRepository;
        private static DataAccess<InformacionDelServicio> _infoServiceRepository;
        private static DataAccess<UltimaPosicionDb> _lastLocationRepository;
        private static DataAccess<ParametrosSucursal> _pSucursalRepository;

        //Z
        private static DataAccess<ZPedidoDb> _zPedidoRepository;
        private static DataAccess<ZPedidoDetalleDb> _zPedidoDetalleRepository;
        private static DataAccess<ZClienteDb> _zClienteRepository;
        private static DataAccess<ZPedidoComboDb> _zPedidoComboRepository;

        //Tabla Prueba
        private static DataAccess<TestModel> _pruebaRepository;
        #endregion

        #region Public Repository Creation properties...

        /// <summary>
        /// Get / Set Propiedad en repositorio ruta.
        /// </summary>
        public static DataAccess<ParametrizarDb> ParametrizarRepository => _parametrizarRepository ?? (_parametrizarRepository = new DataAccess<ParametrizarDb>());
        public static DataAccess<VendedorDb> VendedorRepository => _vendedorRepository ?? (_vendedorRepository = new DataAccess<VendedorDb>());
        public static DataAccess<InicioSesion> LoginRepository => _loginRepository ?? (_loginRepository = new DataAccess<InicioSesion>());
        public static DataAccess<ClienteDb> ClienteRepository => _clienteRepository ?? (_clienteRepository = new DataAccess<ClienteDb>());
        public static DataAccess<DepartamentoDb> DepartamentoRepository => _departamentoRepository ?? (_departamentoRepository = new DataAccess<DepartamentoDb>());
        public static DataAccess<CiudadDb> CiudadRepository => _ciudadRepository ?? (_ciudadRepository = new DataAccess<CiudadDb>());
        public static DataAccess<BarrioDb> BarrioRepository => _barrioRepository ?? (_barrioRepository = new DataAccess<BarrioDb>());
        public static DataAccess<TipoContribuyenteDb> TipoContribuyenteRepository => _tipoContribuyenteRepository ?? (_tipoContribuyenteRepository = new DataAccess<TipoContribuyenteDb>());
        public static DataAccess<RegimenDb> RegimenRepository => _regimenRepository ?? (_regimenRepository = new DataAccess<RegimenDb>());
        public static DataAccess<PedidoDb> PedidoRepository => _pedidoRepository ?? (_pedidoRepository = new DataAccess<PedidoDb>());
        public static DataAccess<PedidoDetalleDb> PedidoDetalleRepository => _pedidoDetalleRepository ?? (_pedidoDetalleRepository = new DataAccess<PedidoDetalleDb>());
        public static DataAccess<PaisDb> PaisRepository => _paisRepository ?? (_paisRepository = new DataAccess<PaisDb>());
        public static DataAccess<ClientesRutasDb> ClientesRutasRepository => _clientesRutasRepository ?? (_clientesRutasRepository = new DataAccess<ClientesRutasDb>());
        public static DataAccess<RutaDb> RutasRepository => _rutaRepository ?? (_rutaRepository = new DataAccess<RutaDb>());
        public static DataAccess<ProductoDb> ProductoRepository => _productoRepository ?? (_productoRepository = new DataAccess<ProductoDb>());
        public static DataAccess<ProductosPrecioDb> ProductosPrecioRepository => _productosPrecioRepository ?? (_productosPrecioRepository = new DataAccess<ProductosPrecioDb>());
        public static DataAccess<ProductosBodegaDb> ProductosBodegaRepository => _productosBodegaRepository ?? (_productosBodegaRepository = new DataAccess<ProductosBodegaDb>());
        public static DataAccess<PortafolioVendedorDb> PortafolioRepository => _portafolioRepository ?? (_portafolioRepository = new DataAccess<PortafolioVendedorDb>());
        public static DataAccess<ListaPreciosDb> ListaPreciosRepository => _listaPreciosRepository ?? (_listaPreciosRepository = new DataAccess<ListaPreciosDb>());
        public static DataAccess<ListaPreciosDetalleDb> ListaPreciosDetalleRepository => _listaDetallePreciosRepository ?? (_listaDetallePreciosRepository = new DataAccess<ListaPreciosDetalleDb>());
        public static DataAccess<CanalDb> CanalPreciosRepository => _canalPreciosRepository ?? (_canalPreciosRepository = new DataAccess<CanalDb>());
        public static DataAccess<ExcluirCanalDb> ExcluirCanalRepository => _excluirCanalRepository ?? (_excluirCanalRepository = new DataAccess<ExcluirCanalDb>());
        public static DataAccess<IvaDb> IvaRepository => _ivaRepository ?? (_ivaRepository = new DataAccess<IvaDb>());
        public static DataAccess<EventoDb> EventoRepository => _eventosRepository ?? (_eventosRepository = new DataAccess<EventoDb>());
        public static DataAccess<EventoDetalleDb> EventoDetalleRepository => _eventoDetalleRepository ?? (_eventoDetalleRepository = new DataAccess<EventoDetalleDb>());
        public static DataAccess<MotivoDb> MotivoRepository => _motivoRepository ?? (_motivoRepository = new DataAccess<MotivoDb>());
        public static DataAccess<GlobalInfoDb> GlobalInfoRepository => _gInfoRepository ?? (_gInfoRepository = new DataAccess<GlobalInfoDb>());
        public static DataAccess<UsuarioDb> UsuarioRepository => _usuarioRepository ?? (_usuarioRepository = new DataAccess<UsuarioDb>());
        public static DataAccess<ParametrizarCajaDb> PCajaRepository => _pCajaRepository ?? (_pCajaRepository = new DataAccess<ParametrizarCajaDb>());
        public static DataAccess<ClientesVisitadosDb> ClientesVisitadosRepository => _cVisitadosRepository ?? (_cVisitadosRepository = new DataAccess<ClientesVisitadosDb>());
        public static DataAccess<ProductoAlternoDb> ProductoAlternoRepository => _productoAlternoRepository ?? (_productoAlternoRepository = new DataAccess<ProductoAlternoDb>());
        public static DataAccess<ProductoConjuntoDb> ProductoConjuntoRepository => _productoConjuntoRepository ?? (_productoConjuntoRepository = new DataAccess<ProductoConjuntoDb>());
        public static DataAccess<ProductoConjuntoDetalleDb> ProductoConjuntoDetalleRepository => _productoConjuntoDetalleRepository ?? (_productoConjuntoDetalleRepository = new DataAccess<ProductoConjuntoDetalleDb>());
        public static DataAccess<ProductoConjuntoPreciosDb> ProductoConjuntoPreciosRepository => _productoConjuntoPreciosRepository ?? (_productoConjuntoPreciosRepository = new DataAccess<ProductoConjuntoPreciosDb>());
        public static DataAccess<PedidoComboDb> PedidoComboRepository => _pedidoComboRepository ?? (_pedidoComboRepository = new DataAccess<PedidoComboDb>());
        public static DataAccess<RegistrosParaServidor> RegistrosParaServidorRepository => _registrosParaServidorRepository ?? (_registrosParaServidorRepository = new DataAccess<RegistrosParaServidor>());
        public static DataAccess<TipoDocumentoDb> TipoDocumentoRepository => _tDocumentoRepository ?? (_tDocumentoRepository = new DataAccess<TipoDocumentoDb>());
        public static DataAccess<ClientesNuevosDb> ClientesNuevosRepository => _cNuevosRepository ?? (_cNuevosRepository = new DataAccess<ClientesNuevosDb>());
        public static DataAccess<ZonaDb> ZonaRepository => _zonaRepository ?? (_zonaRepository = new DataAccess<ZonaDb>());
        public static DataAccess<UbicacionGeograficaDb> UbicacionRepository => _ubicacionRepository ?? (_ubicacionRepository = new DataAccess<UbicacionGeograficaDb>());
        public static DataAccess<InformacionDelServicio> InfoServiceRepository => _infoServiceRepository ?? (_infoServiceRepository = new DataAccess<InformacionDelServicio>());
        public static DataAccess<UltimaPosicionDb> LastLocationRepository => _lastLocationRepository ?? (_lastLocationRepository = new DataAccess<UltimaPosicionDb>());
        public static DataAccess<GpsVendedor> GpsRepository => _gpsRepository ?? (_gpsRepository = new DataAccess<GpsVendedor>());
        public static DataAccess<ParametrosSucursal> ParametrosSucursalRepository => _pSucursalRepository ?? (_pSucursalRepository = new DataAccess<ParametrosSucursal>());

        //Z
        public static DataAccess<ZPedidoDb> ZPedidoRepository => _zPedidoRepository ?? (_zPedidoRepository = new DataAccess<ZPedidoDb>());
        public static DataAccess<ZPedidoDetalleDb> ZPedidoDetalleRepository => _zPedidoDetalleRepository ?? (_zPedidoDetalleRepository = new DataAccess<ZPedidoDetalleDb>());
        public static DataAccess<ZClienteDb> ZClienteRepository => _zClienteRepository ?? (_zClienteRepository = new DataAccess<ZClienteDb>());
        public static DataAccess<ZPedidoComboDb> ZPedidoComboRepository => _zPedidoComboRepository ?? (_zPedidoComboRepository = new DataAccess<ZPedidoComboDb>());

        //Tabla de prueba
        public static DataAccess<TestModel> PruebaRepo => _pruebaRepository ?? (_pruebaRepository = new DataAccess<TestModel>());
        #endregion

        public static void ResetSingleton()
        {
            _parametrizarRepository = null;
            _vendedorRepository = null;
            _loginRepository = null;
            _clienteRepository = null;
            _departamentoRepository = null;
            _ciudadRepository = null;
            _barrioRepository = null;
            _tipoContribuyenteRepository = null;
            _regimenRepository = null;
            _pedidoRepository = null;
            _pedidoDetalleRepository = null;
            _paisRepository = null;
            _clientesRutasRepository = null;
            _rutaRepository = null;
            _productoRepository = null;
            _productosPrecioRepository = null;
            _productosBodegaRepository = null;
            _portafolioRepository = null;
            _listaPreciosRepository = null;
            _listaDetallePreciosRepository = null;
            _canalPreciosRepository = null;
            _excluirCanalRepository = null;
            _ivaRepository = null;
            _eventosRepository = null;
            _eventoDetalleRepository = null;
            _motivoRepository = null;
            _gInfoRepository = null;
            _usuarioRepository = null;
            _pCajaRepository = null;
            _cVisitadosRepository = null;
            _productoAlternoRepository = null;
            _cVisitadosRepository = null;
            _productoAlternoRepository = null;
            _productoConjuntoRepository = null;
            _productoConjuntoDetalleRepository = null;
            _productoConjuntoPreciosRepository = null;
            _pedidoComboRepository = null;
            _registrosParaServidorRepository = null;
            _tDocumentoRepository = null;
            _cNuevosRepository = null;
            _zonaRepository = null;
            _ubicacionRepository = null;
            _infoServiceRepository = null;
            _lastLocationRepository = null;
            _gpsRepository = null;
            //DataAccess<ParametrizarDb>._conn = null;
            _pSucursalRepository = null;

            _zPedidoComboRepository = null;
            _zPedidoDetalleRepository = null;
            _zPedidoRepository = null;
            _zClienteRepository = null;
        }
    }
}
