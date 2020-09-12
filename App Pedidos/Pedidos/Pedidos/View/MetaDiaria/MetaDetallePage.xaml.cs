using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Helpers.Herramientas;
using Pedidos.Model.AppModels.Metas;
using Pedidos.View.CustomCellsTemplate;
using Pedidos.View.CustomCellsTemplate.Metas;
using Xamarin.Forms;

namespace Pedidos.View.MetaDiaria
{
    public partial class MetaDetallePage : ContentPage
    {
        public ICollection<ItemsMetaMovil> MetaItems { get; set; }

        public MetaDetallePage(string nombreMeta, ICollection<ItemsMetaMovil> items)
        {
            InitializeComponent();
            lblNombreMeta.Text = nombreMeta;
            MetaItems = items;
            InicializarValores();
        }
        
        private void InicializarValores()
        {
            MetaDetalleListView.ItemTemplate = new DataTemplate(typeof(ItemsMetaListCell));
            MetaDetalleListView.ItemsSource = MetaItems;
        }

        private async void MetaDetalleListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                if (e.SelectedItem == null) return;
                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ocurrió el siguiente error al seleccionar el item de la lista\n\n{ex.Message}", "Ok");
            }
        }

        protected override void OnDisappearing()
        {
            MetaItems = null;
            base.OnDisappearing();
        }
    }
}
