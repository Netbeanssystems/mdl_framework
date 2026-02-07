using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using DocumentFormat.OpenXml.Office2010.Excel;

public partial class PaymentResponse : System.Web.UI.Page
{   // public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;
        //private string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ToString();
		private string connectionString = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ToString();
    protected string encData;
    protected void Page_Load(object sender, EventArgs e)
    {
        string test = Request["encData"].ToString();

        var sb = new StringBuilder();
        string EncodedKey = "A7C9F96EEE0602A61F184F4F1B92F0566B9E61D98059729EAD3229F882E81C3A";
        //string EncodedKey = "tgqVp8e2sHpAywivUuORO9TooVqSIAmVnCw5YG3t18M=";
        string EncodeKey = "fBc5628ybRQf88f/aqDUOQ==";
        AES256 aes = new AES256();
        string DecryptedParam = aes.Decrypt(test, EncodedKey);
        sb.AppendLine($"Decrypted data = " + DecryptedParam);
        string[] roll_array;
        roll_array = DecryptedParam.Split('|');
        foreach (var item in roll_array)
        {
            sb.AppendLine(item);
        }

        if (roll_array[2] == "FAIL")
        {
            //try
            //{
            //    string URI = "https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery";  
            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //    var request = (HttpWebRequest)WebRequest.Create(URI);

            //    var postData = "queryRequest=|" + roll_array[13].ToString() + "|" + roll_array[0].ToString() + "|" + roll_array[3].ToString();
            //    postData += "&aggregatorId=SBIEPAY";
            //    postData += "&merchantId=" + roll_array[13].ToString() + "";

            //    var data = Encoding.ASCII.GetBytes(postData);
            //    request.Method = "POST";
            //    request.ContentType = "application/x-www-form-urlencoded";
            //    request.ContentLength = data.Length;
            //    using (var stream = request.GetRequestStream())
            //    {
            //        stream.Write(data, 0, data.Length);
            //    }
            //    var response1 = (HttpWebResponse)request.GetResponse();

            //    var responseString = new StreamReader(response1.GetResponseStream()).ReadToEnd();

            //    //ViewData["DoubleVeriRes"] = responseString;
            //}
            //catch (Exception ex)
            //{
            //    //ViewData["DoubleVeriRes"] = ex.Message;
            //}

            try
            {
                DoubleVerificationLabel.Text = "";

                string mid = "1000112";
                string trxid = "";// our unique cleint trx id/ order no
                string amount = ""; //transaction posting amout
              string URI = "https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery";//Testing environment url ==>>"https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery"
              //string URI = "https://www.sbiepay.sbi/payagg/statusQuery/getStatusQuery ";//Testing environment url ==>>"https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery"
                DoubleVerificationLabel.Text = "URL Hit Completed";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var request = (HttpWebRequest)WebRequest.Create(URI);

                var postData = "queryRequest=|" + roll_array[13].ToString() + "|" + roll_array[0].ToString() + "|" + roll_array[3].ToString();
                postData += "&aggregatorId=SBIEPAY";
                postData += "&merchantId=" + mid + "";
                DoubleVerificationLabel.Text = "Ready with post data.";

                var data = Encoding.ASCII.GetBytes(postData);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;
                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
                var response = (HttpWebResponse)request.GetResponse();
                DoubleVerificationLabel.Text = "Get response completed.";

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                DoubleVerificationLabel.Text = "Output is :" + responseString;

                Response.Write(responseString);
            }
            catch (Exception ex)
            {
                DoubleVerificationLabel.Text = DoubleVerificationLabel.Text + "  " + ex.Message;
            }



            panel_fail.Visible = true;
            string paymentType = "";
            string job_id = "-";
            string reg_id = "-";
            string pageName = "";
            string id = "";
            fail_ord.Text = roll_array[0].ToString();
            fail_amt.Text = roll_array[3].ToString();
            fail_dt.Text = roll_array[10].ToString();
            fail_sts.Text = roll_array[2].ToString();
            fail_reson.Text = test;
		    string PaymentId = fail_ord.Text.ToString();
            string Tranamount = fail_amt.Text.ToString();
            string TranDate = fail_dt.Text.ToString();
            string status = fail_sts.Text.ToString();
            string strResponseMsg = DecryptedParam;
            string others = roll_array[6].ToString();
            string[] others1 = others.Split(',');
            if (others != null && others1 != null)
            {
                Session["job_id"] = job_id;
                Session["reg_id"] = reg_id;
                if ((others1[0] == "1" || others1[0] == "JobPortal") && others1.Length == 4)
                {
                    Session["paymentType"] = paymentType = others1[0];
                    Session["job_id"] = job_id = others1[2];
                    Session["reg_id"] = reg_id = others1[3];
                }
                else if ((others1[0] == "Tender" || others1[0] == "HR-PRMS-REGISTRATION" || others1[0] == "SECURITYPASSFEE") && others1.Length == 2)
                {
                    id = others1[1];
                    Session["job_id"] = job_id = id;
                    Session["paymentType"] = paymentType = others1[0];
                }
            }
            string TranID= roll_array[1].ToString();
            string CurrencyCode = roll_array[4].ToString();

            SaveintoDb(PaymentId, Tranamount, TranDate, status, strResponseMsg, paymentType, TranID, CurrencyCode, job_id, reg_id);
        }
        else
        {
            //try
            //{
            //    string URI = "https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery";  //Production environment url ==>>"https://www.sbiepay.sbi/payagg/statusQuery/getStatusQuery"
            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //    var request = (HttpWebRequest)WebRequest.Create(URI);

            //    var postData = "queryRequest=|" + roll_array[13].ToString() + "|" + roll_array[0].ToString() + "|" + roll_array[3].ToString();
            //    postData += "&aggregatorId=SBIEPAY";
            //    postData += "&merchantId=" + roll_array[13].ToString() + "";

            //    var data = Encoding.ASCII.GetBytes(postData);
            //    request.Method = "POST";
            //    request.ContentType = "application/x-www-form-urlencoded";
            //    request.ContentLength = data.Length;
            //    using (var stream = request.GetRequestStream())
            //    {
            //        stream.Write(data, 0, data.Length);
            //    }
            //    var response1 = (HttpWebResponse)request.GetResponse();

            //    var responseString = new StreamReader(response1.GetResponseStream()).ReadToEnd();

            //    //ViewData["DoubleVeriRes"] = responseString;
            //}
            //catch (Exception ex)
            //{
            //    //ViewData["DoubleVeriRes"] = ex.Message;
            //}
            try
            {
                DoubleVerificationLabel.Text = "";

                string mid = "1000112";
                string trxid = "";// our unique cleint trx id/ order no
                string amount = ""; //transaction posting amout
                string URI = "https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery";//Testing environment url ==>>"https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery"
                //string URI = "https://www.sbiepay.sbi/payagg/statusQuery/getStatusQuery";//Testing environment url ==>>"https://test.sbiepay.sbi/payagg/statusQuery/getStatusQuery"
                DoubleVerificationLabel.Text = "URL Hit Completed";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var request = (HttpWebRequest)WebRequest.Create(URI);

                var postData = "queryRequest=|" + roll_array[13].ToString() + "|" + roll_array[0].ToString() + "|" + roll_array[3].ToString();
                postData += "&aggregatorId=SBIEPAY";
                postData += "&merchantId=" + mid + "";
                DoubleVerificationLabel.Text = "Ready with post data.";

                var data = Encoding.ASCII.GetBytes(postData);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;
                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
                var response = (HttpWebResponse)request.GetResponse();
                DoubleVerificationLabel.Text = "Get response completed.";

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                DoubleVerificationLabel.Text = "Output is :" + responseString;

                Response.Write(responseString);
            }
            catch (Exception ex)
            {
                DoubleVerificationLabel.Text = DoubleVerificationLabel.Text + "  " + ex.Message;
            }

			string paymentType = "";
            string job_id = "-";
            string reg_id = "-";
            string id = "";
			suc_ord.Text = roll_array[0].ToString();
            suc_amt.Text = roll_array[3].ToString();
            suc_dt.Text = roll_array[10].ToString();
            suc_sts.Text = roll_array[2].ToString();
            suc_enc_res.Text = test;
            suc_res.Text = DecryptedParam;
            string PaymentId = suc_ord.Text.ToString();
            string Tranamount = suc_amt.Text.ToString();
            string TranDate= suc_dt.Text.ToString();
            string status = suc_sts.Text.ToString();
            string strResponseMsg = suc_res.Text.ToString();
            string others = roll_array[6].ToString();
            string[] others1 = others.Split(',');
            if (others != null && others1 != null)
            {
                Session["job_id"] = job_id;
                Session["reg_id"] = reg_id;
                if ((others1[0] == "1" || others1[0] == "JobPortal") && others1.Length == 4)
                {
                    Session["paymentType"] = paymentType = others1[0];
                    Session["job_id"] = job_id = others1[2];
                    Session["reg_id"] = reg_id = others1[3];
                }
                else if ((others1[0] == "Tender" || others1[0] == "HR-PRMS-REGISTRATION" || others1[0] == "SECURITYPASSFEE") && others1.Length == 2)
                {
                    id = others1[1];
                    Session["job_id"] = job_id = id;
                    Session["paymentType"] = paymentType = others1[0];
                }
            }
            string TranID= roll_array[1].ToString();
            string CurrencyCode = roll_array[4].ToString();

            SaveintoDb(PaymentId, Tranamount, TranDate, status, strResponseMsg, paymentType, TranID, CurrencyCode, job_id, reg_id);
        }
		
    }
	public void SaveintoDb(string PaymentId, string Tranamount, string TranDate, string status, string strResponseMsg,string PaymentType, string TranID, string CurrencyCode,string job_id,string reg_id)
    {
       
       using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("usp_Allpaymentdetails", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Calltype", 1);
                cmd.Parameters.AddWithValue("@PaymentId", PaymentId);
                cmd.Parameters.AddWithValue("@Transamount", Tranamount);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@Paymentdate", TranDate);
                cmd.Parameters.AddWithValue("@ResponseMsg", strResponseMsg);
                cmd.Parameters.AddWithValue("@paymenttype", PaymentType);
				cmd.Parameters.AddWithValue("@TransactionID", TranID);
                cmd.Parameters.AddWithValue("@CurrencyCode", CurrencyCode);
				cmd.Parameters.AddWithValue("@reg_id", reg_id);
                cmd.Parameters.AddWithValue("@job_id", Session["job_id"].ToString());
                Session["id"] = PaymentId;
                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
                Response.Redirect(status == "SUCCESS" ? "Thankyou.aspx" : "Paymentfailed.aspx");
            }
        }
    }

}