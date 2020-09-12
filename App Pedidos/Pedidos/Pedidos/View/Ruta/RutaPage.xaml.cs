using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Helpers.Animaciones;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Sqlite;
using Pedidos.View.CustomCellsTemplate.Rutas;
using Pedidos.View.Pedido;
using Pedidos.ViewModel.Rutas;
using Xamarin.Forms;

namespace Pedidos.View.Ruta
{
    public partial class RutaPage : BasePage
    {
        #region Variables

        
        private readonly IMasterNavigation _masterNavigation;
        private readonly RutasService _rutasService;
        private readonly ParametrizarLocalService _pLocalService;

        #endregion

        #region Constructor

        public RutaPage(IMasterNavigation masterNavigation)
        {
            InitializeComponent();

            
            //Servicios
            _rutasService = new RutasService(App.LocalData.Servidor);
            _pLocalService = new ParametrizarLocalService();
            _masterNavigation = masterNavigation;

            InicializarValores();
            //CargarDatos();
        }

        #endregion

        #region Propiedades

        private IEnumerable<RutaMovil> _rutas;
        public IEnumerable<RutaMovil> Rutas
        {
            get { return _rutas; }
            set
            {
                if (value == null)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lblResultContainer.IsVisible = true;
                        RutasInfiniteList.IsVisible = false;
                    });

                    return;
                }

                if (Equals(_rutas, value)) return;
                _rutas = value;

                if (!_rutas.Any())
                {
                    Device.BeginInvokeOnMainThread(() => 
                    {
                        lblResultContainer.IsVisible = true;
                        RutasInfiniteList.IsVisible = false;
                    });
                    
                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    RutasInfiniteList.ItemsSource = value;
                    RutasInfiniteList.HeightRequest = value.Count() * 40;
                    lblResultContainer.IsVisible = false;
                    RutasInfiniteList.IsVisible = true;
                });
            }
        }

        public bool UpdateLista { get; set; } = true;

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

        private async void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                var selectedRuta = (RutaMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                await Navigation.PushAsync(new RutaDetalladaPage(selectedRuta));

                //DependencyService.Get<IAndroidToast>().ShowToast("Id ruta: " + selectedRuta.RutaId);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ha ocurrido el siguiente error al seleccionar la ruta de la lista: " + ex.Message, "Ok");
            }

        }

        private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!Rutas.Any())
                {
                    RutasInfiniteList.EndRefresh();
                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    UpdateLista = false;
                    RutasInfiniteList.BeginRefresh();

                    if (MainSearchBar.Text == string.Empty)
                    {
                        RutasInfiniteList.ItemsSource = Rutas.ToList();
                        RutasInfiniteList.EndRefresh();
                        return;
                    }

                    var busqueda = MainSearchBar.Text.Trim();

                    RutasInfiniteList.ItemsSource = Rutas.Where(x => x.Descripcion.ToLower().Contains(busqueda.ToLower())).ToList();
                    RutasInfiniteList.EndRefresh();
                    UpdateLista = true;
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", "Ocurrio el siguiente error al realizar la busqueda: " + ex.Message, "Ok");
            }
        }

        //Cierra la pantalla modal informativa
        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            await Task.WhenAll(
                AnimarCierreContainer());
            infoContainer.IsVisible = false;
        }

        #endregion

        #region Metodos

        protected override void OnAppearing()
        {
            base.OnAppearing();
            //CargarDatos();
        }

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private async void InicializarValores()
        {
            try
            {
                //if (App.LocalData.AnimacionRutas)
                //{
                //    stackMainLayout.Opacity = 0;
                //    await AnimarInfoContainer();
                //    App.LocalData.AnimacionRutas = false;
                //    _pLocalService.UpdateConfig(App.LocalData);
                //}
                //else
                //{
                //    stackMainLayout.Opacity = 1;
                //}

                SetloadingScreen = true;
                RutasInfiniteList.ItemTemplate = new DataTemplate(typeof(RutaListCell));
                RutasInfiniteList.RefreshCommand = RefreshListCommand;

                var rutas = await GetListaRutas(0);
                Rutas = rutas;
                SetloadingScreen = false;
            }
            catch (HttpRequestException httpEx)
            {
                Rutas = null;
                await DisplayAlert("Error", $"{httpEx.Message}", "Ok");
            }
            catch (Exception ex)
            {
                Rutas = null;
                await DisplayAlert("Error", "Ha Ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void CargarDatos()
        {
            try
            {
                var rutas = await GetListaRutas(0);
                Rutas = rutas;
            }
            catch (HttpRequestException httpEx)
            {
                Rutas = null;
                await DisplayAlert("Error", $"{httpEx.Message}", "Ok");
            }
            catch (Exception ex)
            {
                Rutas = null;
                await DisplayAlert("Error", "Ha Ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async Task AnimarInfoContainer()
        {
            await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, false);
        }

        private async Task AnimarCierreContainer()
        {
            await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, true, stackMainLayout);
        }
        
        //Metodos para el comando RefreshList
        private async Task ActualizarLista()
        {
            try
            {
                if (!UpdateLista) return;
                var rutas = await _rutasService.CargarRutas(App.LocalData.IdVendedor, 0);
                Rutas = rutas;

                RutasInfiniteList.EndRefresh();
            }
            catch (Exception ex)
            {
                RutasInfiniteList.EndRefresh();
                await
                    DisplayAlert("Error", "Ocurrio el siguiente error mientras refrescaba la lista: " + ex.Message, "Ok");
            }

        }

        #endregion

        #region Consultas a Bd

        private async Task<List<RutaMovil>> GetListaRutas(int criterio)
        {
            var a = UnitOfWorkGlobal.RutasRepository.Get();
            var rutas = await _rutasService.CargarRutas(App.LocalData.IdVendedor, criterio);
            return rutas;
        }

        #endregion

        #region Comnados

        private Command _refreshListCommand;

        public ICommand RefreshListCommand => _refreshListCommand ?? (_refreshListCommand = new Command(async () => await ActualizarLista()));

        #endregion
    }
}
