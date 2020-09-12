using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Interface.Portable.Pedidos;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Tools;
using Pedidos.View.CustomCellsTemplate.Productos;
using Pedidos.ViewModel.Productos;
using Xamarin.Forms;

namespace Pedidos.View.Producto
{
    public partial class ProductosPage : ContentPage
    {
        #region Constructor

        public ProductosPage(ClienteMovil cliente, IPedido pedido = null)
        {
            InitializeComponent();

            //BindingContext = new ProductosPageViewModel();
            clienteActual = cliente;
            listaProductos.ItemTemplate = new DataTemplate(typeof(ProductosListCell));
            _listItem = new PedidoDetalleMovil();

            if (pedido != null)
            {
                _pedido = pedido;
            }

            _zPedidoDetalleService = new ZPedidoDetalleLocalService();
            _yPos = contenedor.Y;

        }

        #endregion

        #region Variables

        private readonly double _yPos;
        private IPedido _pedido;
        private IConnectionProductos _iProductos;
        private PedidoDetalleMovil _listItem;
        private ProductoMovil _item;
        private ClienteMovil clienteActual;

        //Servicios
        private readonly ZPedidoDetalleLocalService _zPedidoDetalleService;

        #endregion

        #region Eventos

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            //_pedido.PedidoMovil.ProductosPedido = ((ProductosPageViewModel)BindingContext).ListaProductos.ToList();
        }

        #endregion

        #region Métodos
        #endregion

        private void btnAdicionar_OnClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                txtCantidad.Text = "0";
            }

            var cantidad = int.Parse(txtCantidad.Text);

            cantidad++;
            txtCantidad.Text = cantidad.ToString();
        }

        private async void btnSustraer_OnClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                txtCantidad.Text = "0";
            }

            var cantidad = int.Parse(txtCantidad.Text);

            if (cantidad == 0)
            {
                await DisplayAlert("Información", "La cantidad no puede ser un valor negativo", "Ok");
                return;
            }
            cantidad--;
            txtCantidad.Text = cantidad.ToString();
        }

        private async void agregar_OnClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCantidad.Text) || txtCantidad.Text == "0")
            {
                await DisplayAlert("Alerta", "Debe escoger una cantidad.", "Ok");
                txtCantidad.Focus();
                return;
            }

            _listItem.Cantidad = Convert.ToInt32(txtCantidad.Text);

            if (especialLayout.IsVisible)
            {
                _listItem.Total = _listItem.Cantidad * Convert.ToDouble(lblPrecioEspecial.Text);
                especialLayout.IsVisible = false;
            }
            else
            {
                _listItem.Total = PrecioPorCantidad(_listItem.Cantidad, _item, true);
                tablaPrecios.IsVisible = false;
            }

            _pedido.PedidoMovil.PedidoDetalle.Add(_listItem);
            //_pedido.ActualizarLista();

            //_zPedidoDetalleService.RegistrarDetalleZ(_listItem);

            modalPanel.IsVisible = false;
            EstadoInicial();
        }

        private void cancelar_OnClicked(object sender, EventArgs e)
        {
            modalPanel.IsVisible = false;
            EstadoInicial();
        }

        private async void AnimarModal()
        {
            await Task.WhenAll(
                AnimacionCadena());
        }

        private async Task AnimacionCadena()
        {
            await contenedor.TranslateTo(0, 110, 800, Easing.BounceOut);
        }

        private void EstadoInicial()
        {
            contenedor.TranslationY = _yPos;
            txtCantidad.Text = "";
        }

        private async void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                _item = (ProductoMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                if (_pedido == null) return;

                //var infoProducto = await GetInfoProducto(_item.IdProducto, clienteActual.ClienteId, GlobalVar.SucursalId, App.LocalData.IdEquipo);

                //var itemLista = new PedidoDetalleMovil
                //{
                //    PedidoId = _pedido.PedidoMovil.PedidoId,
                //    IdProducto = _item.IdProducto,
                //    Descripcion = _item.DescripcionLarga,
                //    Precio = infoProducto.PrecioPublico,
                //    EsCombo = _item.EsCombo
                //};

                //_listItem = itemLista;

                //if (infoProducto.ListaId != 0 || infoProducto.CanalId != 0 || infoProducto.EventoId != 0)
                //{
                //    lblPrecioEspecial.Text = infoProducto.PrecioPublico.ToString();
                //    especialLayout.IsVisible = true;
                //}
                //else
                //{
                //    CargarTabla(_item);
                //    tablaPrecios.IsVisible = true;
                //}

                //lblNombreProducto.Text = _item.DescripcionLarga;
                //modalPanel.IsVisible = true;
                //AnimarModal();
                //txtCantidad.Focus();
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }

        }

        private void CargarTabla(ProductoMovil selectedItem)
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
            lblTotal2.Text = (selectedItem.Cantidad2 * selectedItem.PrecioPublico1).ToString("C");
            lblTotal3.Text = (selectedItem.Cantidad3 * selectedItem.PrecioPublico1).ToString("C");
            lblTotal4.Text = (selectedItem.Cantidad4 * selectedItem.PrecioPublico1).ToString("C");
        }

        private double PrecioPorCantidad(double cantidad, ProductoMovil sItem, bool total = false)
        {
            if (cantidad <= 0) return 0;

            if (cantidad < sItem.Cantidad1)
            {
                return !total ? sItem.PrecioPublico1 : sItem.PrecioPublico1 * cantidad;
            }

            if (cantidad == sItem.Cantidad2 && cantidad < sItem.Cantidad3)
            {
                return !total ? sItem.PrecioPublico2 : sItem.PrecioPublico2 * cantidad;
            }

            if (cantidad == sItem.Cantidad3 && cantidad < sItem.Cantidad4)
            {
                return !total ? sItem.PrecioPublico3 : sItem.PrecioPublico3 * cantidad;
            }

            return !total ? sItem.PrecioPublico4 : sItem.PrecioPublico4 * cantidad;
        }

        private async void Cantidad_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCantidad.Text))
                {
                    lblPrecioUnitario.Text = "0";
                    lblTotal.Text = "0";
                    return;
                }

                var cantidad = Convert.ToInt32(txtCantidad.Text);

                lblPrecioUnitario.Text = PrecioPorCantidad(cantidad, _item).ToString("#,###,###.##");
                lblTotal.Text = PrecioPorCantidad(cantidad, _item, true).ToString("#,###,###.##");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Ok");
            }
        }

        //private async Task<ProductoEspecial> GetInfoProducto(int productoId, int? clienteId, short sucursalId, short equipoId)
        //{
        //    try
        //    {
        //        //var productoService = new ProductosService(App.LocalData.Servidor);

        //        //var infoProducto = await Task.Run(() => productoService.EstudioProducto(productoId, clienteId, sucursalId, equipoId));
        //        //return infoProducto;
        //    }
        //    catch (Exception ex)
        //    {
        //        DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
        //        throw new Exception(ex.Message);
        //    }
        //}

        private void SearchIcon_OnTapped(object sender, EventArgs e)
        {

        }
    }
}
