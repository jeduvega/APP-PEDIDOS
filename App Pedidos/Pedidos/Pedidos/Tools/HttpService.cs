using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PCLStorage;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Xamarin.Forms;

namespace Pedidos.Tools
{
    public static class HttpService
    {
        private static HttpClient GetHttpClient(string servidor, double timeOut = 20)
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://" + servidor),
                Timeout = TimeSpan.FromSeconds(timeOut)
            };

            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-sqlite3"));
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", GlobalVar.AuthHeaderValue);

            return httpClient;
        }

        public static async Task PostAsync<T>(string url, T itemToAdd)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host, 120))
                {
                    var data = JsonConvert.SerializeObject(itemToAdd);
                    var content = new StringContent(data, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);

                    CheckResponse(response, url);

                    var dato = await response.Content.ReadAsStringAsync();
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<ProductosSinExistencia>> PostPedidoAsync<T>(string url, T itemToAdd)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host, 120))
                {
                    var data = JsonConvert.SerializeObject(itemToAdd);
                    var content = new StringContent(data, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);

                    CheckResponse(response, url);

                    var dato = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<ProductosSinExistencia>>(dato);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<int> GetAsyncInt(string url)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host))
                {
                    var response = await client.GetAsync(url);

                    CheckResponse(response, url);

                    var rpt = await response.Content.ReadAsStringAsync();
                    return Convert.ToInt32(rpt);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<bool> GetAsyncBool(string host, string url)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(host))
                {
                    var response = await client.GetAsync(url);
                    CheckResponse(response, url);
                    var rpt = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(rpt);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<bool> GetAsyncBool(string url)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host))
                {
                    var response = await client.GetAsync(url);
                    CheckResponse(response, url);

                    var rpt = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(rpt);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<T> GetAsync<T>(string url)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host))
                {
                    var response = await client.GetAsync(url);
                    CheckResponse(response, url);

                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<T>(json);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<T>> GetAsyncList<T>(string url)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host))
                {
                    var response = await client.GetAsync(url);

                    CheckResponse(response, url);
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<T>>(json);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<T>> PostListAsync<T>(string url, T itemToAdd)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host, 60))
                {
                    var data = JsonConvert.SerializeObject(itemToAdd);
                    var content = new StringContent(data, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);

                    CheckResponse(response, url);

                    var dato = await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<List<T>>(dato);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<T>> PostListAsyncc<T>(string url, List<T> itemToAdd)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host, 60))
                {
                    var data = JsonConvert.SerializeObject(itemToAdd);
                    var content = new StringContent(data, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);
                    CheckResponse(response, url);

                    var dato = await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<List<T>>(dato);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<ObservableCollection<T>> GetAsyncObservable<T>(string url)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");

                using (var client = GetHttpClient(App.LocalData.Host))
                {
                    var response = await client.GetAsync(url);
                    CheckResponse(response, url);
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<ObservableCollection<T>>(json);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task DownloadFileAsync(string url, string fileName, IFolder localFolder)
        {
            try
            {
                if (!App.IsInternetAvailable)
                    throw new Exception("Para realizar operaciones en modo servidor o que necesiten de conexion a internet debe estar conectado a una red movil o WiFi!");
                                
                var database = await localFolder.CreateFileAsync(fileName, CreationCollisionOption.ReplaceExisting);

                using (var httpClient = GetHttpClient(App.LocalData.Host))
                using (var manejador = await database.OpenAsync(FileAccess.ReadAndWrite))
                {
                    var httpResponse = await httpClient.GetAsync(url);

                    CheckResponse(httpResponse, url);

                    var dataBuffer = await httpResponse.Content.ReadAsByteArrayAsync();
                    await manejador.WriteAsync(dataBuffer, 0, dataBuffer.Length);
                }
            }
            catch (HttpRequestException httpEx)
            {
                if (httpEx.Message.ToLower().Equals("an error occurred while sending the request"))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", httpEx);
                }

                throw;
            }
            catch (TaskCanceledException taskEx)
            {
                if (taskEx.Message.ToLower().Equals("a task was canceled."))
                {
                    throw new Exception("No ha sido posible conectarse al servidor debido a un problema en la red!", taskEx);
                }

                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private static void CheckResponse(HttpResponseMessage r, string url)
        {
            switch (r.StatusCode)
            {
                case System.Net.HttpStatusCode.OK:
                    break;

                case System.Net.HttpStatusCode.BadRequest:
                    throw new HttpRequestException($"La solicitud contiene una estructura erronea!");

                case System.Net.HttpStatusCode.Forbidden:
                    throw new HttpRequestException($"No tiene permisos para acceder a este sitio!");

                case System.Net.HttpStatusCode.InternalServerError:
                    throw new HttpRequestException($"Ocurrió un error en el servidor al procesar la solicitud!\nURL: {url}");

                case System.Net.HttpStatusCode.NotFound:
                    throw new HttpRequestException($"La dirección o el archivo al que intenta acceder no existe en el servidor!\nURL: {url}");

                default:
                    throw new HttpRequestException($"Error!\nURL: {url}\nCodigo de la respuesta: {r.StatusCode}");
            }
        }
    }
}
