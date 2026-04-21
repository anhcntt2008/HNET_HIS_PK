using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Web;
using NLog;

namespace VMS.Viettel.Pharmacy
{
    public class CreateRequest
    {
        private static Logger _log;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pzUrl"></param>
        /// <param name="pzData"></param>
        /// <param name="pzAuthorization"></param>
        /// <param name="pzMethod"></param>
        /// <param name="pzContentType"></param>
        /// <returns></returns>
        public static string WebRequest(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
        {
            try
            {
                var httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
                //httpWebRequest.Timeout = 100 Timeout.Infinite;
                //httpWebRequest.KeepAlive = true;
                httpWebRequest.ContentType = pzContentType;
                httpWebRequest.Method = pzMethod;
                if (!string.IsNullOrEmpty(pzAuthorization))
                    httpWebRequest.Headers.Add("Authorization", pzAuthorization);
                httpWebRequest.Proxy = new WebProxy();//no proxy
                if (!string.IsNullOrEmpty(pzData))
                {
                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string json = pzData;

                        streamWriter.Write(json);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                }
                InitiateSslTrust();//bypass SSL
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                var result = string.Empty;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                }
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace("WebRequest " + ex.Message);
                return null;
            }

        }
        public static byte[] WebRequestToBytes(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "WebRequestToBytes"));
                var httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
                httpWebRequest.ContentType = pzContentType;
                httpWebRequest.Method = pzMethod;
                httpWebRequest.Headers.Add("Authorization", pzAuthorization);
                httpWebRequest.Proxy = new WebProxy();//no proxy
                if (!string.IsNullOrEmpty(pzData))
                {
                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string json = pzData;

                        streamWriter.Write(json);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                }
                InitiateSslTrust();//bypass SSL
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                var result = string.Empty;
                byte[] bytes;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    bytes = StrBytes(streamReader);
                }
                return bytes;
            }
            catch (Exception ex)
            {
                _log.Trace("WebRequest " + ex.Message);
                return null;
            }

        }
        private static byte[] StrBytes(StreamReader reader)
        {
            var bytes = default(byte[]);
            using (var memstream = new MemoryStream())
            {
                var buffer = new byte[512];
                var bytesRead = default(int);
                while ((bytesRead = reader.BaseStream.Read(buffer, 0, buffer.Length)) > 0)
                    memstream.Write(buffer, 0, bytesRead);
                bytes = memstream.ToArray();
            }
            return bytes;
        }
        public static void InitiateSslTrust()
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
            }
            catch (Exception ex)
            {

            }
        }
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public string CallRestApi(string webServiceLink, string method, string content)
        {
            try
            {

                byte[] bytes = Encoding.UTF8.GetBytes(content);
                var request = (HttpWebRequest)System.Net.WebRequest.Create(webServiceLink) as HttpWebRequest;
                if (request != null)
                {
                    request.Method = method;
                    request.ContentType = "application/json";
                    request.ContentLength = bytes.Length;
                    request.KeepAlive = true;

                    using (Stream putStream = request.GetRequestStream())
                    {
                        putStream.Write(bytes, 0, bytes.Length);
                    }
                    using (var response = request.GetResponse() as HttpWebResponse)
                    {
                        if (request.HaveResponse && response != null)
                        {
                            var reader = new StreamReader(response.GetResponseStream());
                            var result = reader.ReadToEnd();
                            result = result.Replace("\\", "");
                            if (result.StartsWith("\""))
                            {
                                result = result.Substring(1);
                            }
                            if (result.EndsWith("\""))
                            {
                                result = result.Substring(0, result.Length - 1);
                            }
                            return result;
                        }
                        throw new Exception("Error fetching data.");
                    }
                }
                else
                {
                    throw new Exception("Request is Null");
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}