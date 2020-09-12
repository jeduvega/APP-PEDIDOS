using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate
{
    public class PedidoDetalleHeaderCellTemplate : DataTemplate
    {
        public PedidoDetalleHeaderCellTemplate()
        {
            var lblTotal = new Label
            {
                Text = "Total pedido: ",
                TextColor = Color.Black,
                FontSize = 15,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center
            };

            var lblValorTotal = new Label
            {
                Text = "0",
                TextColor = Color.Black,
                FontSize = 15,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center
            };
            //lblValorTotal.SetBinding(Label.TextProperty , "TotalPedido");

            var lblItem = new Label
            {
                Text = "No. Items: ",
                TextColor = Color.Black,
                FontSize = 15,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center
            };

            var lblValorItems = new Label
            {
                Text = "0",
                TextColor = Color.Black,
                FontSize = 15,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center
            };
            //lblValorItems.SetBinding(Label.TextProperty, "NroItems");

            var mainContainer = new StackLayout
            {
                Children = { lblTotal, lblValorTotal, lblItem, lblValorItems},
                Orientation = StackOrientation.Horizontal,
                Padding = new Thickness(8),
                BackgroundColor = Color.White
            };
        }
    }
}
