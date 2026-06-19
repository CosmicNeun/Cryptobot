using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace tpopovska.Core
{
    public static class SecurityHelper
    {
        private static readonly string GlavniKljuc = "TpopovskaSuperSecretKey2026!";

        public static string Encrypt(string cistTekst)
        {
            if (string.IsNullOrEmpty(cistTekst)) return cistTekst;
            byte[] bajtoviTeksta = Encoding.Unicode.GetBytes(cistTekst);

            using (Aes enkriptor = Aes.Create())
            {
                Rfc2898DeriveBytes generatorKljuca = new Rfc2898DeriveBytes(GlavniKljuc, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64 });
                enkriptor.Key = generatorKljuca.GetBytes(32);
                enkriptor.IV = generatorKljuca.GetBytes(16);

                using (MemoryStream tokMemorije = new MemoryStream())
                {
                    using (CryptoStream tokSifrovanja = new CryptoStream(tokMemorije, enkriptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        tokSifrovanja.Write(bajtoviTeksta, 0, bajtoviTeksta.Length);
                        tokSifrovanja.Close();
                    }
                    return Convert.ToBase64String(tokMemorije.ToArray());
                }
            }
        }

        public static string Decrypt(string sifrovaniTekst)
        {
            if (string.IsNullOrEmpty(sifrovaniTekst)) return sifrovaniTekst;
            byte[] bajtoviSifre = Convert.FromBase64String(sifrovaniTekst);

            using (Aes enkriptor = Aes.Create())
            {
                Rfc2898DeriveBytes generatorKljuca = new Rfc2898DeriveBytes(GlavniKljuc, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64 });
                enkriptor.Key = generatorKljuca.GetBytes(32);
                enkriptor.IV = generatorKljuca.GetBytes(16);

                using (MemoryStream tokMemorije = new MemoryStream())
                {
                    using (CryptoStream tokSifrovanja = new CryptoStream(tokMemorije, enkriptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        tokSifrovanja.Write(bajtoviSifre, 0, bajtoviSifre.Length);
                        tokSifrovanja.Close();
                    }
                    return Encoding.Unicode.GetString(tokMemorije.ToArray());
                }
            }
        }
    }
}