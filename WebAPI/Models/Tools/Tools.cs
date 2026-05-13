using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Resources;
using System.Security.Cryptography;
using System.Text;

namespace WebAPI.Models.Tools
{
    public static class Tools
    {
        public static readonly CultureInfo Region = CultureInfo.GetCultureInfo("es-CO");

        public static string ToNewDecrypt(this string cadena, int id = 0)
        {
            try
            {
                var password = cadena.Desencriptar();
                return password.Encriptar(true);
            }
            catch (Exception)
            {
                return "Error";
            }           
        }

        public static string Encriptar(this string cadena, bool newEncrypt = false)
        {
            try
            {
                var paraphrase = newEncrypt ? "APLKeyUser//2025" : "APLKeyUser//";
                var clave = Encoding.ASCII.GetBytes(paraphrase);
                var iv = Encoding.ASCII.GetBytes("Devjoker7.37hAES");

                var inputBytes = Encoding.ASCII.GetBytes(cadena);
                var cripto = new RijndaelManaged();

                byte[] encripted;

                using (var ms = new MemoryStream(inputBytes.Length))
                {
                    using (var objCryptoStream = new CryptoStream(ms, cripto.CreateEncryptor(clave, iv), CryptoStreamMode.Write))
                    {
                        objCryptoStream.Write(inputBytes, 0, inputBytes.Length);
                        objCryptoStream.FlushFinalBlock();
                        objCryptoStream.Close();
                    }
                    encripted = ms.ToArray();
                }
                return Convert.ToBase64String(encripted);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        public static string Desencriptar(this string cadena, bool newEncrypt = false)
        {
            try
            {
                var paraphrase = newEncrypt ? "APLKeyUser//2025" : "APLKeyUser//"; var clave = Encoding.ASCII.GetBytes(paraphrase);
                var iv = Encoding.ASCII.GetBytes("Devjoker7.37hAES");

                var inputBytes = Convert.FromBase64String(cadena);
                var cripto = new RijndaelManaged();

                string textoLimpio;

                using (var ms = new MemoryStream(inputBytes))
                {
                    using (var objCryptoStream = new CryptoStream(ms, cripto.CreateDecryptor(clave, iv), CryptoStreamMode.Read))
                    {
                        using (var sr = new StreamReader(objCryptoStream, true))
                        {
                            textoLimpio = sr.ReadToEnd();
                        }
                    }
                }
                return textoLimpio;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}