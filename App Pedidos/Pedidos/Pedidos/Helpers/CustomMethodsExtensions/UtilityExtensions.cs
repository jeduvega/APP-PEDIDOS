using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Pedidos.Helpers.CustomMethodsExtensions
{
    public static class UtilityExtensions
    {
        //public static string NormalizeText(string text)
        //{
        //    var t = text.Trim();

        //    var transform =
        //        String.Concat(
        //            Regex.Replace(text, "");

        //    var s = NormalizationForm.FormD;

        //    return transform;
        //}

        public static string ReplaceSpecials(this string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "NULL";

            var special = new List<char>()
            {
                'Á','É','Í','Ó','Ú','á','é','í','ó','ú', 'Ñ', 'ñ'
            };

            var normal = new List<char>()
            {
                'A','E','I','O','U','a','e','i','o','u', 'N', 'n'
            };

            for (int i = 0; i <= (special.Count - 1); i++)
            {
                s = s.Replace(special[i], normal[i]);
            }

            return s;
        }
    }
}
