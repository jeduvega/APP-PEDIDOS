using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Pedidos.Droid.Base;
using Pedidos.Interface.Android;
using Xamarin.Forms;

[assembly: Dependency(typeof(DownloadFile))]

namespace Pedidos.Droid.Base
{
    public class DownloadFile : IDownloadFile
    {
        public async Task Download(Uri url, string path, string fileName)
        {
            var cliente = new WebClient();
            cliente.DownloadFileAsync(url, Path.Combine(path, fileName));

            //cliente.DownloadFileCompleted += new AsyncCompletedEventHandler(Completado);
        }

        private void Completado(object sender, AsyncCompletedEventArgs e)
        {
            Toast.MakeText(Forms.Context, "Sincronización Exitosa", ToastLength.Long).Show();
        }
    }
}