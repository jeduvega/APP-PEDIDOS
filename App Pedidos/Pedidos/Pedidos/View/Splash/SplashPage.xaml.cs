using System;
using System.Threading.Tasks;
using Pedidos.Helpers.Animaciones;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.Login;
using Pedidos.View.MasterPage;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]

namespace Pedidos.View.Splash
{
    public partial class SplashPage : ContentPage
    {
        #region Variables

        //Servicios
        private ParametrizarLocalService _configService;

        #endregion

        #region Constructor

        public SplashPage()
        {
            InitializeComponent();
            NavigationPage.SetHasNavigationBar(this, false);
            Navigation.RemovePage(this);

            _configService = new ParametrizarLocalService();

            Inicio();
        }

        #endregion

        #region Metodos

        private async void Inicio()
        {
            UnitOfWorkGlobal.CrearTablas();
            var config = _configService.GetConfiguracionMovil();

            await Task.Delay(300);

            if (config == null)
            {
                var nuevaConfig = ParametrizarMovil.InstanciaInicial();

                _configService.GuardarParametros(nuevaConfig);
                App.LocalData = nuevaConfig;
            }
            else
            {
                App.LocalData = config;
            }

            Device.BeginInvokeOnMainThread(() =>
            {
                App.PaginaActual = new LoginPage();
            });

        }

        #endregion
    }
}
