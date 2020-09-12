using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Plugin.Connectivity;

namespace Pedidos.Tools
{
    public class AppHelper
    {
        public static List<PedidoDetalleMovil> ConsecutivoDetalle(List<PedidoDetalleMovil> listaDetalle)
        {
            var reg = listaDetalle.Count;

            for (var i = 0; i <= reg - 1; i++)
            {
                //listaDetalle[i].Consecutivo = (i + 1);
            }

            return listaDetalle;
        }

        public static byte CalcularDigitoDeChequeo(string noDocumento)
        {
            var vector = new int[15];
            vector[0] = 3; vector[1] = 7; vector[2] = 13; vector[3] = 17; vector[4] = 19;
            vector[5] = 23; vector[6] = 29; vector[7] = 37; vector[8] = 41; vector[9] = 43;
            vector[10] = 47; vector[11] = 53; vector[12] = 59; vector[13] = 67; vector[14] = 71;

            var acumulador = 0;

            for (var contador = 0; contador < noDocumento.Length; contador++)
            {
                var temp = noDocumento[(noDocumento.Length - 1) - contador].ToString();
                acumulador = acumulador + (Convert.ToInt32(temp) * vector[contador]);
            }

            var residuo = acumulador % 11;

            return residuo > 1 ? Convert.ToByte(11 - residuo) : Convert.ToByte(residuo);
        }

        public static async void MensajeConexion(int region)
        {
            switch (region)
            {
                case 1:
                    await App.Current.MainPage.DisplayAlert("Alerta", "Estimado usuario, debe tener en cuenta que para activar el " +
                                         "contexto de trabajo \"Servidor\" en la aplicación deberá conectarse " +
                                         "a una red de datos moviles o una red WiFi. ", "Ok");
                    break;

                case 2:
                    await App.Current.MainPage.DisplayAlert("Alerta", "Debe encender los datos moviles o conectarse a una red wifi para la descarga de datos.", "Ok");
                    break;

                case 3:
                    await App.Current.MainPage.DisplayAlert("Alerta", "Debe encender los datos moviles o conectarse a una red wifi para la subida de datos.", "Ok");
                    break;
            }
        }
    }
}
