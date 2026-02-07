using System;
using System.Web.UI;
using Com.MDL.Services;
using System.Collections.Generic;
using System.Data;
using ServiceProvider;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public partial class Confirm : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        List<KeyValuePair<string, string>> postparamslist = new List<KeyValuePair<string, string>>();
        for (int i = 0; i < Request.Form.Keys.Count; i++)
        {
            KeyValuePair<string, string> postparam = new KeyValuePair<string, string>(Request.Form.Keys[i], Request.Form[i]);
            postparamslist.Add(postparam);
        }
        string invoice = postparamslist.Single(acc => acc.Key == "invoice").Value;
        string additionalinfo = postparamslist.Single(acc => acc.Key == "addnl_detail").Value;
        var json = additionalinfo;
        var Jsondata = (JObject)JsonConvert.DeserializeObject(json);
        string job_id = Jsondata["job_id"].Value<string>();
        string reg_id = Jsondata["reg_id"].Value<string>();
        string payment_reference = postparamslist.Single(acc => acc.Key == "payment_reference").Value;
        string sign = postparamslist.Single(acc => acc.Key == "sign").Value;
        string hashInput = "#" + invoice + "#" + payment_reference + "#";
        Byte[] data = StringToByteArray(sign);
        string pubstr;
        using (StreamReader sr = File.OpenText(Server.MapPath("~/App_Data/pub.xml")))
        {
            pubstr = sr.ReadToEnd().Trim();
            sr.Close();
        }
        RSACryptoServiceProvider RSAVerifier = new RSACryptoServiceProvider();
        RSAVerifier.FromXmlString(pubstr);
        bool verify = RSAVerifier.VerifyData(Encoding.UTF8.GetBytes(hashInput), CryptoConfig.MapNameToOID("SHA512"), data);
        //Response.Write("<div style='background-color:white; box-shadow:5px 5px 5px 5px'>");
        //Response.Write("<center><div style='background-color:lightblue'><h1> Response Details</h1><br></div><table width=600px>");
        //if (verify)
        //{
        //    foreach (KeyValuePair<string, string> param in postparamslist)
        //    {
        //        Response.Write("<tr><td>" + param.Key + "</td><td>" + param.Value + "</td></tr>");
        //    }
        //}
        //else
        //{
        //    Response.Write("<tr><td>Signature not Verified</td></tr>");
        //}
        //Response.Write("</table></center>");
        string Status = "";
        if (Request.Form["status"].ToString().Trim() == "S")
        {
            Status = "Y";
        }
        else
        {
            Status = "N";
        }

        if (verify)
        {
            object[] Updatedata = new object[5];
            Updatedata[0] = job_id.ToString().Trim();
            Updatedata[1] = reg_id.ToString().Trim();
            Updatedata[2] = Request.Form["amount"].ToString().Trim();
            Updatedata[3] = Request.Form["payment_reference"].ToString().Trim();
            Updatedata[4] = Status;
            string succcess = objApp.App_Update_ShipmentData(Updatedata);
            if (succcess == "1")
            {
                Response.Redirect("Receipt.aspx?job_id=" + objdal.Encode(job_id.ToString()) + "&reg_id=" + objdal.Encode(reg_id.ToString()), false);
            }
        }
    }

    public static byte[] StringToByteArray(String hex)
    {
        int NumberChars = hex.Length;
        byte[] bytes = new byte[NumberChars / 2];
        for (int i = 0; i < NumberChars; i += 2)
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        return bytes;
    }



}