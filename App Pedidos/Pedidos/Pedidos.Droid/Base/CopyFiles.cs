using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Pedidos.Droid.Base;
using Pedidos.Interface.Android;
using Xamarin.Forms;

[assembly: Xamarin.Forms.Dependency(typeof(CopyFiles))]

namespace Pedidos.Droid.Base
{
    public class CopyFiles : IFileCopy
    {
        public CopyFiles()
        {
        }

        public void Backup(string fromFile, string toFile)
        {
            if (System.IO.File.Exists(toFile))
            {
                System.IO.File.Delete(toFile);
            }

            if (!System.IO.File.Exists(fromFile))
            {
                //Toast.MakeText(Forms.Context, "No existe el archivo origen", ToastLength.Long).Show();
                return;
            }

            System.IO.File.Copy(fromFile, toFile);
            //System.IO.File.Replace();

            //if (System.IO.File.Exists(toFile))
            //{
            //    Toast.MakeText(Forms.Context, "Copia exitosa", ToastLength.Long).Show();
            //}
            //else
            //{
            //    Toast.MakeText(Forms.Context, "Copia fallida", ToastLength.Long).Show();
            //}
        }

        public void CreateFile(string fileName, string folderName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName)) return;
                if (string.IsNullOrWhiteSpace(folderName)) return;

                if (!System.IO.Directory.Exists(folderName))
                {
                    System.IO.Directory.CreateDirectory(folderName);
                }

                if (!System.IO.File.Exists(folderName+fileName))
                {
                    System.IO.File.Create(fileName);
                }
            }
            catch (Exception ex)
            {
                //ignored
                throw;
            }
        }

        public void RestoreBackup(string fromFile, string toFile)
        {
            if (System.IO.File.Exists(toFile))
            {
                System.IO.File.Delete(toFile);
            }

            System.IO.File.Copy(fromFile, toFile);

            //if (System.IO.File.Exists(toFile))
            //{
            //    Toast.MakeText(Forms.Context, "Restauración exitosa", ToastLength.Long).Show();
            //}
            //else
            //{
            //    Toast.MakeText(Forms.Context, "Restauración fallida", ToastLength.Long).Show();
            //}
        }
    }
}