using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.InformacionVendedorGps;
using Pedidos.Model.DBMovil.Prueba;
using Pedidos.Model.DBMovil.ServicioAndroid;
using Pedidos.Model.DBMovil.Temporal;
using SQLite;
using System.IO;
using Xamarin.Forms;

namespace Pedidos.Sqlite
{
    public static class UnitOfWorkGlobal
    {
        private  const string _dbName = "App_Plus.sqlite";
        private static IConfig Config { get => DependencyService.Get<IConfig>(); }
        private static string DbRoute { get => Path.Combine(Config.DirectorioDb, _dbName); }

        public static SQLiteConnection _conn = new SQLiteConnection(DbRoute,false);

        public static void CrearTablas()
        {
            _conn.CreateTable<BarrioDb>();
            _conn.CreateTable<CanalDb>();
            _conn.CreateTable<ExcluirCanalDb>();
            _conn.CreateTable<CiudadDb>();
            _conn.CreateTable<ClienteDb>();
            _conn.CreateTable<ClientesNuevosDb>();
            _conn.CreateTable<ClientesRutasDb>();
            _conn.CreateTable<ClientesVisitadosDb>();
            _conn.CreateTable<DepartamentoDb>();
            _conn.CreateTable<EventoDb>();
            _conn.CreateTable<EventoDetalleDb>();
            _conn.CreateTable<IvaDb>();
            _conn.CreateTable<ListaPreciosDb>();
            _conn.CreateTable<ListaPreciosDetalleDb>();
            _conn.CreateTable<MotivoDb>();
            _conn.CreateTable<PaisDb>();
            _conn.CreateTable<ParametrizarCajaDb>();
            _conn.CreateTable<ParametrizarDb>();
            _conn.CreateTable<ParametrosSucursal>();
            _conn.CreateTable<PedidoComboDb>();
            _conn.CreateTable<PedidoDb>();
            _conn.CreateTable<PedidoDetalleDb>();
            _conn.CreateTable<ProductoAlternoDb>();
            _conn.CreateTable<ProductoConjuntoDb>();
            _conn.CreateTable<ProductoConjuntoDetalleDb>();
            _conn.CreateTable<ProductoConjuntoPreciosDb>();
            _conn.CreateTable<ProductoDb>();
            _conn.CreateTable<ProductosPrecioDb>();
            _conn.CreateTable<RegimenDb>();
            _conn.CreateTable<RegistrosParaServidor>();
            _conn.CreateTable<RutaDb>();
            _conn.CreateTable<TipoContribuyenteDb>();
            _conn.CreateTable<TipoDocumentoDb>();
            _conn.CreateTable<UsuarioDb>();
            _conn.CreateTable<ZonaDb>();
            _conn.CreateTable<ZPedidoDb>();
            _conn.CreateTable<ZPedidoDetalleDb>();
            _conn.CreateTable<ZPedidoComboDb>();
            _conn.CreateTable<ZClienteDb>();
        }

        public static void InitTransaction()
        {
            if (!_conn.IsInTransaction)
                _conn.BeginTransaction();
        }

        public static void EndTransaction()
        {
            _conn.Commit();
        }

        public static void RollBackTransaction()
        {
            _conn.Rollback();
        }

        #region private static member variables...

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

        #region public  Repository Creation properties...

        /// <summary>
        /// Get / Set Propiedad en repositorio ruta.
        /// </summary>
        public static DataAccess<ParametrizarDb> ParametrizarRepository => _parametrizarRepository ?? (_parametrizarRepository = new DataAccess<ParametrizarDb>(_conn));
        public static DataAccess<VendedorDb> VendedorRepository => _vendedorRepository ?? (_vendedorRepository = new DataAccess<VendedorDb>(_conn));
        public static DataAccess<InicioSesion> LoginRepository => _loginRepository ?? (_loginRepository = new DataAccess<InicioSesion>(_conn));
        public static DataAccess<ClienteDb> ClienteRepository => _clienteRepository ?? (_clienteRepository = new DataAccess<ClienteDb>(_conn));
        public static DataAccess<DepartamentoDb> DepartamentoRepository => _departamentoRepository ?? (_departamentoRepository = new DataAccess<DepartamentoDb>(_conn));
        public static DataAccess<CiudadDb> CiudadRepository => _ciudadRepository ?? (_ciudadRepository = new DataAccess<CiudadDb>(_conn));
        public static DataAccess<BarrioDb> BarrioRepository => _barrioRepository ?? (_barrioRepository = new DataAccess<BarrioDb>(_conn));
        public static DataAccess<TipoContribuyenteDb> TipoContribuyenteRepository => _tipoContribuyenteRepository ?? (_tipoContribuyenteRepository = new DataAccess<TipoContribuyenteDb>(_conn));
        public static DataAccess<RegimenDb> RegimenRepository => _regimenRepository ?? (_regimenRepository = new DataAccess<RegimenDb>(_conn));
        public static DataAccess<PedidoDb> PedidoRepository => _pedidoRepository ?? (_pedidoRepository = new DataAccess<PedidoDb>(_conn));
        public static DataAccess<PedidoDetalleDb> PedidoDetalleRepository => _pedidoDetalleRepository ?? (_pedidoDetalleRepository = new DataAccess<PedidoDetalleDb>(_conn));
        public static DataAccess<PaisDb> PaisRepository => _paisRepository ?? (_paisRepository = new DataAccess<PaisDb>(_conn));
        public static DataAccess<ClientesRutasDb> ClientesRutasRepository => _clientesRutasRepository ?? (_clientesRutasRepository = new DataAccess<ClientesRutasDb>(_conn));
        public static DataAccess<RutaDb> RutasRepository => _rutaRepository ?? (_rutaRepository = new DataAccess<RutaDb>(_conn));
        public static DataAccess<ProductoDb> ProductoRepository => _productoRepository ?? (_productoRepository = new DataAccess<ProductoDb>(_conn));
        public static DataAccess<ProductosPrecioDb> ProductosPrecioRepository => _productosPrecioRepository ?? (_productosPrecioRepository = new DataAccess<ProductosPrecioDb>(_conn));
        public static DataAccess<ProductosBodegaDb> ProductosBodegaRepository => _productosBodegaRepository ?? (_productosBodegaRepository = new DataAccess<ProductosBodegaDb>(_conn));
        public static DataAccess<PortafolioVendedorDb> PortafolioRepository => _portafolioRepository ?? (_portafolioRepository = new DataAccess<PortafolioVendedorDb>(_conn));
        public static DataAccess<ListaPreciosDb> ListaPreciosRepository => _listaPreciosRepository ?? (_listaPreciosRepository = new DataAccess<ListaPreciosDb>(_conn));
        public static DataAccess<ListaPreciosDetalleDb> ListaPreciosDetalleRepository => _listaDetallePreciosRepository ?? (_listaDetallePreciosRepository = new DataAccess<ListaPreciosDetalleDb>(_conn));
        public static DataAccess<CanalDb> CanalPreciosRepository => _canalPreciosRepository ?? (_canalPreciosRepository = new DataAccess<CanalDb>(_conn));
        public static DataAccess<ExcluirCanalDb> ExcluirCanalRepository => _excluirCanalRepository ?? (_excluirCanalRepository = new DataAccess<ExcluirCanalDb>(_conn));
        public static DataAccess<IvaDb> IvaRepository => _ivaRepository ?? (_ivaRepository = new DataAccess<IvaDb>(_conn));
        public static DataAccess<EventoDb> EventoRepository => _eventosRepository ?? (_eventosRepository = new DataAccess<EventoDb>(_conn));
        public static DataAccess<EventoDetalleDb> EventoDetalleRepository => _eventoDetalleRepository ?? (_eventoDetalleRepository = new DataAccess<EventoDetalleDb>(_conn));
        public static DataAccess<MotivoDb> MotivoRepository => _motivoRepository ?? (_motivoRepository = new DataAccess<MotivoDb>(_conn));
        public static DataAccess<GlobalInfoDb> GlobalInfoRepository => _gInfoRepository ?? (_gInfoRepository = new DataAccess<GlobalInfoDb>(_conn));
        public static DataAccess<UsuarioDb> UsuarioRepository => _usuarioRepository ?? (_usuarioRepository = new DataAccess<UsuarioDb>(_conn));
        public static DataAccess<ParametrizarCajaDb> PCajaRepository => _pCajaRepository ?? (_pCajaRepository = new DataAccess<ParametrizarCajaDb>(_conn));
        public static DataAccess<ClientesVisitadosDb> ClientesVisitadosRepository => _cVisitadosRepository ?? (_cVisitadosRepository = new DataAccess<ClientesVisitadosDb>(_conn));
        public static DataAccess<ProductoAlternoDb> ProductoAlternoRepository => _productoAlternoRepository ?? (_productoAlternoRepository = new DataAccess<ProductoAlternoDb>(_conn));
        public static DataAccess<ProductoConjuntoDb> ProductoConjuntoRepository => _productoConjuntoRepository ?? (_productoConjuntoRepository = new DataAccess<ProductoConjuntoDb>(_conn));
        public static DataAccess<ProductoConjuntoDetalleDb> ProductoConjuntoDetalleRepository => _productoConjuntoDetalleRepository ?? (_productoConjuntoDetalleRepository = new DataAccess<ProductoConjuntoDetalleDb>(_conn));
        public static DataAccess<ProductoConjuntoPreciosDb> ProductoConjuntoPreciosRepository => _productoConjuntoPreciosRepository ?? (_productoConjuntoPreciosRepository = new DataAccess<ProductoConjuntoPreciosDb>(_conn));
        public static DataAccess<PedidoComboDb> PedidoComboRepository => _pedidoComboRepository ?? (_pedidoComboRepository = new DataAccess<PedidoComboDb>(_conn));
        public static DataAccess<RegistrosParaServidor> RegistrosParaServidorRepository => _registrosParaServidorRepository ?? (_registrosParaServidorRepository = new DataAccess<RegistrosParaServidor>(_conn));
        public static DataAccess<TipoDocumentoDb> TipoDocumentoRepository => _tDocumentoRepository ?? (_tDocumentoRepository = new DataAccess<TipoDocumentoDb>(_conn));
        public static DataAccess<ClientesNuevosDb> ClientesNuevosRepository => _cNuevosRepository ?? (_cNuevosRepository = new DataAccess<ClientesNuevosDb>(_conn));
        public static DataAccess<ZonaDb> ZonaRepository => _zonaRepository ?? (_zonaRepository = new DataAccess<ZonaDb>(_conn));
        public static DataAccess<UbicacionGeograficaDb> UbicacionRepository => _ubicacionRepository ?? (_ubicacionRepository = new DataAccess<UbicacionGeograficaDb>(_conn));
        public static DataAccess<InformacionDelServicio> InfoServiceRepository => _infoServiceRepository ?? (_infoServiceRepository = new DataAccess<InformacionDelServicio>(_conn));
        public static DataAccess<UltimaPosicionDb> LastLocationRepository => _lastLocationRepository ?? (_lastLocationRepository = new DataAccess<UltimaPosicionDb>(_conn));
        public static DataAccess<GpsVendedor> GpsRepository => _gpsRepository ?? (_gpsRepository = new DataAccess<GpsVendedor>(_conn));
        public static DataAccess<ParametrosSucursal> ParametrosSucursalRepository => _pSucursalRepository ?? (_pSucursalRepository = new DataAccess<ParametrosSucursal>(_conn));

        //Z
        public static DataAccess<ZPedidoDb> ZPedidoRepository => _zPedidoRepository ?? (_zPedidoRepository = new DataAccess<ZPedidoDb>(_conn));
        public static DataAccess<ZPedidoDetalleDb> ZPedidoDetalleRepository => _zPedidoDetalleRepository ?? (_zPedidoDetalleRepository = new DataAccess<ZPedidoDetalleDb>(_conn));
        public static DataAccess<ZClienteDb> ZClienteRepository => _zClienteRepository ?? (_zClienteRepository = new DataAccess<ZClienteDb>(_conn));
        public static DataAccess<ZPedidoComboDb> ZPedidoComboRepository => _zPedidoComboRepository ?? (_zPedidoComboRepository = new DataAccess<ZPedidoComboDb>(_conn));

        //Tabla de prueba
        public static DataAccess<TestModel> PruebaRepo => _pruebaRepository ?? (_pruebaRepository = new DataAccess<TestModel>(_conn));
        #endregion

        public static void ResetSingleton()
        {
            if (_conn != null)
            {
                _conn.Close();
                _conn.Dispose();
                _conn = new SQLiteConnection(DbRoute, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex, false);
            }
            else
            {
                _conn = new SQLiteConnection(DbRoute, SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.FullMutex, false);
            }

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
            _pSucursalRepository = null;

            _zPedidoComboRepository = null;
            _zPedidoDetalleRepository = null;
            _zPedidoRepository = null;
            _zClienteRepository = null;
        }
    }
}
