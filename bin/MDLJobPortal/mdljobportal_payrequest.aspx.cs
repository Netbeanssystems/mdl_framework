using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_mdljobportal_payrequest : System.Web.UI.Page
{
    decimal invoice_amt;
    string Email, MobileNo, Note, Invoice, addnl_detail;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.HttpMethod == "POST")
        {
            for (int i = 0; i < Request.Form.Keys.Count; i++)
            {
                switch (Request.Form.Keys[i])
                {
                    case "invoice_amt":
                        invoice_amt = Convert.ToDecimal(Request.Form[i]);
                        break;
                    case "email":
                        Email = Request.Form[i];
                        break;
                    case "mobile_no":
                        MobileNo = Request.Form[i];
                        break;
                    case "invoice":
                        Invoice = Request.Form[i];
                        break;
                    case "note":
                        Note = Request.Form[i];
                        break;
                    case "addnl_detail":
                        addnl_detail = Request.Form[i];
                        break;
                }
            }

            var Add_details = JObject.Parse(addnl_detail); 
            string order_name = Add_details["order_name"].ToString();
            string Job_reg_No = Add_details["Job_reg_No"].ToString();
            string reg_id = Add_details["reg_id"].ToString();
            string Job_Id = Add_details["Job_Id"].ToString();  
            string MerchantLogin = "86811";
            string MerchantPass = "0f703860";
            string AdditionalDetails = order_name + "," + Job_reg_No + "," + reg_id + "," + Job_Id;
            string ProductID = "SHIPBUILDERS";
            string ClientCode = "123";
            string CustomerAccountNo = "9999999999";
            string TransactionType = "NBFundtransfer";
            string TransactionAmount = invoice_amt.ToString();            
            string TransactionCurrency = "INR";
            string TransactionServiceCharge = "0";
            string TransactionID = Invoice;
            string TransactionDateTime = DateTime.Now.ToLongDateString(); 

            TransferFund(MerchantLogin, MerchantPass, AdditionalDetails, ProductID, ClientCode, CustomerAccountNo, TransactionType, TransactionAmount, TransactionCurrency, TransactionServiceCharge, TransactionID, TransactionDateTime);
        }
    }

    public static void TransferFund(string MerchantLogin, string MerchantPass, string AdditionalDetails, string ProductID, string ClientCode, string CustomerAccountNo, string TransactionType, string TransactionAmount, string TransactionCurrency, string TransactionServiceCharge, string TransactionID, string TransactionDateTime)
    {

        string strURL, strClientCode, strClientCodeEncoded;
        byte[] b;
        string strResponse = "";
        string ru = "https://mazagondock.in/MDLJobPortal/mdljobportal_payresponse.aspx";

        try
        {
            b = Encoding.UTF8.GetBytes(ClientCode);
            strClientCode = Convert.ToBase64String(b);
            strClientCodeEncoded = HttpUtility.UrlEncode(strClientCode);
            strURL = "" + ConfigurationManager.AppSettings["TransferURL"].ToString();
            strURL = strURL.Replace("[MerchantLogin]", MerchantLogin + "&");
            strURL = strURL.Replace("[MerchantPass]", MerchantPass + "&");
            strURL = strURL.Replace("[TransactionType]", TransactionType + "&");
            strURL = strURL.Replace("[ProductID]", ProductID + "&");
            strURL = strURL.Replace("[TransactionAmount]", TransactionAmount + "&");
            strURL = strURL.Replace("[TransactionCurrency]", TransactionCurrency + "&");
            strURL = strURL.Replace("[TransactionServiceCharge]", TransactionServiceCharge + "&");
            strURL = strURL.Replace("[ClientCode]", strClientCodeEncoded + "&");
            strURL = strURL.Replace("[TransactionID]", TransactionID + "&");
            strURL = strURL.Replace("[TransactionDateTime]", TransactionDateTime + "&");
            strURL = strURL.Replace("[CustomerAccountNo]", CustomerAccountNo + "&"); 
            strURL = strURL.Replace("[udf9param]", AdditionalDetails + "&");
            strURL = strURL.Replace("[ru]", ru + "&");// Remove on Production

            //  string reqHashKey = requestkey;
            string reqHashKey = "2a47f96aeb9498f754";
            string signature = "";
            string strsignature = MerchantLogin + MerchantPass + TransactionType + ProductID + TransactionID + TransactionAmount + TransactionCurrency;
            byte[] bytes = Encoding.UTF8.GetBytes(reqHashKey);
            byte[] bt = new System.Security.Cryptography.HMACSHA512(bytes).ComputeHash(Encoding.UTF8.GetBytes(strsignature));
            // byte[] b = new HMACSHA512(bytes).ComputeHash(Encoding.UTF8.GetBytes(prodid));
            signature = byteToHexString(bt).ToLower();
            strURL = strURL.Replace("[signature]", signature);

            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12; // comparable to modern browsers
            HttpContext.Current.Response.Redirect(strURL, false);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static string byteToHexString(byte[] byData)
    {
        StringBuilder sb = new StringBuilder((byData.Length * 2));
        for (int i = 0; (i < byData.Length); i++)
        {
            int v = (byData[i] & 255);
            if ((v < 16))
            {
                sb.Append('0');
            }
            sb.Append(v.ToString("X"));
        }
        return sb.ToString();
    }
}