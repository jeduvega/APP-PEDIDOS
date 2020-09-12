using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Xamarin.Forms;

namespace Pedidos.ViewModel.Pedido
{
    public class HistoricoPageViewModel : ChangesNotification
    {
        #region Constructor

        public HistoricoPageViewModel()
        {
            InicializarValores();

            //SearchCommand = new Command(obj =>
            //{
            //    var result = _listaPedidos.Where(x => x.NombreCliente.ToLower().Contains(obj.ToString().ToLower())).ToList();
            //    LoadClientes(result);
            //});

            Device.BeginInvokeOnMainThread(async () =>
            {
                await LoadData();
            });
        }

        #endregion

        #region Variables

        // Variables
        private bool _isBusy;
        private int _criterio;
        private List<PedidoMovil> _listaPedidos;

        //Servicios
        private static PedidoServidorService _pedidoService;
        private static ClienteServidorService _clienteService;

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
                _criterio = lstPedidos.Any() ? lstPedidos.Min(x => x.Consecutivo) : _criterio;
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
                var lstPedidos = await GetListaPedidos(_criterio);
                AddPedido(lstPedidos);
                _criterio = lstPedidos.Any() ? lstPedidos.Min(x => x.Consecutivo) : _criterio;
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
                var pedidos = await Task.Run(() => _pedidoService.GetHistoricoVendedor(App.LocalData.IdVendedor, criterio));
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
            _pedidoService = new PedidoServidorService();
            //_clienteService = new ClienteServidorService();
            ListaPedidos = new List<PedidoMovil>();
        }
        #endregion
    }
}
