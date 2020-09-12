using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Pedidos.Helpers.Validaciones
{
    public static class FieldValidation
    {
        public static bool ValidarSoloTexto(string cadena)
        {
            var stringList = cadena.ToCharArray();

            foreach (var c in stringList)
            {
                int n;

                if (int.TryParse(c.ToString(), out n))
                    return false;
            }

            return true;
        }

        public static bool ValidarSoloNumero(string cadena)
        {
            var stringList = cadena.ToCharArray();

            foreach (var c in stringList)
            {
                int n;

                if (!int.TryParse(c.ToString(), out n))
                    return false;

                var a = new Tuple<bool, string>(true , "a");
            }

            return true;
        }

        public static string ValidateOnlyLetters(string cadena)
        {
            var soloLetras = new Regex("^[a-zA-Z ]+");
            var coincidencias = soloLetras.Match(cadena);

            return coincidencias.Value;
        }

        public static string ValidateOnlyNumbers(string cadena)
        {
            var soloNumeros = new Regex("^[0-9 ]+");
            var coincidencias = soloNumeros.Match(cadena);

            return coincidencias.Value;
        }

        public static string ValidateNoSpecialChars(string cadena)
        {
            var noSpecialChars = new Regex("^[a-zA-Z0-9 ]+");
            var coincidencias = noSpecialChars.Match(cadena);

            return coincidencias.Value;
        }
    }
}
