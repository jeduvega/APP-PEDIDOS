using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;

namespace WebAPI.BaseDeDatos.Tools
{
    public class SessionHelpers
    {
        private static BDPlusEntities _db;

        public static BDPlusEntities Db => _db ?? (_db = new BDPlusEntities());

        public static int GetUser()
        {
            return (int)HttpContext.Current.Session["user_id"]; ;
        }
        public static byte GetPerfil()
        {
            var perfil = HttpContext.Current.Session["perfil_id"];
            if (perfil == null)
            {
                return 0;
            }
            return (byte)perfil;
        }
    }
}