using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MesMoudle
{
    public class HttpUtil
    {
        /// <summary>
        /// get请求
        /// </summary>
        /// <param name="url">网络地址</param>
        /// <param name="parm">参数</param>
        /// <returns></returns>
        public static string HttpGet(string url, string parm)
        {
            return HttpRequest(url, parm, "GET");
        }

        public static string HttpGet(string Url)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
            request.Proxy = null;
            request.KeepAlive = false;
            request.Method = "GET";
            request.ContentType = "application/json; charset=UTF-8";
            request.AutomaticDecompression = DecompressionMethods.GZip;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.UTF8);
            string retString = myStreamReader.ReadToEnd();

            myStreamReader.Close();
            myResponseStream.Close();

            if (response != null)
            {
                response.Close();
            }
            if (request != null)
            {
                request.Abort();
            }
            //Root rt = JsonConvert.DeserializeObject<Root>(retString);

            return retString;
        }

        /// <summary>
        /// post请求
        /// </summary>
        /// <param name="url">网络地址</param>
        /// <param name="parm">参数</param>
        /// <returns></returns>
        public static string HttpPost(string url, string parm)
        {
            return HttpRequest(url, parm, "POST");
        }

        /// <summary>
        /// 网络请求
        /// </summary>
        /// <param name="url">网络地址</param>
        /// <param name="parm">参数</param>
        /// <param name="method">请求方式</param>
        /// <returns></returns>
        public static string HttpRequest(string url, string parm, string method)
        {
            if (method.Equals("GET"))
                url = url + "?" + parm;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            //request.Proxy = GlobalProxySelection.GetEmptyWebProxy();
            request.Method = method;
            request.Timeout = 50 * 10000;
            request.AllowWriteStreamBuffering = true;
            request.AllowWriteStreamBuffering = true;
            // request.ContentType = "text/html;charset=UTF-8";
            request.ContentType = "application/json";
            request.AutomaticDecompression = DecompressionMethods.GZip;
            // request.ContentType = "application/x-www-form-urlencoded";
            if (method.Equals("POST"))
            {
                StreamWriter wr = new StreamWriter(request.GetRequestStream(), Encoding.UTF8);
                wr.Write(parm);
                wr.Flush();
                wr.Close();
            }
            HttpWebResponse respone = (HttpWebResponse)request.GetResponse();
            var stream = respone.GetResponseStream();
            StreamReader red = new StreamReader(stream, Encoding.UTF8);
            string str = red.ReadToEnd();

            stream.Flush();
            stream.Close();
            red.Close();

            return str;
        }

        /// <summary>
        /// 发送Post请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postdata"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static string Post(string url, string postdata, string contentType = "application/json")
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Timeout = 15 * 1000;
            req.Method = "POST";
            req.ContentType = contentType;
            Encoding encoding = Encoding.UTF8;
            byte[] data = encoding.GetBytes(postdata);
            req.ContentLength = data.Length;
            using (Stream reqStream = req.GetRequestStream())
            {
                reqStream.Write(data, 0, data.Length);
                reqStream.Close();
            }
            HttpWebResponse resp = (HttpWebResponse)req.GetResponse();
            Stream stream = resp.GetResponseStream();
            //获取响应内容  
            string response = string.Empty;
            using (StreamReader reader = new StreamReader(stream, encoding))
            {
                response = reader.ReadToEnd();
                reader.Close();
                stream.Close();
            }
            return response;
        }
    }
}
