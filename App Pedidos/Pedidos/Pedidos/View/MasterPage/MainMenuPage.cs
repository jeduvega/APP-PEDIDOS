using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.Cliente;
using Pedidos.View.Configuracion;
using Pedidos.View.Historico;
using Pedidos.View.Login;
using Pedidos.View.MetaDiaria;
using Pedidos.View.Pedido;
using Pedidos.View.Ruta;
using Plugin.Connectivity;
using Xamarin.Forms;

namespace Pedidos.View.MasterPage
{
    public class MainMenuPage : MasterDetailPage, IMasterNavigation
    {
        #region Variables 

        
        private MenuPage _menuPage;
        private Color _barColor;

        //Servicios
        private readonly RutasLocalService _rutaLocalService;
        private readonly RutasServidorService _rutaServidorService;
        private readonly RutasService _rutaService;
        private readonly ClienteService _clienteService;
        private readonly ParametrizarLocalService _configService;

        #endregion

        #region Propiedades

        public MenuItem PaginaActual { get; set; }

        #endregion

        public MainMenuPage()
        {
            
            _barColor = App.LocalData.Servidor ? Color.Default : Color.DarkRed;
            _menuPage = new MenuPage();
            _rutaLocalService = new RutasLocalService();
            _rutaServidorService = new RutasServidorService();

            _rutaService = new RutasService(App.LocalData.Servidor);
            _clienteService = new ClienteService(App.LocalData.Servidor);
            _configService = new ParametrizarLocalService();

            _menuPage.Menu.ItemSelected += (sender, e) => NavigateTo(e.SelectedItem as MenuItem);
            
            Master = _menuPage;
            if (App.LocalData.IdEquipo == 0)
            {
                PaginaActual = new MenuItem
                {
                    Title = "Configuración",
                    IconSource = "ic_settings_black_24dp",
                    TargetType = typeof(ParametrizarPage)
                };

                SetNavPage(new ParametrizarPage(this));
            }
            else
            {
                SetNavPage(new PedidoPage());
            }

            NavigationPage.SetHasNavigationBar(this, false);
        }

        public async void NavigateTo(MenuItem selectedPage)
        {
            if (selectedPage == null) return;

            //if (PaginaActual != null && selectedPage.Page == PaginaActual.Page)
            //{
            //    _menuPage.Menu.SelectedItem = null;
            //    IsPresented = false;
            //    return;
            //}

            PaginaActual = selectedPage;

            _barColor = App.LocalData.Servidor ? Color.Default : Color.DarkRed;

            try
            {
                if (selectedPage.Page == null)
                {
                    if (selectedPage.Title == "Cerrar Sesión")
                    {
                        var msg = await Application.Current.MainPage.DisplayAlert("Alerta", "¿Quiere cerrar la sesión actual?.", "Si", "No");
                        if (!msg)
                        {
                            CerrarMenu();
                            return;
                        }

                        App.LocalData.IdVendedor = 0;
                        App.LocalData.RecordarPassword = false;
                        App.LocalData.Password = string.Empty;
                        _configService.UpdateConfig(App.LocalData);
                        await Task.Delay(400);

                        await Task.Run(() => App.PaginaActual = new LoginPage(true));
                        return;
                    }

                    if (selectedPage.TargetType != typeof(PedidoPage))
                    {
                        selectedPage.Page = (Page)Activator.CreateInstance(selectedPage.TargetType, this);
                    }
                    else
                    {
                        selectedPage.Page = (Page)Activator.CreateInstance(selectedPage.TargetType);
                    }
                }

                //Si no esta cargado el Id de equipo
                if (App.LocalData.IdEquipo == 0)
                {
                    CerrarMenu();

                    if (selectedPage.TargetType != typeof(ParametrizarPage))
                    {
                        await Application.Current.MainPage.DisplayAlert("Alerta", "Debe configurar el equipo con el que va a trabajar la aplicacion.", "Ok");
                    }

                    return;
                }

                //Validacion para cuando esta en contexto local
                if (!App.LocalData.Servidor)
                {
                    if (selectedPage.TargetType == typeof(HistoricoPage) || selectedPage.TargetType == typeof(FiltrarHistoricoPage) || selectedPage.TargetType == typeof(MetaDiariaPage))
                    {
                        CerrarMenu();
                        await Application.Current.MainPage.DisplayAlert("Alerta", "No puede acceder a esta sección en modo local.", "Ok");
                        return;
                    }
                }

                SetNavPage(selectedPage.Page);

                //Detail = new NavigationPage(selectedPage.Page) { BarBackgroundColor = (Color)Application.Current.Resources["testRes"] };
            }
            catch (Exception err)
            {
                CerrarMenu();
                await Application.Current.MainPage.DisplayAlert("Error", "Error : " + err.Message, "OK");
            }

            CerrarMenu();
        }

        private void CerrarMenu()
        {
            _menuPage.Menu.SelectedItem = null;
            IsPresented = false;
        }

        private void SetNavPage(Page p)
        {
            Application.Current.Resources["barColor"] = App.LocalData.Servidor ? (Color)Application.Current.Resources["primaryColor"] : (Color)Application.Current.Resources["close"];

            Detail = new NavigationPage(p)
            {                
                BarBackgroundColor = (Color)Application.Current.Resources["barColor"]
            };
        }
    }
}
