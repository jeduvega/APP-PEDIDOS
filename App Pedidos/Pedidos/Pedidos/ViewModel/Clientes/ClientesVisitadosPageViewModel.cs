using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.Cliente;
using Xamarin.Forms;

namespace Pedidos.ViewModel.Clientes
{
    public class ClientesVisitadosPageViewModel : ChangesNotification
    {
        #region Constructor

        public ClientesVisitadosPageViewModel()
        {
            //_clienteService = new ClienteService(App.LocalData.Servidor);

            ListaClientes = new ObservableCollection<ClienteMovil>();

            SearchCommand = new Command(obj =>
            {
                var result = _clientList.Where(x => x.NombreCompleto.ToLower().Contains(obj.ToString().ToLower())).ToList();
                LoadClientes(result);
            });

            Device.BeginInvokeOnMainThread(async () =>
            {
                await LoadData();
            });
        }
        #endregion

        #region Variables y propiedades

        // Variables
        private bool _isBusy;
        private int _nroItems;
        private List<ClienteMovil> _clientList;
        private int rutaId;

        //Servicios
        private static ClienteService _clienteService;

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

        public int RutaId
        {
            get { return rutaId;}
            set
            {
                if (rutaId == value) return;

                rutaId = value;

                OnPropertyChanged();
            }
        }
        #endregion

        //Mensaje para lista vacia
        private string _mensajeLista;
        private bool _msgVisibility;
        private bool _listVisibility;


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
        #endregion

        #region Comandos

        // Cargar listas
        private DelegateCommandAsync _loadCommand;
        private DelegateCommandAsync _loadMoreCommand;

        public ICommand LoadCommand => _loadCommand ?? (_loadCommand = new DelegateCommandAsync(LoadCommandExecute));
        public ICommand LoadMoreItemsCommand => _loadMoreCommand ?? (_loadMoreCommand = new DelegateCommandAsync(LoadMoreCommandExecute));
        public ICommand SearchCommand { get; }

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

        private void LoadClientes(IEnumerable<ClienteMovil> clientes)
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
            catch (Exception)
            {
                // ignored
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

        private void ActualizarMensaje(List<ClienteMovil> clientes)
        {
            MsgVisibility = !clientes.Any();
            ListVisibility = !MsgVisibility;

            if (!clientes.Any())
            {
                MensajeLista = "No ha visitado ningún cliente aún.";
            }
        }
        #endregion

        #region Consulta a Base de Datos

        private async Task<List<ClienteMovil>> GetListaClientes(int criterio)
        {
            try
            {
                var clientes = await Task.Run(() => _clienteService.CargarClientesVisitados(criterio));
                return clientes;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                throw new Exception(ex.Message);

            }
        }
        #endregion
    }
}
