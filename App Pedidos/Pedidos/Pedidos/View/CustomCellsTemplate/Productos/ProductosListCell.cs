using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Productos
{
    public class ProductosListCell : ViewCell
    {
        public ProductosListCell()
        {
            var nombre = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"],
            };
            nombre.SetBinding(Label.TextProperty, new Binding("ShowProductName"));

            var existencias = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.End,
            };
            existencias.SetBinding(Label.TextProperty, new Binding("MostrarExistencias"));

            var precio = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End,
                WidthRequest = 80
            };
            precio.SetBinding(Label.TextProperty, new Binding("MostrarPrecio"));

            var iva = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.EndAndExpand,
                HorizontalTextAlignment = TextAlignment.End
            };
            iva.SetBinding(Label.TextProperty, new Binding("IvaVenta"));

            var proveedor = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HorizontalTextAlignment = TextAlignment.Start
            };
            proveedor.SetBinding(Label.TextProperty, new Binding("NombreProveedor"));

            var decorAccent = new StackLayout
            {
                WidthRequest = 2.5,
                BackgroundColor = (Color)Application.Current.Resources["accent"],
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            var panelSuperior = new StackLayout
            {
                Spacing = 3,
                Padding = new Thickness(0),
                Children = { nombre, precio },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Padding = new Thickness(0),
                Children = { existencias, iva },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panel3 = new StackLayout
            {
                Spacing = 3,
                Padding = new Thickness(0),
                Children = { proveedor },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelContainer = new StackLayout
            {
                Children = { panelSuperior, panelInferior, panel3 },
                Orientation = StackOrientation.Vertical,
                Padding = new Thickness(4),
                BackgroundColor = Color.White,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var container = new StackLayout
            {
                Children = { decorAccent, panelContainer },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                BackgroundColor = Color.White
            };

            View = new StackLayout
            {
                Padding = new Thickness(1, 1.5),
                Children = { container }
            };
        }
    }
}
