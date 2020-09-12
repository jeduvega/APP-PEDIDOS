using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.CustomRenderers;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Metas
{
    public class ItemsMetaListCell : ViewCell
    {
        public ItemsMetaListCell()
        {
            #region Plantilla con pBar Circular

            #region Elementos

            //Circular progress bar
            var pCirularBar = new CircularProgressBar
            {
                WidthRequest = 70,
                HeightRequest = 70,
                ProgressColor = (Color)App.Current.Resources["accent"],
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };
            pCirularBar.SetBinding(CircularProgressBar.ProgressProperty, new Binding("PorcentajePedido"));

            var porcentajeMeta = new Label
            {
                TextColor = Color.Gray,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.StartAndExpand,
                HorizontalTextAlignment = TextAlignment.Start
            };
            porcentajeMeta.SetBinding(Label.TextProperty, new Binding("PorcentajePedido", stringFormat: "{0:#0}"));

            var lblPorc = new Label
            {
                Text = "%",
                TextColor = Color.Gray,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.Start
            };

            var lblFacturacion = new Label
            {
                Text = "Facturado: ",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.Start
            };

            var progresoFacturacion = new ProgressBar
            {
                VerticalOptions = LayoutOptions.CenterAndExpand,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };
            progresoFacturacion.SetBinding(ProgressBar.ProgressProperty, new Binding("Porcentaje"));

            var porcentajeFacturacion = new Label
            {
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.Start,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };
            porcentajeFacturacion.SetBinding(Label.TextProperty, new Binding("Porcentaje", stringFormat: "{0:##0%}"));

            //Contenedor superior
            //Nombre Meta
            var itemDescripcion = new Label
            {
                TextColor = (Color)App.Current.Resources["primaryColor"],
                FontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label)),
                HorizontalOptions = LayoutOptions.StartAndExpand,
                VerticalOptions = LayoutOptions.Center
            };
            itemDescripcion.SetBinding(Label.TextProperty, new Binding("Descripcion"));

            var qty = new Label
            {
                Text = "Cantidad: ",
                TextColor = Color.Gray,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.Start,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };

            var cantidadItem = new Label
            {
                TextColor = Color.Gray,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.StartAndExpand,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };
            cantidadItem.SetBinding(Label.TextProperty, new Binding("Cantidad"));

            var qtyVendedor = new Label
            {
                Text= "Vendidos: ",
                TextColor = Color.Gray,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.Start,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };

            var qtyVendedorPedido = new Label
            {
                TextColor = Color.Gray,
                FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)),
                HorizontalOptions = LayoutOptions.StartAndExpand,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };
            qtyVendedorPedido.SetBinding(Label.TextProperty, new Binding("CantidadVendedorPedido"));

            #endregion

            #region Contenedores
            
            var pBarContainer = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Center,
                Children = { pCirularBar }
            };

            var porcentajeContainer = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.Center,
                Children = { porcentajeMeta, lblPorc }
            };

            var facturadoContainer = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Spacing = 2,
                Children = { lblFacturacion, progresoFacturacion, porcentajeFacturacion }
            };

            var gridContainer = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition{ Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition{ Height = new GridLength(1, GridUnitType.Star) },
                },

                ColumnDefinitions =
                {
                    new ColumnDefinition{ Width = new GridLength(1, GridUnitType.Star) }
                }
            };

            var gridPercentContainer = new Grid
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand,

                RowDefinitions =
                {
                    new RowDefinition{ Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition{ Height = new GridLength(20) },
                    new RowDefinition{ Height = new GridLength(1, GridUnitType.Star) }
                },

                ColumnDefinitions =
                {
                    new ColumnDefinition{ Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition{ Width = new GridLength(50) },
                    new ColumnDefinition{ Width = new GridLength(1, GridUnitType.Star) }
                }
            };

            gridPercentContainer.Children.Add(pBarContainer, 0, 0);
            Grid.SetColumnSpan(pBarContainer, 3);
            Grid.SetRowSpan(pBarContainer, 3);

            gridPercentContainer.Children.Add(porcentajeContainer, 1, 1);

            var qtyPanel = new StackLayout
            {
                Padding = new Thickness(1),
                Children = { qty, cantidadItem },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
            };

            var qtyPanelPedido = new StackLayout
            {
                Padding = new Thickness(1),
                Children = { qtyVendedor, qtyVendedorPedido },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
            };

            gridContainer.Children.Add(qtyPanel, 0, 0);
            gridContainer.Children.Add(qtyPanelPedido, 0, 1);

            var panelSuperior = new StackLayout
            {
                Padding = new Thickness(1),
                Children = { itemDescripcion },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
            };

            var panelMedio = new StackLayout
            {
                Padding = new Thickness(2),
                Children = { facturadoContainer },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelIzq = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                WidthRequest = 100,
                Padding = new Thickness(2),
                Children = { gridPercentContainer },
            };

            var panelDer = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Padding = new Thickness(2),
                Spacing = 0,
                Children = { panelSuperior, panelMedio, gridContainer },
            };

            var container = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Padding = new Thickness(1),
                Spacing = 0,
                Children = { panelIzq, panelDer }
            };

            #endregion

            #endregion

            View = container;
        }
    }
}
