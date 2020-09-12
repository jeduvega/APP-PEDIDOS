using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.Pedido;
using Xamarin.Forms;

namespace Pedidos.ViewModel.Productos
{
    public class ProductosPageViewModel : ChangesNotification
    {
        public ProductosPageViewModel()
        {
            //_productoService = new ProductosService(App.LocalData.Servidor);
            InfoVisibility = true;

            ListaProductos = new ObservableCollection<ProductoMovil>();
            parametroBusqueda = string.Empty;

            Device.BeginInvokeOnMainThread(async () =>
            {
                await LoadData();
            });
        }

        #region Variables

        // Variables
        private bool _isBusy;
        private string _searchParameter;
        private bool _infoVisibility;
        private int _nroItems;
        private List<ProductoMovil> _listaProductos;
        public IConnectionProductos IProductos;
        public string parametroBusqueda;

        //Servicios
        private static ProductosService _productoService;

        #endregion

        #region Bindings

        public ObservableCollection<ProductoMovil> ListaProductos { get; set; }
        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        public string SearchParameter
        {
            get { return _searchParameter; }
            set
            {
                if (_searchParameter == value) return;

                _searchParameter = value;
                OnPropertyChanged();
            }
        }

        public bool InfoVisibility
        {
            get { return _infoVisibility; }
            set
            {
                if (_infoVisibility == value) return;

                _infoVisibility = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Comandos

        // Cargar listas
        private DelegateCommandAsync _loadCommand;
        private DelegateCommandAsync _loadMoreCommand;
        private DelegateCommandAsync _searchCommand;

        public ICommand LoadCommand => _loadCommand ?? (_loadCommand = new DelegateCommandAsync(LoadCommandExecute));
        public ICommand LoadMoreItemsCommand => _loadMoreCommand ?? (_loadMoreCommand = new DelegateCommandAsync(LoadMoreCommandExecute));
        public ICommand SearchCommand => _searchCommand ?? (_searchCommand = new DelegateCommandAsync(SearchCommandExecute));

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

        private async Task SearchCommandExecute()
        {
            parametroBusqueda = SearchParameter;
            await LoadData();
        }

        private void AddProducto(IEnumerable<ProductoMovil> productos)
        {
            foreach (var producto in productos)
            {
                ListaProductos.Add(producto);
            }
        }

        private void LoadProductos(IEnumerable<ProductoMovil> productos)
        {
            ListaProductos.Clear();
            foreach (var item in productos)
            {
                ListaProductos.Add(item);
            }
        }

        private async Task LoadData()
        {
            if (IsBusy) return;

            IsBusy = true;

            var searchParameter = string.IsNullOrWhiteSpace(parametroBusqueda) ? "0" : parametroBusqueda;

            try
            {
                var lstProductos = await GetListaProductos(GlobalVar.SucursalId, App.LocalData.IdVendedor, searchParameter, 0);
                LoadProductos(lstProductos);
                InfoVisibility = Visibility(lstProductos);
                _nroItems = lstProductos.Any() ? lstProductos.Min(x => x.IdProducto) : _nroItems;
            }
            catch (Exception)
            {
                // ignored
            }

            _listaProductos = ListaProductos.ToList();

            IsBusy = false;
        }

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            var searchParameter = string.IsNullOrWhiteSpace(parametroBusqueda) ? "0" : parametroBusqueda;

            try
            {
                var lstProductos = await GetListaProductos(GlobalVar.SucursalId, App.LocalData.IdVendedor, searchParameter,_nroItems);
                AddProducto(lstProductos);
                _nroItems = lstProductos.Any() ? lstProductos.Min(x => x.IdProducto) : _nroItems;
            }
            catch (Exception)
            {
                // ignored
            }

            _listaProductos = ListaProductos.ToList();

            IsBusy = false;
        }

        private bool Visibility(List<ProductoMovil> parametro)
        {
            return !parametro.Any();
        }

        #endregion


        #endregion

        #region Consulta a Base de Datos

        private static async Task<List<ProductoMovil>> GetListaProductos(short sucursalId, int vendedorId, string searchParameter, int criterio)
        {
            try
            {
                var productos = await Task.Run(() => _productoService.CargarProductos(searchParameter, criterio));
                return productos;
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
