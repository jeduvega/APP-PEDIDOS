using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.LocalServices;
using Pedidos.View.MasterPage;
using Xamarin.Forms;

namespace Pedidos.View.Login
{
    public partial class LoadingPage : ContentPage
    {
        public LoadingPage(InicioSesion login, ParametrizarDb parametrizar)
        {
            InitializeComponent();

            Login = login;
            Configuracion = parametrizar;

            activityIndicator.SetBinding(VisualElement.IsVisibleProperty, new Binding("IsBusy", BindingMode.OneWay, source: this));
            activityIndicator.SetBinding(ActivityIndicator.IsRunningProperty, new Binding("IsBusy", BindingMode.OneWay, source: this));

            CheckLoginData(Login, Configuracion);

            NavigationPage.SetHasNavigationBar(this, false);
            Navigation.RemovePage(this);
        }

        private InicioSesion Login;
        private ParametrizarDb Configuracion;

        public bool Wait
        {
            set
            {
                activityIndicator.IsRunning = value;
                IsBusy = value;
            }
        }

        private async Task SetPage(Page page)
        {
            App.PaginaActual = page;
        }

        private async void CheckLoginData(InicioSesion datosSesion, ParametrizarDb config)
        {
            try
            {
                if (datosSesion == null)
                {
                    DependencyService.Get<IAndroidToast>().ShowToast("No existen las credenciales, verifica sus datos o contacte con el administrador.");
                    await SetPage(new NavigationPage(new LoginPage()));
                    return;
                }

                Wait = true;

                //var checkLogin = await LoginService.IniciarSesion(datosSesion);
                //if (!checkLogin)
                //{                    
                //    return;
                //}

                await SetPage(new MainMenuPage());
            }
            catch (Exception err)
            {
                Wait = false;
                DependencyService.Get<IAndroidToast>().ShowToast(err.Message);
                await SetPage(new NavigationPage(new LoginPage()));
            }
        }
    }
}
