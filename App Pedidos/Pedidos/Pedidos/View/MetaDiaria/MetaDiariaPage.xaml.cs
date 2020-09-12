using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Helpers.Animaciones;
using Pedidos.Helpers.Herramientas;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels.Metas;
using Pedidos.ServidorServices;
using Pedidos.View.CustomCellsTemplate.Metas;
using Pedidos.View.Pedido;
using Pedidos.ViewModel.Metas;
using Xamarin.Forms;

namespace Pedidos.View.MetaDiaria
{
    public partial class MetaDiariaPage : ContentPage
    {
        #region Variables

        private readonly IMasterNavigation _masterNavigation;
        private static MetasDiariasServidorService _metasService;
        private static ParametrizarLocalService _pLocalService;

        #endregion

        #region Constructor

        public MetaDiariaPage(IMasterNavigation masterNavigation)
        {
            if (!App.LocalData.Servidor) return;

            InitializeComponent();
            
            //Servicios
            _metasService = new MetasDiariasServidorService();
            _pLocalService = new ParametrizarLocalService();

            _masterNavigation = masterNavigation;

            InicializarValores();
        }

        #endregion

        #region Propiedades

        public MetasDiariasMovil Metas { get; set; }

        private List<MetaMovil> _metasDiarias;
        public List<MetaMovil> MetasDiarias
        {
            get { return _metasDiarias; }
            set
            {
                if (value == null)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lst_InfiniteListView.ItemsSource = new List<MetaMovil>();
                        lst_InfiniteListView.IsVisible = false;
                        lblResultContainer.IsVisible = true;
                    });
                    return;
                }
                _metasDiarias = value;

                if (!_metasDiarias.Any())
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lst_InfiniteListView.ItemsSource = new List<MetaMovil>();
                        lst_InfiniteListView.IsVisible = false;
                        lblResultContainer.IsVisible = true;
                    });
                    
                    return;
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    lst_InfiniteListView.ItemsSource = value;
                    //lst_InfiniteListView.HeightRequest = value.Count() * 70;
                    lst_InfiniteListView.IsVisible = true;
                    lblResultContainer.IsVisible = false;
                });
            }
        }

        private List<ItemsMetaMovil> _itemsMeta;
        public List<ItemsMetaMovil> ItemsMeta
        {
            get { return _itemsMeta; }
            set
            {
                if (Equals(_itemsMeta, value)) return;
                _itemsMeta = value;

                if (!_itemsMeta.Any())
                {
                    itemsMetaListView.ItemsSource = new List<ItemsMetaMovil>();
                    itemsMetaListView.IsVisible = false;
                }

                itemsMetaListView.ItemsSource = value;
                itemsMetaListView.HeightRequest = value.Count() * 70;
                itemsMetaListView.IsVisible = true;
            }
        }

        private bool _setLoadingScreen;
        public bool SetloadingScreen
        {
            get => _setLoadingScreen;
            set
            {
                _setLoadingScreen = value;

                LoadingContainer.IsVisible = value;
                Loading.IsRunning = value;
            }
        }

        #endregion

        #region Eventos

        protected override bool OnBackButtonPressed()
        {
            base.OnBackButtonPressed();

            try
            {
                if (_masterNavigation.PaginaActual.TargetType != typeof(PedidoPage))
                {
                    var homePage = new MasterPage.MenuItem
                    {
                        Title = "Pedidos",
                        IconSource = "ic_assignment_black_24dp",
                        TargetType = typeof(PedidoPage)
                    };

                    _masterNavigation.NavigateTo(homePage);
                    return true;
                }

                if (Device.RuntimePlatform == Device.Android)
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        var result =
                            await
                                DisplayAlert("Alerta", "¿Esta seguro de querer cerrar la aplicación?", "Si",
                                    "No");

                        if (result) DependencyService.Get<IMetodosAndroid>().CloseApp();
                    });
                }
                return true;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return false;
            }
        }

        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            await Task.WhenAll(
                AnimarCierreContainer());
            infoContainer.IsVisible = false;
        }

        private async void Cerrar_OnClicked(object sender, EventArgs e)
        {
            await AnimacionesMeta.AnimarModalItemsMeta(new VisualElement[] { metaDetalleContainer, dataContainer }, true);
        }

        #endregion

        #region Metodos

        protected override async void OnAppearing()
        {
            await CargarDatos();
            base.OnAppearing();
        }

        protected override void OnDisappearing()
        {
            GC.Collect();
            base.OnDisappearing();
        }

        private async void InicializarValores()
        {
            try
            {
                //if (App.LocalData.AnimacionMetas)
                //{
                //    dataContainer.Opacity = 0;
                //    await AnimarInfoContainer();
                //    App.LocalData.AnimacionMetas = false;
                //    _pLocalService.UpdateConfig(App.LocalData);
                //}
                //else
                //{
                //    dataContainer.Opacity = 1;
                //}

                SetloadingScreen = true;
                lst_InfiniteListView.ItemTemplate = new DataTemplate(typeof(MetasDiariasListCell));
                itemsMetaListView.ItemTemplate = new DataTemplate(typeof(ItemsMetaListCell));
                await GetListaMetas(0);
                SetloadingScreen = false;
            }
            catch (Exception ex)
            {
                MetasDiarias = null;
                await DisplayAlert("Error", "Ha Ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private async Task CargarDatos()
        {
            await GetListaMetas(0);
        }

        private async void ListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                var selectedMeta = (MetaMovil)e.SelectedItem;
                ((ListView)sender).SelectedItem = null;

                if (selectedMeta.ItemsMeta.Count == 0)
                {
                    await DisplayAlert("Alerta", "Esta meta no tiene items", "Ok");
                    return;
                }

                var itemsMeta = selectedMeta.ItemsMeta;
                //var itemsmeta = Metas.ItemMeta;

                //var itemsSelectedMeta = itemsmeta.Select(c => new ItemsMetaMovil
                //{
                //    MetaId = c.MetaId,
                //    Cantidad = c.Cantidad,
                //    ItemId = c.ItemId,
                //    Descripcion = c.Descripcion,
                //    Porcentaje = c.Porcentaje
                //}).Where(x => x.MetaId == selectedMeta.MetaId).ToList();

                //lblNombreMeta.Text = selectedMeta.Descripcion;
                //ItemsMeta = itemsSelectedMeta;

                //await AnimacionesMeta.AnimarModalItemsMeta(new VisualElement[] { metaDetalleContainer, dataContainer });
                //AbrirDetalleMeta();
                await Navigation.PushModalAsync(new MetaDetallePage(selectedMeta.Descripcion, itemsMeta));
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió el siguiente error al seleccionar el item de la lista\n\n{ex.Message}", "Ok");
            }            
        }

        private async Task AbrirDetalleMeta()
        {
            if (metaDetalleContainer.IsVisible) return;

            metaDetalleContainer.IsVisible = true;
        }

        private async Task GetListaMetas(int criterio)
        {
            try
            {
                var metas = await _metasService.GetMetasDiarias(App.LocalData.IdVendedor, criterio);

                var m = new MetasDiariasMovil();

                if (m == null)
                {
                    MetasDiarias = null;
                    return;
                }

                if (metas.MetaDiaria == null)
                {
                    MetasDiarias = null;
                    return;
                }

                if (metas.MetaDiaria.Any())
                {
                    foreach (var meta in metas.MetaDiaria)
                    {
                        meta.TipoMetaDescripcion = SetMetaDescripcion(meta.TipoMeta);
                    }
                }

                MetasDiarias = metas.MetaDiaria;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error cargando la lista", "Ha ocurrido el siguiente error: "+ex.Message, "Ok");
            }
        }

        private string SetMetaDescripcion(int tipoMeta)
        {
            return tipoMeta == 1 ? "General" : "Por Item";
        }

        private async Task AnimarInfoContainer()
        {
            infoContainer.IsVisible = true;
            await infoContainer.FadeTo(1, 500, Easing.Linear);
            await imgInformacion.FadeTo(1, 500, Easing.Linear);
            await imgDialogo.FadeTo(1, 500, Easing.Linear);
        }

        private async Task AnimarCierreContainer()
        {
            await imgDialogo.FadeTo(0, 500, Easing.Linear);
            await imgInformacion.FadeTo(0, 500, Easing.Linear);
            await infoContainer.FadeTo(0, 500, Easing.Linear);
            await dataContainer.FadeTo(1, 500, Easing.Linear);
            infoContainer.IsVisible = false;
        }

        #endregion
    }
}
