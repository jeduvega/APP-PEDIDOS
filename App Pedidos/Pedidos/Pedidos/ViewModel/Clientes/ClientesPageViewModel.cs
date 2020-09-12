using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Conexion.Clientes;
using Pedidos.Model.AppModels;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels.Combos;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.Cliente;
using Plugin.Connectivity;
using Xamarin.Forms;
using Plugin.Connectivity.Abstractions;

namespace Pedidos.ViewModel.Clientes
{
    public class ClientesPageViewModel : ChangesNotification
    {
        #region Constructor

        public ClientesPageViewModel()
        {
            //_clienteService = new ClienteService(App.LocalData.Servidor);
            _comboService = new ComboService(App.LocalData.Servidor);
            _zClienteService = new ZClienteLocalService();

            ListaClientes = new ObservableCollection<ClienteMovil>();

            SearchCommand = new Command(obj =>
            {
                FiltrarBusqueda(obj);
            });


            //Device.BeginInvokeOnMainThread(async () =>
            //{
            //    await LoadData();
            //});

            CargarLista();
        }
        #endregion

        #region Variables y propiedades

        // Variables
        private bool _isBusy;
        private int _nroItems;
        private List<ClienteMovil> _clientList;

        //Servicios
        private static ClienteService _clienteService;
        private static ComboService _comboService;
        private static ZClienteLocalService _zClienteService;

        private readonly ClienteMovil _cliente = new ClienteMovil();
        #endregion

        #region Variables para Binding

        #region CargarLista
        public ObservableCollection<ClienteMovil> ListaClientes { get; set; }
        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        #endregion

        //Mensaje para lista vacia
        private string _mensajeLista;
        private bool _msgVisibility;
        private bool _listVisibility;
        private string _searchText;

        public string MensajeLista
        {
            get { return _mensajeLista; }
            set
            {
                if (_mensajeLista == value) return;

                _mensajeLista = value;
                OnPropertyChanged();
            }
        }

        public bool MsgVisibility
        {
            get { return _msgVisibility; }
            set
            {
                if (_msgVisibility == value) return;

                _msgVisibility = value;
                OnPropertyChanged();
            }
        }
        public bool ListVisibility
        {
            get { return _listVisibility; }
            set
            {
                if (_listVisibility == value) return;

                _listVisibility = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get { return _searchText; }
            set
            {
                if (_searchText == value) return;

                _searchText = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Comandos

        // Cargar listas
        private DelegateCommandAsync _loadCommand;
        private DelegateCommandAsync _loadMoreCommand;
        private DelegateCommand _nuevoClienteCommand;

        public ICommand LoadCommand => _loadCommand ?? (_loadCommand = new DelegateCommandAsync(LoadCommandExecute));
        public ICommand LoadMoreItemsCommand => _loadMoreCommand ?? (_loadMoreCommand = new DelegateCommandAsync(LoadMoreCommandExecute));
        public ICommand NuevoClienteCommand => _nuevoClienteCommand ?? (_nuevoClienteCommand = new DelegateCommand(NuevoCliente));
        public ICommand SearchCommand { get; private set; }

        #endregion

        #region Metodos

        #region Cargar Listas
        private async Task LoadCommandExecute()
        {
            await LoadData();
        }

        private async Task LoadMoreCommandExecute()
        {
            await LoadMoreData();
        }

        private void AddCliente(IEnumerable<ClienteMovil> clientes)
        {
            foreach (var cliente in clientes)
            {
                ListaClientes.Add(cliente);
            }
        }

        private void LoadClientes(List<ClienteMovil> clientes)
        {
            ListaClientes.Clear();
            foreach (var item in clientes)
            {
                ListaClientes.Add(item);
            }
        }

        private async Task LoadData()
        {
            if (IsBusy) return;

            IsBusy = true;

            var clients = new List<ClienteMovil>();

            try
            {
                clients = await GetListaClientes(0);
                LoadClientes(clients);
                //_nroItems = clients.Any() ? clients.Min(x => x.ClienteId) : _nroItems;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast("Ocurrio un error al cargar los clientes, intente nuevamente!");
                return;
            }

            _clientList = ListaClientes.ToList();

            IsBusy = false;
            ActualizarMensaje(clients);
        }

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var clientes = await GetListaClientes(_nroItems);
                AddCliente(clientes);
                //_nroItems = clientes.Any() ? clientes.Min(x => x.ClienteId) : _nroItems;
            }
            catch (Exception)
            {
                // ignored
            }

            _clientList = ListaClientes.ToList();

            IsBusy = false;
        }
        #endregion

        #region Nuevo Cliente

        private async void NuevoCliente()
        {
            var combos = await _comboService.GetAppCombos(App.LocalData.IdVendedor) ?? new AppCombos();

            var clientePendiente = await Task.Run(() => VerificarClienteZ());

            if (clientePendiente != null)
            {
                //await Application.Current.MainPage.Navigation.PushAsync(new NuevoClientePage(combos, true, clientePendiente));
                return;
            }

            //await Application.Current.MainPage.Navigation.PushAsync(new NuevoClientePage(combos, false, null));
        }

        #endregion

        private void ActualizarMensaje(List<ClienteMovil> clientes)
        {
            MsgVisibility = !clientes.Any();
            ListVisibility = !MsgVisibility;

            if (!clientes.Any())
            {
                MensajeLista = "No tiene ningun cliente registrado aún.";
            }
        }

        #endregion

        #region Consulta a Base de Datos

        private static async Task<List<ClienteMovil>> GetListaClientes(int criterio)
        {
            try
            {
                var clientes = await _clienteService.CargarClientes(App.LocalData.IdVendedor, criterio);
                return clientes;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                throw new Exception(ex.Message);
            }
        }

        private ClienteMovil VerificarClienteZ()
        {
            var clienteZ = _zClienteService.GetCliente();

            return null;
        }

        private async void CargarLista()
        {
            await LoadData();
        }

        private void FiltrarBusqueda(object filtro)
        {
            var items = ListaClientes;
            var f = (string)filtro;

            try
            {
                if (ListaClientes == null) return;

                if (string.IsNullOrWhiteSpace(f))
                {
                    LoadClientes(_clientList);
                }
                else
                {
                    var filtrados = items.Where(x => x.NombreCompleto.ToLower().Contains(f.ToLower())).ToList();

                    if (!filtrados.Any())
                    {
                        App.Current.MainPage.DisplayAlert("Alerta", "No se encontraron coincidencias.", "Ok");
                        return;
                    }

                    LoadClientes(filtrados);
                }

            }
            catch (Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Error", ex.Message, "Ok");
            }
        }
        #endregion
    }
}
