using Pedidos.CustomRenderers;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate
{
    public class TestListCell : ViewCell
    {
        public TestListCell()
        {
            var pCirularBar = new CircularProgressBar
            {
                Progress = 60,
                WidthRequest = 80,
                HeightRequest = 80,
                ProgressColor = Color.Red,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };

            var lblPorcentaje = new Label
            {
                Text = "60%",
                TextColor = Color.Black,
                FontSize = 15
            };

            var lbl1 = new Label
            {
                Text = "Etiqueta1",
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Start,
                FontSize = 12
            };
            lbl1.SetBinding(Label.TextProperty, new Binding("."));

            var lbl2 = new Label
            {
                Text = "Etiqueta2",
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Start,
                FontSize = 12
            };

            var lbl3 = new Label
            {
                Text = "Etiqueta3",
                TextColor = Color.Black,
                HorizontalOptions = LayoutOptions.Start,
                FontSize = 12
            };

            var absolute = new AbsoluteLayout
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand,
            };

            var pBarContainer = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Center,
                Children = { pCirularBar }
            };

            absolute.Children.Add(pBarContainer);
            AbsoluteLayout.SetLayoutFlags(pBarContainer, AbsoluteLayoutFlags.All);
            AbsoluteLayout.SetLayoutBounds(pBarContainer, new Rectangle(0, 0, 1, 1));

            absolute.Children.Add(lblPorcentaje);
            AbsoluteLayout.SetLayoutFlags(lblPorcentaje, AbsoluteLayoutFlags.All);
            AbsoluteLayout.SetLayoutBounds(lblPorcentaje, new Rectangle(.6, .65, .45, .45));

            var panelIzq = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Start,
                Padding = new Thickness(2),
                Children = { absolute }
            };

            var panelDer = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.StartAndExpand,
                Padding = new Thickness(2),
                Children = { lbl1, lbl2, lbl3 }
            };

            var container = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Padding = new Thickness(1),
                Children = { panelIzq, panelDer }
            };

            View = container;
        }
    }
}
