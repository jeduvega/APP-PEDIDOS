using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Helpers.Herramientas;
using Pedidos.Interface.Portable.Pedidos;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.CustomCellsTemplate.Cliente;
using Xamarin.Forms;

namespace Pedidos.View.Cliente
{
    public partial class ClientesRutaDiariaPage : BasePage
    {
        #region Variables

        //Servicios

        private ClienteService _clienteService;
        private IPedido _pedido;
        private SyncServidorService _syncService;
        private ParametrizarLocalService configLocalService;

        #endregion

        #region Constructor

        public ClientesRutaDiariaPage(IPedido pedido)
        {
            InitializeComponent();
            _pedido = pedido;


            //CargarDatos();
        }

        #endregion

        #region Propiedades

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

        private IEnumerable<ClienteMovil> _listaClientes = new List<ClienteMovil>();

        public IEnumerable<ClienteMovil> ListaClientes
        {
            get { return _listaClientes; }
            set
            {
                if (Equals(_listaClientes, value)) return;
                _listaClientes = value;

                if (value.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        ListaClientesDiarios.ItemsSource = value;
                        ListaClientesDiarios.IsVisible = true;
                        lblResutlContainer.IsVisible = false;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    ListaClientesDiarios.ItemsSource = value;
                    ListaClientesDiarios.IsVisible = false;
                    lblResutlContainer.IsVisible = true;
                });
            }
        }

        #endregion

        #region Eventos

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarDatos();
        }

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private async void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                var c = (ClienteMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                var exigeOrden = App.LocalData.Servidor ? await _syncService.CheckExigeOrden() : await configLocalService.CheckExigeOrden();

                if (exigeOrden)
                {
                    await DisplayAlert("Alerta", "No se puede seleccionar clientes de esta lista cuando está activo el cargado automatico de clientes.", "Ok");
                    return;
                }

                var res = await _pedido.CargarCliente(c);
                if (!res) return;

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    ListaClientesDiarios.BeginRefresh();

                    if (!ListaClientes.Any())
                    {
                        ListaClientesDiarios.EndRefresh();
                        return;
                    }

                    if (buscador.Text == string.Empty)
                    {
                        ListaClientesDiarios.ItemsSource = ListaClientes.ToList();
                        ListaClientesDiarios.EndRefresh();
                        return;
                    }

                    var busqueda = buscador.Text.Trim();

                    ListaClientesDiarios.ItemsSource = ListaClientes.Where(x =>
                                                                            (x.NombreCompleto.ToLower().Contains(busqueda.ToLower())
                                                                            || x.NoIdentificacion.ToLower().Contains(busqueda.ToLower()))
                                                                          ).ToList();
                    ListaClientesDiarios.EndRefresh();
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", "Ocurrio el siguiente error al realizar la busqueda: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region Metodos

        private void InicializarValores()
        {
            ListaClientesDiarios.ItemTemplate = new DataTemplate(typeof(ClienteDiarioListCell));
        }

        private async Task IniciarServicios()
        {
            await Task.Run(() =>
            {
                _clienteService = new ClienteService(App.LocalData.Servidor);
                _syncService = new SyncServidorService();
                configLocalService = new ParametrizarLocalService();
            });
        }

        private async Task CargarListaDiaria()
        {
            var ruta = GlobalVar.Ruta;

            if (ruta == null)
            {
                ListaClientes = new List<ClienteMovil>();
                return;
            }

            var clientesDiarios = await _clienteService.GetClientesRuta(App.LocalData.IdVendedor, ruta.RutaId);
            ListaClientes = clientesDiarios.Select(x => x.Cliente).ToList();
        }

        private async void CargarDatos()
        {
            try
            {
                SetloadingScreen = true;

                InicializarValores();
                await IniciarServicios();
                await CargarListaDiaria();

                SetloadingScreen = false;
            }
            catch (Exception ex)
            {
                SetloadingScreen = false;
                await DisplayAlert("Error", "Ha ocurrido un error cargando la lista: " + ex.Message, "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        #endregion

        #region Consultas a Bd

        #endregion
    }
}
