using Pedidos.Interface.Portable.Pedidos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Tools;
using Pedidos.View.CustomCellsTemplate.Cliente;
using Pedidos.ViewModel.Clientes;
using Xamarin.Forms;
using Pedidos.Helpers.Herramientas;
using Pedidos.Sqlite;

namespace Pedidos.View.Cliente
{
    public partial class ClientesExtraRutaPage : BasePage
    {
        #region Variables

        private readonly IPedido _pedido;
        

        //Servicios
        private ClienteService _clienteService;

        #endregion

        #region Constructor

        public ClientesExtraRutaPage(IPedido pedido)
        {
            InitializeComponent();

            _pedido = pedido;
            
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
                        ListaClientesExtraRuta.ItemsSource = value;
                        ListaClientesExtraRuta.IsVisible = true;
                        lblResultContainer.IsVisible = false;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    ListaClientesExtraRuta.ItemsSource = value;
                    ListaClientesExtraRuta.IsVisible = false;
                    lblResultContainer.IsVisible = true;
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
                var cliente = (ClienteMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                var resp = await _pedido.CargarCliente(cliente);

                if (!resp) return;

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
                    ListaClientesExtraRuta.BeginRefresh();

                    if (!ListaClientes.Any())
                    {
                        ListaClientesExtraRuta.EndRefresh();
                        return;
                    }

                    if (buscador.Text == string.Empty)
                    {
                        ListaClientesExtraRuta.ItemsSource = ListaClientes.ToList();
                        ListaClientesExtraRuta.EndRefresh();
                        return;
                    }

                    var busqueda = buscador.Text.Trim();

                    ListaClientesExtraRuta.ItemsSource = ListaClientes.Where(x =>
                                                                                (x.NombreCompleto.ToLower().Contains(busqueda.ToLower())
                                                                                || x.NoIdentificacion.ToLower().Contains(busqueda.ToLower()))
                                                                            ).ToList();
                    ListaClientesExtraRuta.EndRefresh();
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", "Ocurrio el siguiente error al realizar la busqueda: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region Metodos

        private async Task IniciarServicios()
        {
            await Task.Run(() =>
            {
                _clienteService = new ClienteService(App.LocalData.Servidor);
            });
        }

        private void InicializarValores()
        {
            ListaClientesExtraRuta.ItemTemplate = new DataTemplate(typeof(ClienteListCell));
        }

        private async void CargarDatos()
        {
            try
            {
                SetloadingScreen = true;

                InicializarValores();
                await IniciarServicios();
                await CargarListaExtraRuta();

                SetloadingScreen = false;
            }
            catch (Exception ex)
            {
                SetloadingScreen = false;
                await DisplayAlert("Error", "Ha ocurrido un error cargando la lista: " + ex.Message, "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private async Task CargarListaExtraRuta()
        {
            var rutaId = GlobalVar.Ruta != null ? GlobalVar.Ruta.RutaId : 0;
            var clientesExtraRuta = await _clienteService.CargarClientesExtraRutas(App.LocalData.IdVendedor, rutaId, 0); ;
            ListaClientes = clientesExtraRuta;
        }

        #endregion

        #region Consultas a Bd

        #endregion
    }
}
