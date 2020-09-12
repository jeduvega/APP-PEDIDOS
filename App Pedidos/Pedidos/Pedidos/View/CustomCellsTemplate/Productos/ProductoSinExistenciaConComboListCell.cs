using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Productos
{
    public class ProductoSinExistenciaConComboListCell : ViewCell
    {
        public ProductoSinExistenciaConComboListCell()
        {
            var nombre = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"]
            };
            nombre.SetBinding(Label.TextProperty, new Binding("ShowProductName"));

            var nombreCombo = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryListText"]
            };
            nombreCombo.SetBinding(Label.TextProperty, new Binding("ShowProductComboName"));

            var qtyLabel = new Label
            {
                Text = "Req.: ",
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.EndAndExpand,
            };

            var cantidad = new Label
            {
                TextColor = Color.Red,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.End,
            };
            cantidad.SetBinding(Label.TextProperty, new Binding("MostrarCantidad"));

            var stkLabel = new Label
            {
                Text = "Exist.: ",
                Style = (Style)Application.Current.Resources["secondaryListText"],
                HorizontalOptions = LayoutOptions.EndAndExpand,
            };

            var existencia = new Label
            {
                TextColor = Color.Green,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End
            };
            existencia.SetBinding(Label.TextProperty, new Binding("MostrarExistencia"));

            var qtyContainer = new StackLayout
            {
                Spacing = 3,
                Children = { qtyLabel, cantidad },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.End
            };

            var stockContainer = new StackLayout
            {
                Spacing = 3,
                Children = { stkLabel, existencia },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.End
            };

            var stkQtyCointainer = new StackLayout
            {
                Spacing = 0,
                Padding = new Thickness(2),
                Children = { qtyContainer, stockContainer },
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.End,
                WidthRequest = 130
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
                Children = { nombre },
                Orientation = StackOrientation.Horizontal
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { nombreCombo, stkQtyCointainer },
                Orientation = StackOrientation.Horizontal
            };

            var panelContainer = new StackLayout
            {
                Children = { panelSuperior, panelInferior },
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
