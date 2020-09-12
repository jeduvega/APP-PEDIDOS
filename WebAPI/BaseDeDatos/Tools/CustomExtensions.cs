using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Tools
{
    public static class CustomExtensions
    {
        public static DateTime ToDateTime(this string dtString, string dtFormat = "dd-MM-yyyy", string culture = "es-CO")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dtString)) return DateTime.MinValue;

                var r = DateTime.ParseExact(dtString, dtFormat, CultureInfo.GetCultureInfo(culture));
                return r;
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        public static List<TEntity> ToListExt<TEntity>(this TEntity obj)
        {
            return new List<TEntity>
            {
                obj
            };
        }
    }
}