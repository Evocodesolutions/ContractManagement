using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Script.Serialization;
using static Planning.Utility.Sms;

namespace Planning.Utility
{
    public class Sms
    {
        public class SMSResponse
        {
            public string Response_Code { get; set; }
            public string Body { get; set; }
            public string Message_Id { get; set; }
            public string Message_Count { get; set; }
            public string Total_Numbers { get; set; }
            public string Balance_Deducted { get; set; }
            public string Message_Type { get; set; }
            public string Current_Balance { get; set; }
        }

        public static SMSResponse SendSMS(string numberTo, string message)
        {
            string parameters;

            string token = "qr07iU3sRCdHafo014650c7TocNLLDY6inX8";
            /*Build URL*/
            parameters = string.Format("sender={0}&to={1}&message={2}&token={3}", "YANG", numberTo, message, token);


            var httpWebRequest = (HttpWebRequest)WebRequest.Create(string.Format("{0}?{1}", "http://sms.pdmt.com.np/api/v3/sms", parameters));
            httpWebRequest.ContentType = "application/x-www-form-urlencoded;";
            httpWebRequest.Method = "GET";
            httpWebRequest.Accept = "application/json";
            using (var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse())
            {
                using (var responseReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    var response = responseReader.ReadToEnd();
                    SMSResponse smsResponse = (SMSResponse)js.Deserialize(response, typeof(SMSResponse));

                    return smsResponse;
                }
            }
        }
    }
}