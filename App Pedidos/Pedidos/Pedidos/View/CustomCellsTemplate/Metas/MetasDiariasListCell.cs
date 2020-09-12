using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.CustomRenderers;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate.Metas
{
    public class MetasDiariasListCell : ViewCell
    {
        public MetasDiariasListCell()
        {
            #region Plantilla con pBar Lineal

            //#region Elementos

            ////Contenedor superior
            //var metaDescripcion = new Label
            //{
            //    TextColor = Color.FromHex("#2f7059"),
            //    FontSize = 15,
            //    HorizontalOptions = LayoutOptions.StartAndExpand
            //};
            //metaDescripcion.SetBinding(Label.TextProperty, new Binding("Descripcion"));

            ////Etiquetas para mostrar el bono
            //var lblBono = new Label
            //{
            //    Text = "Incentivo: ",
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.EndAndExpand,
            //    HorizontalTextAlignment = TextAlignment.End
            //};

            //var bonoMeta = new Label
            //{
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.End,
            //};
            //bonoMeta.SetBinding(Label.TextProperty, new Binding("Bono"));

            ////Contenedor inferior
            //var lblPorcentaje = new Label
            //{
            //    Text = "Completado: ",
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.Start,
            //    HorizontalTextAlignment = TextAlignment.Start
            //};

            //var porcentajeMeta = new Label
            //{
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.Start,
            //    HorizontalTextAlignment = TextAlignment.Start
            //};
            //porcentajeMeta.SetBinding(Label.TextProperty, new Binding("Completado"));

            //var lblPorc = new Label
            //{
            //    Text = "%",
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.FillAndExpand,
            //    HorizontalTextAlignment = TextAlignment.Start
            //};

            //var lblFechaFin = new Label
            //{
            //    Text = "Finaliza el: ",
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.EndAndExpand,
            //    HorizontalTextAlignment = TextAlignment.End
            //};

            //var fechaFin = new Label
            //{
            //    TextColor = Color.Gray,
            //    FontSize = 12,
            //    HorizontalOptions = LayoutOptions.End,
            //    HorizontalTextAlignment = TextAlignment.End
            //};
            //fechaFin.SetBinding(Label.TextProperty, new Binding("FechaFin", stringFormat: "{0:yyyy-MM-dd}"));

            //var pBar = new ProgressBar
            //{
            //    Progress = .5,
            //    HorizontalOptions = LayoutOptions.FillAndExpand
            //};
            ////pBar.SetBinding(ProgressBar.ProgressProperty, new Binding("Completado"));

            //#endregion

            //#region Contenedores

            //var panelSuperior = new StackLayout
            //{
            //    Spacing = 3,
            //    Children = { metaDescripcion, lblBono, bonoMeta },
            //    Orientation = StackOrientation.Horizontal
            //};

            //var panelInferior = new StackLayout
            //{
            //    Spacing = 3,
            //    Children = { lblPorcentaje, porcentajeMeta, lblPorc, lblFechaFin, fechaFin },
            //    Orientation = StackOrientation.Horizontal
            //};

            //var pBarContainer = new StackLayout
            //{
            //    Padding = 5,
            //    Children = { pBar },
            //    Orientation = StackOrientation.Horizontal
            //};

            //var panelContainer = new StackLayout
            //{
            //    Children = { panelSuperior, panelInferior, pBarContainer },
            //    Orientation = StackOrientation.Vertical,
            //    Padding = new Thickness(8),
            //    BackgroundColor = Color.White
            //};

            //#endregion

            #endregion


            #region Plantilla con pBar Circular

            #region Elementos

            //Circular progress bar
            var pCirularBar = new CircularProgressBar
            {
                WidthRequest = 80,
                HeightRequest = 80,
                ProgressColor = (Color)Application.Current.Resources["accent"],
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };
            pCirularBar.SetBinding(CircularProgressBar.ProgressProperty, new Binding("CompletadoPedido"));

            var porcentajeMeta = new Label
            {
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.Start,
                HorizontalTextAlignment = TextAlignment.Start
            };
            porcentajeMeta.SetBinding(Label.TextProperty, new Binding("CompletadoPedido"));

            var lblPorc = new Label
            {
                Text = "%",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HorizontalTextAlignment = TextAlignment.Start
            };

            //Contenedor superior
            //Nombre Meta
            var metaDescripcion = new Label
            {
                Style = (Style)Application.Current.Resources["listTitle"],
                HorizontalOptions = LayoutOptions.StartAndExpand
            };
            metaDescripcion.SetBinding(Label.TextProperty, new Binding("Descripcion"));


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
            progresoFacturacion.SetBinding(ProgressBar.ProgressProperty, new Binding("Completado"));

            var porcentajeFacturacion = new Label
            {
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.Start,
                VerticalOptions = LayoutOptions.CenterAndExpand
            };
            porcentajeFacturacion.SetBinding(Label.TextProperty, new Binding("Completado", stringFormat: "{0:##0%}"));

            //Panel Inferior
            //Etiquetas para mostrar el bono
            var lblBono = new Label
            {
                Text = "Incentivo: ",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.Start,
                HorizontalTextAlignment = TextAlignment.End
            };

            var bonoMeta = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.StartAndExpand,
            };
            bonoMeta.SetBinding(Label.TextProperty, new Binding("Bono", stringFormat: "{0:##,###,##0}"));

            var lblFechaInicio = new Label
            {
                Text = "Inició: ",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End
            };

            var fechaInicio = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End
            };
            fechaInicio.SetBinding(Label.TextProperty, new Binding("FechaInicio", stringFormat: "{0:dd-MM-yyyy}"));

            var lblFechaFin = new Label
            {
                Text = "Finaliza: ",
                Style = (Style)Application.Current.Resources["subTitleText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End
            };

            var fechaFin = new Label
            {
                Style = (Style)Application.Current.Resources["secondaryText"],
                HorizontalOptions = LayoutOptions.End,
                HorizontalTextAlignment = TextAlignment.End
            };
            fechaFin.SetBinding(Label.TextProperty, new Binding("FechaFin", stringFormat: "{0:dd-MM-yyyy}"));

            #endregion

            #region Contenedores

            //var absolute = new AbsoluteLayout
            //{
            //    HorizontalOptions = LayoutOptions.FillAndExpand,
            //    VerticalOptions = LayoutOptions.FillAndExpand
            //};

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

            //absolute.Children.Add(pBarContainer);
            //AbsoluteLayout.SetLayoutFlags(pBarContainer, AbsoluteLayoutFlags.All);
            //AbsoluteLayout.SetLayoutBounds(pBarContainer, new Rectangle(0, 0, 1, 1));

            //absolute.Children.Add(porcentajeContainer);
            //AbsoluteLayout.SetLayoutFlags(porcentajeContainer, AbsoluteLayoutFlags.All);
            //AbsoluteLayout.SetLayoutBounds(porcentajeContainer, new Rectangle(.5, .5, .45, .45));

            var gridContainer = new Grid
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

            gridContainer.Children.Add(pBarContainer, 0, 0);
            Grid.SetColumnSpan(pBarContainer, 3);
            Grid.SetRowSpan(pBarContainer, 3);

            gridContainer.Children.Add(porcentajeContainer, 1, 1);

            var panelSuperior = new StackLayout
            {
                Padding = new Thickness(1),
                Children = { metaDescripcion },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelMedio = new StackLayout
            {
                Padding = new Thickness(2),
                Children = { facturadoContainer },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            //var panelMedio = new StackLayout
            //{
            //    Spacing = 3,
            //    Children = { lblItems, itemsMeta, lblTipo, tipoMeta },
            //    Orientation = StackOrientation.Horizontal,
            //    HorizontalOptions = LayoutOptions.FillAndExpand,
            //};

            var panelInferior = new StackLayout
            {
                Spacing = 3,
                Children = { lblBono, bonoMeta },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelInferior2 = new StackLayout
            {
                Spacing = 3,
                Children = { lblFechaFin, fechaFin },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelInferior3 = new StackLayout
            {
                Spacing = 3,
                Children = { lblFechaInicio, fechaInicio },
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand
            };

            var panelIzq = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                //HorizontalOptions = LayoutOptions.Start,
                WidthRequest = 100,
                Padding = new Thickness(2),
                Children = { gridContainer },
            };

            var panelDer = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Padding = new Thickness(2),
                Children = { panelSuperior, panelMedio, panelInferior, panelInferior3, panelInferior2 }
            };

            var container = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Padding = new Thickness(6),
                Children = { panelIzq, panelDer }
            };

            #endregion

            #endregion

            View = container;
        }
    }
}
