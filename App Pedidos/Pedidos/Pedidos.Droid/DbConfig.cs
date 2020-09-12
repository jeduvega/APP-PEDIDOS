using Android.OS;
using Pedidos.Droid;
using Pedidos.Interface.Android;
using Xamarin.Forms;

[assembly: Dependency(typeof(DbConfig))]

namespace Pedidos.Droid
{
    public class DbConfig : IConfig
    {
        private string _directorioDb;

        public string DirectorioDb
        {
            get
            {
                if (string.IsNullOrEmpty(_directorioDb))
                {
                    _directorioDb = System.Environment.GetFolderPath(
                        System.Environment.SpecialFolder.Personal);
                }
                return _directorioDb;
            }
        }

    }
}