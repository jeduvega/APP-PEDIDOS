using System;
using System.Collections.Generic;
using System.Linq;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.CustomCellsTemplate.Pedidos;
using Xamarin.Forms;

namespace Pedidos.View.Pedido
{
    public partial class PedidoDetalladoPage : ContentPage
    {
        #region Variables

        //Servicios
        
        private readonly RutasServidorService _rutaSService;
        private readonly RutasService _rutaService;
        private readonly RutasLocalService _rutaLocalService;
        private readonly PedidoService _pedidoService;

        #endregion

        #region Constructor

        public PedidoDetalladoPage(PedidoMovil pMovil)
        {
            InitializeComponent();
            BindingContext = this;

            
            _rutaService = new RutasService(App.LocalData.Servidor);
            _rutaLocalService = new RutasLocalService();
            _pedidoService = new PedidoService(App.LocalData.Servidor);
            listaDetalle.ItemTemplate = new DataTemplate(typeof(PedidoDetalleListCell));
            //Title = pMovil.PedidoId;

            CargarDatos(pMovil);
        }

        #endregion

        #region Propiedades

        private IEnumerable<PedidoDetalleMovil> _listaDetalle;

        public IEnumerable<PedidoDetalleMovil> ListaDetalle
        {
            get { return _listaDetalle; }
            set
            {
                if(value == null)return;

                _listaDetalle = value;

                listaDetalle.ItemsSource = value;
                listaDetalle.HeightRequest = value.Count()*50;
            }
        }

        #endregion
        
        #region Eventos

        private void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null) return;
            //var producto = (ProductoMovil)e.SelectedItem;
            ((ListView)sender).SelectedItem = null;
        }

        #endregion

        #region Metodos

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private async void CargarDatos(PedidoMovil pedido)
        {
            try
            {
                if (pedido == null)
                {
                    await DisplayAlert("Error", "Error al cargar el pedido.", "Ok");
                    await Navigation.PopAsync();
                    return;
                }



                var ruta = GlobalVar.Ruta;

                lblPedidoNo.Text = pedido.PedidoId;
                lblNombreCliente.Text = pedido.NombreCliente;
                lblFechaPedido.Text = pedido.FechaPedido.ToString("dd/MM/yyyy");
                lblZonaDescripcion.Text = ruta != null ? ruta.ZonaDescripcion : "Zona" ;
                ListaDetalle = pedido.PedidoDetalle;
                lblRutaDescripcion.Text = ruta != null ? ruta.Descripcion : "Extra Ruta";
                lblCantidad.Text = pedido.PedidoDetalle.Select(x => x.Cantidad).Sum().ToString("##0");
                lblTotalPedido.Text = "$" + pedido.TotalPedido.ToString("#,###,##0");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Ocurrio el siguiente error mientras se cargaba el pedido: "+ex.Message, "Ok");
            }
        }

        #endregion
        
        #region Consultas

        private Tuple<string, string> GetRutaDescripcion(short rutaId)
        {
            var infoRuta = _rutaLocalService.InfoRutaZona(rutaId);
            return infoRuta;
        }

        #endregion
    }
}
