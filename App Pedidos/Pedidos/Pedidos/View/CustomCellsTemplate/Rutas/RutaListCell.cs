using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Rutas
{
    public class RutaListCell : ViewCell
    {
        public RutaListCell()
        {
            var nombreRuta = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"]
            };
            nombreRuta.SetBinding(Label.TextProperty, new Binding("Descripcion"));

            var lblNroClientes = new Label
            {
                Text = "Nro. de Clientes: ",
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };
            //alias.SetBinding(Label.TextProperty, new Binding("Alias"));

            var nroClientes = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };
            nroClientes.SetBinding(Label.TextProperty, new Binding("CantidadClientes"));

            var diasRuta = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.StartAndExpand,
                HorizontalTextAlignment = TextAlignment.Start
            };
            diasRuta.SetBinding(Label.TextProperty, new Binding("CadenaDiasRuta"));

            var panelSuperior = new StackLayout
            {
                Spacing = 3,
                Children = { nombreRuta, lblNroClientes, nroClientes },
                Orientation = StackOrientation.Horizontal
            };

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { diasRuta },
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
