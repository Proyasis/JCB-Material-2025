using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Pros.RSM.Business.Common
{
    
    internal static class SecurityManagement
    {
        private static string EncryptionKey = "";
        
        static SecurityManagement()
        {
            //System.Configuration.AppSettingsReader settingsReader = new System.Configuration.AppSettingsReader();
            ////Get your key from config file to open the lock!
            //EncryptionKey = (string)settingsReader.GetValue("SecurityKey", typeof(String));


            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("333 - c");
            //}

            EncryptionKey = AppSettings.SecurityKey;

            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("333 - d");
            //}


            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("EncryptionKey : " + EncryptionKey);
            //}

        }

        public static string GenerateKey()
        {
            System.Security.Cryptography.TripleDESCryptoServiceProvider desc = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
            desc.GenerateKey();
            string key = Convert.ToBase64String(desc.Key); //web.config KEY
            return key;
        }

        public static byte[] Encrypt(string clearText)
        {
            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("Encrypt method start ");
            //}

            byte[] retValue = null;
            //string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                    retValue = ms.ToArray();
                }
            }

            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("Encrypt method end and retValue : " + retValue);
            //}

            return retValue;
        }

        public static byte[] Decrypt(string cipherText)
        {
            //string EncryptionKey = "MAKV2SPBNI99212";
            byte[] retValue = null;
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    retValue = ms.ToArray();
                }
            }
            return retValue;
        }

        public static string Encrypt1(string clearText)
        {
            string EncryptionKey = "CITS2PRPAS32244";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt1(string cipherText)
        {
            string EncryptionKey = "CITS2PRPAS32244";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
    }
}
