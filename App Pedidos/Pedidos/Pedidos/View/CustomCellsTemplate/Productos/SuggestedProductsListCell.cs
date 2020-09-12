using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Productos
{
    public class SuggestedProductsListCell : ViewCell
    {
        public SuggestedProductsListCell()
        {
            var productName = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"],
            };
            productName.SetBinding(Label.TextProperty, new Binding("ShowProductName"));

            var price = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.EndAndExpand,
                HorizontalTextAlignment = TextAlignment.End
            };
            price.SetBinding(Label.TextProperty, new Binding("ShowPrice"));

            var quantity = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HorizontalTextAlignment = TextAlignment.Start
            };
            quantity.SetBinding(Label.TextProperty, new Binding("ShowQty"));

            var existences = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.End,

            };
            existences.SetBinding(Label.TextProperty, new Binding("ShowExistence"));
                        
            var provider = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HorizontalTextAlignment = TextAlignment.Start
            };
            provider.SetBinding(Label.TextProperty, new Binding("ProductProvider"));

            var qtyLabel = new Label
            {
                Text = "Cantidad: ",
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.Start,
            };

            var stkLabel = new Label
            {
                Text = "Existencias: ",
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.End,
            };

            var priceContainer = new StackLayout
            {
                Spacing = 3,
                Children = { price },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.End,
                WidthRequest = 80
            };

            var qtyContainer = new StackLayout
            {
                Spacing = 3,
                Children = { qtyLabel, quantity },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.StartAndExpand
            };

            var stkContainer = new StackLayout
            {
                Spacing = 3,
                Children = { stkLabel, existences },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.EndAndExpand
            };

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
                Children = { productName, priceContainer },
                Orientation = StackOrientation.Horizontal
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { qtyContainer, stkContainer },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panel3 = new StackLayout
            {
                Spacing = 3,
                Children = { provider },
                Orientation = StackOrientation.Horizontal
            };

            var panelContainer = new StackLayout
            {
                Children = { panelSuperior, panelInferior, panel3 },
                Orientation = StackOrientation.Vertical,
                Padding = new Thickness(8),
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
                Spacing = 3,
                Padding = new Thickness(3, 2),
                Children = { container }
            };
        }
    }
}
