using PCLStorage;
using Pedidos.Interface.Android;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.Helpers.Herramientas
{
    public static class FileManager
    {
        private static string RootDir
        {
            get => "/storage/emulated/0/";
        }


        /// <summary>
        /// Copy a file to another directory.
        /// optional: Create the file and the directory if they don't exist.
        /// </summary>
        /// <param name="toFileName">Destiny file's name.</param>
        /// <param name="tofolder">Destiny folder's name.</param>
        /// <param name="altDbName">Optional: name of another file you may want to copy.</param>
        /// <returns>A task with the result of the process.</returns>
        public static async Task CopyFile(string toFileName, string tofolder, string altDbName = "")
        {
            try
            {
                var rootFolder = await FileSystem.Current.GetFolderFromPathAsync(RootDir);

                var folderExist = await rootFolder.CheckExistsAsync(tofolder);
                if (folderExist == ExistenceCheckResult.NotFound)
                {
                    await rootFolder.CreateFolderAsync(tofolder, CreationCollisionOption.GenerateUniqueName);
                }

                var destFolder = await FileSystem.Current.GetFolderFromPathAsync(RootDir + tofolder);

                var fileExist = await destFolder.CheckExistsAsync(toFileName);
                if (fileExist == ExistenceCheckResult.NotFound)
                {
                    await destFolder.CreateFileAsync(toFileName, CreationCollisionOption.GenerateUniqueName);
                }

                var db = altDbName == string.Empty ? toFileName : altDbName;
                var carpeta = DependencyService.Get<IConfig>();
                var rutaArchivo = carpeta.DirectorioDb + "/" + db;

                var rutaDestino = destFolder.Path + "/" + toFileName;

                DependencyService.Get<IFileCopy>().Backup(rutaArchivo, rutaDestino);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                throw new Exception("error en backup!", ex);
            }
        }
    }
}
