using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Enity
{
    public class CryptoHelper
    {
        public byte[] DESKey = Encoding.UTF8.GetBytes("SECURITY");
        public byte[] DESIV = Encoding.UTF8.GetBytes("ENCRYPTS");

        private Encoding m_Encoder = Encoding.GetEncoding("GB2312");

        public Encoding Encoder
        {
            get { return m_Encoder; }
            set { m_Encoder = value; }
        }

        public CryptoHelper()
        {

        }

        public CryptoHelper(Encoding encoding)
        {
            m_Encoder = encoding;
        }

        /// <summary>
        /// DES加密字符串
        /// </summary>
        /// <param name="encryptStr"></param>
        /// <returns></returns>
        public string EncryptDES(string encryptStr)
        {
            if (encryptStr == null)
                throw new ArgumentNullException("str");
            if (DESKey == null || DESKey.Length <= 0)
                throw new ArgumentNullException("Key");
            if (DESIV == null || DESIV.Length <= 0)
                throw new ArgumentNullException("IV");

            string str = "";

            using (DESCryptoServiceProvider desp = new DESCryptoServiceProvider())
            {
                desp.Key = DESKey;
                desp.IV = DESIV;

                using (ICryptoTransform encryptor = desp.CreateEncryptor())
                {
                    byte[] buffer = m_Encoder.GetBytes(encryptStr);
                    byte[] array = encryptor.TransformFinalBlock(buffer, 0, buffer.Length);
                    str = Convert.ToBase64String(array);
                }
            }

            return str;
        }

        /// <summary>
        /// DES解密字符串
        /// </summary>
        /// <param name="decryptStr"></param>
        /// <returns></returns>
        public string DecryptDES(string decryptStr)
        {
            if (decryptStr == null)
                throw new ArgumentNullException("str");
            if (DESKey == null || DESKey.Length <= 0)
                throw new ArgumentNullException("Key");
            if (DESIV == null || DESIV.Length <= 0)
                throw new ArgumentNullException("IV");

            string str = "";

            using (DESCryptoServiceProvider desp = new DESCryptoServiceProvider())
            {
                desp.Key = DESKey;
                desp.IV = DESIV;

                using (ICryptoTransform decryptor = desp.CreateDecryptor())
                {
                    byte[] buffer = Convert.FromBase64String(decryptStr);
                    byte[] array = decryptor.TransformFinalBlock(buffer, 0, buffer.Length);
                    str = m_Encoder.GetString(array);
                }
            }

            return str;
        }

        /// <summary>
        /// 文件加密
        /// </summary>
        /// <param name="sPath">源文件路径</param>
        /// <param name="dPath">目标文件路径</param>
        /// <param name="encrypt">是否解密</param>
        /// <returns></returns>
        public bool EncryptDESFile(string sPath, string dPath, bool encrypt = true)
        {
            if (sPath == null || sPath.Length <= 0)
                throw new ArgumentNullException("sPath");

            if (dPath == null || dPath.Length <= 0 || sPath == dPath)
            {
                int index = sPath.LastIndexOf('.');
                if (index != -1)
                    dPath = sPath.Substring(0, index) + "_加密" + sPath.Substring(index);
            }

            if (dPath == null || dPath.Length <= 0)
                throw new ArgumentNullException("dPath");

            bool ret = false;

            using (StreamReader sr = new StreamReader(sPath, m_Encoder))
            {
                using (StreamWriter sw = new StreamWriter(dPath, false, m_Encoder))
                {
                    while (!sr.EndOfStream)
                    {
                        string content = sr.ReadLine();
                        string text = "";

                        if (encrypt)
                        {
                            string[] str = content.Split(',');
                            int count = str.Length;
                            for (int i = 0; i < count; i++)
                            {
                                if (i == count - 1)
                                    text += EncryptDES(str[i]);
                                else
                                    text += EncryptDES(str[i]) + ",";
                            }
                        }
                        else
                        {
                            text = content;
                        }

                        sw.WriteLine(text);
                    }

                    sw.Flush();
                    ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// 文件解密
        /// </summary>
        /// <param name="sPath">源文件路径</param>
        /// <param name="dPath">目标文件路径</param>
        /// <param name="decrypt">是否解密</param>
        /// <returns></returns>
        public bool DecryptDESFile(string sPath, string dPath, bool decrypt = true)
        {
            if (sPath == null || sPath.Length <= 0)
                throw new ArgumentNullException("sPath");

            if (dPath == null || dPath.Length <= 0 || sPath == dPath)
            {
                int index = sPath.LastIndexOf('.');
                if (index != -1)
                    dPath = sPath.Substring(0, index) + "_解密" + sPath.Substring(index);
            }

            if (dPath == null || dPath.Length <= 0)
                throw new ArgumentNullException("dPath");

            bool ret = false;

            using (StreamReader sr = new StreamReader(sPath, m_Encoder))
            {
                using (StreamWriter sw = new StreamWriter(dPath, false, m_Encoder))
                {
                    while (!sr.EndOfStream)
                    {
                        string content = sr.ReadLine();
                        string text = "";

                        if (decrypt)
                        {
                            string[] str = content.Split(',');
                            int count = str.Length;
                            for (int i = 0; i < count; i++)
                            {
                                if (i < count - 1)
                                    text += DecryptDES(str[i]) + ",";
                                else
                                    text += DecryptDES(str[i]);
                            }
                        }
                        else
                        {
                            text = content;
                        }

                        sw.WriteLine(text);
                    }

                    sw.Flush();
                    ret = true;
                }
            }

            return ret;
        }
    }
}
