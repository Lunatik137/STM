using BSS;
using Microsoft.VisualBasic;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;

public static class APIHelper
{
    public static string CallApiRaw(string strAPI, string sMethod, string token, string sbody, out string dataWSResponse, string contentType = null, int timeout = 300000)
    {
        string msg = dataWSResponse = "";
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strAPI);
            request.Timeout = timeout; // timeout in milliseconds
            request.Method = sMethod;
            request.ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/json" : contentType;
            if (!string.IsNullOrEmpty(token)) request.Headers.Add("Authorization", token);
            if (sMethod == "POST" || sMethod == "PUT")
            {
                var data = Encoding.UTF8.GetBytes(sbody);
                var newStream = request.GetRequestStream();
                newStream.Write(data, 0, data.Length);
                newStream.Close();
            }

            WebResponse(request, out dataWSResponse);
        }
        catch (WebException ex)
        {
            if (ex.Status == WebExceptionStatus.Timeout)
                return $"CallApiRaw Exception: Quá thời gian phản hồi. {strAPI}";
            else return $"CallApiRaw Exception: {ex.Message}. Url: {strAPI}";
        }
        catch (Exception ex)
        {
            // Log.ProcessError("CallApiRaw Exception :" + ex.Message + ". strAPI: " + strAPI);
            return $"CallApiRaw Exception: {ex.Message}. Url: {strAPI}";
        }
        return msg;
    }

    public static string CallApiRawAuthenBasic(string strAPI, string sMethod, string userName, string passWord, string sbody, out string dataWSResponse)
    {
        string msg = dataWSResponse = "";
        try
        {
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(strAPI);
            request.Timeout = 11000; // timeout in milliseconds
            request.Method = sMethod;
            request.ContentType = "application/json";

            string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(userName + ":" + passWord));
            request.Headers.Add("Authorization", "Basic " + encoded);

            if (sMethod == "POST" || sMethod == "PUT")
            {
                var data = Encoding.Default.GetBytes(sbody);
                var newStream = request.GetRequestStream();
                newStream.Write(data, 0, data.Length);
                newStream.Close();
            }

            WebResponse(request, out dataWSResponse);
        }
        catch (WebException ex)
        {
            if (ex.Status == WebExceptionStatus.Timeout)
                return "Request timeout".ToMessageForUser();
            else return $"CallApiRawAuthenBasic Exception: {ex.Message}. Url: {strAPI}";
        }
        catch (Exception ex)
        {
            return $"CallApiRawAuthenBasic Exception: {ex.Message}. Url: {strAPI}";
        }
        return msg;
    }

    private static void WebResponse(HttpWebRequest request, out string strRes)
    {
        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        {
            Stream dataStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            strRes = reader.ReadToEnd();
            reader.Close();
            dataStream.Close();
        }
    }
    public static string CallApiQR(string url, out string base64)
    {
        base64 = string.Empty;
        string msg = string.Empty;
        try
        {
            using (var client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                response.EnsureSuccessStatusCode();
                byte[] imageBytes = response.Content.ReadAsByteArrayAsync().Result;
                base64 = Convert.ToBase64String(imageBytes);
            }
        }
        catch (Exception ex)
        {
            return msg = $"CallApiQR Exception: {ex.Message}. Url: {url}";
        }
        return msg;
    }
    public static string CallApiWipo(string strAPI, string sMethod, string token, string sbody, out string dataWSResponse, string contentType = null, int timeout = 25000)
    {
        string msg = dataWSResponse = "";
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strAPI);
            request.Timeout = timeout;
            request.Method = sMethod;
            request.ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/json" : contentType;

            if (!string.IsNullOrEmpty(token))
                request.Headers.Add("Authorization", token);

            if (sMethod == "POST" || sMethod == "PUT")
            {
                var data = Encoding.UTF8.GetBytes(sbody);
                using (var newStream = request.GetRequestStream())
                {
                    newStream.Write(data, 0, data.Length);
                }
            }

            WebResponse(request, out dataWSResponse);
        }
        catch (WebException ex)
        {
            if (ex.Status == WebExceptionStatus.Timeout)
                return $"CallApiRaw Exception: Quá thời gian phản hồi. {strAPI}";

            using (var response = ex.Response as HttpWebResponse)
            {
                if (response != null)
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        dataWSResponse = reader.ReadToEnd();
                    }
                }
            }

            return $"CallApiRaw Exception: {ex.Message}. Url: {strAPI}";
        }
        catch (Exception ex)
        {
            return $"CallApiRaw Exception: {ex.Message}. Url: {strAPI}";
        }
        return msg;
    }
}