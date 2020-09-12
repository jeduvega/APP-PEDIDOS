using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Pedidos
{
    public class PedidoHistoricoListCell : ViewCell
    {
        public PedidoHistoricoListCell()
        {
            var nombre = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"],
            };
            nombre.SetBinding(Label.TextProperty, new Binding("PedidoId"));

            var alias = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
            };
            alias.SetBinding(Label.TextProperty, new Binding("NombreCliente"));

            var fecha = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End,
                WidthRequest = 150
            };
            fecha.SetBinding(Label.TextProperty, new Binding("FechaPedido", stringFormat: "{0:yyyy-MM-dd HH:mm}"));

            var totalPedido = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.EndAndExpand,
                HorizontalTextAlignment = TextAlignment.End,
                WidthRequest = 80
            };
            totalPedido.SetBinding(Label.TextProperty, new Binding("TotalMostrar"));

            var panelSuperior = new StackLayout
            {
                Spacing = 3,
                Children = { nombre, fecha },
                Orientation = StackOrientation.Horizontal
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { alias, totalPedido },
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
