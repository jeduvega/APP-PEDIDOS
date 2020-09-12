using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Helpers.Herramientas;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.CustomCellsTemplate.Pedidos;
using Pedidos.View.Pedido;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Pedidos.View.Historico
{
    [XamlCompilation(XamlCompilationOptions.Compile)]

    public partial class HistoricoPage : BasePage
    {
        #region variables

        //Servicios
        private readonly PedidoServidorService _pedidoService;
        #endregion

        #region Constructor

        public HistoricoPage(DateTime fechaIni, DateTime fechaFin, int clienteId, short rutaId)
        {
            InitializeComponent();
            if (!App.LocalData.Servidor) return;
            //Inicializar Servicios
            _pedidoService = new PedidoServidorService();

            historico_InfiniteListView.ItemAppearing += Historico_InfiniteListView_ItemAppearing;

            _fechaIni = fechaIni;
            _fechaFin = fechaFin;
            _clienteId = clienteId;
            _rutaId = rutaId;
            _criterio = 0;

            InicializarValores();
            CargarDatos(fechaIni, fechaFin, clienteId, rutaId);
        }

        #endregion

        #region Propiedades

        private ObservableCollection<PedidoMovil> _listaPedidos;

        public ObservableCollection<PedidoMovil> ListaPedidos
        {
            get { return _listaPedidos; }
            set
            {
                if (Equals(_listaPedidos, value)) return;
                _listaPedidos = value;

                if (!value.Any())
                {
                    lblResultContainer.IsVisible = true;
                    historico_InfiniteListView.IsVisible = false;
                    lblPedidoQty.Text = "$0";
                    lblPedidoTotal.Text = "$0";
                    return;
                }
                
                historico_InfiniteListView.ItemsSource = value;
                historico_InfiniteListView.HeightRequest = value.Count() * 60;

                lblResultContainer.IsVisible = false;
                historico_InfiniteListView.IsVisible = true;
                lblPedidoQty.Text = value.Count.ToString();
                lblPedidoTotal.Text = "$" + value.Sum(x => x.TotalPedido).ToString("###,##0");

                if (_criterio == 0)
                    _criterio = value.Any() ? value.Min(x => x.Consecutivo) : _criterio;
            }
        }

        private bool _setLoadingScreen;
        public bool SetloadingScreen
        {
            get => _setLoadingScreen;
            set
            {
                _setLoadingScreen = value;

                //LoadingContainer.IsVisible = value;
                //Loading.IsRunning = value;
            }
        }

        //Propiedades para los comandos
        private readonly DateTime _fechaIni;
        private readonly DateTime _fechaFin;
        private readonly int _clienteId;
        private readonly short _rutaId;
        private int _criterio;

        #endregion

        #region Eventos

        private async void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null) return;
            var selectedItem = (PedidoMovil) e.SelectedItem;
            ((ListView) sender).SelectedItem = null;

            await Navigation.PushAsync(new PedidoDetalladoPage(selectedItem));
        }

        private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                //DependencyService.Get<IAndroidToast>().ShowToast("Se envió " + MainSearchBar.Text);

                if (!ListaPedidos.Any())
                {
                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    historico_InfiniteListView.BeginRefresh();

                    var listaBackup = ListaPedidos.ToList();

                    if (MainSearchBar.Text == string.Empty)
                    {
                        ListaPedidos = ListToObservable(listaBackup);
                        historico_InfiniteListView.EndRefresh();
                        return;
                    }

                    var busqueda = MainSearchBar.Text.Trim();
                    
                    historico_InfiniteListView.ItemsSource = ListaPedidos.Where(x => x.NombreCliente != null && (x.PedidoId.ToLower().Contains(busqueda.ToLower())
                                                                             || x.NombreCliente.ToLower().Contains(busqueda.ToLower()))).ToList();

                    historico_InfiniteListView.EndRefresh();
                });

            }
            catch (Exception ex)
            {
                Application.Current.MainPage.DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        private async void Historico_InfiniteListView_ItemAppearing(object sender, ItemVisibilityEventArgs e)
        {
            var ultimoPedido = (PedidoMovil)e.Item;
            if (_criterio > 0)
            {
                if (ultimoPedido.Consecutivo == _criterio)
                {
                    await LoadMoreData();
                }
            }
        }

        #endregion

        #region Metodos

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private void InicializarValores()
        {
            historico_InfiniteListView.ItemTemplate = new DataTemplate(typeof(PedidoHistoricoListCell));
        }

        public async void CargarDatos(DateTime fechaIni, DateTime fechaFin, int clienteId, short rutaId)
        {
            try
            {
                SetloadingScreen = true;
                await GetPedidosHistorico(fechaIni, fechaFin, clienteId, rutaId);
                SetloadingScreen = false;
            }
            catch (Exception ex)
            {
                SetloadingScreen = false;
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrio un error mientras se cargaba a la vista: "+ex.Message, "Ok");
            }
        }

        #endregion

        #region Consultas a Bd

        public async Task GetPedidosHistorico(DateTime fechaIni, DateTime fechaFin, int clienteId, short rutaId)
        {
            var pedidosVendedor = await _pedidoService.GetPedidoFiltrados(fechaIni, fechaFin, clienteId, rutaId, 0);
            _criterio = 0;
            ListaPedidos = ListToObservable(pedidosVendedor);
        }

        #endregion

        #region Comandos

        #endregion

        #region Metodos para la lista

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var lstPedidos = await _pedidoService.GetPedidoFiltrados(_fechaIni, _fechaFin, _clienteId, _rutaId, _criterio);

                AgregarItemsLista(lstPedidos);

                _criterio = lstPedidos.Any() ? lstPedidos.Min(x => x.Consecutivo) : _criterio;
            }
            catch (Exception ex)
            {
                // ignored
            }

            IsBusy = false;
        }

        private void AgregarItemsLista(List<PedidoMovil> pedidos)
        {
            if (!pedidos.Any())
            {
                DependencyService.Get<IAndroidToast>().ShowToast("No hay pedidos para mostrar");
                return;
            }

            ListaPedidos = new ObservableCollection<PedidoMovil>(pedidos);
        }        

        private ObservableCollection<PedidoMovil> ListToObservable(List<PedidoMovil> lista)
        {
            var listaObservable = new ObservableCollection<PedidoMovil>();

            foreach (var item in lista)
            {
                var a = lista.Select(x => new PedidoMovil
                {
                    PedidoId = x.PedidoId,
                    Consecutivo = x.Consecutivo,
                    IdCliente = x.IdCliente,
                    NombreCliente = x.NombreCliente,
                    RutaId = x.RutaId,
                    MotivoId = x.MotivoId,
                    VendedorId = x.VendedorId,
                    Procesado = x.Procesado,
                    Observacion = x.Observacion,
                    FechaPedido = x.FechaPedido,
                    TotalPedido = x.TotalPedido,
                    BodegaId = x.BodegaId,
                    CentroDeCostoId = x.CentroDeCostoId,
                    EmpresaId = x.EmpresaId,
                    IdEquipo = x.IdEquipo,
                    TotalIva = x.TotalIva,
                    TotalUtilidad = x.TotalUtilidad,
                    UsuarioId = x.UsuarioId,
                    PedidoDetalle = x.PedidoDetalle
                }).ToList();

                listaObservable.Add(item);
            }


            return listaObservable;
        } 

        #endregion
    }
}
