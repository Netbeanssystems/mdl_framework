using System;
using System.Collections.Specialized;
using System.Net;
using System.Web;
/// <summary>
/// Summary description for TextSMS
/// </summary>
/// 
/// 
namespace sendSMS
{
    public class TextSMS
    {
        public TextSMS()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public class Response
        {
            public string message_id { get; set; }
            public int message_count { get; set; }
            public double price { get; set; }
        }
        public class RootObject
        {
            public Response Response { get; set; }
            public string ErrorMessage { get; set; }
            public int Status { get; set; }
        }
        public static int sendSMS(string strMessage, string mobilenumber, string templateId)
        {
            int n = 0;
            string username = "mdlweb.sms";
            string pin = "r64o8ktg";
            string message = strMessage;
            string mnumber = mobilenumber;//9975089320
            string signature = "MDLMBI";
            string dlt_entity_id = "1001830420000011072";
            string dlt_template_id = templateId;
            string sURL;
            sURL = "https://smsgw.sms.gov.in/failsafe/HttpLink?username=" + username + "&pin=" + pin + "&message=" + message + "&mnumber=" + mnumber + "&signature=" + signature + "&dlt_entity_id=" + dlt_entity_id + "&dlt_template_id=" + dlt_template_id;
            try
            {
                using (WebClient client = new WebClient())
                {
                    string s = client.DownloadString(sURL);
                    var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<RootObject>(s);
                    n = responseObject.Status;
                }
            }
            catch (Exception ex)
            {
                //lblMessage.Text = ex.ToString();
            }
            return n;
        }
    }
}