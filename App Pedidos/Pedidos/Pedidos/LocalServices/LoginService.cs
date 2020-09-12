using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PCLStorage;
using Pedidos.Helpers.Herramientas;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Xamarin.Forms;

namespace Pedidos.LocalServices
{
    public class LoginService
    {
        

        public LoginService()
        {
            
        }

        public async Task<bool> IniciarSesion(InicioSesion datosSesion)
        {
            try
            {
                var usuario = await Task.Run(() => GetUserData(datosSesion)) ;

                if (usuario == null)
                {
                    return false;
                }

                if (App.LocalData != null)
                {
                    App.LocalData.NombreDeUsuario = usuario.NombreUsuario;
                    App.LocalData.IdVendedor = usuario.UsuarioId;
                    App.LocalData.Password = usuario.Contrasena;

                    if (App.LocalData.RecordarPassword != datosSesion.RecordarPass)
                    {
                        App.LocalData.RecordarPassword = datosSesion.RecordarPass;
                    }

                    var pDb = EntityConverterMovil.ParamsMovilToParamsDb(App.LocalData);
                    UnitOfWorkGlobal.ParametrizarRepository.Update(pDb);
                }

                return true;
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                throw ex;
            }
        }

        private UsuarioMovil GetUserData(InicioSesion data)
        {
            var password = DependencyService.Get<ISecurity>().Encriptar(data.Pass);
            //var c = UnitOfWork.UsuarioRepository.GetFirst(x => x.NombreUsuario == "BRAYAN ORTIZ ");
            //var p = DependencyService.Get<ISecurity>().Desencriptar(c.Contrasena);
            var user = UnitOfWorkGlobal.UsuarioRepository.GetFirst(x => x.Contrasena == password);
            if (user == null) return null;

            if (user.UsuarioId != App.LocalData.IdVendedor) ClearZ();

            var userMovil = EntityConverterMovil.UserDbToUserMovil(user);
            return userMovil;
        }

        private void ClearZ()
        {
            UnitOfWorkGlobal.ZPedidoRepository.DeleteAll();
            UnitOfWorkGlobal.ZPedidoDetalleRepository.DeleteAll();
        }

        //public static void GetDb()
        //{
        //    DownloadDb();
        //}

        //private static async void DownloadDb()
        //{
        //    var uri = new Uri("http://192.168.0.206:8000/DownloadTest/App_Plus_Movil.sqlite");
        //    var carpetaRaiz = await FileSystem.Current.GetFolderFromPathAsync("/storage/emulated/0/");
        //    var a = await carpetaRaiz.GetFilesAsync();
        //    var path = carpetaRaiz.Path;
        //    const string fileName = "App_Plus.sqlite";

        //    await SyncDbService.GetDb(uri, path, fileName);
        //}

        //private static short GetAutenticacion()
        //{

        //}
    }
}
