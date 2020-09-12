using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Sqlite;
using Xamarin.Forms;

namespace Pedidos.View.InformacionPersonal
{
    public partial class InformacionPersonalPage : ContentPage
    {
        #region Variables

        private readonly ParametrizarLocalService _pLocalService;

        #endregion

        #region Constructor

        public InformacionPersonalPage()
        {
            InitializeComponent();

            _pLocalService =new ParametrizarLocalService();

            InicializarValores();
        }

        #endregion

        #region Eventos 

        protected override bool OnBackButtonPressed()
        {
            base.OnBackButtonPressed();

            try
            {
                if (Device.RuntimePlatform == Device.Android)
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        var result =
                            await
                                DisplayAlert("Alerta", "¿Esta seguro de querer cerrar la aplicación?", "Si",
                                    "No");

                        if (result) DependencyService.Get<IMetodosAndroid>().CloseApp();
                    });
                }
                return true;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return false;
            }
        }

        private async void CerrarModal_OnTapped(object sender, EventArgs e)
        {
            await Task.WhenAll(
                AnimarCierreContainer());
        }

        #endregion

        #region Metodos

        private async void InicializarValores()
        {
            if (App.LocalData.AnimacionInformacionVendedor)
            {
                infoContainer.Opacity = 0;
                await AnimarInfoContainer();
                App.LocalData.AnimacionInformacionVendedor = false;
                _pLocalService.UpdateConfig(App.LocalData);
            }
            else
            {
                infoContainer.Opacity = 1;
            }
        }

        private async Task AnimarInfoContainer()
        {
            modalInformativeContainer.IsVisible = true;
            await modalInformativeContainer.FadeTo(1, 500, Easing.Linear);
            await imgInformacion.FadeTo(1, 500, Easing.Linear);
            await imgDialogo.FadeTo(1, 500, Easing.Linear);
        }

        private async Task AnimarCierreContainer()
        {
            await imgDialogo.FadeTo(0, 500, Easing.Linear);
            await imgInformacion.FadeTo(0, 500, Easing.Linear);
            await modalInformativeContainer.FadeTo(0, 500, Easing.Linear);
            await infoContainer.FadeTo(1, 500, Easing.Linear);
            modalInformativeContainer.IsVisible = false;
        }

        #endregion


    }

}
