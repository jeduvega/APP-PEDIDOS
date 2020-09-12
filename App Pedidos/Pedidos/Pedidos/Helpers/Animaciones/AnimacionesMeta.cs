using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Android;
using Xamarin.Forms;

namespace Pedidos.Helpers.Animaciones
{
    public static class AnimacionesMeta
    {
        public static async Task AnimarModalItemsMeta(VisualElement[] vElements, bool cerrar = false)
        {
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

        public static async Task AnimarTituloMetas(VisualElement[] vElements)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await vElements[0].FadeTo(1, 1000, Easing.Linear);
                await Task.Delay(500);
                await Task.WhenAll(vElements[0].FadeTo(0, 1000, Easing.Linear),
                                    vElements[1].FadeTo(1, 400, Easing.Linear));
            });
        }
    }
}
