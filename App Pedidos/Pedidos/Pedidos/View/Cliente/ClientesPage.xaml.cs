using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Helpers.Animaciones;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.Interface.Portable.Clientes;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Sqlite;
using Pedidos.View.CustomCellsTemplate.Cliente;
using Pedidos.View.MasterPage;
using Pedidos.View.Pedido;
using Xamarin.Forms;

namespace Pedidos.View.Cliente
{
    public partial class ClientesPage : BasePage, IClientes
    {
        #region Variables

        private readonly IMasterNavigation _masterNavigation;
        private readonly ClienteService _clienteService;
        private readonly ParametrizarLocalService _pLocalService;
        
        private int _criterio;

        #endregion

        #region Constructor

        public ClientesPage(IMasterNavigation masterNavigation)
        {
            InitializeComponent();
            
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _pLocalService =new ParametrizarLocalService();
            _masterNavigation = masterNavigation;
            _criterio = 0;

            InicializarValores();
        }

        #endregion

        #region Propiedades

        private ObservableCollection<ClienteMovil> _listaClientes;
        public ObservableCollection<ClienteMovil> ListaClientes
        {
            get { return _listaClientes; }
            set
            {
                if (Equals(_listaClientes, value)) return;
                _listaClientes = value;

                if (!value.Any())
                {
                    lblResultContainer.IsVisible = true;
                    lst_InfiniteListView.IsVisible = false;
                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    lst_InfiniteListView.ItemsSource = value;
                    lst_InfiniteListView.HeightRequest = value.Count() * 40;

                    lblResultContainer.IsVisible = false;
                    lst_InfiniteListView.IsVisible = true;
                });

                if (_criterio == 0)
                    _criterio = value.Any() ? value.Min(x => x.ClienteId ?? 0) : _criterio;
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

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            //await CargarDatosLista();
        }

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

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

        private void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null) return;
            var clienteMovil = (ClienteMovil)e.SelectedItem;
            ((ListView)sender).SelectedItem = null;

            Navigation.PushAsync(new InfoClientePage(clienteMovil));
        }

        private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //DependencyService.Get<IAndroidToast>().ShowToast("Se envió " + MainSearchBar.Text);


                if (!ListaClientes.Any())
                {
                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    UpdateLista = false;
                    lst_InfiniteListView.BeginRefresh();

                    var listaBackup = ListaClientes.ToList();

                    if (MainSearchBar.Text == string.Empty)
                    {
                        ListaClientes = ListToObservable(listaBackup);
                        lst_InfiniteListView.EndRefresh();
                        return;
                    }

                    var busqueda = MainSearchBar.Text.Trim();

                    lst_InfiniteListView.ItemsSource = ListaClientes.Where(x => x.NombreCompleto != null && (x.NombreCompleto.ToLower().Contains(busqueda.ToLower())
                                                                                                          || x.Alias.ToLower().Contains(busqueda.ToLower()))).ToList();

                    lst_InfiniteListView.EndRefresh();
                    UpdateLista = true;
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        private async void BtnNuevoCliente_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await Navigation.PushAsync(new NuevoClientePage(this));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            await Task.WhenAll(
                AnimarCierreContainer());
            infoContainer.IsVisible = false;
        }

        #endregion

        #region Metodos

        private async void InicializarValores()
        {
            try
            {
                //if (App.LocalData.AnimacionClientes)
                //{
                //    mainRelativeContainer.Opacity = 0;
                //    await AnimarInfoContainer();
                //    App.LocalData.AnimacionClientes = false;
                //    _pLocalService.UpdateConfig(App.LocalData);
                //}
                //else
                //{
                //    mainRelativeContainer.Opacity = 1;
                //}

                SetloadingScreen = true;
                lst_InfiniteListView.ItemTemplate = new DataTemplate(typeof(ClienteListCell));
                lst_InfiniteListView.RefreshCommand = RefreshListCommand;

                var lista = await GetListaClientes();
                ListaClientes = new ObservableCollection<ClienteMovil>(lista);
                SetloadingScreen = false;
            }
            catch (HttpRequestException httpEx)
            {
                SetloadingScreen = false;
                ListaClientes = null;
                await DisplayAlert("Error", $"{httpEx.Message}", "Ok");
            }
            catch (Exception ex)
            {
                SetloadingScreen = false;
                ListaClientes = null;
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async Task CargarDatosLista()
        {
            try
            {
                var lista = await GetListaClientes();
                ListaClientes = new ObservableCollection<ClienteMovil>(lista);
            }
            catch (HttpRequestException httpEx)
            {
                SetloadingScreen = false;
                ListaClientes = null;
                await DisplayAlert("Error", $"{httpEx.Message}", "Ok");
            }
            catch (Exception ex)
            {
                SetloadingScreen = false;
                ListaClientes = null;
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private async Task AnimarInfoContainer()
        {
            await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, false);
        }

        private async Task AnimarCierreContainer()
        {
            await AnimacionesGenerales.AnimarInfoContainer(new VisualElement[] { infoContainer, imgInformacion, imgDialogo }, true, mainRelativeContainer);
        }

        //Metodos para el comando RefreshList
        private async Task ActualizarLista()
        {
            try
            {
                if (!UpdateLista) return;
                var clientes = await GetListaClientes();
                ListaClientes = ListToObservable(clientes);

                lst_InfiniteListView.EndRefresh();
            }
            catch (Exception ex)
            {
                lst_InfiniteListView.EndRefresh();
                await
                    DisplayAlert("Error", "Ocurrio el siguiente error mientras refrescaba la lista: " + ex.Message, "Ok");
            }

        }

        #endregion

        #region Metodos de interfaz

        public async Task ActualizarListaClientes()
        {
            var clientesActualizados = await GetListaClientes();
            ListaClientes = ListToObservable(clientesActualizados);
            DependencyService.Get<IAndroidToast>().ShowToast("Lista de clientes actualizada!");
        }

        #endregion

        #region Consultas

        private async Task<List<ClienteMovil>> GetListaClientes()
        {
            var clientes = await _clienteService.CargarClientes(App.LocalData.IdVendedor, 0);
            return clientes;
        }

        #endregion

        #region Metodos para la lista

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var lstClientes = await _clienteService.CargarClientes(App.LocalData.IdVendedor, _criterio);

                AgregarItemsLista(lstClientes);

                _criterio = lstClientes.Any() ? lstClientes.Min(x => x.ClienteId ?? 0) : _criterio;
            }
            catch (Exception ex)
            {
                // ignored
            }

            IsBusy = false;
        }

        private void AgregarItemsLista(List<ClienteMovil> clientes)
        {
            if (!clientes.Any())
            {
                DependencyService.Get<IAndroidToast>().ShowToast("No hay mas pedidos para mostrar");
                return;
            }

            foreach (var cliente in clientes)
            {
                ListaClientes.Add(cliente);
            }
        }

        private ObservableCollection<ClienteMovil> ListToObservable(List<ClienteMovil> lista)
        {
            var listaObservable = new ObservableCollection<ClienteMovil>();

            if (lista == null) return listaObservable;

            foreach (var item in lista)
            {
                var a = lista.Select(x => new ClienteMovil
                {
                    ClienteId = x.ClienteId,
                    TipoDocumento = x.TipoDocumento,
                    NoIdentificacion = x.NoIdentificacion,
                    NombreCompleto = x.NombreCompleto,
                    PrimerNombre = x.PrimerNombre,
                    PrimerApellido = x.PrimerApellido,
                    Direccion = x.Direccion,
                    Telefono = x.Telefono,
                    Email = x.Email,
                    PaisId = x.PaisId,
                    DepartamentoId = x.DepartamentoId,
                    CiudadId = x.CiudadId,
                    BarrioId = x.BarrioId,
                    CiudadExpedicionId = x.CiudadExpedicionId,
                    FechaNacimiento = x.FechaNacimiento,
                    TipoPersonaId = x.TipoPersonaId,
                    RegimenId = x.RegimenId,
                    TipoContribuyenteId = x.TipoContribuyenteId,
                    AplicaDpc = x.AplicaDpc,
                    UsaDatos = x.UsaDatos,
                    CanalId = x.CanalId,
                    FechaInicioCanal = x.FechaInicioCanal,
                    FechaFinCanal = x.FechaFinCanal,
                    ListaId = x.ListaId,
                    FechaInicioLista = x.FechaInicioLista,
                    FechaFinLista = x.FechaFinLista,
                    Alias = x.Alias
                }).ToList();

                listaObservable.Add(item);
            }


            return listaObservable;
        }

        #endregion

        #region Comandos

        private Command _refreshListCommand;
        public ICommand RefreshListCommand => _refreshListCommand ?? (_refreshListCommand = new Command(async () => await ActualizarLista()));

        #endregion
    }
}
