using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.LocalServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.Configuracion;
using Pedidos.View.MasterPage;
using Plugin.Connectivity;
using Xamarin.Forms;

namespace Pedidos.ViewModel
{
    public class ConfigurarHostPageViewModel : ChangesNotification
    {
        #region Constructor

        public ConfigurarHostPageViewModel()
        {
            //Config = UnitOfWork.ParametrizarRepository.GetFirst(x => x.Id == 1);
        }

        #endregion

        #region Variables Locales

        private static ParametrizarDb Config;

        #endregion

        #region BindableProperties

        //Propiedades enlazadas a la vista
        private string _hostApl;
        private string _hostLocal;

        public string HostApl
        {
            get { return _hostApl; }
            set
            {
                _hostApl = Config.HostApl ?? value;
                OnPropertyChanged();
            }
        }

        public string HostLocal
        {
            get { return _hostLocal; }
            set
            {
                _hostLocal = Config.HostLocal ?? value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands

        public Command GuardarHostCommand
        {
            get
            {
                return new Command(Login);
            }
        }

        public Command GoBackCommand
        {
            get
            {
                return new Command(Regresar);
            }
        }

        #endregion

        #region Metodos

        private async void Login(object obj)
        {
            if (string.IsNullOrEmpty(HostApl))
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Debe introducir la dirección Host de APL.", "Aceptar");
                return;
            }

            if (string.IsNullOrEmpty(HostLocal))
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Debe introducir la direccion host local.", "Aceptar");
                return;
            }
            
            //Config.HostApl = HostApl;
            //Config.HostLocal = HostLocal;

            //var a = await ParametrizarService.ActualizarHost(Config);

            //if (!a)
            //{
            //    await Application.Current.MainPage.DisplayAlert("Alerta", "Error en el guardado de datos.", "Ok");
            //}

            await Application.Current.MainPage.Navigation.PopModalAsync();
        }

        private async void Regresar()
        {
           await Application.Current.MainPage.Navigation.PopModalAsync();
        }
        #endregion
    }
}
