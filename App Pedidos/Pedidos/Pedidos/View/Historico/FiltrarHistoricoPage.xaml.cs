using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Helpers.Animaciones;
using Pedidos.Helpers.Herramientas;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Sqlite;
using Pedidos.View.Pedido;
using Xamarin.Forms;

namespace Pedidos.View.Historico
{
    public partial class FiltrarHistoricoPage : ContentPage
    {
        #region Variables

        //Servicios
        private readonly RutasService _rutaService;
        private readonly ClienteService _clienteService;
        private readonly ParametrizarLocalService _pLocalService;
        

        private readonly IMasterNavigation _masterNavigation;

        #endregion

        #region Constructor

        public FiltrarHistoricoPage(IMasterNavigation masterNavigation)
        {
            if (!App.LocalData.Servidor) return;

            InitializeComponent();
            
            //Inicializar Servicios
            _rutaService = new RutasService(App.LocalData.Servidor);
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _pLocalService = new ParametrizarLocalService();

            _masterNavigation = masterNavigation;

            BindingContext = this;

            InicializarValores();

            //Task.Run(async () => await CargarDatos());
        }

        #endregion

        #region Propiedades

        private IEnumerable<RutaMovil> _listaRutas;
        public IEnumerable<RutaMovil> ListaRutas
        {
            get => _listaRutas;
            set
            {
                if (value == null) return;
                if (Equals(_listaRutas, value)) return;
                _listaRutas = value;

                CargarComboRutas();
            }
        }

        private IEnumerable<ClienteMovil> _listaClientes;
        public IEnumerable<ClienteMovil> ListaClientes
        {
            get => _listaClientes;
            set
            {
                if (value == null) return;
                if (Equals(_listaClientes, value)) return;
                _listaClientes = value;

                CargarComboClientes();
            }
        }

        public int ClienteId { get; set; }
        public short RutaId { get; set; }

        private bool _setLoadingScreen;
        public bool SetloadingScreen
        {
            get => _setLoadingScreen;
            set
            {
                _setLoadingScreen = value;

                LoadingContainer.IsVisible = value;
                Loading.IsRunning = value;
            }
        }

        #endregion

        #region Eventos

        protected override bool OnBackButtonPressed()
        {
            base.OnBackButtonPressed();

            try
            {
                if (_masterNavigation.PaginaActual.TargetType != typeof(PedidoPage))
                {
                    var homePage = new MasterPage.MenuItem
                    {
                        Title = "Pedidos",
                        IconSource = "ic_assignment_black_24dp",
                        TargetType = typeof(PedidoPage)
                    };

                    _masterNavigation.NavigateTo(homePage);
                    return true;
                }

                if (Device.RuntimePlatform == Device.Android)
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        var result =
                            await
                                DisplayAlert("Alerta", "¿Esta seguro de querer cerrar la aplicación?", "Si",
                                    "No");

                        if (result) DependencyService.Get<IMetodosAndroid>().CloseApp();
                    });
                }
                return true;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return false;
            }
        }

        private async void Filtrar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await FiltrarBusqueda();
                //ReiniciarValores();
            }
            catch (Exception ex)
            {
                //ReiniciarValores();
                await DisplayAlert("Error", "Ocurrio el siguiente error mientras se realizaba la busqueda: " + ex.Message, "Ok");
            }
        }

        private void ClientePicker_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (clientePicker.SelectedIndex == -1)
                {
                    ClienteId = 0;
                    return;
                }

                var picker = (Picker)sender;
                var item = (ClienteMovil)picker.SelectedItem;

                ClienteId = item.ClienteId ?? 0;
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Ha ocurrido el siguiente error al seleccionar el cliente: " + ex.Message, "");
            }
        }

        private void RutaPicker_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rutaPicker.SelectedIndex == -1)
                {
                    RutaId = 0;
                    return;
                }

                var picker = (Picker)sender;
                var item = (RutaMovil)picker.SelectedItem;

                RutaId = item.RutaId;
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", "Ha ocurrido el siguiente error al seleccionar la ruta: " + ex.Message, "");
            }
        }

        private void BorrarClienteSeleccionado_OnTapped(object sender, EventArgs e)
        {
            try
            {
                if (clientePicker.SelectedIndex != -1) clientePicker.SelectedIndex = -1;
                ClienteId = 0;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        private void BorrarRutaSeleccionada_OnTapped(object sender, EventArgs e)
        {
            try
            {
                if (rutaPicker.SelectedIndex != -1) rutaPicker.SelectedIndex = -1;
                RutaId = 0;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        //Cierra el modal de presentacion
        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            await Task.WhenAll(
                AnimarCierreContainer());
            infoContainer.IsVisible = false;
        }

        #endregion

        #region Metodos

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        protected override async void OnAppearing()
        {
            await CargarDatos();
        }

        private async void InicializarValores()
        {
            try
            {
                //if (App.LocalData.AnimacionHistorico)
                //{
                //    seccionContainer.Opacity = 0;
                //    await AnimarInfoContainer();
                //    App.LocalData.AnimacionHistorico = false;
                //    _pLocalService.UpdateConfig(App.LocalData);
                //}
                //else
                //{
                //    seccionContainer.Opacity = 1;
                //}

                SetloadingScreen = true;
                fechaInicialPicker.MaximumDate = DateTime.Now.Date;
                fechaFinPicker.MaximumDate = DateTime.Now.Date;

                fechaInicialPicker.Date = DateTime.Now.Date;
                fechaFinPicker.Date = DateTime.Now.Date;

                clientePicker.SelectedIndex = -1;
                rutaPicker.SelectedIndex = -1;

                ClienteId = 0;
                RutaId = 0;

                await GetRutasVendedor();
                await GetClientesVendedor();
                SetloadingScreen = false;
            }
            catch (Exception ex)
            {
                SetloadingScreen = false;
                await DisplayAlert("Error", $"Ocurrió un error al cargar los datos: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
            
        }

        private async Task CargarDatos()
        {
            try
            {
                await GetRutasVendedor();
                await GetClientesVendedor();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al cargar los datos: {ex.Message}", "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private void CargarComboRutas()
        {
            rutaPicker.Title = "Escoja una ruta";
            rutaPicker.SetBinding(Picker.ItemsSourceProperty, "ListaRutas");
            rutaPicker.ItemDisplayBinding = new Binding("Descripcion");

            rutaPicker.SelectedIndex = -1;
        }

        private void CargarComboClientes()
        {
            clientePicker.Title = "Escoja un cliente";
            clientePicker.SetBinding(Picker.ItemsSourceProperty, "ListaClientes");
            clientePicker.ItemDisplayBinding = new Binding("NombreCompleto");

            clientePicker.SelectedIndex = -1;
        }

        private async Task FiltrarBusqueda()
        {
            if (fechaInicialPicker.Date > fechaFinPicker.Date)
            {
                await DisplayAlert("Alerta", "La fecha inicial no puede ser mayor a la fecha final!", "Ok");
                return;
            }

            var dias = fechaFinPicker.Date - fechaInicialPicker.Date;
            if (dias.Days > 30)
            {
                await DisplayAlert("Alerta", "El rango maximo de dias a consultar no puede ser mayor a 30.", "Ok");
                return;
            }

            var fechaIni = fechaInicialPicker.Date;
            var fechaFin = fechaFinPicker.Date;

            await Navigation.PushAsync(new HistoricoPage(fechaIni, fechaFin, ClienteId, RutaId));
        }

        private void ReiniciarValores()
        {
            ClienteId = 0;
            RutaId = 0;
            rutaPicker.SelectedIndex = -1;
            clientePicker.SelectedIndex = -1;
            fechaInicialPicker.Date = DateTime.Now;
            fechaFinPicker.Date = DateTime.Now;
        }

        private async Task AnimarInfoContainer()
        {
            await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, false);

            //infoContainer.IsVisible = true;
            //await infoContainer.FadeTo(1, 500, Easing.Linear);
            //await imgInformacion.FadeTo(1, 500, Easing.Linear);
            //await imgDialogo.FadeTo(1, 500, Easing.Linear);
        }

        private async Task AnimarCierreContainer()
        {
            await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, true, seccionContainer);

            //await imgDialogo.FadeTo(0, 500, Easing.Linear);
            //await imgInformacion.FadeTo(0, 500, Easing.Linear);
            //await infoContainer.FadeTo(0, 500, Easing.Linear);
            //await seccionContainer.FadeTo(1, 500, Easing.Linear);
            //infoContainer.IsVisible = false;
        }

        #endregion

        #region Consultas

        private async Task GetRutasVendedor()
        {
            var rutas = await _rutaService.CargarRutas(App.LocalData.IdVendedor, 0);
            ListaRutas = rutas;
        }

        private async Task GetClientesVendedor()
        {
            var clientes = await _clienteService.CargarClientes(App.LocalData.IdVendedor, 0);
            ListaClientes = clientes;
        }

        #endregion
    }
}
