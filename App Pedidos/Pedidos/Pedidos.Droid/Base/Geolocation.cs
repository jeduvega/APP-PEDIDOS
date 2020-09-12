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
using Android.Views;
using Android.Widget;
using Pedidos.Droid.Base;
using Pedidos.Interface.Android;
using Xamarin.Forms;

[assembly: Dependency(typeof(Geolocation))]

namespace Pedidos.Droid.Base
{
    public class Geolocation : IGeolocation
    {
        private readonly LocationManager _locationManager = null;

        public Geolocation()
        {
            _locationManager = (LocationManager)Forms.Context.GetSystemService(Context.LocationService);
        }

        public Task<Tuple<double, double>> GetLocationAsync()
        {

            var provider = _locationManager.GetBestProvider(new Criteria() { Accuracy = Accuracy.Fine }, true);
            var location = _locationManager.GetLastKnownLocation(provider);

            if (location == null) return null;

            var result = new Tuple<double, double>(location.Latitude, location.Longitude);

            return Task.FromResult(result);
        }

        public Task<bool> IsGpsEnabled()
        {
            return Task.FromResult(_locationManager.IsProviderEnabled(LocationManager.GpsProvider));
        }

        public double?[] GetLocation()
        {
            var loc = new double?[2];

            if (_locationManager.AllProviders.Count <= 0) return loc;
            var provider = _locationManager.GetBestProvider(new Criteria { Accuracy = Accuracy.Fine, PowerRequirement = Power.Medium }, true);
            if(provider == null) return loc;
            if (_locationManager.IsProviderEnabled(provider))
            {
                var ubicacion = _locationManager.GetLastKnownLocation(provider);
                if (ubicacion == null) return loc;

                loc[0] = ubicacion.Latitude;
                loc[1] = ubicacion.Longitude;

                return loc;
            }

            return loc;
        }
    }
}