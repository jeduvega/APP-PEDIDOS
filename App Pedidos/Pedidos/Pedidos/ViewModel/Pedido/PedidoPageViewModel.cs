using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Interface.Ruta;
using Pedidos.LocalServices;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.Pedido;
using Xamarin.Forms;

namespace Pedidos.ViewModel.Pedido
{
    public class PedidoPageViewModel : ChangesNotification
    {
        #region Constructor

        public PedidoPageViewModel()
        {
            InicializarValores();

            //SearchCommand = new Command(obj =>
            //{
            //    FiltrarBusqueda(obj);
            //});

            //Device.BeginInvokeOnMainThread(async () =>
            //{
            //    await LoadData();

            //var result = _listaPedidos.Where(x => (x.NombreCliente.ToLower().Contains(obj.ToString().ToLower())
            //                                        || x.PedidoId.ToLower().Contains(obj.ToString().ToLower()))).ToList();
            //LoadClientes(result);
            //});

            //CargarLista();
        }

        #endregion

        #region Variables

        // Variables
        private bool _isBusy;
        private int _nroItems;
        private List<PedidoMovil> _listaPedidos;

        //Servicios
        private static PedidoService _pedidoService;
        private static ZPedidoLocalService _zpedidoLocalService;
        private static RutasService _rutasService;
        private static ClientesRutaService _clientesRutaService;
        private static ClienteService _clienteService;

        #endregion

        #region Bindings

        public List<PedidoMovil> ListaPedidos { get; set; }
        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        //Binding para los labels
        private string _ruta;
        private string _zona;
        private string _dia;
        private string _totalClientes;
        private string _visitados;
        private string _porVisitar;
        private string _searchText;

        //Mensaje para lista vacia
        private string _mensajeLista;
        private bool _msgVisibility;
        private bool _listVisibility;

        public string Ruta
        {
            get { return _ruta; }
            set
            {
                if (_ruta == value) return;

                _ruta = value;

                OnPropertyChanged();
            }
        }

        public string Zona
        {
            get { return _zona; }
            set
            {
                if (_zona == value) return;

                _zona = value;
                OnPropertyChanged();
            }
        }

        public string Dia
        {
            get { return _dia; }
            set
            {
                if (_dia == value) return;

                _dia = value;
                OnPropertyChanged();
            }
        }

        public string TotalClientes
        {
            get { return _totalClientes; }
            set
            {
                if (_totalClientes == value) return;

                _totalClientes = value;
                OnPropertyChanged();
            }
        }

        public string Visitados
        {
            get { return _visitados; }
            set
            {
                if (_visitados == value) return;

                _visitados = value;
                OnPropertyChanged();
            }
        }

        public string PorVisitar
        {
            get { return _porVisitar; }
            set
            {
                if (_porVisitar == value) return;

                _porVisitar = value;
                OnPropertyChanged();
            }
        }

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
        private DelegateCommand _nuevoPedidoCommand;

        public ICommand LoadCommand => _loadCommand ?? (_loadCommand = new DelegateCommandAsync(LoadCommandExecute));
        public ICommand LoadMoreItemsCommand => _loadMoreCommand ?? (_loadMoreCommand = new DelegateCommandAsync(LoadMoreCommandExecute));
        //public ICommand SearchCommand { get; private set; }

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

        private void AddPedido(IEnumerable<PedidoMovil> pedidos)
        {
            foreach (var pedido in pedidos)
            {
                ListaPedidos.Add(pedido);
            }
        }

        private void LoadClientes(IEnumerable<PedidoMovil> pedidos)
        {
            try
            {
                if (!pedidos.Any()) return;

                ListaPedidos.Clear();
                foreach (var item in pedidos)
                {
                    ListaPedidos.Add(item);
                }
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }

        }

        private async Task LoadData()
        {
            if (IsBusy) return;

            IsBusy = true;

            var lstPedidos = new List<PedidoMovil>();

            try
            {
                lstPedidos = await GetListaPedidos(0);

                if (App.LocalData.Servidor)
                {
                    _nroItems = lstPedidos.Any() ? lstPedidos.Min(x => x.Consecutivo) : _nroItems;
                }
                else
                {
                    _nroItems = lstPedidos.Any() ? lstPedidos.Min(x => Convert.ToInt32(x.PedidoId)) : _nroItems;
                }
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return;
                // ignored
            }

            _listaPedidos = ListaPedidos.ToList();

            IsBusy = false;
        }

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var lstPedidos = await GetListaPedidos(_nroItems);
                AddPedido(lstPedidos);

                if (App.LocalData.Servidor)
                {
                    _nroItems = lstPedidos.Any() ? lstPedidos.Min(x => x.Consecutivo) : _nroItems;
                }
                else
                {
                    _nroItems = lstPedidos.Any() ? lstPedidos.Min(x => Convert.ToInt32(x.PedidoId)) : _nroItems;
                }
            }
            catch (Exception)
            {
                // ignored
            }

            _listaPedidos = ListaPedidos.ToList();

            IsBusy = false;
        }
        #endregion
        
        #endregion

        #region Consulta a Base de Datos

        private async Task<List<PedidoMovil>> GetListaPedidos(int criterio)
        {
            try
            {
                var pedidos = await Task.Run(() => _pedidoService.CargarPedidos(App.LocalData.IdVendedor, criterio));
                return pedidos;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return null;
            }

        }

        public void InicializarValores()
        {
            //_pedidoService = new PedidoService(App.LocalData.Servidor);
            _zpedidoLocalService = new ZPedidoLocalService();
            //_rutasService = new RutasService(App.LocalData.Servidor);
            _clientesRutaService = new ClientesRutaService(App.LocalData.Servidor);
            //_clienteService = new ClienteService(App.LocalData.Servidor);
            ListaPedidos = new List<PedidoMovil>();
        }

        private async void CargarLista()
        {
            await LoadData();
        }

        private void FiltrarBusqueda(object filtro)
        {
            var items = ListaPedidos;
            var f = (string) filtro;

            try
            {
                if (ListaPedidos == null) return;

                if (string.IsNullOrWhiteSpace(f))
                {
                    ListaPedidos = items;
                }
                else
                {
                    var filtrados = items.Where(x => (x.NombreCliente.ToLower().Contains(f.ToLower())
                                                   || x.PedidoId.ToLower().Contains(f.ToLower()))).ToList();

                    if (!filtrados.Any())
                    {
                        App.Current.MainPage.DisplayAlert("Alerta", "No se encontraron registros.", "Ok");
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
