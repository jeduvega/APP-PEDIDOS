using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using PCLStorage;
using Pedidos.Helpers.Animaciones;
using Pedidos.Interface.Android;
using Pedidos.View.Cliente;
using Xamarin.Forms;
using Pedidos.Interface.Portable.Pedidos;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.CustomCellsTemplate.Productos;
using Plugin.Connectivity;
using Pedidos.Helpers.Herramientas;
using Pedidos.View.CustomCellsTemplate;
using System.Diagnostics;
using Pedidos.Model.AppModels.ExistenciasProductos;
using System.Transactions;

namespace Pedidos.View.Pedido
{
    public partial class NuevoPedidoPage : BasePage, IPedido
    {
        #region Variables



        //Variables compartidas entre vistas de pedido
        public PedidoMovil PedidoMovil { get; set; }

        //Servicios
        private PedidoLocalService _pedidoLocalService;
        private ZPedidoLocalService _zPedidoLocalService;
        private ZPedidoCombosService _zComboService;
        private ProductosService _productoService;
        private ProductosLocalService _productoLocalService;
        private ZPedidoDetalleLocalService _zPedidoDetalleService;
        private MotivoService _motivoService;
        private ClienteService _clienteService;
        private ClienteLocalService _clienteLocalService;
        private ClientesVisitadosLocalService _cVisitadosLocalService;
        private ClientesVisitadosServidorService _cVisitadosServidorService;
        private ProductosComboLocalService _pComboLocalService;
        private ProductoComboServidorService _pComboServidorService;
        private RegistrosParaServidorLocalService _registroXProcesarService;
        private PedidoService _pedidoService;
        private SyncServidorService _syncService;
        private ParametrizarCajaServidorService _paramCajaServidorService;
        private ParametrizarLocalService _paramLocalService;
        private LastLocationServidorService _locationServerService;
        private int _criterio;

        #endregion

        #region Constructor

        public NuevoPedidoPage(ClienteMovil cliente = null)
        {
            InitializeComponent();
            CargarDatos(cliente);
        }

        #endregion

        #region Propiedades

        //Cargar datos cuando hay un pedido pendiente
        public ZPedidoDb CargarPedidoZ
        {
            set
            {
                var detallePedidoZ = _zPedidoDetalleService.GetPedidoDetalleZ();
                ProductosPedidoZ = detallePedidoZ;

                if (detallePedidoZ == null || !detallePedidoZ.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        productosPedido.IsVisible = false;
                        lblInfo.IsVisible = true;
                        lblcantidadProductos.Text = "0";
                        lblTotalPedido.Text = "$0";
                    });
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lblInfo.IsVisible = false;
                        productosPedido.IsVisible = true;
                        productosPedido.ItemsSource = detallePedidoZ;

                        lblcantidadProductos.Text = detallePedidoZ.Select(x => x.Cantidad).Sum().ToString("##0");
                        var totalPedido = detallePedidoZ.Select(x => x.Total).Sum();

                        lblTotalPedido.Text = "$" + totalPedido.ToString("###,##0");
                    });
                }

                Device.BeginInvokeOnMainThread(() => observacionEditor.Text = value.Observacion);
            }
        }

        //Propiedad para agregar y actualizar los productos del pedido
        public ProductoMovil ProductoAgregar { get; set; }

        //Whether product's modal is active or not
        public bool ProductModalsOpen { get; set; }

        //Whether qty's modal is active or not
        public bool QtyModalsOpen { get; set; }

        //Whether suggested's modal is active or not
        public bool SuggestedModalsOpen { get; set; }

        //Whether to update the current ProductoAgregar or not
        public bool IsUpdate { get; set; }

        //Propiedad que se usa para agregar y actualizar los productos del pedido
        public ZPedidoDetalleDb DetalleZ { get; set; }

        public DateTime CurrentDate { get => fechaPedido.Date; }

        //Carga el cliente en el pedido actual
        private ClienteMovil _cliente;
        public ClienteMovil Cliente
        {
            get { return _cliente; }
            set
            {
                if (value == null)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lblCliente.Text = "Seleccione un cliente";
                    });

                    return;
                }

                if (_cliente == value) return;
                _cliente = value;
                _zPedidoLocalService.ActualizarClientePedidoZ(_cliente.ClienteId, _cliente.NoIdentificacion);

                Device.BeginInvokeOnMainThread(() => lblCliente.Text = _cliente.NombreCompleto != "" ? _cliente.NombreCompleto : "Seleccione un cliente");

            }
        }

        //Carga la lista de productos del pedido
        private List<ZPedidoDetalleDb> _productosPedidoZ = new List<ZPedidoDetalleDb>();
        public List<ZPedidoDetalleDb> ProductosPedidoZ
        {
            get { return _productosPedidoZ; }
            set
            {
                if (Equals(_productosPedidoZ, value)) return;
                _productosPedidoZ = value;

                if (value == null || !value.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lblcantidadProductos.Text = "0";
                        lblTotalPedido.Text = "$0";

                        productosPedido.IsVisible = false;
                        lblInfo.IsVisible = true;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    lblInfo.IsVisible = false;
                    productosPedido.IsVisible = true;
                    productosPedido.ItemsSource = _productosPedidoZ;

                    lblcantidadProductos.Text = value.Select(x => x.Cantidad).Sum().ToString("##0");
                    var totalPedido = value.Select(x => x.Total).Sum();

                    lblTotalPedido.Text = "$" + totalPedido.ToString("#,###,##0");
                });

            }
        }

        //Carga la lista de productos del pedido
        private IEnumerable<ProductosSinExistencia> _productsWithoutExistence = new List<ProductosSinExistencia>();
        public IEnumerable<ProductosSinExistencia> ProductsWithoutExistence
        {
            get { return _productsWithoutExistence; }
            set
            {
                if (Equals(_productsWithoutExistence, value)) return;

                if (value == null || !value.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        NoExistenceList.IsVisible = false;
                        LblExistenceResult.IsVisible = true;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    NoExistenceList.IsVisible = false;
                    NoExistenceList.IsVisible = true;
                    NoExistenceList.ItemsSource = value;
                });
            }
        }

        private List<SuggestedProducts> _productosSugeridos = new List<SuggestedProducts>();
        public List<SuggestedProducts> ProductosSugeridos
        {
            get => _productosSugeridos;
            set
            {
                if (value == null) return;

                _productosSugeridos = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    if (_productosSugeridos.Count == 0)
                    {
                        LblSugeridosResult.IsVisible = true;
                        SetLista(_productosSugeridos);
                        SugeridosList.IsVisible = false;
                        return;
                    }

                    LblSugeridosResult.IsVisible = false;
                    SetLista(_productosSugeridos);
                    SugeridosList.IsVisible = true;
                });

            }
        }

        //Carga la lista de productos para escoger
        private ObservableCollection<ProductoMovil> _listaProductos = new ObservableCollection<ProductoMovil>();
        public ObservableCollection<ProductoMovil> ListaProductos
        {
            get { return _listaProductos; }
            set
            {
                if (Equals(_listaProductos, value)) return;

                if (value == null || !value.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        infiniteProductoList.IsVisible = false;
                        lblResultadosBusquedaProductos.IsVisible = true;
                    });

                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    lblResultadosBusquedaProductos.IsVisible = false;
                    infiniteProductoList.IsVisible = true;
                    infiniteProductoList.ItemsSource = value;
                });

                if (_criterio == 0)
                    _criterio = value.Any() ? value.Min(x => x.IdProducto) : _criterio;
            }
        }

        //Guarda la observacion del pedido actual
        private string _observacion = "";
        public string Observacion
        {
            get { return _observacion; }
            set
            {
                if (_observacion == value) return;
                _observacion = value;
                _zPedidoLocalService.ActualizarObservacionPedidoZ(_observacion);
            }
        }

        //Guarda la observacion para las visitas que no tienen pedido
        private string _observacionMotivo = "";
        public string ObservacionMotivo
        {
            get { return _observacionMotivo; }
            set
            {
                if (value != null && _observacionMotivo == value) return;
                _observacionMotivo = value;
            }
        }

        //Guarda el motivo para las visitas sin pedido
        private short _idMotivo;
        public short Motivo
        {
            get { return _idMotivo; }
            set
            {
                if (value == 0)
                {
                    _idMotivo = value;
                    return;
                }

                if (_idMotivo == value) return;
                _idMotivo = value;
                _zPedidoLocalService.ActualizarMotivoPedidoZ(_idMotivo);
            }
        }

        //Carga el nombre del producto en la modal para agregar productos al pedido
        private string _nombreProducto;
        public string NombreProducto
        {
            get { return _nombreProducto; }
            set
            {
                _nombreProducto = value;
                lblNombreProducto.Text = value;
            }
        }

        //Carga el texto en el boton de la modal para agregar productos al pedido
        private string _textoBotonModal = "";
        public string TextoBotonModal
        {
            get { return _textoBotonModal; }
            set
            {
                if (_textoBotonModal != null && _textoBotonModal == value) return;
                _textoBotonModal = value;

                btnAddProducto.Text = value;
            }
        }

        //Carga la lista de motivos en la modal de motivos
        private IEnumerable<MotivoMovil> _listaMotivos;
        public IEnumerable<MotivoMovil> ListaMotivos
        {
            get { return _listaMotivos; }
            set
            {
                if (value == null) return;

                _listaMotivos = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    CargarCombo();
                });
            }
        }

        //Muestra la vista de espera mientras se realiza un proceso y bloquea los elementos detras de ella
        private bool _isLoading;
        public bool IsLoading
        {
            get { return _isLoading; }
            set
            {
                if (Equals(value, _isLoading)) return;

                _isLoading = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    //Habilitar / Deshabilitar Activity Indicator
                    loadingContainer.IsVisible = value;
                    loading.IsRunning = value;

                    //Habilitar / Deshabilitar Contenedores
                    modalAgregarProductoPedido.IsEnabled = !value;
                    modalMotivo.IsEnabled = !value;
                    listaProductosContainer.IsEnabled = !value;
                });

            }
        }

        private bool _activo = true;
        public bool Activo
        {
            get { return _activo; }
            set
            {
                if (Equals(value, _activo)) return;

                _activo = value;
            }
        }

        //Cambia el texto del cuadro de dialogo de espera
        private string _textoDeEspera;
        public string TextoDeEspera
        {
            get { return _textoDeEspera; }
            set
            {
                if (Equals(value, _textoDeEspera)) return;

                _textoDeEspera = value;

                textoEspera.Text = value;
            }
        }

        private string _nroPedido;
        public string NroPedido
        {
            get { return _nroPedido; }
            set
            {
                if (value == null)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        LblPedidoId.Text = "No hay pedido cargado";
                    });

                    return;
                }

                if (Equals(value, _nroPedido)) return;

                _nroPedido = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    LblPedidoId.Text = _nroPedido;
                });

            }
        }

        public string Busqueda { get; set; }

        #endregion

        #region Eventos

        #region OnClick

        private void FechaPedido_DateSelected(object sender, DateChangedEventArgs e)
        {
            _zPedidoLocalService.ActualizarFechaPedidoZ(fechaPedido.Date);
        }

        //Abre la modal para escoger los productos que se van a agregar al pedido
        private async void AgregarProductos_OnClicked(object sender, EventArgs e)
        {
            try
            {
                await CargarListaModalProductos();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se abria la modal de productos: " + ex.Message, "Ok");
            }
        }

        //Buscar productos para agregar al pedido
        private async void BuscarProducto_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(productoSearch.Text))
                {
                    await
                        DisplayAlert("Alerta",
                            "Debe introductir el nombre o el código de un producto para realizar una busqueda", "OK");
                    return;
                }

                if (Busqueda != productoSearch.Text.Trim()) _criterio = 0;

                var textoBuscar = productoSearch.Text.Trim();
                Busqueda = textoBuscar;

                if (textoBuscar.Length > 0 && textoBuscar.Length <= 2)
                {
                    await
                        DisplayAlert("Alerta",
                            "El texto introducido debe ser igual o mayor a 3 caracteres para un mejor filtrado de los productos", "OK");
                    return;
                }

                LoadingScreen(true, "Buscando coincidencias...");

                var productos = await GetListaProductos(textoBuscar, 0);

                var productosExistenciaReal = ActualizarExistenciaConZ(productos);

                LoadingScreen(false);
                ListaProductos = new ObservableCollection<ProductoMovil>(productosExistenciaReal);
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrio un error al buscar la información del producto: " + ex.Message, "Ok");
            }
        }

        //Cerrar modal de productos
        private async void CerrarModalProductos_OnClicked(object sender, EventArgs e)
        {
            try
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    CerrarModales();
                    LimpiarModalProductos();
                });

            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se cerraba la modal: " + ex.Message, "Ok");
            }

        }

        //Cerrar la ventana modal de cantidad sin realizar ninguna acción
        private async void Cancelar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                CerrarModales();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        //Guardar el nuevo pedido desde el boton de la barra de menú
        private async void tbiGuardarPedido_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (!Activo) return;

                Activo = false;

                var pedidoZ = _zPedidoLocalService.GetPedidoZ();

                if (pedidoZ == null)
                {
                    throw new Exception("No hay pedido cargado en la Z, contacte con el administrador!");
                }

                if (pedidoZ.NoIdentificacionCliente == string.Empty)
                {
                    await DisplayAlert("Alerta", "Debe escoger un cliente antes de guardar un pedido.", "Ok");
                    return;
                }

                var detalleZ = _zPedidoDetalleService.GetPedidoDetalleZ();
                if (!detalleZ.Any())
                {
                    await DisplayAlert("Alerta",
                                        "Debe agregar productos al pedido antes de guardarlo.\n " +
                                        "Si lo que desea es saltar este cliente, haga click en la opcion \"No Compra\" mostrado en color rojo!",
                                        "Ok");
                    return;
                }


                var totalFactura = detalleZ.Select(x => x.Total).Sum();
                var ventaMinima = await GetValorVentaMinimaPedido();
                if (totalFactura < ventaMinima)
                {
                    LoadingScreen(false);
                    await DisplayAlert("Alerta", $"No se permiten hacer pedidos con valor menor a {ventaMinima}", "Ok");
                    return;
                }

                LoadingScreen(true, "Guardando pedido, espere por favor...");
                var productosCombo = _zComboService.GetProductosCombo();

                await SaveData(pedidoZ, detalleZ, productosCombo);
            }
            catch (Exception ex)
            {
                UnitOfWorkGlobal.RollBackTransaction();
                await IniciarServicios();
                Activo = true;
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió el siguiente error guardando el pedido:\n\n{ex.Message}", "Ok");
            }
        }

        private async Task SaveData(ZPedidoDb pedidoZ, List<ZPedidoDetalleDb> detalleZ, List<ZPedidoComboDb> combos)
        {
            var locationService = DependencyService.Get<IGeolocation>();
            var location =  locationService.GetLocation();
            var visitado = GetClienteVisitadoNuevo(pedidoZ.IdCliente, pedidoZ.PedidoId, 0, string.Empty, location);
            var pedidoMovil = GetPedidoConstruido(pedidoZ, detalleZ, combos, visitado);

            UnitOfWorkGlobal.InitTransaction();

            await _cVisitadosLocalService.NuevoRegistro(visitado);

            if (!App.LocalData.Servidor)
            {
                GuardarRegistroXProcesarNuevo(pedidoMovil.PedidoId, TipoSubida.Pedido);
            }

            await GuardarPedidoLocal(pedidoMovil);
            await BorrarZ();

            if (Cliente.ClienteId == null) _clienteLocalService.UpdateClienteNuevo(Cliente.NoIdentificacion);

            if (App.LocalData.Servidor)
            {
                var result = await GuardarPedidoServidor(pedidoMovil);
                if (result.Any())
                {
                    UnitOfWorkGlobal.RollBackTransaction();
                    await IniciarServicios();
                    ProductsWithoutExistence = result;
                    LoadingScreen(false);
                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, NoExistenceListContainer, mainContainer });
                    return;
                }

                await _locationServerService.ActualizarUltimoPedido(pedidoMovil);
            }

            UnitOfWorkGlobal.EndTransaction();

            await LimpiarVista();
            LimpiarModalMotivo();
            LoadingScreen(false);
            await Navigation.PopAsync();
            Activo = true;
            DependencyService.Get<IAndroidToast>().ShowToast("Pedido Guardado Exitosamente!");
        }

        //Ventana para escoger el motivo de no compra para el cliente
        private async void CancelarNoCompra_OnClicked(object sender, EventArgs e)
        {
            try
            {
                CerrarModales();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrió un error al cerrar la modal de motivos: " + ex.Message, "Ok");
            }
        }

        //Ventana para escoger el motivo de no compra para el cliente
        private async void GuardarNoCompra_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (motivoPicker.SelectedIndex == -1)
                {
                    await DisplayAlert("Alerta", "Debe escoger un motivo que justifique saltarse este cliente, " +
                                                 "de lo contrario deberá continuar con la toma del pedido.",
                                       "Ok");
                    return;
                }

                LoadingScreen(true, "Guardando Registro, espere por favor...");

                await SaveNoCompra();

                LimpiarModalMotivo();
                LoadingScreen(false);
                CerrarModalMotivo();
                DependencyService.Get<IAndroidToast>().ShowToast("Registro exitoso!");
                Cliente = null;
                await LoadData(null, true);

            }
            catch (Exception ex)
            {
                UnitOfWorkGlobal.RollBackTransaction();
                await IniciarServicios();
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrió el siguiente error mientras se guardaba el cliente pendiente: " + ex.Message, "Ok");
            }
        }

        private async Task SaveNoCompra()
        {
            var pedidoZ = _zPedidoLocalService.GetPedidoZ();

            var locationService = DependencyService.Get<IGeolocation>();
            var location = locationService.GetLocation();

            var visitado = GetClienteVisitadoNuevo(pedidoZ.IdCliente, string.Empty, Motivo, ObservacionMotivo, location);

            UnitOfWorkGlobal.InitTransaction();

            var recentRecordId = await _cVisitadosLocalService.NuevoRegistro(visitado);

            if (!App.LocalData.Servidor)
            {
                GuardarRegistroXProcesarNuevo(recentRecordId.ToString(), TipoSubida.Saltado);
            }

            await BorrarZ();

            if (App.LocalData.Servidor)
            {
                await GuardarNoVisitadoServidor(visitado);
            }

            UnitOfWorkGlobal.EndTransaction();
        }

        private async void TbiRecargar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                var confimacion = await DisplayAlert("Alerta", "¿Esta seguro de que desea recargar el pedido?\nAl hacer esto se borrará el pedido actual.", "Si", "No");
                if (!confimacion) return;

                LoadingScreen(true, "Recargando el pedido...");
                await BorrarZ();
                await Task.Delay(500);
                CerrarModales();
                DependencyService.Get<IAndroidToast>().ShowToast("Recarga exitosa!");
                Cliente = null;
                await LoadData(null, true);
                LoadingScreen(false);
            }
            catch (Exception ex)
            {
                UnitOfWorkGlobal.RollBackTransaction();
                await IniciarServicios();
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrió un error al cancelar el pedido: " + ex.Message, "Ok");
            }
        }

        /// <summary>
        /// This action searches for suggested products for the selected client and then load them in the list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void TbiOpenSugeridos_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (!App.LocalData.Servidor)
                {
                    await DisplayAlert("Alerta", "Funcion no disponible en modo local.", "Ok");
                    return;
                }

                var pedidoZ = _zPedidoLocalService.GetPedidoZ();
                if (pedidoZ.IdCliente == null)
                {
                    ProductosSugeridos = new List<SuggestedProducts>();

                    if (!string.IsNullOrEmpty(pedidoZ.NoIdentificacionCliente))
                    {
                        await DisplayAlert("Alerta", "No se pueden mostrar sugeridos de un cliente recien agregado!", "Ok");
                        return;
                    }

                    await DisplayAlert("Alerta", "Debe escoger un cliente para mostrar los sugeridos.", "Ok");
                    return;
                }

                SuggestedModalsOpen = true;
                var idCliente = pedidoZ.IdCliente ?? 0;
                var sugeridos = await GetSugeridosList(idCliente, App.LocalData.SucursalId);
                ProductosSugeridos = sugeridos;

                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, SugeridosListContainer, mainContainer });
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurriò un error consultando los sugeridos:\n\n{ex.Message}.", "Ok");
            }
        }

        /// <summary>
        /// This action closes the suggested products modal
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void CerrarSugeridos_OnCliked(object sender, EventArgs e)
        {
            try
            {
                CerrarModales();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió un error cerrando la modal:\n\n{ex.Message}.", "Ok");
            }
        }

        /// <summary>
        /// This action closes the suggested products modal
        /// </summary>
        /// <param name="sender">object that fires the event</param>
        /// <param name="e">args for this event</param>
        private async void CloseNoExistenceList_OnClicked(object sender, EventArgs e)
        {
            try
            {
                CerrarModales();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió un error cerrando la modal:\n\n{ex.Message}.", "Ok");
            }
        }

        #region Agregar/Editar Productos en el detalleZ

        //Controles de aumento y disminucion de cantidad de productos en ventana modal
        //Suma 1 a la cantidad del producto
        private async void btnAdicionar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCantidad.Text))
                {
                    txtCantidad.Text = "0";
                }

                var cantidad = int.Parse(txtCantidad.Text);

                cantidad++;
                txtCantidad.Text = cantidad.ToString();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras adicionaba a la cantidad del producto: " + ex.Message, "Ok");
            }
        }

        //Resta 1 a la cantidad del producto
        private async void btnSustraer_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCantidad.Text))
                {
                    txtCantidad.Text = "0";
                }

                var cantidad = int.Parse(txtCantidad.Text);

                if (cantidad == 0)
                {
                    return;
                }
                cantidad--;
                txtCantidad.Text = cantidad.ToString();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras disminuía la cantidad del producto: " + ex.Message, "Ok");
            }
        }

        //Actualiza o guarda el producto escogido en el pedido
        private async void AgregarAlPedido_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCantidad.Text) || txtCantidad.Text == "0")
                {
                    await DisplayAlert("Alerta", "Debe escoger una cantidad.", "Ok");
                    txtCantidad.Focus();
                    return;
                }

                LoadingScreen(true, "Agregando producto al pedido...");

                var cantidad = Convert.ToDouble(txtCantidad.Text);

                if (TextoBotonModal == "Agregar")
                {
                    await AgregarDetalleZ(cantidad, true);
                    productoSearch.Focus();
                }
                else
                {
                    await AgregarDetalleZ(cantidad, false);
                    //await ActualizarDetalleZ(DetalleZ, cantidad);
                }

                await Task.Delay(500);
                LoadingScreen(false);
                productoSearch.Text = string.Empty;
                //productoSearch.Focus();
            }
            catch (Exception ex)
            {
                //_zPedidoDetalleService.DeleteDetalle(ProductoAgregar.IdProducto);
                UnitOfWorkGlobal.RollBackTransaction();
                await IniciarServicios();
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error mientras se agregaba el producto al pedido: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region Context actions

        //Acciones del menu contextual de la lista - evento LongPress de la lista
        //Abre una ventana para editar la cantidad del producto
        private async void Editar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                DetalleZ = (ZPedidoDetalleDb)((MenuItem)sender).CommandParameter;

                IsLoading = true;
                TextoDeEspera = "Cargando la informacion del producto seleccionado para editar...";

                var pedidoZ = _zPedidoLocalService.GetPedidoZ();

                var producto = await _productoService.GetProducto(DetalleZ.IdProducto, Cliente.ClienteId);

                if (producto == null) throw new ArgumentNullException("Error consultando el producto seleccionado");
                if (producto.InformacionVenta == null) throw new ArgumentNullException("Falta información relacionada al producto!");

                ProductoAgregar = producto;

                IsUpdate = true;
                CargarProductoModal(ProductoAgregar, DetalleZ.Cantidad);

                await Task.Delay(500);
                IsLoading = false;

                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, modalAgregarProductoPedido, mainContainer });
                //AnimacionesPedido.AnimarModalAgregar(new VisualElement[] { ModalsContainer, mainRelative });
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                IsUpdate = false;
                IsLoading = false;
                DetalleZ = null;
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se cargaba el producto a editar: " + ex.Message, "Ok");
            }
        }

        //Elimina el producto seleccionado de la lista
        private async void Eliminar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                DetalleZ = (ZPedidoDetalleDb)((MenuItem)sender).CommandParameter;

                _zPedidoDetalleService.EliminarDetalle(DetalleZ);

                if (DetalleZ.EsCombo || DetalleZ.EsAncheta)
                    EliminarZProductosCombo(DetalleZ.IdProducto);

                var detalleActualizado = _zPedidoDetalleService.GetPedidoDetalleZ();
                ProductosPedidoZ = detalleActualizado;
                DependencyService.Get<IAndroidToast>().ShowToast("Producto eliminado satisfactoriamente");
                DetalleZ = null;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DetalleZ = null;
                await DisplayAlert("Alerta", ex.Message, "Ok");
            }
        }

        #endregion

        #endregion

        #region OnTapped

        //Extiende el contenedor de la observación
        private async void Observacion_OnTapped(object sender, EventArgs e)
        {
            try
            {
                obsContainer.IsVisible = !obsContainer.IsVisible;

                if (obsContainer.IsVisible)
                {
                    await AnimacionesPedido.RotarFlechaInformacionRuta(rotarImg);
                    return;
                }

                await AnimacionesPedido.RotarFlechaInformacionRuta(rotarImg, true);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", ex.Message, "Ok");
            }

        }

        //Cambiar cliente
        private async void Cliente_OnTapped(object sender, EventArgs e)
        {
            try
            {
                var detalle = _zPedidoDetalleService.GetAllData();

                if (detalle.Any())
                {
                    var msg = await DisplayAlert("Alerta", "Al cambiar el cliente se eliminaran los productos que estan cargados en el pedido, ¿Estas de acuerdo?", "Si", "No");
                    if (!msg)
                        return;
                }

                await Navigation.PushAsync(new ClienteRutaTabPage(this));
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se cargaban las pantallas de clientes: " + ex.Message, "Ok");
            }
        }

        //Opcion para saltarse un cliente de la lista
        private async void Compra_OnTapped(object sender, EventArgs e)
        {
            try
            {
                var pedidoZ = _zPedidoLocalService.GetPedidoZ();
                if ((pedidoZ.IdCliente == null || pedidoZ.IdCliente != null) && pedidoZ.NoIdentificacionCliente == "")
                {
                    await DisplayAlert("Alerta", "Debe cargar un cliente antes de realizar esta acción.", "Ok");
                    return;
                }

                if (Cliente.ClienteId == null)
                {
                    await DisplayAlert("Alerta", "No puede saltar un cliente nuevo!.", "Ok");
                    return;
                }

                AbrirModalMotivo();
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió el siguiente error mientras se abria la modal de motivos: " + ex.Message, "Ok");
            }
        }

        public async void CheckUserData_OnTapped(object s, EventArgs e)
        {
            try
            {
                if (Cliente == null)
                {
                    await DisplayAlert("Alerta", $"Debe cargar un cliente ver sus datos!", "Ok");
                    return;
                }

                if (Cliente.ClienteId == null || Cliente.ClienteId == 0)
                {
                    await DisplayAlert("Alerta", $"No se pueden visualizar los datos de un cliente recien agregado!", "Ok");
                    return;
                }

                var cModel = await _clienteService.GetClienteData(Cliente.ClienteId);

                if (cModel == null)
                {
                    await DisplayAlert("Alerta", $"No hubo resultados en la busqueda del cliente, intente nuevamente", "Ok");
                    return;
                }

                await Navigation.PushAsync(new InfoClientePage(cModel, true));
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió un error cagando la información del cliente:\n{ex.Message}", "Ok");
            }
        }

        #endregion

        #region OnItemSelected

        //Evento de los items de la lista de productos
        private async void ProductoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                var producto = (ProductoMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                LoadingScreen(true, "Consultando información del producto...");

                var productoCompleto = await _productoService.GetProducto(producto.IdProducto, Cliente.ClienteId);

                if (productoCompleto == null) throw new ArgumentNullException("No existe el producto que intenta consultar.");
                if (productoCompleto.InformacionVenta == null) throw new ArgumentNullException("Falta información referente al producto que intenta consultar.");

                ProductoAgregar = productoCompleto;

                CargarProductoModal(ProductoAgregar);

                await Task.Delay(500);

                LoadingScreen(false);

                AnimacionesPedido.AnimateAddModal(new VisualElement[] { modalAgregarProductoPedido, listaProductosContainer });
                QtyModalsOpen = true;
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                ProductoAgregar = null;
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió el siguiente error mientras se cargaba la informacion del producto seleccionado:\n\n{ex.Message}", "Ok");
            }
        }

        private async void ProductosPedidoListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                DetalleZ = (ZPedidoDetalleDb)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                LoadingScreen(true, "Cargando la informacion del producto seleccionado para editar...");

                var pedidoZ = _zPedidoLocalService.GetPedidoZ();

                var producto = await _productoService.GetProducto(DetalleZ.IdProducto, Cliente.ClienteId);
                if (producto == null) throw new ArgumentNullException("No existe el producto que intenta consultar.");
                if (producto.InformacionVenta == null) throw new ArgumentNullException("Falta información referente al producto que intenta consultar.");

                ProductoAgregar = producto;

                IsUpdate = true;
                CargarProductoModal(ProductoAgregar, DetalleZ.Cantidad);

                await Task.Delay(500);
                LoadingScreen(false);

                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, modalAgregarProductoPedido, mainContainer });
                QtyModalsOpen = true;
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                DetalleZ = null;
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrió un error mientras se cargaba el producto a editar:\n\n" + ex.Message, "Ok");
            }
        }

        private async void SugeridosList_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                var sugerido = (SuggestedProducts)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                LoadingScreen(true, "Consultando informacion del producto...");

                var productoMovil = await _productoService.GetProducto(sugerido.ProductId, Cliente.ClienteId);

                if (productoMovil == null)
                {
                    LoadingScreen(false);
                    await DisplayAlert("Alerta", "No se encontró informaión del producto.", "Ok");
                    return;
                }

                if (productoMovil.InformacionVenta == null) throw new ArgumentNullException("Falta información relacionada al producto!");

                ProductoAgregar = productoMovil;

                var existe = await VerificarSugeridoAgregado(ProductoAgregar.IdProducto);

                if (existe)
                {
                    LoadingScreen(false);
                    await DisplayAlert("Alerta", "Ya se agregó este producto al pedido.", "Ok");
                    return;
                }

                await AgregarDetalleZ(sugerido.ProductQuantity, true, true);

                LoadingScreen(false);
            }
            catch (Exception ex)
            {
                LoadingScreen(false);
                ProductoAgregar = null;
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió el siguiente error mientras se cargaba la informacion del producto seleccionado:\n\n{ex.Message}", "Ok");
            }
        }

        private async void NoStock_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió un error al tocar el item de la lista!", "Ok");
            }
        }

        #endregion

        #region OnUnfocused

        //Evento que se ejecuta cuando el editor de observacion del pedido pierde el foco
        private async void Observacion_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(observacionEditor.Text)) return;

                var observacion = observacionEditor.Text;
                Observacion = observacion;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrió el siguiente error mientras se guardaba la observación: " + ex.Message, "Ok");
            }

        }

        //Guardar la observacion de los registros del motivo
        private async void ObservacionMotivo_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                var observacion = observacion2Editor.Text ?? "";
                ObservacionMotivo = observacion;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Alerta", "Ocurrió el siguiente error mientras se guardaba la observacion para el motivo : " + ex.Message, "Ok");
            }
        }

        #endregion

        #region OnTextChanged

        //Evento que se produce cuando cambia la cantidad del producto en la ventana modal
        private async void Cantidad_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCantidad.Text))
                {
                    lblPrecioUnitario.Text = "$0";
                    lblTotal.Text = "$0";
                    return;
                }

                var cantidad = Convert.ToInt32(txtCantidad.Text);

                if (cantidad == 0)
                {
                    lblPrecioUnitario.Text = "$0";
                    lblTotal.Text = "$0";
                    return;
                }

                lblPrecioUnitario.Text = "$" + PrecioPorCantidad(cantidad, ProductoAgregar).ToString("#,###,###.##");
                lblTotal.Text = "$" + PrecioPorCantidad(cantidad, ProductoAgregar, true).ToString("#,###,###.##");
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        #endregion

        #region Pickers

        private async void MotivoPicker_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (motivoPicker.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (MotivoMovil)picker.SelectedItem;

                Motivo = item.MotivoId;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error de Selección", ex.Message, "Ok");
            }
        }

        #endregion

        #region Cuando se presiona el back button del telefono

        protected override bool OnBackButtonPressed()
        {
            try
            {
                if (NoExistenceListContainer.IsVisible)
                {
                    if (QtyModalsOpen)
                    {
                        AnimacionesPedido.AnimateAddModal(new VisualElement[] { NoExistenceListContainer, modalAgregarProductoPedido }, true);
                        return true;
                    }

                    if (SuggestedModalsOpen)
                    {
                        AnimacionesPedido.AnimateAddModal(new VisualElement[] { NoExistenceListContainer, SugeridosListContainer }, true);
                        return true;
                    }

                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, NoExistenceListContainer, mainContainer }, true);
                    return true;
                }

                if (SugeridosListContainer.IsVisible)
                {
                    SuggestedModalsOpen = false;
                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, SugeridosListContainer, mainContainer }, true);
                    return true;
                }

                if (modalAgregarProductoPedido.IsVisible)
                {
                    if (ProductModalsOpen)
                    {
                        AnimacionesPedido.AnimateAddModal(new VisualElement[] { modalAgregarProductoPedido, listaProductosContainer }, true);
                        QtyModalsOpen = false;
                        ProductoAgregar = null;
                        DetalleZ = null;
                        LimpiarModalAgregar();
                        productoSearch.Focus();
                        return true;
                    }

                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, modalAgregarProductoPedido, mainContainer }, true);
                    QtyModalsOpen = false;
                    ProductoAgregar = null;
                    DetalleZ = null;
                    LimpiarModalAgregar();
                    return true;
                }

                if (listaProductosContainer.IsVisible)
                {
                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, listaProductosContainer, mainContainer }, true);
                    ProductModalsOpen = false;
                    LimpiarModalProductos();
                    return true;
                }

                if (modalMotivo.IsVisible)
                {
                    CerrarModalMotivo();
                    return true;
                }

                return base.OnBackButtonPressed();
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                SeguimientoDeErrores.AddEntry(ex);
                return false;
            }
        }

        private void CerrarModales()
        {
            if (NoExistenceListContainer.IsVisible)
            {
                if (QtyModalsOpen)
                {
                    AnimacionesPedido.AnimateAddModal(new VisualElement[] { NoExistenceListContainer, modalAgregarProductoPedido }, true);
                    return;
                }

                if (SuggestedModalsOpen)
                {
                    AnimacionesPedido.AnimateAddModal(new VisualElement[] { NoExistenceListContainer, SugeridosListContainer }, true);
                    return;
                }

                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, NoExistenceListContainer, mainContainer }, true);
                return;
            }

            if (SugeridosListContainer.IsVisible)
            {
                SuggestedModalsOpen = false;
                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, SugeridosListContainer, mainContainer }, true);
                return;
            }

            if (modalAgregarProductoPedido.IsVisible)
            {
                if (ProductModalsOpen)
                {
                    AnimacionesPedido.AnimateAddModal(new VisualElement[] { modalAgregarProductoPedido, listaProductosContainer }, true);
                    IsUpdate = false;
                    QtyModalsOpen = false;
                    ProductoAgregar = null;
                    DetalleZ = null;
                    LimpiarModalAgregar();
                    productoSearch.Focus();
                    return;
                }

                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, modalAgregarProductoPedido, mainContainer }, true);
                IsUpdate = false;
                QtyModalsOpen = false;
                ProductoAgregar = null;
                DetalleZ = null;
                LimpiarModalAgregar();
                return;
            }

            if (listaProductosContainer.IsVisible)
            {
                AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, listaProductosContainer, mainContainer }, true);
                ProductModalsOpen = false;
                LimpiarModalProductos();
                return;
            }

            if (modalMotivo.IsVisible)
            {
                CerrarModalMotivo();
                return;
            }
        }

        #endregion

        #endregion

        #region Métodos

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        //Inicializa variables
        private void InicializarValores()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                BindingContext = this;
                LoadTemplate();
                infiniteProductoList.ItemTemplate = new DataTemplate(typeof(ProductosListCell));
                SugeridosList.ItemTemplate = new DataTemplate(typeof(SuggestedProductsListCell));
                NoExistenceList.ItemTemplate = new NoStockListTemplateSelector();
            });

        }

        ////Cargar datos iniciales de la vista
        private async void CargarDatos(ClienteMovil idCliente = null, bool clienteSaltado = false)
        {
            try
            {
                LoadingScreen(true, "Cargando Datos...\nEspere por favor");

                _criterio = 0;
                InicializarValores();
                await IniciarServicios();

                await LoadData(idCliente, clienteSaltado);
                LoadingScreen(false);
            }
            catch (Exception ex)
            {
                UnitOfWorkGlobal.RollBackTransaction();
                await IniciarServicios();
                LoadingScreen(false);
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error cargando datos", "Ocurrio el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async Task IniciarServicios()
        {
            await Task.Run(() =>
            {
                _pedidoService = new PedidoService(App.LocalData.Servidor);
                _productoService = new ProductosService(App.LocalData.Servidor);
                _motivoService = new MotivoService(App.LocalData.Servidor);
                _clienteService = new ClienteService(App.LocalData.Servidor);

                _zPedidoDetalleService = new ZPedidoDetalleLocalService();
                _clienteLocalService = new ClienteLocalService();
                _cVisitadosLocalService = new ClientesVisitadosLocalService();
                _registroXProcesarService = new RegistrosParaServidorLocalService();
                _pedidoLocalService = new PedidoLocalService();
                _zComboService = new ZPedidoCombosService();
                _zPedidoLocalService = new ZPedidoLocalService();
                _productoLocalService = new ProductosLocalService();
                _pComboLocalService = new ProductosComboLocalService();
                _paramLocalService = new ParametrizarLocalService();

                _paramCajaServidorService = new ParametrizarCajaServidorService();
                _cVisitadosServidorService = new ClientesVisitadosServidorService();
                _syncService = new SyncServidorService();
                _pComboServidorService = new ProductoComboServidorService();
                _locationServerService = new LastLocationServidorService();
            });
        }

        private bool CheckZpedido(ZPedidoDb p)
        {
            if (p.FechaPedido.Date != CurrentDate)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alerta", "Se procederá a eliminar el pedido cargado en la Z, ya que pertence a una fecha anterior y podría alterar la ruta actual!", "Ok");
                });

                return true;
            }

            return false;
        }

        ////Crea un nuevo pedido y carga el cliente que sigue en la ruta actual si existe alguna
        private async Task NuevoPedido(ClienteMovil idCliente = null)
        {
            var currentPedidoId = await GetUltimoIdPedido();
            var nuevoPedido = ZPedidoDb.NuevoPedidoZ(currentPedidoId);
            _zPedidoLocalService.RegistrarPedidodZ(nuevoPedido);

            if (idCliente != null)
            {
                Cliente = idCliente;
                return;
            }

            Cliente = null;

            if (App.LocalData.Servidor)
            {
                if (await _syncService.CheckExigeOrden())
                    await CargarClienteRuta();

                return;
            }

            await CargarClienteRuta();
        }

        ////Carga el cliente que sigue respecto al orden establecido
        private async Task CargarClienteRuta()
        {
            var ruta = GlobalVar.Ruta;

            ClientesRutasMovil cliente = null;

            if (ruta != null)
            {
                cliente = await GetClienteRuta(ruta.RutaId);
            }

            if (cliente == null)
            {
                Cliente = null;
                return;
            }

            Cliente = cliente.Cliente;
        }

        ////Metodo de interfaz para cargar el cliente desde otras vistas de pedido
        public async Task<bool> CargarCliente(ClienteMovil cliente)
        {
            if (cliente == null)
            {
                await DisplayAlert("Alerta", "Ha ocurrido un error con el cliente que intenta cargar.\nContacte con el administrador de la aplicación.", "Ok");
                return false;
            }

            Cliente = cliente;
            ProductosPedidoZ = new List<ZPedidoDetalleDb>();

            UnitOfWorkGlobal.InitTransaction();

            _zComboService.EliminarTodoComboZ();
            _zPedidoDetalleService.EliminarTodoDetalle();

            UnitOfWorkGlobal.EndTransaction();

            return true;
        }

        //Cargar plantilla de la lista de productos del pedido
        private void LoadTemplate()
        {
            productosPedido.ItemTemplate = new DataTemplate(() =>
            {
                #region List Item template

                var nombre = new Label
                {
                    Style = (Style)Application.Current.Resources["listTitle"],
                };
                nombre.SetBinding(Label.TextProperty, new Binding("Descripcion"));

                var cantidad = new Label
                {
                    Style = (Style)Application.Current.Resources["secondaryListText"],
                    HorizontalOptions = LayoutOptions.StartAndExpand,
                };
                cantidad.SetBinding(Label.TextProperty, new Binding("MostrarCantidadDetalle"));

                var precio = new Label
                {
                    Style = (Style)Application.Current.Resources["secondaryListText"],
                    HorizontalOptions = LayoutOptions.FillAndExpand,
                    HorizontalTextAlignment = TextAlignment.End
                };
                precio.SetBinding(Label.TextProperty, new Binding("MostrarPrecioDetalle"));

                var total = new Label
                {
                    Style = (Style)Application.Current.Resources["secondaryListText"],
                    HorizontalOptions = LayoutOptions.EndAndExpand,
                    HorizontalTextAlignment = TextAlignment.End
                };
                total.SetBinding(Label.TextProperty, new Binding("MostrarTotalDetalle"));

                var panelSuperior = new StackLayout
                {
                    Spacing = 3,
                    Children = { nombre, precio },
                    Orientation = StackOrientation.Horizontal
                };

                var panelInferior = new StackLayout
                {
                    Spacing = 3,
                    Children = { cantidad, total },
                    Orientation = StackOrientation.Horizontal
                };

                var panelContainer = new StackLayout
                {
                    Children = { panelSuperior, panelInferior },
                    Orientation = StackOrientation.Vertical,
                    Padding = new Thickness(8),
                    BackgroundColor = Color.White
                };

                var container = new StackLayout
                {
                    Spacing = 3,
                    Padding = new Thickness(3, 2),
                    Children = { panelContainer },
                    Orientation = StackOrientation.Vertical
                };
                #endregion

                #region Context Actions

                var editAction = new MenuItem { Text = "Editar" };
                editAction.Clicked += Editar_OnClicked;
                editAction.SetBinding(MenuItem.CommandParameterProperty, new Binding("."));

                var deleteAction = new MenuItem { Text = "Eliminar" };
                deleteAction.Clicked += Eliminar_OnClicked;
                deleteAction.SetBinding(MenuItem.CommandParameterProperty, new Binding("."));

                #endregion

                return new ViewCell { View = container, ContextActions = { /*editAction,*/ deleteAction } };
            });
        }

        //Cargar tabla de precios por cantidad en la ventana modal
        private void CargarTabla(ProductoMovil selectedItem)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                //Cantidades
                lblCantidad1.Text = selectedItem.Cantidad1.ToString();
                lblCantidad2.Text = selectedItem.Cantidad2.ToString();
                lblCantidad3.Text = selectedItem.Cantidad3.ToString();
                lblCantidad4.Text = selectedItem.Cantidad4.ToString();

                //Precios
                lblPrecio1.Text = selectedItem.PrecioPublico1.ToString("C");
                lblPrecio2.Text = selectedItem.PrecioPublico2.ToString("C");
                lblPrecio3.Text = selectedItem.PrecioPublico3.ToString("C");
                lblPrecio4.Text = selectedItem.PrecioPublico4.ToString("C");

                //Totales
                lblTotal1.Text = (selectedItem.Cantidad1 * selectedItem.PrecioPublico1).ToString("C");
                lblTotal2.Text = (selectedItem.Cantidad2 * selectedItem.PrecioPublico2).ToString("C");
                lblTotal3.Text = (selectedItem.Cantidad3 * selectedItem.PrecioPublico3).ToString("C");
                lblTotal4.Text = (selectedItem.Cantidad4 * selectedItem.PrecioPublico4).ToString("C");
            });
        }

        //Calcular precio por cantidad
        private double PrecioPorCantidad(double cantidad, ProductoMovil sItem, bool total = false)
        {
            if (cantidad <= 0) return 0;

            if (sItem.Cantidad1 <= cantidad && cantidad < sItem.Cantidad2)
            {
                return !total ? sItem.PrecioPublico1 : sItem.PrecioPublico1 * cantidad;
            }

            if (sItem.Cantidad2 <= cantidad && cantidad < sItem.Cantidad3)
            {
                return !total ? sItem.PrecioPublico2 : sItem.PrecioPublico2 * cantidad;
            }

            if (sItem.Cantidad3 <= cantidad && cantidad < sItem.Cantidad4)
            {
                return !total ? sItem.PrecioPublico3 : sItem.PrecioPublico3 * cantidad;
            }

            return !total ? sItem.PrecioPublico4 : sItem.PrecioPublico4 * cantidad;
        }

        //Cargar combo de motivos
        private void CargarCombo()
        {
            motivoPicker.Title = "Escoja un motivo";
            motivoPicker.SetBinding(Picker.ItemsSourceProperty, "ListaMotivos");
            motivoPicker.ItemDisplayBinding = new Binding("Descripcion");
        }

        #endregion

        #region Metodos nuevos

        private async Task LoadData(ClienteMovil idCliente = null, bool clienteSaltado = false)
        {
            await Task.Run(async () =>
            {
                if (!clienteSaltado)
                    await GetMotivos();

                var pedidoZ = _zPedidoLocalService.GetPedidoZ();

                if (pedidoZ != null)
                {
                    await SetNumeroPedido();

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        fechaPedido.Date = pedidoZ.FechaPedido;

                        if (CheckZpedido(pedidoZ))
                        {
                            UnitOfWorkGlobal.InitTransaction();

                            _zPedidoLocalService.DeleteAllData();
                            _zPedidoDetalleService.DeleteAllData();

                            UnitOfWorkGlobal.EndTransaction();

                            await NuevoPedido();
                            return;
                        }

                        if (pedidoZ.IdCliente == null && idCliente != null)
                        {
                            Cliente = idCliente;
                            CargarPedidoZ = pedidoZ;
                            return;
                        }

                        if (pedidoZ.IdCliente == null && pedidoZ.NoIdentificacionCliente != "")
                        {
                            Cliente = await _clienteLocalService.GetClienteNuevo(pedidoZ.NoIdentificacionCliente);
                            CargarPedidoZ = pedidoZ;
                            return;
                        }

                        if (pedidoZ.IdCliente == null && pedidoZ.NoIdentificacionCliente == string.Empty)
                        {
                            Cliente = null;
                            return;
                        }

                        var clienteInfo = await _clienteService.GetClienteInfo(pedidoZ.IdCliente, pedidoZ.NoIdentificacionCliente);

                        Cliente = clienteInfo;
                        CargarPedidoZ = pedidoZ;
                    });

                    return;
                }

                ProductosPedidoZ = new List<ZPedidoDetalleDb>();

                if (idCliente != null)
                {
                    await NuevoPedido(idCliente);
                    return;
                }

                await NuevoPedido();
                await SetNumeroPedido();
            });
        }

        private async Task SetNumeroPedido()
        {
            await Task.Run(() =>
            {
                var pedidoZ = _zPedidoLocalService.GetPedidoZ();
                NroPedido = pedidoZ?.PedidoId;
            });
        }

        private async Task<bool> VerificarSugeridoAgregado(int productoId)
        {
            var existe = false;

            await Task.Run(() =>
            {
                var productoEnZ = _zPedidoDetalleService.GetDetalle(productoId);

                existe = productoEnZ != null;
            });

            return existe;
        }

        //Metodos para cuando se toca un producto de la lista
        private void CargarProductoModal(ProductoMovil producto, double cantidadZ = 0)
        {
            NombreProducto = producto.DescripcionLarga;

            if (CheckPrecioUnico())
            {
                AsignarValoresSinDpc(producto, cantidadZ);
            }
            else
            {
                AsignarValoresConDpc(producto, cantidadZ);
            }

            if (IsUpdate)
            {
                txtCantidad.Text = cantidadZ.ToString();
                TextoBotonModal = "Actualizar";
                return;
            }

            txtCantidad.Text = "1";
            TextoBotonModal = "Agregar";
        }

        private void AsignarValoresSinDpc(ProductoMovil p, double qty)
        {
            lblPrecioEspecial.Text = "$" + p.PrecioPublico1.ToString("###,##0");
            lblPrecioUnitario.Text = "$" + p.PrecioPublico1.ToString("###,##0");
            lblTotal.Text = IsUpdate ? "$" + (qty * p.PrecioPublico1).ToString("##,###,##0")
                                       : "$" + p.PrecioPublico1.ToString("#,###,##0");
            txtCantidad.Text = qty.ToString();
            lblEmbalaje.Text = p.Embalaje.ToString();

            tablaPrecios.IsVisible = false;
            especialLayout.IsVisible = true;
        }

        private void AsignarValoresConDpc(ProductoMovil p, double qty)
        {
            CargarTabla(p);
            lblPrecioUnitario.Text = "$" + PrecioPorCantidad(qty, p).ToString("##,###,##0");
            lblTotal.Text = IsUpdate ? "$" + PrecioPorCantidad(qty, p, true).ToString("##,###,##0")
                                       : "$" + p.PrecioPublico1.ToString("#,###,##0");
            txtCantidad.Text = qty.ToString();
            lblEmbalaje.Text = p.Embalaje.ToString();

            tablaPrecios.IsVisible = true;
            especialLayout.IsVisible = false;
        }

        //Guardar detalle del pedido en Z
        private async Task AgregarDetalleZ(double cantidadProducto, bool agregar, bool sugerido = false)
        {
            if (App.LocalData.Servidor)
            {
                var list = await GetNoStockProductList(cantidadProducto, agregar);

                if (await CheckStock(list))
                {
                    return;
                }
            }

            var pedido = _zPedidoLocalService.GetPedidoZ();
            if (pedido == null)
            {
                throw new Exception("No hay pedido en la Z");
            }

            ZPedidoDetalleDb detalleZActual = null;

            UnitOfWorkGlobal.InitTransaction();

            if (!agregar && DetalleZ != null)
            {
                detalleZActual = _zPedidoDetalleService.GetDetalle(DetalleZ.IdProducto);

                detalleZActual.Cantidad = cantidadProducto;
                ActualizarZ(detalleZActual);

                CerrarModales();
                DetalleZ = null;
            }
            else
            {
                detalleZActual = _zPedidoDetalleService.GetDetalle(ProductoAgregar.IdProducto);

                if (detalleZActual != null)
                {
                    detalleZActual.Cantidad = detalleZActual.Cantidad + cantidadProducto;
                    ActualizarZ(detalleZActual);
                }
                else
                {
                    var detalle = await ArmarDetalleZ(cantidadProducto, pedido.PedidoId);
                    var idDetalleZ = _zPedidoDetalleService.RegistrarDetalleZ(detalle);

                    if (detalle.EsCombo || detalle.EsAncheta)
                    {
                        if (App.LocalData.Servidor)
                        {
                            var pId = detalle.PedidoId;
                            var productosCombo = await _pComboServidorService.ConsultarProductosCombo(detalle.IdProducto);
                            _zComboService.GuardarComboServidor(productosCombo, pId, idDetalleZ);
                        }
                        else
                        {
                            GuardarZProductosCombo(detalle);
                        }
                    }
                }
            }

            UnitOfWorkGlobal.EndTransaction();

            ActualizarListaDetallePedido();

            DependencyService.Get<IAndroidToast>().ShowToast("Producto agregado exitosamente.");

            if (!sugerido)
                CerrarModales();
        }

        private void ActualizarZ(ZPedidoDetalleDb zDetalle)
        {
            zDetalle.PrecioVenta = AsignarNuevoPrecio(zDetalle.Cantidad);
            zDetalle.Total = (zDetalle.Cantidad * zDetalle.PrecioVenta);

            _zPedidoDetalleService.ActualizarDetalle(zDetalle);
        }

        private void ActualizarListaDetallePedido()
        {
            var detalleActualizadoZ = _zPedidoDetalleService.GetPedidoDetalleZ();
            ProductosPedidoZ = detalleActualizadoZ;
        }

        private async Task<List<ProductosSinExistencia>> GetNoStockProductList(double qty, bool agregar = false)
        {
            var list = new List<ProductosSinExistencia>();

            var pEnZ = UnitOfWorkGlobal.ZPedidoDetalleRepository.Get(x => x.IdProducto == ProductoAgregar.IdProducto);

            if ((ProductoAgregar.EsCombo || ProductoAgregar.EsAncheta) && pEnZ.Any())
            {
                //desglosar
                var productosCombos = UnitOfWorkGlobal.ZPedidoComboRepository.Get(x => x.ProductoId == ProductoAgregar.IdProducto);
                var lista = productosCombos.Select(x => new ProductosSinExistencia
                {
                    ProductoId = x.ProductoId,
                    ProductoComboId = x.ProductoComboId,
                    Descripcion = ProductoAgregar.DescripcionLarga,
                    DescripcionCombo = string.Empty,
                    Cantidad = x.Cantidad * qty,
                    EsCombo = false
                }).ToList();

                list.AddRange(lista);

                list = ActualizarExistenciaConZ(list);
            }
            else
            {
                if (ProductoAgregar.EsCombo || ProductoAgregar.EsAncheta)
                {
                    var productosComboInternos = await _pComboServidorService.ConsultarProductosCombo(ProductoAgregar.IdProducto);
                    var internosDesglosados = DesglosarCombosServidor(productosComboInternos, qty);

                    list.AddRange(internosDesglosados);
                    list = ActualizarExistenciaConZ(list);
                    return list;
                }

                var producto = new ProductosSinExistencia
                {
                    ProductoId = (ProductoAgregar.EsCombo || ProductoAgregar.EsAncheta) ? ProductoAgregar.IdProducto : 0,
                    ProductoComboId = (ProductoAgregar.EsCombo || ProductoAgregar.EsAncheta) ? 0 : ProductoAgregar.IdProducto,
                    Descripcion = (ProductoAgregar.EsCombo || ProductoAgregar.EsAncheta) ? ProductoAgregar.DescripcionLarga : string.Empty,
                    DescripcionCombo = (ProductoAgregar.EsCombo || ProductoAgregar.EsAncheta) ? string.Empty : ProductoAgregar.DescripcionLarga,
                    Cantidad = qty,
                    EsCombo = false
                };

                list.Add(producto);

                list = ActualizarExistenciaConZ(list);
            }

            if (!agregar)
            {
                var zQty = ProductosPedidoZ.FirstOrDefault(x => x.IdProducto == ProductoAgregar.IdProducto);

                List<ZPedidoComboDb> desglosados = new List<ZPedidoComboDb>();

                if (zQty.EsCombo || zQty.EsAncheta)
                {
                    desglosados = _zComboService.GetProductos(zQty.IdProducto);

                    foreach (var i in desglosados)
                    {
                        i.Cantidad = i.Cantidad * zQty.Cantidad;
                    }
                }
                else
                {
                    var unicoProducto = new ZPedidoComboDb
                    {
                        ProductoId = 0,
                        ProductoComboId = zQty.IdProducto,
                        Cantidad = zQty.Cantidad
                    };

                    desglosados.Add(unicoProducto);
                }

                list = (from x in list
                        join xa in desglosados on x.ProductoComboId equals xa.ProductoComboId
                        select new ProductosSinExistencia
                        {
                            ProductoId = x.ProductoId,
                            ProductoComboId = x.ProductoComboId,
                            Descripcion = x.Descripcion,
                            DescripcionCombo = x.DescripcionCombo,
                            Cantidad = x.Cantidad - xa.Cantidad,
                            EsCombo = false
                        }).ToList();
            }

            return list;
        }

        private List<ProductosSinExistencia> TransformarSinExistencia(List<ZPedidoDetalleDb> detalle)
        {
            var idProductos = (from x in detalle
                               select new ProductosSinExistencia
                               {
                                   ProductoId = x.EsCombo ? x.IdProducto : 0,
                                   ProductoComboId = x.EsCombo ? 0 : x.IdProducto,
                                   Descripcion = x.EsCombo ? x.Descripcion : string.Empty,
                                   DescripcionCombo = x.EsCombo ? string.Empty : x.Descripcion,
                                   Cantidad = x.Cantidad,
                                   EsCombo = x.EsCombo
                               }).ToList();

            return idProductos;
        }

        private List<ProductosSinExistencia> DesglosarCombosServidor(List<PedidoComboDb> productosInternosCombo, double qty)
        {
            var desglose = productosInternosCombo.Select(x => new ProductosSinExistencia
            {
                ProductoId = x.ProductoId,
                ProductoComboId = x.ProductoComboId,
                Descripcion = ProductoAgregar.DescripcionLarga,
                DescripcionCombo = string.Empty,
                Cantidad = x.Cantidad * qty,
                EsCombo = false
            }).ToList();

            return desglose;
        }

        private async Task<ZPedidoDetalleDb> ArmarDetalleZ(double qty, string pId)
        {
            var cAlterno = await GetCodigoAlterno(ProductoAgregar.IdProducto);

            var nuevoDetalleZ = new ZPedidoDetalleDb
            {
                PedidoId = pId,
                PedidoDetalleId = _zPedidoDetalleService.GetConsecutivoPorPedido(pId),
                Descripcion = ProductoAgregar.DescripcionLarga,
                IdProducto = ProductoAgregar.IdProducto,
                Cantidad = qty,
                EsCombo = ProductoAgregar.EsCombo,
                //Precio = ProductoAgregar.PrecioPublico1,
                Precio = PrecioPorCantidad(qty, ProductoAgregar),
                Total = PrecioPorCantidad(qty, ProductoAgregar, true),
                UsuarioId = App.LocalData.IdVendedor,
                VendedorId = App.LocalData.IdVendedor,
                DescripcionCorta = ProductoAgregar.DescripcionCorta,
                EquipoId = App.LocalData.IdEquipo,
                AplicaPuntos = ProductoAgregar.InformacionVenta.AplicaPuntos,
                CanalId = ProductoAgregar.InformacionVenta.CanalId,
                ListaId = ProductoAgregar.InformacionVenta.ListaId,
                EventoId = ProductoAgregar.InformacionVenta.EventoId,
                CantidadDpc = ProductoAgregar.InformacionVenta.CantidadDpc,
                Dc1 = ProductoAgregar.Dc1,
                Dc2 = ProductoAgregar.Dc2,
                Dc3 = ProductoAgregar.Dc3,
                Dc4 = ProductoAgregar.Dc4,
                Dc5 = ProductoAgregar.Dc5,
                Df1 = ProductoAgregar.Df1,
                Df2 = ProductoAgregar.Df2,
                Df3 = ProductoAgregar.Df3,
                Df4 = ProductoAgregar.Df4,
                Df5 = ProductoAgregar.Df5,
                ImpoConsumo = ProductoAgregar.InformacionVenta.ImpoConsumo,
                MargenLiquidacion = ProductoAgregar.InformacionVenta.MargenLiquidacion,
                MargenProducto = ProductoAgregar.InformacionVenta.MargenProducto,
                MargenVenta = ProductoAgregar.InformacionVenta.MargenVenta,
                PrecioCosto = ProductoAgregar.InformacionVenta.PrecioCosto,
                PrecioVenta = PrecioPorCantidad(qty, ProductoAgregar),
                //PrecioVenta = ProductoAgregar.InformacionVenta.PrecioPublico,
                PrecioCostoPromedio = ProductoAgregar.InformacionVenta.PrecioCostoPromedio,
                PrecioPublicoReal = ProductoAgregar.InformacionVenta.PrecioPublicoReal,
                ValorIvaCompra = ProductoAgregar.InformacionVenta.IvaCompraValor,
                ValorIvaVenta = ProductoAgregar.InformacionVenta.IvaVentaValor,
                PrefijoIvaCompra = ProductoAgregar.InformacionVenta.IvaCompra,
                PrefijoIvaVenta = ProductoAgregar.InformacionVenta.IvaVenta,
                DescuentoProducto = ProductoAgregar.InformacionVenta.DescuentoProducto,
                CodigoAlterno = cAlterno,
                TipoLiquidacionId = ProductoAgregar.InformacionVenta.TipoLiquidacionId,
                IvaCompraId = ProductoAgregar.IvaCompraId,
                IvaVentaId = ProductoAgregar.IvaVentaId,
                Embalaje = ProductoAgregar.Embalaje,
                EsAlterno = ProductoAgregar.EsAlterno,
                EsAncheta = ProductoAgregar.EsAncheta,
                EsBolsa = ProductoAgregar.EsBolsa,
                EsConcesion = ProductoAgregar.EsConcesion,
                EsObsequio = ProductoAgregar.EsObsequio,
                EsProduccion = ProductoAgregar.EsProduccion,
                EsServicio = ProductoAgregar.EsServicio,
                Interno = ProductoAgregar.Interno,
                NoManejaInventario = ProductoAgregar.NoManejaInventario,
                PerteneceAsociacion = ProductoAgregar.PerteneceAsociacion,
                ProductoWeb = ProductoAgregar.ProductoWeb,
                TieneLote = ProductoAgregar.TieneLote,
                TieneSerial = ProductoAgregar.TieneSerial,
                VenderXFraccion = ProductoAgregar.VenderXFraccion,
                VenderXPeso = ProductoAgregar.VenderXPeso
            };

            return nuevoDetalleZ;
        }

        private double AsignarNuevoPrecio(double cantidad)
        {
            var p = ProductoAgregar;

            if (p.Cantidad1 <= cantidad && cantidad < p.Cantidad2)
            {
                return p.PrecioPublico1;
            }

            if (p.Cantidad2 <= cantidad && cantidad < p.Cantidad3)
            {
                return p.PrecioPublico2;
            }

            if (p.Cantidad3 <= cantidad && cantidad < p.Cantidad4)
            {
                return p.PrecioPublico3;
            }

            return p.PrecioPublico4;
        }

        private async Task<bool> CheckStock(List<ProductosSinExistencia> pNoStock, bool guardando = false)
        {
            var sinExistencia = await GetProductosSinExistencia(pNoStock);

            if (sinExistencia.Count > 0)
            {
                if (guardando)
                {
                    Activo = true;
                    ProductsWithoutExistence = sinExistencia;
                    LoadingScreen(false);
                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, NoExistenceListContainer, mainContainer });
                    await DisplayAlert("Información",
                                        "A continuación se le muestra una lista que contiene los \nproductos que no tienen existencias suficientes para \nsatisfacer la cantidad pedida!",
                                        "Ok");

                    return true;
                }

                ProductsWithoutExistence = sinExistencia;
                LoadingScreen(false);

                if (IsUpdate)
                {
                    AnimacionesPedido.AnimateAddModal(new VisualElement[] { NoExistenceListContainer, modalAgregarProductoPedido });
                }
                else
                {
                    AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, NoExistenceListContainer, mainContainer });
                }

                return true;
            }

            return false;
        }

        //Mostrar la modal de productos
        private async Task CargarListaModalProductos()
        {
            var pedidoZ = _zPedidoLocalService.GetPedidoZ();
            if (pedidoZ.NoIdentificacionCliente == "")
            {
                await DisplayAlert("Alerta", "Debe escoger un cliente antes de agregar productos al pedido.", "Ok");
                return;
            }

            ProductModalsOpen = true;
            AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, listaProductosContainer, mainContainer });
            productoSearch.Focus();
        }

        //Limpiar la modal de productos
        private void LimpiarModalProductos()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                productoSearch.Text = "";
                ListaProductos = new ObservableCollection<ProductoMovil>();
                Busqueda = "";
            });
        }

        //Limpiar la modal de agregar productos
        private void LimpiarModalAgregar()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                lblNombreProducto.Text = string.Empty;
                lblPrecioEspecial.Text = "$0";
                lblPrecioUnitario.Text = "$0";
                lblEmbalaje.Text = string.Empty;
                tablaPrecios.IsVisible = false;
                especialLayout.IsVisible = false;
                txtCantidad.Text = string.Empty;
                lblTotal.Text = "$0";
            });

        }

        //Obtiene el consecutivo del pedido local
        private int GetIdPedido()
        {
            return UnitOfWorkGlobal.PedidoRepository.Consecutivo(x => x.Consecutivo);
        }

        //Arma el objeto del pedido movil y lo retorna para guardarlo local
        private PedidoMovil GetPedidoConstruido(ZPedidoDb pedidoZ, List<ZPedidoDetalleDb> pedidoDetalleZ, List<ZPedidoComboDb> combos, ClientesVisitadosMovil cVisitado)
        {
            var pedidoMovil = EntityConverterMovil.PedidoZPedidoMovil(pedidoZ, pedidoDetalleZ, combos, App.LocalData.Servidor);

            pedidoMovil.Visitado = cVisitado;
            pedidoMovil.NoIdentificacionCliente = Cliente.NoIdentificacion;
            pedidoMovil.NombreCliente = lblCliente.Text;

            return pedidoMovil;
        }

        public async Task<int> GetUltimoIdPedido()
        {
            var pedidosLocales = await _pedidoLocalService.GetPedido();

            if (pedidosLocales == null)
            {
                return await GetLastId();
            }
            else
            {
                return await _pedidoLocalService.GetConsecutivo();
            }
        }

        //Arma el objeto de clientes visitados y lo retorna para guardarlo local
        private ClientesVisitadosMovil GetClienteVisitadoNuevo(int? clienteId,
                                                                string pedidoId = "",
                                                                short motivoId = 0,
                                                                string observacionMotivo = "",
                                                                double?[] location = null)
        {
            var visitado = new ClientesVisitadosMovil
            {
                IdPedido = pedidoId,
                IdCliente = clienteId,
                IdMotivo = motivoId,
                IdRuta = GlobalVar.Ruta != null ? GlobalVar.Ruta.RutaId : 0,
                IdVendedor = App.LocalData.IdVendedor,
                Observacion = observacionMotivo,
                FechaVisita = DateTime.Now,
                SubidoAServidor = App.LocalData.Servidor,
                NoIdentificacionCliente = Cliente.NoIdentificacion,
                Latitud = location?[0],
                Longitud = location?[1]
            };

            return visitado;
        }

        //Arma el objeto de Registro por procesar y lo guarda
        private void GuardarRegistroXProcesarNuevo(string noRegistro, TipoSubida uploadType)
        {
            var registroXProcesar = new RegistrosParaServidor
            {
                FechaRegistro = DateTime.Now.Date,
                NoRegistro = noRegistro,
                TipoSubida = uploadType,
                Procesado = false
            };

            _registroXProcesarService.NuevoRegistro(registroXProcesar);
        }

        private async Task LimpiarVista()
        {
            await CopiarBd("App_Plus.sqlite", "Xion");
            await CopiarBd("App_Plus_Location.sqlite", "Xion");
            Cliente = null;
        }

        //Realizar copia de seguridad en una carpeta del sistema android 
        private async Task CopiarBd(string fileName, string folderName)
        {
            try
            {
                await FileManager.CopyFile(fileName, folderName);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DependencyService.Get<IAndroidToast>().ShowToast($"No se pudo copiar la Base de datos:\n\n{ex.Message}");
            }
        }

        //Verifica si se tiene que mostrar la tabla del DPC
        private bool CheckPrecioUnico()
        {
            return ProductoAgregar.PrecioPublico1 == ProductoAgregar.PrecioPublico2
                   && ProductoAgregar.PrecioPublico3 == ProductoAgregar.PrecioPublico4
                   && ProductoAgregar.PrecioPublico1 == ProductoAgregar.PrecioPublico3
                   && ProductoAgregar.PrecioPublico2 == ProductoAgregar.PrecioPublico4;
        }

        //Guarda el pedido en la bd local
        private async Task GuardarPedidoLocal(PedidoMovil pedido)
        {
            await _pedidoLocalService.RegistrarPedido(pedido);
        }

        //Guarda el pedido en la bd seervidor
        private async Task<List<ProductosSinExistencia>> GuardarPedidoServidor(PedidoMovil pm)
        {
            return await _pedidoService.RegistrarPedido(pm);
        }

        //Guarda los registros de las visitas con motivos en el servidor
        private async Task<bool> GuardarNoVisitadoServidor(ClientesVisitadosMovil cv)
        {
            if (!App.IsInternetAvailable)
            {
                throw new Exception("Debe conectarse a internet para guardar registros en el servidor.");
            }

            await _syncService.SubirClientesSaltados(cv);
            return true;
        }

        private void LimpiarModalMotivo()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                motivoPicker.SelectedIndex = -1;
                ObservacionMotivo = string.Empty;
                observacion2Editor.Text = string.Empty;
            });
        }

        #endregion

        #region Consultas a BD

        //Consultar productos
        private async Task<List<ProductoMovil>> GetListaProductos(string searchParameter, int criterio)
        {
            var productos = await _productoService.GetResultBusqueda(searchParameter, criterio, Cliente.ClienteId);
            return productos;
        }

        private async Task<List<SuggestedProducts>> GetSugeridosList(int clienteId, short sucursalId)
        {
            var sugeridos = await _productoService.GetSugeridos(clienteId, sucursalId);
            return sugeridos;
        }

        private async Task<List<ProductosSinExistencia>> GetProductosSinExistencia(List<ProductosSinExistencia> productos)
        {
            if (App.LocalData.Servidor)
            {
                var sinExistencia = await _productoService.GetProductosSinExistencia(productos);
                return sinExistencia;
            }

            return new List<ProductosSinExistencia>();
        }

        //Obtener el consecutivo de pedido en el servidor
        private async Task<int> GetLastId()
        {
            var pedidoService = new PedidoServidorService();
            return await pedidoService.GetNextId(App.LocalData.IdEquipo);
        }

        //Obtener el cliente que sigue, ordenado por Orden de ClientesRutaMovil
        private async Task<ClientesRutasMovil> GetClienteRuta(int rutaId)
        {
            var clienteRuta = await Task.Run(() => _clienteService.GetClienteRuta(App.LocalData.IdVendedor, rutaId));
            return clienteRuta;
        }

        //Obtiene los motivos para el combo de motivos
        private async Task GetMotivos()
        {
            var motivos = await _motivoService.GetMotivos();
            ListaMotivos = motivos;
        }

        //Borrar datos de la z
        private async Task BorrarZ()
        {
            await Task.Run(() =>
            {
                UnitOfWorkGlobal.ZPedidoRepository.DeleteAll();
                UnitOfWorkGlobal.ZPedidoDetalleRepository.DeleteAll();
                UnitOfWorkGlobal.ZPedidoComboRepository.DeleteAll();
            });
        }

        //obetiene el codigo alterno del producto
        private async Task<string> GetCodigoAlterno(int productoId)
        {
            var codAlterno = await _productoService.GetCodigoAlterno(productoId);
            return codAlterno;
        }

        private void AbrirModalMotivo()
        {
            NavigationPage.SetHasNavigationBar(this, false);
            AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, modalMotivo, mainContainer });
        }

        private void CerrarModalMotivo()
        {
            AnimacionesPedido.AnimateModals(new VisualElement[] { ModalsContainer, modalMotivo, mainContainer }, true);
            NavigationPage.SetHasNavigationBar(this, true);
        }

        private void LoadingScreen(bool mostrar, string msg = "")
        {
            Device.BeginInvokeOnMainThread(() =>
                        {
                            IsLoading = mostrar;
                            TextoDeEspera = msg;
                        });
        }

        //Resta las existencias de los productos que estan en Z al resultado de la busqueda si coinciden
        private List<ProductoMovil> ActualizarExistenciaConZ(List<ProductoMovil> productosServidor)
        {
            if (!productosServidor.Any()) return productosServidor;

            var pServidorEnZ = _zPedidoDetalleService.GetProductosEnZ();

            if (!pServidorEnZ.Any()) return productosServidor;

            var result = RecalcularExistenciasConZ(productosServidor, pServidorEnZ);

            return result;
        }

        //Suma las existencias de los productos que estan en Z a los productos que suben al servidor si coinciden
        private List<ProductosSinExistencia> ActualizarExistenciaConZ(List<ProductosSinExistencia> productoAEvaluar, bool esCombo = false)
        {
            if (!productoAEvaluar.Any()) return productoAEvaluar;

            var pServidorEnZ = _zPedidoDetalleService.GetProductosEnZ();

            if (!pServidorEnZ.Any()) return productoAEvaluar;

            var result = RecalcularExistenciasConZ(productoAEvaluar, pServidorEnZ, esCombo);

            return result;
        }

        private List<ProductoMovil> RecalcularExistenciasConZ(List<ProductoMovil> pServidor, List<ExistenciaProducto> productosZ)
        {
            var cruce = (from x in pServidor
                         join xa in productosZ on x.IdProducto equals xa.ProductoId into lj
                         from xa in lj.DefaultIfEmpty()

                         select new ProductoMovil
                         {
                             IdProducto = x.IdProducto,
                             IdFamilia1 = x.IdFamilia1,
                             IdFamilia2 = x.IdFamilia2,
                             IdFamilia3 = x.IdFamilia3,
                             IdFamilia4 = x.IdFamilia4,
                             IdFamilia5 = x.IdFamilia5,
                             CasaComercialId = x.CasaComercialId,
                             ProveedorId = x.ProveedorId,
                             MarcaId = x.MarcaId,
                             DescripcionLarga = x.DescripcionLarga,
                             DescripcionCorta = x.DescripcionCorta,
                             Existencias = (!x.EsCombo || !x.EsAncheta) ? xa != null ? (x.Existencias - xa.Cantidad) : x.Existencias : 0,
                             PrecioCosto = x.PrecioCosto,
                             PrecioCostoPromedio = x.PrecioCostoPromedio,
                             PrecioPublico1 = x.PrecioPublico1,
                             PrecioPublico2 = x.PrecioPublico2,
                             PrecioPublico3 = x.PrecioPublico3,
                             PrecioPublico4 = x.PrecioPublico4,
                             Cantidad1 = x.Cantidad1,
                             Cantidad2 = x.Cantidad2,
                             Cantidad3 = x.Cantidad3,
                             Cantidad4 = x.Cantidad4,
                             Utilidad1 = x.Utilidad1,
                             Utilidad2 = x.Utilidad2,
                             Utilidad3 = x.Utilidad3,
                             Utilidad4 = x.Utilidad4,
                             EsCombo = x.EsCombo,
                             Embalaje = x.Embalaje,
                             Dc1 = x.Dc1,
                             Dc2 = x.Dc2,
                             Dc3 = x.Dc3,
                             Dc4 = x.Dc4,
                             Dc5 = x.Dc5,
                             Df1 = x.Df1,
                             Df2 = x.Df2,
                             Df3 = x.Df3,
                             Df4 = x.Df4,
                             Df5 = x.Df5,
                             IvaVentaId = x.IvaVentaId,
                             IvaCompraId = x.IvaCompraId,
                             EsAncheta = x.EsAncheta,
                             EsBolsa = x.EsBolsa,
                             EsConcesion = x.EsConcesion,
                             EsObsequio = x.EsObsequio,
                             EsProduccion = x.EsProduccion,
                             EsServicio = x.EsServicio,
                             Interno = x.Interno,
                             NoManejaInventario = x.NoManejaInventario,
                             PerteneceAsociacion = x.PerteneceAsociacion,
                             ProductoWeb = x.ProductoWeb,
                             TieneLote = x.TieneLote,
                             ImpoConsumo = x.ImpoConsumo,
                             TieneSerial = x.TieneSerial,
                             VenderXFraccion = x.VenderXFraccion,
                             VenderXPeso = x.VenderXPeso,
                             NombreProveedor = x.NombreProveedor,
                             InformacionVenta = x.InformacionVenta
                         }).ToList();

            return cruce;
        }

        private List<ProductosSinExistencia> RecalcularExistenciasConZ(List<ProductosSinExistencia> pServidor, List<ExistenciaProducto> productosZ, bool esCombo)
        {
            var cruce = (from x in pServidor
                         join xa in productosZ on x.ProductoComboId equals xa.ProductoId into lj
                         from xa in lj.DefaultIfEmpty()
                         select new ProductosSinExistencia
                         {
                             ProductoId = x.ProductoId,
                             ProductoComboId = x.ProductoComboId,
                             Descripcion = x.Descripcion,
                             DescripcionCombo = x.DescripcionCombo,
                             Cantidad = xa != null ? (x.Cantidad + xa.Cantidad) : x.Cantidad,
                             EsCombo = esCombo
                         }).ToList();

            return cruce;
        }

        private async Task<double> GetValorVentaMinimaPedido()
        {
            var valorMinimo = 0.0;

            if (App.LocalData.Servidor)
            {
                valorMinimo = await _paramCajaServidorService.GetValorMinimoPedido();
            }
            else
            {
                valorMinimo = await _paramLocalService.GetValorMinimoPedido();
            }

            return valorMinimo;
        }

        #endregion

        #region Productos combo

        //Guardar productos combo en la z
        private void GuardarZProductosCombo(ZPedidoDetalleDb detalle)
        {
            var listaProductosCombo = _zComboService.GetProductosDelCombo(detalle);
            _zComboService.GuardarCombo(listaProductosCombo);
        }

        //Eliminar los productos combo de la z correspondientes al producto que se pase como referencia
        private void EliminarZProductosCombo(int productoComboId)
        {
            _zComboService.EliminarDetalleCombo(productoComboId);
        }

        #endregion

        #region Metodos para la lista

        //CArgar mas registros en la lista al llegar al ultimo registro actual
        //private async Task LoadMoreData()
        //{
        //    if (IsBusy) return;

        //    IsBusy = true;

        //    try
        //    {
        //        var lstProductos = await _productoService.GetResultBusqueda(Busqueda, _criterio, Cliente.ClienteId);

        //        AgregarItemsLista(lstProductos);

        //        _criterio = lstProductos.Any() ? lstProductos.Min(x => x.IdProducto) : _criterio;
        //    }
        //    catch (Exception ex)
        //    {
        //        SeguimientoDeErrores.AddEntry(ex);
        //        // ignored
        //    }

        //    IsBusy = false;
        //}

        //Agrega los nuevos registros consultados a la lista de productos actual
        //private void AgregarItemsLista(List<ProductoMovil> productos)
        //{
        //    if (!productos.Any())
        //    {
        //        DependencyService.Get<IAndroidToast>().ShowToast("No hay mas pedidos para mostrar");
        //        return;
        //    }

        //    foreach (var producto in productos)
        //    {
        //        ListaProductos.Add(producto);
        //    }
        //}

        //Convierte una lista de producto movil en una coleccion observable del mismo tipo
        //private ObservableCollection<ProductoMovil> ListToObservable(List<ProductoMovil> lista)
        //{
        //    var listaObservable = new ObservableCollection<ProductoMovil>();

        //    foreach (var item in lista)
        //    {
        //        var a = lista.Select(x => new ProductoMovil
        //        {
        //            IdProducto = x.IdProducto,
        //            IdFamilia1 = x.IdFamilia1,
        //            DescripcionLarga = x.DescripcionLarga,
        //            DescripcionCorta = x.DescripcionCorta,
        //            Existencias = x.Existencias,
        //            PrecioCosto = x.PrecioCosto,
        //            PrecioPublico1 = x.PrecioPublico1,
        //            PrecioPublico2 = x.PrecioPublico2,
        //            PrecioPublico3 = x.PrecioPublico3,
        //            PrecioPublico4 = x.PrecioPublico4,
        //            Cantidad1 = x.Cantidad1,
        //            Cantidad2 = x.Cantidad2,
        //            Cantidad3 = x.Cantidad3,
        //            Cantidad4 = x.Cantidad4,
        //            Utilidad1 = x.Utilidad1,
        //            Utilidad2 = x.Utilidad2,
        //            Utilidad3 = x.Utilidad3,
        //            Utilidad4 = x.Utilidad4,
        //            EsCombo = x.EsCombo,
        //            Embalaje = x.Embalaje,
        //            Dc1 = x.Dc1,
        //            Dc2 = x.Dc2,
        //            Dc3 = x.Dc3,
        //            Dc4 = x.Dc4,
        //            Dc5 = x.Dc5,
        //            Df1 = x.Df1,
        //            Df2 = x.Df2,
        //            Df3 = x.Df3,
        //            Df4 = x.Df4,
        //            Df5 = x.Df5,
        //            IvaVentaId = x.IvaVentaId,
        //            IvaCompraId = x.IvaCompraId,
        //            EsAlterno = x.EsAlterno,
        //            EsAncheta = x.EsAncheta,
        //            EsBolsa = x.EsBolsa,
        //            EsConcesion = x.EsConcesion,
        //            EsObsequio = x.EsObsequio,
        //            EsProduccion = x.EsProduccion,
        //            EsServicio = x.EsServicio,
        //            Interno = x.Interno,
        //            NoManejaInventario = x.NoManejaInventario,
        //            PerteneceAsociacion = x.PerteneceAsociacion,
        //            ProductoWeb = x.ProductoWeb,
        //            TieneLote = x.TieneLote,
        //            ImpoConsumo = x.ImpoConsumo,
        //            TieneSerial = x.TieneSerial,
        //            VenderXFraccion = x.VenderXFraccion,
        //            VenderXPeso = x.VenderXPeso
        //        }).ToList();

        //        listaObservable.Add(item);
        //    }

        //    return listaObservable;
        //}

        #endregion

        private void SetLista(List<SuggestedProducts> list) => SugeridosList.ItemsSource = list;
    }
}
