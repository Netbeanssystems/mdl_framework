using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography.X509Certificates;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceProvider;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using Com.MDL.Services;
using System.Configuration;


public partial class Confirm : System.Web.UI.Page
{
    IJob_User obj_JobUser = new Job_User();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                List<KeyValuePair<string, string>> postparamslist = new List<KeyValuePair<string, string>>();

                if (Request.Form.Keys.Count > 0)
                {
                    for (int i = 0; i < Request.Form.Keys.Count; i++)
                    {
                        KeyValuePair<string, string> postparam = new KeyValuePair<string, string>(Request.Form.Keys[i], Request.Form[i]);
                        postparamslist.Add(postparam);
                    }
                    string invoice = postparamslist.Single(acc => acc.Key == "invoice").Value;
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
                    //
                    //Response.Write("");
                    //Response.Write("<table width=600px style=\"background-color:#ffffff;color:#000000\">");
                    //foreach (KeyValuePair<string, string> param in postparamslist)
                    //{
                    //    Response.Write("<tr><td>" + param.Key + "</td><td>" + param.Value + "</td></tr>");
                    //}
                    //Response.Write("</table>");
                    //
                    if (Request.Form["status"].ToString() == "S")
                    {
                        var Add_details = JObject.Parse(Request.Form["addnl_detail"].ToString());
                        string query = " update [dbo_mdl].[tbl_Job_Applicants] set Payment_sts='" + Request.Form["status"].ToString() + "', PaymentRef_number='" + Request.Form["payment_reference"].ToString() + "' , Payment_Date=getdate() where  reg_Id= '" + Add_details["reg_id"].ToString() + "' and Id='" + Add_details["Job_Id"].ToString() + "' ";
                        objdal.ExecQuery(query);

                        object[] insertdata = new object[12];
                        
                        insertdata[0] = Add_details["reg_id"].ToString();
                        insertdata[1] = Add_details["Job_Id"].ToString();
                        insertdata[2] = Add_details["Job_reg_No"].ToString();
                      //  double FeesAmount = Convert.ToDouble(Request.Form["amount"].ToString());//  postparamslist[2].Value.ToString(); //Amount
                        insertdata[3] = Request.Form["amount"].ToString();
                        insertdata[4] = "Online"; //Payment_Mode
                        insertdata[5] = Request.Form["payment_reference"].ToString(); //Referenece
                        insertdata[6] = Request.Form["payment_type"].ToString(); //Payment Type
                        insertdata[7] = Request.Form["payment_detail"].ToString();//Payment Detail
                        insertdata[8] = Request.Form["card_bank_name"].ToString(); //Card bank Name.
                        insertdata[9] = Request.Form["card_type"].ToString();//Card Type
                        insertdata[10] = IpAddress();//IP Address
                        string succcess = obj_JobUser.Insert_ProcessingFees_Online(insertdata);

                        string where = " Where tbl_User_Processing_Fees.reg_id='" + insertdata[0].ToString() + "' and  tbl_User_Processing_Fees.Id='" + insertdata[1].ToString() + "' ";
                        DataSet ds = obj_JobUser.GetPaymentDetails(where);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            string fullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                            StringBuilder strobj = new StringBuilder();
                            strobj.Append("");
                            strobj.Append("<table width=600px style=\"background-color:#ffffff;color:#000000\">");
                            strobj.Append("<tr><td>Candidate Name </td><td>: " + fullName + "</td></tr>");
                            strobj.Append("<tr><td>Job Name </td><td>: " + ds.Tables[0].Rows[0]["Job_title"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Advertisement No </td><td>: " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Amount Paid </td><td>: " + ds.Tables[0].Rows[0]["Transaction_Amount"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Transaction ID</td><td>: " + ds.Tables[0].Rows[0]["payment_reference"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Payment Type </td><td>: " + ds.Tables[0].Rows[0]["payment_type"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Payment Detail</td><td>: " + ds.Tables[0].Rows[0]["payment_detail"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Payment Date </td><td>: " + ds.Tables[0].Rows[0]["payment_date"].ToString() + "</td></tr>");
                            strobj.Append("<tr><td>Payment Status </td><td>: Success</td></tr>");
                            strobj.Append("</table>");

                            divTransactionDetails.InnerHtml = strobj.ToString();

                            //Transaction detail Send Mail
                            string primary_email = ds.Tables[0].Rows[0]["primary_email"].ToString();
                            string cc = ConfigurationManager.AppSettings["CC"].ToString();
                            string from = ConfigurationManager.AppSettings["from"].ToString();
                            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Transaction Detail.";
                            StringBuilder strTransaction = new StringBuilder();
                            strTransaction.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>");
                            strTransaction.Append("<b>Dear " + fullName + ",</b><br><br> Your Transaction Completed Successfully for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + ".<br/><br/>Your Transaction Detail is as follows.<br/><br/>");
                            //
                            strTransaction.Append("<table border='0' style=\"font-size:13px; face:Verdana Arial Helvetica sans-serif; color:#00008A\">");
                            strTransaction.Append("<tr><td>Candidate Name </td><td>: " + fullName + "</td></tr>");
                            strTransaction.Append("<tr><td>Job Name </td><td>: " + ds.Tables[0].Rows[0]["Job_title"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Advertisement No </td><td>: " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Amount Paid </td><td>: " + ds.Tables[0].Rows[0]["Transaction_Amount"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Transaction ID</td><td>: " + ds.Tables[0].Rows[0]["payment_reference"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Payment Type </td><td>: " + ds.Tables[0].Rows[0]["payment_type"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Payment Detail</td><td>: " + ds.Tables[0].Rows[0]["payment_detail"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Payment Date </td><td>: " + ds.Tables[0].Rows[0]["payment_date"].ToString() + "</td></tr>");
                            strTransaction.Append("<tr><td>Payment Status </td><td>: Success</td></tr>");
                            strTransaction.Append("</table>");
                            //
                            strTransaction.Append("</font> </td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>");
                            strTransaction.Append("<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />");
                            strTransaction.Append("<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>");
                            objdal.sendMail(primary_email, from, strTransaction.ToString(), subject, cc);

                            //

                        }
                    }
                    else
                    {

                        var Add_details = JObject.Parse(Request.Form["addnl_detail"].ToString());
                        string query = " update [dbo_mdl].[tbl_Job_Applicants] set Payment_sts='" + Request.Form["status"].ToString() + "', PaymentRef_number='" + Request.Form["payment_reference"].ToString() + "' , Payment_Date=getdate() where  reg_Id= '" + Add_details["reg_id"].ToString() + "' and Id='" + Add_details["Job_Id"].ToString() + "' ";
                        objdal.ExecQuery(query);

                        StringBuilder strobj1 = new StringBuilder();
                        strobj1.Append("");
                        strobj1.Append("<div><h2>Transaction Details</h2></div> <br/><br/>");
                        strobj1.Append("<table class=\"payment\" width=600px style=\"background-color:#ffffff;color:#000000\">");
                        strobj1.Append("<tr><td>Job Registration No</td><td>: " + Add_details["Job_reg_No"].ToString() + "</td></tr>");
                        strobj1.Append("<tr><td>Transaction ID</td><td>: " + Request.Form["payment_reference"].ToString() + "</td></tr>");
                        //strobj1.Append("<tr><td>Payment Type</td><td>" + Request.Form["paymentTypes"].ToString() + "</td></tr>");
                        if (Request.Form["status"].ToString() == "F")
                        {
                            strobj1.Append("<tr><td>Payment Status</td><td>: Fail</td></tr>");
                        }
                        else
                        {
                            strobj1.Append("<tr><td>Payment Status</td><td>: Cancel</td></tr>");
                        }
                        strobj1.Append("</table>");
                        divTransactionDetails.InnerHtml = strobj1.ToString();

                    }
                }
                else
                {
                    Response.Redirect("Logout.aspx");
                }
            }
            else
            {
                //Response.Redirect("Logout.aspx");
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

        //
    }
    public static byte[] StringToByteArray(String hex)
    {
        int NumberChars = hex.Length;
        byte[] bytes = new byte[NumberChars / 2];
        for (int i = 0; i < NumberChars; i += 2)
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        return bytes;
    }

    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];
        }
        return strIpAddress;
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}