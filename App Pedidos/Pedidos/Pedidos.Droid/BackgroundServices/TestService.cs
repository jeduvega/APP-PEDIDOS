using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;
using Android.Widget;
using Java.Lang;
using Xamarin.Forms;

namespace Pedidos.Droid.BackgroundServices
{
    [Service(Label = "AndroidTestService", Name = "com.apl.pedidos.TestService", Enabled = true, Exported = true)]

    public class TestService : Service
    {
        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            var t = new Task(async () =>
            {
                try
                {
                    //var _locationManager = (LocationManager)Android.App.Application.Context.GetSystemService(LocationService);
                    var mensaje = "sin acciones";

                    do
                    {
                        var gpsEnabled = await IsGpsEnabled();

                        if (gpsEnabled)
                        {
                            mensaje = "Sin ubicacion";

                            var ubicacion = GetDeviceLocation();

                            if (ubicacion != null)
                            {
                                mensaje = $"Lat: {ubicacion.Latitude} - Long: {ubicacion.Longitude}.";

                                //await GuardarUbicacionLocal(ubicacion.Latitude, ubicacion.Longitude, _accesoUbicacion);

                            }

                            //if (CrossConnectivity.Current.IsConnected)
                            //{
                            //    await GuardarUbicacionServidor(_accesoUbicacion, _clienteHttp);
                            //    await GuardarGpsServidor(_accesoGps, _clienteHttp);
                            //}
                        }

                        Notificacion(mensaje);
                        Log.Debug("Msg from Service", "Servicio corriendo!");

                        Thread.Sleep(5000);
                    } while (true);
                }
                catch (System.Exception ex)
                {
                    Toast.MakeText(this, ex.Message, ToastLength.Short).Show();
                    Log.Debug("Msg from Service", "error: " +ex.Message);
                }
                
            });
            t.Start();

            return StartCommandResult.NotSticky;
        }

        private void ShowBackgroundTaskToast(string m, byte l = 1)
        {
            var lenght = l == 1 ? ToastLength.Short : ToastLength.Long;

            var handler = new Handler(Looper.MainLooper);
            var rtoast = new Runnable(() =>
            {
                Toast.MakeText(Android.App.Application.Context, m, lenght).Show();
            });

            handler.Post(rtoast);
        }

        public override IBinder OnBind(Intent intent)
        {
            return null;
        }

        public override void OnDestroy()
        {
            Log.Debug("Msg from Service", "Servicio destruido");
            base.OnDestroy();
            Android.App.Application.Context.SendBroadcast(new Intent("com.apl.pedidos.TestReceiver"));
        }

        public void Notificacion(string message)
        {
            var nMgr = (NotificationManager)GetSystemService(NotificationService);
            var notification = new Notification(Resource.Drawable.app_icon, "Test Service");
            var pendingIntent = PendingIntent.GetActivity(this, 0, new Intent(this, typeof(MainActivity)), 0);
            notification.SetLatestEventInfo(this, "Test mensaje", message, pendingIntent);
            nMgr.Notify(0, notification);
        }

        #region Localizacion

        public Location GetDeviceLocation()
        {
            Location ubicacion = null;
            var manager = (LocationManager)GetSystemService(LocationService);

            if (manager.AllProviders.Count <= 0) return null;
            var provider = manager.GetBestProvider(new Criteria { Accuracy = Accuracy.Coarse, PowerRequirement = Power.Medium }, true);
            if (manager.IsProviderEnabled(provider))
            {
                ubicacion = manager.GetLastKnownLocation(provider);
            }

            return ubicacion;
        }

        private Task<bool> IsGpsEnabled()
        {
            var _locationManager = (LocationManager)GetSystemService(LocationService);
            return Task.FromResult(_locationManager.IsProviderEnabled(LocationManager.GpsProvider));
        }

        #endregion
    }
}