using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Sqlite;
using Pedidos.View.CustomCellsTemplate.Cliente;
using Xamarin.Forms;

namespace Pedidos.View.Ruta
{
    public partial class RutaDetalladaPage : BasePage
    {
        #region Variables

        

        //Servicios
        private readonly ClienteService _clienteService;
        private readonly RutasService _rutaService;
        private readonly RutasLocalService _rutaLocalService;

        #endregion

        #region Constructor

        public RutaDetalladaPage(RutaMovil rutaSeleccionada)
        {
            InitializeComponent();
            
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _rutaService = new RutasService(App.LocalData.Servidor);
            _rutaLocalService = new RutasLocalService();

            listaClientesRuta.ItemSelected += ClienteRutaSelected;

            RutaSeleccionada = rutaSeleccionada;
            //Title = rutaSeleccionada.Descripcion;

            //CargarDatos();
        }

        #endregion

        #region Propiedades

        public RutaMovil RutaSeleccionada { get; set; }

        private IEnumerable<ClienteMovil> _listaClientesRuta;

        public IEnumerable<ClienteMovil> ListaClientesRuta
        {
            get { return _listaClientesRuta; }
            set
            {
                if (Equals(_listaClientesRuta, value)) return;
                _listaClientesRuta = value;

                if (!value.Any())
                {
                    lblResultTotalClientesRuta.IsVisible = true;
                    listaClientesRuta.IsVisible = false;
                    return;
                }

                listaClientesRuta.ItemsSource = value;

                lblResultTotalClientesRuta.IsVisible = false;
                listaClientesRuta.IsVisible = true;
            }
        }

        #endregion

        #region Eventos

        protected override void OnDisappearing()
        {
            RutaSeleccionada = null;
            ListaClientesRuta = new List<ClienteMovil>();
            GC.Collect();
            base.OnDisappearing();
        }

        private void ClienteRutaSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception)
            {
                DisplayAlert("Error", "Ocurrió un error al seleccionar el item de la lista.", "Ok");
            }            
        }

        #endregion

        #region Metodos

        private async Task CargarDatos()
        {
            listaClientesRuta.ItemTemplate = new DataTemplate(typeof(ClienteListCell));

            await Task.Run(() =>
            {
                CargarVista();
            });

            await CargarListaVisitados();
        }

        protected override async void OnAppearing()
        {
            try
            {
                base.OnAppearing();
                await CargarDatos();
            }
            catch (Exception)
            {
                await DisplayAlert("Error", "Error cargando la información de la ruta", "Ok");
            }
        }

        private async Task CargarListaVisitados()
        {
            var clientesRuta = await GetListaClientesDiarios(0);
            ListaClientesRuta = clientesRuta;
        }

        private void CargarVista()
        {
            //var infoRutaZona = GetRutaDescripcion(RutaSeleccionada.RutaId);

            Device.BeginInvokeOnMainThread(() =>
            {
                //Set valores encabezado
                lblNombreRuta.Text = RutaSeleccionada.Descripcion;
                lblZonaRuta.Text = RutaSeleccionada.ZonaDescripcion;
                //lblZonaRuta.Text = infoRutaZona.Result.Item2;
                lblDiasRuta.Text = RutaSeleccionada.CadenaDiasRuta;

                //Set valores lista
                lblTotalClientesRuta.Text = RutaSeleccionada.CantidadClientes.ToString("##0");
            });
        }

        #endregion

        #region Consultas

        private async Task<List<ClienteMovil>> GetListaClientesDiarios(int criterio)
        {
            var clientesRuta = await _clienteService.GetClientesRuta(App.LocalData.IdVendedor, RutaSeleccionada.RutaId);
            return clientesRuta.Select(x => x.Cliente).ToList();
        }

        private async Task<Tuple<string, string>> GetRutaDescripcion(short rutaId)
        {
            var infoRuta = await _rutaLocalService.GetInfoRuta(rutaId);
            return infoRuta;
        }

        #endregion
    }
}
