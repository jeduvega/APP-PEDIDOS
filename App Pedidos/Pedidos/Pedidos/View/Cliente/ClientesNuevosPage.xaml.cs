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
using Pedidos.Sqlite;
using Pedidos.View.CustomCellsTemplate.Cliente;
using Xamarin.Forms;

namespace Pedidos.View.Cliente
{
    public partial class ClientesNuevosPage : BasePage
    {
        #region Variables

        //Variable para acceder a los metodos compartidos de PedidoPage
        private readonly IPedido _pedido;
        

        //Servicios
        private ClienteService _clienteService;
        private ClienteLocalService _clienteLocalService;

        #endregion

        #region Constructor

        public ClientesNuevosPage(IPedido pedido)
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
                        ListaClientesNuevos.ItemsSource = value;
                        ListaClientesNuevos.IsVisible = true;
                        lblResutlContainer.IsVisible = false;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    ListaClientesNuevos.ItemsSource = value;
                    ListaClientesNuevos.IsVisible = false;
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
                var cliente = (ClienteMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                var resp = await _pedido.CargarCliente(cliente);

                if (!resp) return;

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    ListaClientesNuevos.BeginRefresh();

                    if (!ListaClientes.Any())
                    {
                        ListaClientesNuevos.EndRefresh();
                        return;
                    }

                    if (buscador.Text == string.Empty)
                    {
                        ListaClientesNuevos.ItemsSource = ListaClientes.ToList();
                        ListaClientesNuevos.EndRefresh();
                        return;
                    }

                    var busqueda = buscador.Text.Trim();

                    ListaClientesNuevos.ItemsSource = ListaClientes.Where(x =>
                                                                            (x.NombreCompleto.ToLower().Contains(busqueda.ToLower())
                                                                            || x.NoIdentificacion.ToLower().Contains(busqueda.ToLower()))
                                                                          ).ToList();
                    ListaClientesNuevos.EndRefresh();
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", "Ocurrio el siguiente error al realizar la busqueda: " + ex.Message, "Ok");
                SeguimientoDeErrores.AddEntry(ex);
            }
        }

        #endregion

        #region Metodos

        private void InicializarValores()
        {
            ListaClientesNuevos.ItemTemplate = new DataTemplate(typeof(ClienteListCell));
        }

        private async Task IniciarServicios()
        {
            await Task.Run(() =>
            {
                _clienteService = new ClienteService(App.LocalData.Servidor);
                _clienteLocalService = new ClienteLocalService();
            });
        }

        private async Task CargarListaVisitados()
        {
            var clientesNuevos = await _clienteLocalService.CargarClientesNuevos(0);
            ListaClientes = clientesNuevos;
        }

        private async void CargarDatos()
        {
            try
            {
                SetloadingScreen = true;

                InicializarValores();
                await IniciarServicios();
                await CargarListaVisitados();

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
