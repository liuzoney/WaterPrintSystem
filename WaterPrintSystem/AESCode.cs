using System.Security.Cryptography;
using Aes = System.Security.Cryptography.Aes;

namespace WaterPrintSystem
{
    static class AESCode
    {
       static readonly string aesToken = "wk223U5aYYS5R7tP0oI8uY6wE4rT1yU5";  //密钥：32个字符==64位
        /// <summary>
        /// AES加密
        /// </summary>
        /// <param name="data"></param>
        /// <param name="key"></param>
        /// <returns>加密后的数据</returns>
        public static byte[] AesEncrypt(byte[] data)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Convert.FromBase64String(aesToken); ;
                aes.IV = new byte[16];
                using MemoryStream ms = new();
                using (CryptoStream cs = new(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                    return ms.ToArray();
                }

            }
        }

        /// <summary>
        /// AES解密
        /// </summary>
        /// <param name="data"></param>
        /// <returns>解密后的数据</returns>
        public static byte[] AesDecrypt(byte[] data)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Convert.FromBase64String(aesToken); ;
                aes.IV = new byte[16];
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                        cs.FlushFinalBlock();
                        return ms.ToArray();
                    }
                }

            }
        }
    }
}
