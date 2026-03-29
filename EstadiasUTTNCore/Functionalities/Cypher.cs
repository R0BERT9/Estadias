using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace EstadiasUTTNCore.Functionalities
{
    public class Cypher
    {
        private static byte[] _key = Encoding.ASCII.GetBytes("ahgsdahske9qwk");
        private static byte[] _iv = Encoding.ASCII.GetBytes("Devjoker7.37hAES");
        public static string Encrypt(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            byte[] encrypted;
            // CAMBIO: Usamos Aes en lugar de RijndaelManaged para .NET 10
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = _key;
                aesAlg.IV = _iv;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(text.Trim());
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(encrypted);
        }

        public static string Decrypt(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText)) return string.Empty;

            try
            {
                string text = string.Empty;
                byte[] cipherText = Convert.FromBase64String(encryptedText.Trim());

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = _key;
                    aesAlg.IV = _iv;

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                    {
                        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                            {
                                text = srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                return text;
            }
            catch
            {
                // Si la desencriptación falla (por ejemplo, texto no válido), 
                // devolvemos el original o vacío para no romper el sistema.
                return encryptedText;
            }
        }
    }
}