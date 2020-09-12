using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class DownloadWebService
    {
        public static async Task GetDatabase()
        {
            try
            {
                Uri url = new Uri("C:\\APL\\ArchivosPruebaDescarga");
                var cliente = new HttpClient();

            }
            catch (Exception)
            {
                
                throw;
            }
        }
    }
}