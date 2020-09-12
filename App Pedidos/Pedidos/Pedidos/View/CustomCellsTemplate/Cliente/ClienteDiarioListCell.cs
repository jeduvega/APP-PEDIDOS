using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Cliente
{
    class ClienteDiarioListCell : ViewCell
    {
        public ClienteDiarioListCell()
        {
            var nombre = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"],
            };
            nombre.SetBinding(Label.TextProperty, new Binding("NombreCompleto"));

            var alias = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
            };
            alias.SetBinding(Label.TextProperty, new Binding("Alias"));

            var id = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.StartAndExpand
            };
            id.SetBinding(Label.TextProperty, new Binding("ShowId"));

            var visited = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End
            };
            visited.SetBinding(Label.TextProperty, new Binding("ShowVisited"));

            var panelSuperior = new StackLayout
            {
                Spacing = 3,
                Children = { nombre },
                Orientation = StackOrientation.Horizontal
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { alias },
                Orientation = StackOrientation.Horizontal
            };

            var panelId = new StackLayout
            {
                Spacing = 3,
                Children = { id, visited },
                Orientation = StackOrientation.Horizontal
            };

            var panelContainer = new StackLayout
            {
                Children = { panelSuperior, panelInferior, panelId },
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
