using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.CustomRenderers.Android;
using Pedidos.Tools;
using Xamarin.Forms;

namespace Pedidos.View.MasterPage
{
    public class MenuPage : ContentPage
    {
        public ListView Menu { get; set; }

        public MenuPage()
        {
            Title = "Menú"; // The Title property must be set.

            #region Contenedor Principal...

            var layoutPrincipal = new StackLayout
            {
                Spacing = 0,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            #endregion

            #region Contenedor del Header...

            var layoutHeader = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HeightRequest = 150
            };

            #endregion

            #region Elementos del header...

            var roundedFrame = new CustomRoundedFrame
            {
                CornerRadio = 15,
                BackgroundColor = Color.White,
                Padding = new Thickness(10),
                HeightRequest = 50,
                WidthRequest = 50
            };

            var absolute = new AbsoluteLayout
            {
                BackgroundColor = (Color)Application.Current.Resources["primaryColor"],
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.Fill,
                Padding = new Thickness(5)
            };

            //var nombreLabel = new ContentView
            //{
            //    Padding = new Thickness(0),
            //    Content = new Label
            //    {
            //        TextColor = Color.FromHex("ffffff"),
            //        Text = "Porcentaje diario"/*App.LocalData.NombreDeUsuario*/,
            //        BackgroundColor = Color.Transparent,
            //        FontSize = 18
            //    }
            //};

            var nombreVendedor = new Label
            {
                TextColor = Color.FromHex("ffffff"),
                Text = App.LocalData.NombreDeUsuario /*App.LocalData.NombreDeUsuario*/,
                BackgroundColor = Color.Transparent,
                FontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label))
            };

            //var rutaLabel = new Label
            //{
            //    TextColor = Color.FromHex("ffffff"),
            //    Text = NombreRuta/*App.LocalData.NombreDeUsuario*/,
            //    BackgroundColor = Color.Transparent,
            //    FontSize = 18
            //};

            var empresa = new Label
            {
                TextColor = Color.FromHex("#003d59"),
                Text = "Grupo APL" /*App.LocalData.NombreDeUsuario*/,
                BackgroundColor = Color.Transparent,
                FontSize = 24,
                HorizontalOptions = LayoutOptions.Center
            };

            //var imagen = new Image
            //{
            //    Source = ImageSource.FromFile("apl_infinito_final"),
            //    HeightRequest = 40,
            //    WidthRequest = 40
            //};

            #endregion

            #region Elementos del Menu...

            Menu = new MenuListView();

            var menuLabel = new ContentView
            {
                Padding = new Thickness(10, 20, 0, 5),
                Content = new Label
                {
                    TextColor = Color.FromHex("000000"),
                    Text = "Menu",
                    FontSize = 18,
                    HorizontalTextAlignment = TextAlignment.Center
                }
            };

            #endregion

            layoutHeader.Children.Add(absolute);

            absolute.Children.Add(nombreVendedor);
            AbsoluteLayout.SetLayoutFlags(nombreVendedor, AbsoluteLayoutFlags.PositionProportional);
            AbsoluteLayout.SetLayoutBounds(nombreVendedor, new Rectangle(.5f, .5f, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));


            layoutPrincipal.Children.Add(layoutHeader);
            layoutPrincipal.Children.Add(Menu);

            Content = layoutPrincipal;
        }
    }
}
