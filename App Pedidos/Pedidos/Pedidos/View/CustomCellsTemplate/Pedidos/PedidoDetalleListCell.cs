using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Pedidos
{
    class PedidoDetalleListCell : ViewCell
    {
        public PedidoDetalleListCell()
        {
            var nombre = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"],
            };
            nombre.SetBinding(Label.TextProperty, new Binding("Descripcion"));

            var cantidad = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.StartAndExpand,
            };
            cantidad.SetBinding(Label.TextProperty, new Binding("MostrarCantidadDetalle"));

            var precio = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End,
                WidthRequest = 65
            };
            precio.SetBinding(Label.TextProperty, new Binding("MostrarPrecioDetalle"));

            var total = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End,
                WidthRequest = 65
            };
            total.SetBinding(Label.TextProperty, new Binding("MostrarTotalDetalle"));

            var lblCantidad = new Label
            {
                Text = "Cantidad: ",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.Start,
                HorizontalTextAlignment = TextAlignment.End
            };

            var lblTotal = new Label
            {
                Text = "Total: ",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End
            };

            var panelSuperior = new StackLayout
            {
                Spacing = 3,
                Children = { nombre, precio },
                Orientation = StackOrientation.Horizontal
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { lblCantidad, cantidad, lblTotal, total },
                Orientation = StackOrientation.Horizontal
            };

            var panelContainer = new StackLayout
            {
                Children = { panelSuperior, panelInferior },
                Orientation = StackOrientation.Vertical,
                Padding = new Thickness(8),
                BackgroundColor = Color.White
            };

            View = new StackLayout
            {
                Spacing = 3,
                Padding = new Thickness(3, 2),
                Children = { panelContainer },
                Orientation = StackOrientation.Vertical
            };
        }
    }
}
