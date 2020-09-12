using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using PCLStorage;
using Pedidos.Interface.Android;
using Pedidos.Tools;
using Xamarin.Forms;

namespace Pedidos.LocalServices
{
    public class SyncDbService
    {
        public static async Task GetDb(Uri uri, string path, string fileName)
        {
            try
            {
                //const string fileName = "db.zip";
                //await HttpService.DownloadFileAsync(url, fileName, dbFolder);
                await DependencyService.Get<IDownloadFile>().Download(uri, path, fileName);
            }
            catch (Exception err)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(err.Message);
            }
        }
    }
}
