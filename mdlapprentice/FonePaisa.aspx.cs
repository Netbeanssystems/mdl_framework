using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FonePaisa : System.Web.UI.Page
{
    decimal invoice_amt;
    string Email, MobileNo, Note, Invoice, addnl_detail;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.HttpMethod == "POST")
        {
            string hashValue = ApprenticefonePaisaHelper.apiKey; //Pass your Registered secret key available from EBS secure portal
            string V3URL = "https://secure.fonepaisa.com/pg/pay";

            string HashData = hashValue;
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


            HashData += "#" + ApprenticefonePaisaHelper.id + "#" + ApprenticefonePaisaHelper.merchant_id + "#" + Invoice + "#" + String.Format("{0:0.00}", invoice_amt) + "#";

            String pemstr;
            using (StreamReader sr = File.OpenText(Server.MapPath("~/App_Data/priv.pem")))
            {
                pemstr = sr.ReadToEnd().Trim();
                sr.Close();
            }
            RSACryptoServiceProvider rsa = ApprenticefonePaisaHelper.DecodeRSAPrivateKey(ApprenticefonePaisaHelper.PEM("RSA PRIVATE KEY", pemstr));
            //Initiate a new instanse with 2048 bit key size
            StringBuilder sBuilder = new StringBuilder();
            byte[] data = rsa.SignData(Encoding.UTF8.GetBytes(HashData), CryptoConfig.MapNameToOID("SHA512"));
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            string FormName = "form1";
            string Method = "post";
            Response.Clear();
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head>");
            sb.Append("<META HTTP-EQUIV=\"CACHE-CONTROL\" CONTENT=\"no-store, no-cache, must-revalidate\" />");
            sb.Append("<META HTTP-EQUIV=\"PRAGMA\" CONTENT=\"no-store, no-cache, must-revalidate\" />");
            sb.Append(string.Format("</head><body onload=\"document.{0}.submit()\">", FormName));
            sb.Append(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, V3URL));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "msg_name", "request_payment"));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "id", ApprenticefonePaisaHelper.id));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "merchant_id", ApprenticefonePaisaHelper.merchant_id));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "merchant_display", ApprenticefonePaisaHelper.merchant_display));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "invoice_amt", String.Format("{0:0.00}", invoice_amt)));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "email", Email));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "mobile_no", MobileNo));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "note", Note));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "invoice", Invoice));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value='{1}' />", "addnl_info", addnl_detail));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "callback_url", "http://" + Request.Url.Host +
    (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port) + "/" + ApprenticefonePaisaHelper.callback_url));
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\" />", "callback_failure_url", "http://" + Request.Url.Host +
    (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port) + "/" + ApprenticefonePaisaHelper.callback_failure_url));
            sb.Append(string.Format("<input type=\"hidden\" name=\"sign\" value=\"{0}\" />", sBuilder.ToString().ToUpper()));
            sb.Append("</form>");
            sb.Append("</body></html>");
            Response.Write(sb.ToString());
            Response.End();
        }

    }

}