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
    public static class SystemFolderManagement
    {
        /// <summary>
        /// Crea o verifica la existencia de una carpeta y retorna información acerca de la misma.
        /// (Opcional)Crea o verifica la existencia de un archivo si se pasa el parametro de fileName.
        /// </summary>
        /// <param name="folderName">Nombre que tendra la carpeta a crear/verificar existencia.</param>
        /// <param name="fileName">(Opcional) Nombre del archivo a crear/verificar existencia.</param>
        /// <returns>Objeto IFolder(Objeto que contiene informacion de la carpeta creada).</returns>
        public static async Task<IFolder> ManageFolder(string folderName, string fileName = null)
        {
            var rootFolder = await FileSystem.Current.GetFolderFromPathAsync("/storage/emulated/0/");

            var folderExist = await rootFolder.CheckExistsAsync(folderName);
            if (folderExist == ExistenceCheckResult.NotFound)
            {
                await rootFolder.CreateFolderAsync(folderName, CreationCollisionOption.GenerateUniqueName);
            }

            var createdFolder = await FileSystem.Current.GetFolderFromPathAsync(rootFolder.Path + folderName);

            if (fileName == null) return createdFolder;

            var fileExist = await createdFolder.CheckExistsAsync(fileName);
            if (fileExist == ExistenceCheckResult.NotFound)
            {
                await createdFolder.CreateFileAsync(fileName, CreationCollisionOption.GenerateUniqueName);
            }

            return createdFolder;
        }
    }
}
