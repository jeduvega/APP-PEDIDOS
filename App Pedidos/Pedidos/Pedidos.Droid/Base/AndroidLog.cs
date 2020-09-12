using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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

[assembly: Dependency(typeof(AndroidLog))]

namespace Pedidos.Droid.Base
{
    public class AndroidLog : IAndroidLog
    {
        public string RootDirectory
        {
            get
            {
                var rootDir = "/storage/emulated/0/";
                var logFolderName = "Log Vendedores";
                var logName = "Log - " + DateTime.Now.ToString("dd-MM-yyyy") +".txt";

                var fullPath = Path.Combine(rootDir+logFolderName, logName);

                if (!Directory.Exists(rootDir + logFolderName))
                {
                    Directory.CreateDirectory(rootDir + logFolderName);
                }

                if (!File.Exists(fullPath))
                {
                    var fs = new FileStream(fullPath, FileMode.Create, FileAccess.ReadWrite);
                    fs.Dispose();
                    //File.Create(fullPath);
                }

                return fullPath;
            }
        }

        public string RootDirectory2
        {
            get
            {
                var rootDir = "/storage/emulated/0/";
                var logFolderName = "Log Vendedores";
                var logName = "LogAppVendedores-Procesos" + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";

                var fullPath = Path.Combine(rootDir + logFolderName, logName);

                if (!Directory.Exists(rootDir + logFolderName))
                {
                    Directory.CreateDirectory(rootDir + logFolderName);
                }

                if (!File.Exists(fullPath))
                {
                    var fs = new FileStream(fullPath, FileMode.Create, FileAccess.ReadWrite);
                    fs.Dispose();
                    //File.Create(fullPath);
                }

                return fullPath;
            }
        }

        public void AddLogEntry(string logText)
        {
            using (var w = File.AppendText(RootDirectory))
            {
                w.WriteLine($"{DateTime.Now.ToString(CultureInfo.InvariantCulture)} \n {DateTime.Now.TimeOfDay} \n {logText} \n\n");
            }
        }

        public void AddExceptionLogEntry(string logText)
        {
            using (var w = File.AppendText(RootDirectory))
            {
                w.WriteLine($"{DateTime.Now.ToString(CultureInfo.InvariantCulture)} \n {DateTime.Now.TimeOfDay} \n {logText}");
            }
        }

        public void AddExceptionLogEntry(Exception ex)
        {
            try
            {
                var innerEx = ex.InnerException?.InnerException?.InnerException?.Message ??
                                   ex.InnerException?.InnerException?.Message ??
                                   ex.InnerException?.Message ?? ex.Message;

                var logMsg = $"--------------------------------------------------------------------------------\r\n";
                logMsg += DateTime.Now.ToString("dd-MM-yyyy") + " - EXCEPCION\r\n";
                if (ex.Message != null) logMsg += "Mensaje: " + ex.Message + "\r\n";
                if (ex.InnerException != null) logMsg += "Excepción Interna: " + innerEx + "\r\n";
                if (ex.Source != null) logMsg += "Fuente del error: " + ex.Source + "\r\n";
                if (ex.StackTrace != null) logMsg += "Seguimiento del error: " + ex.StackTrace + "\r\n";
                logMsg += $"-------------------------------------------------------------------------------- \r\n\r\n";

                using (var w = File.AppendText(RootDirectory))
                {
                    w.WriteLine($"{DateTime.Now.ToString(CultureInfo.InvariantCulture)} \n {DateTime.Now.TimeOfDay} \n {logMsg}");
                }
            }
            catch (Exception exx)
            {
                //ignored
            }
            
        }
    }
}