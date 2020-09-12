using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.InformacionVendedor
{
    public class InfoVendedorCell : ViewCell
    {
        public InfoVendedorCell()
        {
            var item1 = new Image();

            var item2 = new Label();
            var item3 = new Label();
            var item4 = new Label();

            var stacklayout = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                Padding = new Thickness(8)
            };

            stacklayout.Children.Add(item2);
            stacklayout.Children.Add(item3);
            stacklayout.Children.Add(item4);

            var contenedor = new Grid();

            contenedor.RowDefinitions.Add(new RowDefinition {Height = new GridLength(1, GridUnitType.Star)});
            contenedor.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            contenedor.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            contenedor.Children.Add(item1, 0, 0);
            contenedor.Children.Add(stacklayout, 0, 1);

            View = contenedor;
        }
    }
}
