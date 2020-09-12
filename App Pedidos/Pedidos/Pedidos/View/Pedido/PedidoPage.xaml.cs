using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Helpers.Animaciones;
using Pedidos.Helpers.Herramientas;
using Pedidos.Helpers.InformacionGeneral;
using Pedidos.Helpers.Validaciones;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.Interface.Portable.Conexion.Pedidos;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.CustomCellsTemplate.Cliente;
using Pedidos.View.CustomCellsTemplate.Pedidos;
using Pedidos.ViewModel.Pedido;
using Plugin.Connectivity;
using Xamarin.Forms;

namespace Pedidos.View.Pedido
{
    public partial class PedidoPage : BasePage, IPedidos
    {
        #region Variables

        

        //Servicios
        private RutasService _rutaService;
        private RutasLocalService _rutaLocalService;
        private RutasServidorService _rutaServidorService;
        private PedidoService _pedidoService;
        private ClienteService _clienteService;
        private ClienteLocalService _clienteLocalService;
        private PedidoLocalService _pedidoLocalService;
        private ZPedidoLocalService _zPedidoLocalService;
        private static ParametrizarLocalService _pLocalService;
        private RegistrosParaServidorLocalService _registrosParaServidorService;

        #endregion

        #region Constructor

        public PedidoPage()
        {
            InitializeComponent();
            InicializarValores();
        }

        #endregion

        #region Propiedades

        public int RutaId { get; set; }

        private string[] _informacionRuta = new string[7];
        public string[] InformacionRuta
        {
            get { return _informacionRuta; }
            set
            {
                _informacionRuta = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    lblDia.Text = _informacionRuta[0];
                    lblZona.Text = _informacionRuta[1];
                    lblRuta.Text = _informacionRuta[2];
                    lblCliente.Text = _informacionRuta[3];
                    lblCVisitados.Text = _informacionRuta[4];
                    lblCPendientes.Text = _informacionRuta[5];
                    LblCompletionPercent.Text = _informacionRuta[6];
                });

            }
        }

        private double _routeCompletion;
        public double RouteCompletion
        {
            get => _routeCompletion;
            set
            {
                _routeCompletion = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    CompletionPercent.Progress = _routeCompletion;
                });
            }
        }

        private List<PedidoMovil> _listaPedidos;
        public List<PedidoMovil> ListaPedidos
        {
            get { return _listaPedidos; }
            set
            {
                if (Equals(_listaPedidos, value)) return;
                _listaPedidos = value;

                if (!value.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        MensajeLista = "No hay pedidos para mostrar.";
                        MensajeVisible = true;
                        PedidoInfiniteList.IsVisible = false;
                        lblPedidoQty.Text = "0";
                        lblPedidoTotal.Text = "$0";
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    MensajeLista = "";
                    PedidoInfiniteList.ItemsSource = value;
                    MensajeVisible = false;
                    PedidoInfiniteList.IsVisible = true;
                    lblPedidoQty.Text = value.Count.ToString();
                    lblPedidoTotal.Text = "$" + value.Sum(x => x.TotalPedido).ToString("###,##0");
                });


                if (_criterio == 0)
                    _criterio = value.Any() ? value.Min(x => x.Consecutivo) : _criterio;
            }
        }

        private IEnumerable<ClienteMovil> _listaClientesDiarios;
        public IEnumerable<ClienteMovil> ListaClientesDiarios
        {
            get { return _listaClientesDiarios; }
            set
            {
                if (Equals(_listaClientesDiarios, value)) return;
                _listaClientesDiarios = value;

                if (!value.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lblResultCDiariosContainer.IsVisible = true;
                        listaClientesDiarios.IsVisible = false;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    listaClientesDiarios.ItemsSource = value;
                    //listaClientesDiarios.HeightRequest = value.Count() * 60;
                    lblResultCDiariosContainer.IsVisible = false;
                    listaClientesDiarios.IsVisible = true;
                });
            }
        }

        private IEnumerable<ClienteMovil> _listaClientesPendientes;
        public IEnumerable<ClienteMovil> ListaClientesPendientes
        {
            get { return _listaClientesPendientes; }
            set
            {
                if (Equals(_listaClientesPendientes, value)) return;
                _listaClientesPendientes = value;

                if (!value.Any())
                {
                    lblResultCPendientesContainer.IsVisible = true;
                    listaClientesPendientes.IsVisible = false;
                    return;
                }

                listaClientesPendientes.ItemsSource = value;
                //listaClientesPendientes.HeightRequest = value.Count() * 60;

                lblResultCPendientesContainer.IsVisible = false;
                listaClientesPendientes.IsVisible = true;
            }
        }

        private IEnumerable<ClienteMovil> _listaClientesVisitados;
        public IEnumerable<ClienteMovil> ListaClientesVisitados
        {
            get { return _listaClientesVisitados; }
            set
            {
                if (Equals(_listaClientesVisitados, value)) return;
                _listaClientesVisitados = value;

                if (!value.Any())
                {
                    lblResultCVisitadosContainer.IsVisible = true;
                    listaClientesVisitados.IsVisible = false;
                    return;
                }

                listaClientesVisitados.ItemsSource = value;
                //listaClientesVisitados.HeightRequest = value.Count() * 60;

                lblResultCVisitadosContainer.IsVisible = false;
                listaClientesVisitados.IsVisible = true;
            }
        }

        private bool _mensajeVisible;
        public bool MensajeVisible
        {
            get { return _mensajeVisible; }
            set
            {
                _mensajeVisible = value;

                lblResultados.IsVisible = _mensajeVisible;
            }
        }

        private string _mensajeLista;
        public string MensajeLista
        {
            get { return _mensajeLista; }
            set
            {
                _mensajeLista = value;
                lblResultados.Text = _mensajeLista;
            }
        }

        //private bool _btnState;
        //public bool BtnState
        //{
        //    get => _btnState;
        //    set
        //    {
        //        if (Equals(value, _btnState)) return;

        //        _btnState = value;
        //        fabNuevoPedido.IsEnabled = _btnState;
        //    }
        //}

        private bool _loading;
        public bool LoadingIndicator
        {
            get => _loading;
            set
            {
                if (Equals(value, _loading)) return;

                _loading = value;

                LoadingContainer.IsVisible = _loading;
                Loading.IsRunning = _loading;
            }
        }

        private bool loadingPendiente;
        public bool LoadingPendiente
        {
            get => loadingPendiente;
            set
            {
                if (Equals(value, loadingPendiente)) return;

                loadingPendiente = value;

                PendientesLoadingContainer.IsVisible = loadingPendiente;
                PendienteLoading.IsRunning = loadingPendiente;
            }
        }

        private bool loadingVisitado;
        public bool LoadingVisitado
        {
            get => loadingVisitado;
            set
            {
                if (Equals(value, loadingVisitado)) return;

                loadingVisitado = value;

                VisitadosLoadingContainer.IsVisible = loadingVisitado;
                VisitadosLoading.IsRunning = loadingVisitado;
            }
        }

        private bool loadingTotalCliente;
        public bool LoadingTotalCliente
        {
            get => loadingTotalCliente;
            set
            {
                if (Equals(value, loadingTotalCliente)) return;

                loadingTotalCliente = value;

                VisitadosLoadingContainer.IsVisible = loadingTotalCliente;
                VisitadosLoading.IsRunning = loadingTotalCliente;
            }
        }

        public bool MensajeMostrado { get; set; } = false;

        #region Propiedades para los comandos

        private int _criterio;

        #endregion

        #endregion

        #region Eventos

        #region OnClicked

        private async void FechaPedido_DateSelected(object sender, DateChangedEventArgs e)
        {
            try
            {
                LoadingIndicator = true;
                await CargarPedidos();
                LoadingIndicator = false;
            }
            catch (Exception)
            {
                LoadingIndicator = false;
            } 
        }

        private async void NuevoPedido_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await NuevoPedido();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se creaba el nuevo pedido: " + ex.Message, "Ok");
            }
        }

        private async void CerrarModalClientesDiarios_OnClicked(object sender, EventArgs e)
        {
            try
            {
                AnimacionesPedido.AnimarModalListasClientes(new VisualElement[] { ClienteListContainer, clientesDiariosContainer, mainRelativeContainer }, true);
                LimpiarListasClientes();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se cerraba la lista de clientes: " + ex.Message, "Ok");
            }
        }

        private async void CerrarModalClientesPendientes_OnClicked(object sender, EventArgs e)
        {
            try
            {
                AnimacionesPedido.AnimarModalListasClientes(new VisualElement[] { ClienteListContainer, clientesPendientesContainer, mainRelativeContainer }, true);

                LimpiarListasClientes();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se cerraba la lista de clientes: " + ex.Message, "Ok");
            }
        }

        private async void CerrarModalClientesVisitados_OnClicked(object sender, EventArgs e)
        {
            try
            {
                AnimacionesPedido.AnimarModalListasClientes(new VisualElement[] { ClienteListContainer, clientesVisitadosContainer, mainRelativeContainer }, true);

                LimpiarListasClientes();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se cerraba la lista de clientes: " + ex.Message, "Ok");
            }
        }

        private async void Prueba_OnClicked(object sender, EventArgs e)
        {
            try
            {
                var repo = new TestService();
                repo.SaveRecord();

                Device.BeginInvokeOnMainThread(() => { DependencyService.Get<IAndroidToast>().ShowToast("Registro generado"); });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Error al guardar registro de prueba: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region OnTapped

        private async void InfoRuta_OnTapped(object sender, EventArgs e)
        {
            try
            {
                infoRutaContainer.IsVisible = !infoRutaContainer.IsVisible;

                if (infoRutaContainer.IsVisible)
                {
                    await AnimacionesPedido.RotarFlechaInformacionRuta(rotarImg);
                    return;
                }

                await AnimacionesPedido.RotarFlechaInformacionRuta(rotarImg, true);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        private async void TotalClientes_OnTapped(object sender, EventArgs e)
        {
            try
            {
                LoadingTotalCliente = true;
                await Task.Run(() =>
                {
                    AnimacionesPedido.AnimarModalListasClientes(new VisualElement[] { ClienteListContainer, clientesDiariosContainer, mainRelativeContainer });
                });
                await CargarListasClientes(TipoConsulta.TotalClientes);
                LoadingTotalCliente = false;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingTotalCliente = false;
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se abria la lista de clientes: " + ex.Message, "Ok");
            }
        }

        private async void ClientesPendientes_OnTapped(object sender, EventArgs e)
        {
            try
            {
                LoadingPendiente = true;
                await Task.Run(() =>
                {
                    AnimacionesPedido.AnimarModalListasClientes(new VisualElement[] { ClienteListContainer, clientesPendientesContainer, mainRelativeContainer });
                });
                await CargarListasClientes(TipoConsulta.ClientesPendientes);
                LoadingPendiente = false;

            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingPendiente = false;
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se abria la lista de clientes: " + ex.Message, "Ok");
            }
        }

        private async void ClientesVisitados_OnTapped(object sender, EventArgs e)
        {
            try
            {
                LoadingVisitado = true;
                await Task.Run(() =>
                {
                    AnimacionesPedido.AnimarModalListasClientes(new VisualElement[] { ClienteListContainer, clientesVisitadosContainer, mainRelativeContainer });
                });
                await CargarListasClientes(TipoConsulta.ClientesVisitados);
                LoadingVisitado = false;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                LoadingVisitado = false;
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se abría la lista de clientes: " + ex.Message, "Ok");
            }
        }

        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            try
            {
                await AnimarCierreContainer();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se abria la lista de clientes: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region OnItemSelected

        private async void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                var selectedItem = (PedidoMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                await Navigation.PushAsync(new PedidoDetalladoPage(selectedItem));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió un error al cargar el pedido: " + ex.Message, "Ok");
            }
        }

        private async void ClientesDiariosLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error al seleccionar el elemento de la lista" + ex.Message, "Ok");
            }
        }

        private async void ClientesPendientesLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error al seleccionar el elemento de la lista" + ex.Message, "Ok");
            }
        }

        private async void ClientesVisitadosLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrió el siguiente error al seleccionar el elemento de la lista" + ex.Message, "Ok");
            }
        }

        #endregion

        #region OnTextChanged

        private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    if (ListaPedidos == null || !ListaPedidos.Any()) return;

                    PedidoInfiniteList.BeginRefresh();

                    if (MainSearchBar.Text == string.Empty)
                    {
                        PedidoInfiniteList.ItemsSource = ListaPedidos.ToList();
                        PedidoInfiniteList.EndRefresh();
                        return;
                    }

                    var busqueda = MainSearchBar.Text.Trim();

                    PedidoInfiniteList.ItemsSource = ListaPedidos.Where(x => x.PedidoId.ToLower().Contains(busqueda.ToLower()) || x.NombreCliente.ToLower().Contains(busqueda.ToLower())).ToList();
                    PedidoInfiniteList.EndRefresh();
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", "Ocurrio el siguiente error al realizar la busqueda: " + ex.Message, "Ok");
            }
        }

        #endregion

        #endregion

        #region Metodos

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var task = CargarDatos();
        }

        protected override bool OnBackButtonPressed()
        {
            try
            {
                if (ClienteListContainer.IsVisible)
                {
                    AnimacionesPedido.AnimarModalProductos(new VisualElement[] { ClienteListContainer, mainRelativeContainer }, true);
                    return true;
                }

                return base.OnBackButtonPressed();
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return false;
            }
        }

        private async void InicializarValores()
        {
            try
            {
                //Inicializar Lista
                PedidoInfiniteList.ItemTemplate = new DataTemplate(typeof(PedidoListCell));
                listaClientesDiarios.ItemTemplate = new DataTemplate(typeof(ClienteListCell));
                listaClientesVisitados.ItemTemplate = new DataTemplate(typeof(ClienteListCell));
                listaClientesPendientes.ItemTemplate = new DataTemplate(typeof(ClienteListCell));
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrio un error inicializando los datos: " + ex.Message, "Ok");
            }

        }

        private async Task CargarDatos()
        {
            try
            {
                LoadingIndicator = true;
                IniciarServicios();

                var task = CargarPedidos();
                await GetInfoRutaVendedor();
                await GetRutaDiaria();
                var task1 = CargarInfoRuta();

                if (!fabNuevoPedido.IsEnabled)
                {
                    fabNuevoPedido.IsEnabled = true;
                }

                LoadingIndicator = false;
            }
            catch (Exception ex)
            {
                LoadingIndicator = false;
                fabNuevoPedido.IsEnabled = false;
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrio un error al cargar los datos:\n{ex.Message}", "Ok");
            }
        }

        private void IniciarServicios()
        {
            //Servicios
            _rutaService = new RutasService(App.LocalData.Servidor);
            _pedidoService = new PedidoService(App.LocalData.Servidor);
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _pedidoLocalService = new PedidoLocalService();
            _zPedidoLocalService = new ZPedidoLocalService();
            _pLocalService = new ParametrizarLocalService();
            _rutaLocalService = new RutasLocalService();
            _rutaServidorService = new RutasServidorService();
            _clienteLocalService = new ClienteLocalService();
            _registrosParaServidorService = new RegistrosParaServidorLocalService();
        }

        private async Task CargarInfoRuta()
        {
            await ActualizarDatosRuta(GlobalVar.DiaActual, GlobalVar.Ruta);

            if (GlobalVar.Ruta == null)
            {
                if (!MensajeMostrado)
                {
                    DependencyService.Get<IAndroidToast>().ShowToast("No hay ruta asignada para el dia de hoy.");
                    MensajeMostrado = true;
                }
            }
        }

        private async Task CargarPedidos()
        {
            var pedidos = await _pedidoLocalService.CargarPedidos(App.LocalData.IdVendedor, date: fechaPedido.Date);
            ListaPedidos = pedidos;
        }

        public async Task ActualizarDatosRuta(int diaRuta, RutaMovil ruta, bool externalCall = false)
        {
            var diaActual = GeneralInfo.GetDia(diaRuta);

            if (ruta == null)
            {
                var listaInformacion = new List<string>
                    {
                        diaActual,
                        "No hay ruta asignada para hoy",
                        "No hay ruta asignada para hoy",
                        "0 Clientes",
                        "0 Visitados",
                        "0 Pendientes",
                        "0%"
                    };

                RouteCompletion = 0;
                InformacionRuta = listaInformacion.ToArray();

                return;
            }

            var conteoClientes = await _clienteService.GetConteoClientes(App.LocalData.IdVendedor, ruta.RutaId);
            double porcentajeRuta = conteoClientes.ClientesVisitados == 0 ? 0 : conteoClientes.ClientesVisitados / (double)conteoClientes.TotalClientes;

            var per = (porcentajeRuta * 100).ToString();

            if (porcentajeRuta > 0 && porcentajeRuta < 1)
            {
                per = (porcentajeRuta * 100).ToString("##.0");
            }
            else if (porcentajeRuta == 1)
            {
                per = (porcentajeRuta * 100).ToString("##0");
            }

            var lstInformacion = new List<string>
                {
                   diaActual,
                   ruta.ZonaDescripcion,
                   ruta.Descripcion,
                   conteoClientes.TotalClientes + " Cliente(s) Total(es).",
                   conteoClientes.ClientesVisitados + " Visitado(s).",
                   conteoClientes.Pendientes + " Pendiente(s).",
                   per + "%"
                };

            RouteCompletion = porcentajeRuta;
            InformacionRuta = lstInformacion.ToArray();

        }

        private async Task NuevoPedido()
        {
            if (!App.LocalData.Servidor && !CheckLocalData.CheckClientes())
            {
                await DisplayAlert("Alerta", "Debe descargar datos antes de trabajar en contexto local", "Ok");
                return;
            }

            if (App.LocalData.Servidor && CheckLocalData.CheckRegistrosXProcesar())
            {
                await DisplayAlert("Alerta", "Hay registros locales pendientes por subir.\nDirijase a Configuración y suba los registros pendientes antes de trabajar en modo servidor", "Ok");
                return;
            }

            await Navigation.PushAsync(new NuevoPedidoPage());
        }

        //Actualizar la lista de pedidos
        public async Task RefreshPedidos()
        {
            await CargarInfoRuta();
        }

        private async Task CargarListasClientes(TipoConsulta tipo)
        {
            var clientes = await GetListaClientes(0, tipo);

            switch (tipo)
            {
                case TipoConsulta.TotalClientes:

                    ListaClientesDiarios = clientes;
                    break;

                case TipoConsulta.ClientesPendientes:
                    ListaClientesPendientes = clientes;
                    break;

                case TipoConsulta.ClientesVisitados:
                    ListaClientesVisitados = clientes;
                    break;
            }
        }

        private async Task<List<ClienteMovil>> GetListaClientes(int criterio, TipoConsulta tipoConsulta)
        {
            var ruta = GlobalVar.Ruta;

            if (ruta == null)
            {
                return new List<ClienteMovil>();
            }

            switch (tipoConsulta)
            {
                case TipoConsulta.TotalClientes:

                    var clientesTotales = await _clienteService.GetClientesRuta(App.LocalData.IdVendedor, ruta.RutaId);
                    return clientesTotales.Select(x => x.Cliente).ToList();


                case TipoConsulta.ClientesVisitados:

                    var clientesVisitados = await _clienteService.CargarClientesVisitados(0);
                    return clientesVisitados;


                case TipoConsulta.ClientesPendientes:
                    var clientesPendientes = await _clienteService.CargarClientesPendientes(ruta.RutaId);
                    return clientesPendientes;

            }

            return new List<ClienteMovil>();
        }

        private void LimpiarListasClientes()
        {
            ListaClientesDiarios = new List<ClienteMovil>();
            ListaClientesPendientes = new List<ClienteMovil>();
            ListaClientesVisitados = new List<ClienteMovil>();
        }

        private async Task AnimarInfoContainer()
        {
            //await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, false);
        }

        private async Task AnimarCierreContainer()
        {
            //await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, true, mainRelativeContainer);
        }

        //Trae en una tupla el nombre de la ruta y la zona del idruta consultado
        private async Task<Tuple<string, string>> GetRutaDescripcion(short rutaId)
        {
            var infoRuta = await _rutaLocalService.GetInfoRuta(rutaId);
            return infoRuta;
        }

        //Obtiene la informacion de la ruta diaria
        private async Task GetInfoRutaVendedor()
        {
            //Validacion para las rutas, solo aplica para los usuarios diferentes del default(VentasDiarias)
            if (!App.LocalData.Servidor && App.LocalData.IdVendedor != 1)
            {
                var rutasLocal = await _rutaLocalService.CargarRutas(App.LocalData.IdVendedor, 0);

                if (!rutasLocal.Any())
                {
                    await Application.Current.MainPage.DisplayAlert("Alerta", "No posee rutas guardadas localmente.\nDescargue datos ó cambie el contexto de trabajo a Servidor y verifique sus rutas online.", "Ok");
                    return;
                }

                return;
            }

            var rutasServidor = await _rutaServidorService.CargarRutas(App.LocalData.IdVendedor, 0);

            if (!rutasServidor.Any())
            {
                if (App.LocalData.IdVendedor != 1)
                    await Application.Current.MainPage.DisplayAlert("Alerta", "No posee rutas asignadas, contacte con el personal administrativo.", "Ok");
            }
        }

        private async Task GetRutaDiaria()
        {
            var ruta = await GetRutaActual();
            GlobalVar.Ruta = ruta;
        }

        private async Task<RutaMovil> GetRutaActual()
        {
            var actualDay = (short)DiasDeSemana.ConvertirDay(DateTime.Now.DayOfWeek);
            GlobalVar.DiaActual = actualDay;

            var ruta = await _rutaService.CargarRuta(App.LocalData.IdVendedor, actualDay);

            return ruta;
        }

        private async Task GetListaClientesDiarios(int idRuta)
        {
            if (idRuta == 0)
            {
                GlobalVar.ClientesDiarios = new List<ClientesRutasMovil>();
                return;
            }

            var clientesDiarios = await _clienteService.GetClientesRuta(App.LocalData.IdVendedor, idRuta);
            GlobalVar.ClientesDiarios = clientesDiarios;
        }

        #endregion

        #region Comandos

        #endregion

        #region Metodos de los comandos

        //private async Task LoadMoreData()
        //{
        //    if (IsBusy) return;

        //    IsBusy = true;

        //    try
        //    {
        //        var lstPedidos = await _pedidoLocalService.CargarPedidos(App.LocalData.IdVendedor, _criterio);

        //        AgregarItemsLista(lstPedidos);

        //        _criterio = lstPedidos.Any() ? lstPedidos.Min(x => x.Consecutivo) : _criterio;
        //    }
        //    catch (Exception ex)
        //    {
        //        // ignored
        //    }

        //    IsBusy = false;
        //}

        //private void AgregarItemsLista(List<PedidoMovil> pedidos)
        //{
        //    if (!pedidos.Any())
        //    {
        //        DependencyService.Get<IAndroidToast>().ShowToast("No hay mas pedidos para mostrar");
        //        return;
        //    }

        //    foreach (var pedido in pedidos)
        //    {
        //        ListaPedidos.Add(pedido);
        //    }
        //}

        //private async void PedidoInfiniteList_ItemAppearing(object sender, ItemVisibilityEventArgs e)
        //{
        //    var ultimoPedido = (PedidoMovil)e.Item;
        //    if (_criterio > 0)
        //    {
        //        if (ultimoPedido.Consecutivo == _criterio)
        //        {
        //            await LoadMoreData();
        //        }
        //    }
        //}

        //private ObservableCollection<PedidoMovil> ListToObservable(List<PedidoMovil> lista)
        //{
        //    var listaObservable = new ObservableCollection<PedidoMovil>();

        //    foreach (var item in lista)
        //    {
        //        var a = lista.Select(x => new PedidoMovil
        //        {
        //            PedidoId = x.PedidoId,
        //            Consecutivo = x.Consecutivo,
        //            IdCliente = x.IdCliente,
        //            NombreCliente = x.NombreCliente,
        //            RutaId = x.RutaId,
        //            MotivoId = x.MotivoId,
        //            VendedorId = x.VendedorId,
        //            Procesado = x.Procesado,
        //            Observacion = x.Observacion,
        //            FechaPedido = x.FechaPedido,
        //            TotalPedido = x.TotalPedido,
        //            BodegaId = x.BodegaId,
        //            CentroDeCostoId = x.CentroDeCostoId,
        //            EmpresaId = x.EmpresaId,
        //            IdEquipo = x.IdEquipo,
        //            TotalIva = x.TotalIva,
        //            TotalUtilidad = x.TotalUtilidad,
        //            UsuarioId = x.UsuarioId,
        //            PedidoDetalle = x.PedidoDetalle
        //        }).ToList();

        //        listaObservable.Add(item);
        //    }


        //    return listaObservable;
        //}

        #endregion
    }
}
