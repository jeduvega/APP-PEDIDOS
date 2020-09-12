using System;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using ButtonCircle.FormsPlugin.Droid;
using Pedidos.Droid.BackgroundServices;
using System.Collections.Generic;
using System.Linq;
using Android.Util;
using Android.Locations;
using Pedidos.Droid.Base;
using Android.Telephony;
using Android.Support.V4.Content;
using Android.Support.V4.App;
using System.Threading;

namespace Pedidos.Droid
{
    [Activity(Label = "Vendedores",
                Icon = "@drawable/app_icon",
                Theme = "@style/MainTheme",
                MainLauncher = false,
                ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation,
                ScreenOrientation = ScreenOrientation.Portrait, LaunchMode = LaunchMode.SingleTop)
    ]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        private RestartService _restartService;
        private Receiver _testReceiver;
        private ServicioGps gpsService;
        private Intent sIntent;

        protected override void OnCreate(Bundle bundle)
        {
            try
            {
                base.OnCreate(bundle);

                ButtonCircleRenderer.Init();
                TabLayoutResource = Resource.Layout.Tabbar;
                ToolbarResource = Resource.Layout.Toolbar;

                var uniqueId = GetImei();

                global::Xamarin.Forms.Forms.Init(this, bundle);
                LoadApplication(new App(uniqueId));

                AppDomain.CurrentDomain.UnhandledException += SaveErrorOnCrash;

                AppService.Current.LocationServiceConnected += (object sender, ServiceConnectedEventArgs e) =>
                {
                    Log.Debug("Service", "ServiceConnected Event Raised");
                    // notifies us of location changes from the system
                    AppService.Current.LocationService.LocationChanged += HandleLocationChanged;
                    //notifies us of user changes to the location provider (ie the user disables or enables GPS)
                    AppService.Current.LocationService.ProviderDisabled += HandleProviderDisabled;
                    AppService.Current.LocationService.ProviderEnabled += HandleProviderEnabled;
                    // notifies us of the changing status of a provider (ie GPS no longer available)
                    AppService.Current.LocationService.StatusChanged += HandleStatusChanged;
                };
            }
            catch 
            {
                //ignore
            }
        }

        private string GetImei()
        {
            var tm = (TelephonyManager)GetSystemService(TelephonyService);
            string imei;
            if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
            {
                //Mayores a Android 6.0
                int permissionCheck = Convert.ToInt32(ContextCompat.CheckSelfPermission(this, Android.Manifest.Permission.ReadPhoneState));

                if (permissionCheck != PermissionChecker.PermissionGranted)
                {
                    ActivityCompat.RequestPermissions(this, new string[] { Android.Manifest.Permission.ReadPhoneState }, 0);
                    Thread.Sleep(5000);
                    permissionCheck = Convert.ToInt32(ContextCompat.CheckSelfPermission(this, Android.Manifest.Permission.ReadPhoneState));
                    if (permissionCheck != PermissionChecker.PermissionGranted) return "";
                }
            }

            imei = tm.GetImei(0);

            return imei;
        }

        protected void SaveErrorOnCrash(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var ex = e.ExceptionObject as Exception;
                var logger = new AndroidLog();
                logger.AddLogEntry(ex != null ? $"{ex.Message}\n\n{ex.Source}\n\n{ex.StackTrace}" : e.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error capturando el error no manejado: {ex.Message}\n\n{ex.Source}\n\n{ex.StackTrace}");
            }
        }

        //protected override void OnDestroy()
        //{
        //    StopService(sIntent);
        //    SendBroadcast(new Intent("com.apl.pedidos.TestReceiver"));
        //    base.OnDestroy();
        //}

        void StartLocationService()
        {
            var intent = new Intent(Application.Context, typeof(LocationService));
            Application.Context.StartService(intent);
        }

        void StartLocService()
        {
            var intent = new Intent(Application.Context, typeof(ServicioLocation));
            Application.Context.StartService(intent);
        }

        void StartTestService()
        {
            var intent = new Intent(Application.Context, typeof(TestService));
            Application.Context.StartService(intent);
        }

        void StartServicioGps()
        {
            //var intent = new Intent(Application.Context, typeof(ServicioGps));
            Application.Context.StartService(sIntent);
        }

        private IEnumerable<string> GetServices()
        {
            var aManager = (ActivityManager)GetSystemService(ActivityService);
            var listaServicios = aManager.GetRunningServices(int.MaxValue).Select(x => x.Service.ClassName).ToList();
            return listaServicios;
        }

        private bool ServiceRunning()
        {
            var servicio = GetServices().Where(x => x.Contains(typeof(TestService).Name)).ToList();
            return servicio.Any();
        }

        #region Android Location Service methods

        ///<summary>
        /// Updates UI with location data
        /// </summary>
        public void HandleLocationChanged(object sender, LocationChangedEventArgs e)
        {
            Android.Locations.Location location = e.Location;
            Log.Debug("Service", "Foreground updating");

        }

        public void HandleProviderDisabled(object sender, ProviderDisabledEventArgs e)
        {
            Log.Debug("Service", "Location provider disabled event raised");
        }

        public void HandleProviderEnabled(object sender, ProviderEnabledEventArgs e)
        {
            Log.Debug("Service", "Location provider enabled event raised");
        }

        public void HandleStatusChanged(object sender, StatusChangedEventArgs e)
        {
            Log.Debug("Service", "Location status changed, event raised");
        }

        #endregion
    }
}

