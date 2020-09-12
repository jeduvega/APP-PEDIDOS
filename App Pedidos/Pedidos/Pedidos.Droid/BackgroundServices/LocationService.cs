using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Android.App;
using Android.Content;
using Android.Locations;
using Android.OS;
using System.Threading.Tasks;
using Android.Widget;
using Java.Lang;
using Pedidos.Droid.BackgroundServices.AccesoBd;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.InformacionVendedorGps;
using Pedidos.Model.DBMovil.ServicioAndroid;
using Exception = System.Exception;
using Thread = System.Threading.Thread;
using Xamarin.Forms;
using Plugin.Connectivity;
using Newtonsoft.Json;
using Android;

namespace Pedidos.Droid.BackgroundServices
{
    [Service(Label = "ServicioUbicacion", Enabled = true)]

    public class LocationService : Service
    {
        private Accuracy _precision;
        private Power _power;
        private Criteria _criteria;

        private LocationManager _locationManager;
        private BaseDeDatos<VendedorDb> _accesoVendedor;
        private BaseDeDatos<UbicacionGeograficaDb> _accesoUbicacion;
        private BaseDeDatos<GpsVendedor> _accesoGps;
        private HttpClient _clienteHttp;
        private Thread _hiloLocal;
        private Thread _hiloServidor;


        #region Acceso a BD

        #region Consultas

        private List<VendedorDb> ConsultarVendedorDb()
        {
            var vendedor = _accesoVendedor.Get();
            return vendedor;
        }

        private List<GpsVendedor> ConsultarStatusGps()
        {
            var gpsData = _accesoGps.Get();
            return gpsData;
        }

        //private List<ParametrizarDb> GetParametros()
        //{
        //    var parametros = _accesoParametros.Get();
        //    return parametros;
        //} 

        private GpsVendedor ConsultarUltimoStatus()
        {
            var gpsData = _accesoGps.Get(null, 0, x => x.Id);
            return gpsData.Any() ? gpsData[0] : null;
        }

        #endregion

        #region Insert

        private async Task GuardarUbicacionLocal(double latitud, double longitud)
        {
            await Task.Run(() =>
            {
                //var parametros = GetParametros();
                //if (!parametros.Any()) return;

                var nuevaUbicacion = new UbicacionGeograficaDb
                {
                    //VendedorId = parametros[0].IdVendedor,
                    Latitud = latitud,
                    Longitud = longitud,
                    FechaRegistro = DateTime.Now,
                    //EquipoId = parametros[0].IdEquipo
                };

                _accesoUbicacion.Insert(nuevaUbicacion);
            });

        }

        private async Task GuardarUbicacionServidor()
        {
            var locationData = _accesoUbicacion.Get();

            if (!locationData.Any()) return;
            var locationDataJson = JsonConvert.SerializeObject(locationData);
            var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");
            var resp = await _clienteHttp.PostAsync("/WebApi/Vendedores/Nuevo/Ubicacion/UbicacionGeografica", content);
            var dato = await resp.Content.ReadAsStringAsync();

            var maxId = locationData.Max(x => x.Id);
            _accesoUbicacion.Delete(x => x.Id <= maxId);
        }

        private async Task GuardarStatusGpsLocal(GpsStatus status)
        {
            await Task.Run(() =>
                   {
                       //var parametros = GetParametros();
                       //if (!parametros.Any()) return;

                       var gpsStatus = new GpsVendedor
                       {
                           //VendedorId = parametros[0].IdVendedor,
                           GpsEncendido = status == GpsStatus.Encendido,
                           FechaRegistro = DateTime.Now,
                           //EquipoId = parametros[0].IdEquipo
                       };

                       _accesoGps.Insert(gpsStatus);
                   });
        }

        private async Task GuardarStatusGpsServidor()
        {
            var vendedor = ConsultarVendedorDb();

            var gpsStatus = new GpsVendedor
            {
                VendedorId = vendedor.Any() ? vendedor[0].PersonaId : 0,
                GpsEncendido = false,
                FechaRegistro = DateTime.Now
            };

            var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
            var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");
            var resp = await _clienteHttp.PostAsync("/WebApi/Vendedores/Nuevo/Ubicacion/StatusGps", content);
            var dato = await resp.Content.ReadAsStringAsync();
        }

        private async Task GuardarGpsServidor()
        {
            var gpsStatus = _accesoGps.Get();

            if (!gpsStatus.Any()) return;
            var locationDataJson = JsonConvert.SerializeObject(gpsStatus);
            var content = new StringContent(locationDataJson, Encoding.UTF8, "application/json");
            var resp = await _clienteHttp.PostAsync("/WebApi/Vendedores/Nuevo/Ubicacion/StatusGps", content);
            var dato = await resp.Content.ReadAsStringAsync();

            if (gpsStatus.Count > 1)
            {
                var maxId = gpsStatus.Max(x => x.Id);
                _accesoGps.Delete(x => x.Id < maxId);
            }
        }

        #endregion

        #endregion

        public override void OnCreate()
        {
            base.OnCreate();
            _precision = Accuracy.Coarse;
            _power = Power.Medium;
            _locationManager = (LocationManager)Android.App.Application.Context.GetSystemService(LocationService);
            _criteria = new Criteria { Accuracy = _precision, PowerRequirement = _power };
            _accesoVendedor = new BaseDeDatos<VendedorDb>();
            _accesoUbicacion = new BaseDeDatos<UbicacionGeograficaDb>();
            _accesoGps = new BaseDeDatos<GpsVendedor>();
            //_accesoParametros = new BaseDeDatos<ParametrizarDb>();

            _clienteHttp = new HttpClient
            {
                BaseAddress = new Uri("http://192.168.0.208:8000"),
                Timeout = TimeSpan.FromSeconds(10)
            };
            _clienteHttp.DefaultRequestHeaders.Accept.Clear();
            _clienteHttp.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public Location GetDeviceLocation()
        {
            Location ubicacion = null;

            if (_locationManager.AllProviders.Count <= 0) return null;
            var provider = _locationManager.GetBestProvider(_criteria, true);
            if (_locationManager.IsProviderEnabled(provider))
            {
                ubicacion = _locationManager.GetLastKnownLocation(provider);
            }

            return ubicacion;
        }

        private Task<bool> IsGpsEnabled()
        {
            return Task.FromResult(_locationManager.IsProviderEnabled(LocationManager.GpsProvider));
        }

        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            var mensaje = "Sin Acciones";
            var iniciado = false;
            Location ubicacion;
            var location = new double[2];

            try
            {
                var t = new Task(async () =>
                {
                    do
                    {
                        iniciado = true;

                        //var parametros = GetParametros();

                        //if (parametros.Any())
                        //{
                        //    if (parametros[0].IdVendedor != 0)
                        //    {
                        //        if (parametros[0].IdEquipo != 0)
                        //        {
                                    var ultimoEstadoGuardado = ConsultarUltimoStatus();
                                    var gpsEnabled = await IsGpsEnabled();

                                    if (!gpsEnabled)
                                    {
                                        mensaje = "No guardo status gps";

                                        if (ultimoEstadoGuardado != null)
                                        {
                                            if (ultimoEstadoGuardado.GpsEncendido)
                                            {
                                                await GuardarStatusGpsLocal(GpsStatus.Apagado);
                                                mensaje = "Guardó status gps";
                                            }
                                        }
                                        else
                                        {
                                            await GuardarStatusGpsLocal(GpsStatus.Apagado);
                                            mensaje = "Guardó status gps";
                                        }
                                    }
                                    else
                                    {
                                        if (ultimoEstadoGuardado != null)
                                        {
                                            if (!ultimoEstadoGuardado.GpsEncendido) await GuardarStatusGpsLocal(GpsStatus.Encendido);
                                        }
                                        else
                                        {
                                            await GuardarStatusGpsLocal(GpsStatus.Encendido);
                                        }

                                        mensaje = "Sin ubicacion";
                                        ubicacion = GetDeviceLocation();

                                        if (ubicacion != null)
                                        {
                                            location[1] = ubicacion.Latitude;
                                            location[2] = ubicacion.Longitude;

                                            mensaje = $"Lat: {location[1]} - Long: {location[2]}.";

                                            _hiloLocal = new Thread(async () =>
                                            {
                                                await GuardarUbicacionLocal(location[1], location[2]);
                                            });

                                            _hiloLocal.Start();
                                        }

                                        if (CrossConnectivity.Current.IsConnected)
                                        {
                                            _hiloServidor = new Thread(async () =>
                                            {
                                                await GuardarUbicacionServidor();
                                            });
                                            _hiloServidor.Start();
                                        }

                                        if (CrossConnectivity.Current.IsConnected)
                                        {
                                            await GuardarStatusGpsServidor();
                                        }
                                    }
                        //        }
                        //    }
                        //}

                        Notificacion(mensaje);
                        Thread.Sleep(5000);

                    } while (iniciado);
                });
                t.Start();

                return StartCommandResult.Sticky;
            }
            catch (Exception)
            {
                return StartCommandResult.Sticky;
            }
        }

        public override IBinder OnBind(Intent intent)
        {
            return null;
        }

        public override void OnTaskRemoved(Intent rootIntent)
        {
            base.OnTaskRemoved(rootIntent);
            var intent = new Intent(this, typeof(LocationService));
            var pIntent = PendingIntent.GetService(this, 1, intent, PendingIntentFlags.OneShot);
        }

        /// <summary>
        /// Metodo que invoca un mensaje toast desde una tarea en segundo plano (Background Task).
        /// </summary>
        /// <param name="m">Mensaje que se va a mostrar en el toast.</param>
        /// <param name="l">Duracion de la visibilidad del toast en pantalla - 1: Corta, 2: Larga</param>
        private void ShowBackgroundTaskToast(string m, byte l = 1)
        {
            var lenght = l == 1 ? ToastLength.Short : ToastLength.Long;

            var handler = new Handler(Looper.MainLooper);
            var rtoast = new Runnable(() =>
            {
                Toast.MakeText(Forms.Context, m, lenght).Show();
            });

            handler.Post(rtoast);
        }

        public void Notificacion(string message)
        {
            var nMgr = (NotificationManager)GetSystemService(NotificationService);
            var notification = new Notification(Resource.Drawable.ic_group_collapse_02, "Vendedores");
            var pendingIntent = PendingIntent.GetActivity(this, 0, new Intent(this, typeof(MainActivity)), 0);
            notification.SetLatestEventInfo(this, "Ubicacion Actual", message, pendingIntent);
            nMgr.Notify(0, notification);
        }

        private enum GpsStatus
        {
            Apagado = 0,
            Encendido = 1
        }
    }
}