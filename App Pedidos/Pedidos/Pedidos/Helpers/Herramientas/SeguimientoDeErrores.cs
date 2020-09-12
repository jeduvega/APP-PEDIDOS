using Pedidos.Interface.Android;
using System;
using Xamarin.Forms;

namespace Pedidos.Helpers.Herramientas
{
    public static class SeguimientoDeErrores
    {
        public static void AddEntry(string logText)
        {
            try
            {
                DependencyService.Get<IAndroidLog>().AddLogEntry(logText);
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public static void AddEntry(Exception ex)
        {
            try
            {
                var logMsg = $"--------------------------------------------------------------------------------\r\n";
                logMsg += DateTime.Now.ToString("dd-MM-yyyy") + " - EXCEPCION\r\n";
                if (ex.Message != null) logMsg += "Mensaje: " + ex.Message + "\r\n";
                if (ex.InnerException != null) logMsg += "Excepción Interna: " + ex.InnerException.Message + "\r\n";
                if (ex.Source != null) logMsg += "Fuente del error: " + ex.Source + "\r\n";
                if (ex.StackTrace != null) logMsg += "Seguimiento del error: " + ex.StackTrace + "\r\n";
                logMsg += $"-------------------------------------------------------------------------------- \r\n\r\n";

                DependencyService.Get<IAndroidLog>().AddExceptionLogEntry(logMsg);
            }
            catch(Exception e)
            {
                // ignored
            }
        }

        //public static void AddEntry(DbEntityValidationException ex)
        //{
        //    try
        //    {
        //        using (var w = File.AppendText(DirectorioRaiz))
        //        {
        //            w.WriteLine("--------------------------------------------------------------------------------");
        //            w.WriteLine(DateTime.Now.ToString(CultureInfo.InvariantCulture) + " - ENTITY VALIDACION EXCEPCION");
        //            if (ex.TargetSite.DeclaringType != null) w.WriteLine("Clase-Base: " + ex.TargetSite.DeclaringType.Name);
        //            w.WriteLine("Metodo-Base: " + ex.TargetSite);
        //            w.WriteLine("Fuente: " + ex.Source);

        //            //var error = ex.EntityValidationErrors.First().ValidationErrors.First();
        //            //w.WriteLine("Propiedad: \"{0}\", Error: \"{1}\"", error.PropertyName, error.ErrorMessage);

        //            //Recorremos los errores de validacion presentados
        //            foreach (var eve in ex.EntityValidationErrors)
        //            {
        //                w.WriteLine("Entidad de tipo \"{0}\" en estado \"{1}\" tiene los siguientes errores de validación : ", eve.Entry.Entity.GetType().Name, eve.Entry.State);

        //                foreach (var ve in eve.ValidationErrors)
        //                    w.WriteLine("Propiedad: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
        //            }

        //            w.WriteLine("TargetSite: " + ex.TargetSite);
        //            w.WriteLine("StackTrace: " + ex.StackTrace);
        //            w.WriteLine("InnerException: " + ex.InnerException);
        //            w.WriteLine("--------------------------------------------------------------------------------");
        //        }
        //    }
        //    catch
        //    {
        //        // ignored
        //    }
        //}
    }
}
