using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Xamarin.Forms;

namespace Pedidos.Helpers.Animaciones
{
    public static class AnimacionesCliente
    {
        public static async Task AnimarModalRuta(VisualElement[] vElements, bool cerrar = false)
        {
            //Device.BeginInvokeOnMainThread(() =>
            //{
            //    DependencyService.Get<IAndroidToast>().ShowToast("Entro a la animacion");
            //});

            if (cerrar)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    vElements[0].IsEnabled = false;
                    await vElements[0].FadeTo(0, 1000, Easing.Linear);
                    vElements[0].IsVisible = false;
                    vElements[1].IsEnabled = true;
                });

                return;
            }

            Device.BeginInvokeOnMainThread(async () =>
            {
                vElements[1].IsEnabled = false;
                vElements[0].IsVisible = true;
                await vElements[0].FadeTo(1, 1000, Easing.Linear);
                vElements[0].IsEnabled = true;
            });
        }
    }
}
