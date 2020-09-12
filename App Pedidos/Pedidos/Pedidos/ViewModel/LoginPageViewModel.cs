using System;
using PCLStorage;
using Pedidos.Interface.Android;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.Configuracion;
using Pedidos.View.Login;
using Pedidos.View.MasterPage;
using Plugin.Connectivity;
using Xamarin.Forms;

namespace Pedidos.ViewModel
{
    public class LoginPageViewModel : ChangesNotification
    {
        #region Constructor

        public LoginPageViewModel()
        {
        }

        #endregion

        #region Variables Locales

        private readonly ParametrizarDb _datos;
        private readonly VendedorDb _usuario;

        #endregion

        #region BindableProperties

        //Propiedades enlazadas a la vista
        private string _user;
        private string _pass;
        private bool _recordarLogin;

        public string User
        {
            get { return _user; }
            set
            {
                _user = value;
                OnPropertyChanged();
            }
        }

        public string Pass
        {
            get { return _pass; }
            set
            {
                _pass = value;
                OnPropertyChanged();
            }
        }

        public bool RecordarLogin
        {
            get { return _recordarLogin; }
            set
            {
                _recordarLogin = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands

        public Command LoginCommand => new Command(Login);

        public Command ConfigurarCommand => new Command(ConfigurarHost);

        public Command SyncCommand => new Command(DownloadDb);

        #endregion

        #region Metodos

        private async void Login(object obj)
        {
            
            if (_usuario == null)
            {
                DependencyService.Get<IAndroidToast>()
                    .ShowToast("Contacte con el administrador para crear un usuario antes de usar la aplicación.");
                return;
            }

            if (string.IsNullOrEmpty(_datos.HostApl))
            {
                DependencyService.Get<IAndroidToast>()
                    .ShowToast("Debe configurar la dirección Host de APL antes de iniciar sesión.");
                return;
            }

            if (string.IsNullOrEmpty(_datos.HostLocal))
            {
                DependencyService.Get<IAndroidToast>()
                    .ShowToast("Debe configurar la dirección Host local antes de iniciar sesión.");
                return;
            }

            if (string.IsNullOrEmpty(User))
            {
                await Application.Current.MainPage.DisplayAlert("Alerta", "Introduzca su nombre de usuario", "Ok");
                return;
            }

            if (string.IsNullOrEmpty(Pass))
            {
                await Application.Current.MainPage.DisplayAlert("Alerta", "Introduzca su contraseña", "Ok");
                return;
            }

            var sesionData = new InicioSesion
            {
                User = User,
                Pass = Pass,
                RecordarPass = RecordarLogin
            };

            //var a = await LoginService.IniciarSesion(sesionData);

            //if (!a)
            //{
            //    await Application.Current.MainPage.DisplayAlert("Alerta", "Credenciales invalidas o contacte con el adminitrador para crear un nuevo usuario.", "Ok");
            //}

            App.PaginaActual = new NavigationPage(new MainMenuPage());
        }

        private void ConfigurarHost()
        {
            if (_usuario == null)
            {
                DependencyService.Get<IAndroidToast>().ShowToast("Contacte con el administrador para crear un usuario antes de usar la aplicación.");
                return;
            }
        }

        private static async void DownloadDb()
        {
            var uri = new Uri("http://192.168.0.208:8000/DownloadTest/App_Plus_Movil.txt");
            var carpetaRaiz = await FileSystem.Current.GetFolderFromPathAsync("/storage/emulated/0/");
            var path = carpetaRaiz.Path;
            const string fileName = "BDMobil.db3";

            await SyncDbService.GetDb(uri, path, fileName);
        }

        #endregion

    }
}
