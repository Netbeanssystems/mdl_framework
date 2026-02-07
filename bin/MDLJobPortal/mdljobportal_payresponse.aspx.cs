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
using Com.MDL.Services;
using System.Configuration;
using System.Collections.Specialized;

public partial class MDLJobPortal_mdljobportal_payresponse : System.Web.UI.Page
{
    IJob_User obj_JobUser = new Job_User();
    jobportal objdal = new jobportal();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                NameValueCollection nvc = Request.Form;

                if (Request.Params["mmp_txn"] != null)
                {
                    string postingmmp_txn = Request.Params["mmp_txn"].ToString();
                    string postingmer_txn = Request.Params["mer_txn"].ToString();
                    string postinamount = Request.Params["amt"].ToString();
                    string postingprod = Request.Params["prod"].ToString();
                    string postingdate = Request.Params["date"].ToString();
                    string postingbank_txn = Request.Params["bank_txn"].ToString();
                    string postingf_code = Request.Params["f_code"].ToString();
                    string postingbank_name = Request.Params["bank_name"].ToString();
                    string signature = Request.Params["signature"].ToString();
                    string postingdiscriminator = Request.Params["discriminator"].ToString();
                    string AdditionalDetails = Request.Params["udf9"].ToString();
                    string[] addnl_param = AdditionalDetails.Split(',');
                    string order_name = addnl_param[0].ToString().Trim();
                    string Job_reg_No = addnl_param[1].ToString().Trim();
                    string reg_id = addnl_param[2].ToString().Trim();
                    string Job_Id = addnl_param[3].ToString().Trim();

                    string respHashKey = "fdb412b361e33378d0";
                    string ressignature = "";
                    string strsignature = postingmmp_txn + postingmer_txn + postingf_code + postingprod + postingdiscriminator + postinamount + postingbank_txn;
                    byte[] bytes = Encoding.UTF8.GetBytes(respHashKey);
                    byte[] b = new System.Security.Cryptography.HMACSHA512(bytes).ComputeHash(Encoding.UTF8.GetBytes(strsignature));
                    ressignature = byteToHexString(b).ToLower();

                    if (signature == ressignature)
                    {
                        if (postingf_code == "Ok")
                        { 
                            string query = " update [dbo_mdl].[tbl_Job_Applicants] set Payment_sts='S', PaymentRef_number='" + postingmmp_txn + "' , Payment_Date=getdate() where  reg_Id= '" + reg_id + "' and Id='" + Job_Id + "' ";
                            objdal.ExecQuery(query);

                            object[] insertdata = new object[12];

                            insertdata[0] = reg_id;
                            insertdata[1] = Job_Id;
                            insertdata[2] = Job_reg_No;
                            insertdata[3] = postinamount;
                            insertdata[4] = "Online"; //Payment_Mode
                            insertdata[5] = postingmmp_txn; //Referenece
                            insertdata[6] = postingdiscriminator; //Payment Type
                            insertdata[7] = postingmer_txn;//Payment Detail
                            insertdata[8] = postingbank_name; //Card bank Name.
                            insertdata[9] = postingdiscriminator;//Card Type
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

                                //string cc = ConfigurationManager.AppSettings["CC"].ToString();
                                //string from = ConfigurationManager.AppSettings["from"].ToString();

                                string cc = "";
                                string from = "";

                                if (ds.Tables[0].Rows[0]["IsExecutive"].ToString().Trim() == "Y")
                                {
                                    cc = ConfigurationManager.AppSettings["MDLExecutive"].ToString();
                                    from = ConfigurationManager.AppSettings["MDLExecutive"].ToString();
                                }
                                else
                                {
                                    cc = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                                    from = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                                }


                                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Transaction Detail.";
                                StringBuilder strTransaction = new StringBuilder();
                                strTransaction.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>");
                                strTransaction.Append("<b>Dear " + fullName + ",</b><br><br> Your Transaction Completed Successfully for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + ".<br/><br/>Your Transaction Detail is as follows.<br/><br/>");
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
                                strTransaction.Append("</font> </td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>");
                                strTransaction.Append("<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />");
                                strTransaction.Append("<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>");
                                //objdal.sendMail(primary_email, from, strTransaction.ToString(), subject, cc);

                                objdal.sendMail_Online(primary_email, from, strTransaction.ToString(), subject, cc);
                            }
                        }
                        else if (postingf_code == "F")
                        {
                            string queryFail = " update [dbo_mdl].[tbl_Job_Applicants] set Payment_sts='F', PaymentRef_number='" + postingmmp_txn + "', Payment_Date=getdate() where  reg_Id= '" + reg_id + "' and Id='" + Job_Id + "' ";
                            objdal.ExecQuery(queryFail);

                            StringBuilder strobj1 = new StringBuilder();
                            strobj1.Append("");
                            strobj1.Append("<div><h2>Transaction Details</h2></div> <br/><br/>");
                            strobj1.Append("<table class=\"payment\" width=600px style=\"background-color:#ffffff;color:#000000\">");
                            strobj1.Append("<tr><td>Job Registration No</td><td>: " + Job_reg_No.ToString() + "</td></tr>");
                            strobj1.Append("<tr><td>Transaction ID</td><td>: " + postingmmp_txn + "</td></tr>");
                            strobj1.Append("<tr><td>Payment Status</td><td>: Fail</td></tr>");
                            strobj1.Append("</table>");
                            divTransactionDetails.InnerHtml = strobj1.ToString();
                        }
                        else if (postingf_code == "C")
                        {
                            string queryCancelled = " update [dbo_mdl].[tbl_Job_Applicants] set Payment_sts='F', PaymentRef_number='" + postingmmp_txn + "', Payment_Date=getdate() where  reg_Id= '" + reg_id + "' and Id='" + Job_Id + "' ";
                            objdal.ExecQuery(queryCancelled);

                            StringBuilder strobj1 = new StringBuilder();
                            strobj1.Append("");
                            strobj1.Append("<div><h2>Transaction Details</h2></div> <br/><br/>");
                            strobj1.Append("<table class=\"payment\" width=600px style=\"background-color:#ffffff;color:#000000\">");
                            strobj1.Append("<tr><td>Job Registration No</td><td>: " + Job_reg_No.ToString() + "</td></tr>");
                            strobj1.Append("<tr><td>Transaction ID</td><td>: " + postingmmp_txn + "</td></tr>");
                            strobj1.Append("<tr><td>Payment Status</td><td>: Cancelled</td></tr>");
                            strobj1.Append("</table>");
                            divTransactionDetails.InnerHtml = strobj1.ToString();
                        } 
                    }
                    else
                    {
                        string query = " update [dbo_mdl].[tbl_Job_Applicants] set Payment_sts='F', PaymentRef_number='" + postingmmp_txn + "', Payment_Date=getdate() where  reg_Id= '" + reg_id + "' and Id='" + Job_Id + "' ";
                        objdal.ExecQuery(query);

                        StringBuilder strobj1 = new StringBuilder();
                        strobj1.Append("");
                        strobj1.Append("<div><h2>Transaction Details</h2></div> <br/><br/>");
                        strobj1.Append("<table class=\"payment\" width=600px style=\"background-color:#ffffff;color:#000000\">");
                        strobj1.Append("<tr><td>Job Registration No</td><td>: " + Job_reg_No.ToString() + "</td></tr>");
                        strobj1.Append("<tr><td>Transaction ID</td><td>: " + postingmmp_txn + "</td></tr>");
                        strobj1.Append("<tr><td>Payment Status</td><td>: Fail</td></tr>");
                        strobj1.Append("</table>");
                        divTransactionDetails.InnerHtml = strobj1.ToString();
                    }
                }
                else
                {
                    Response.Redirect("Logout.aspx");
                }
            }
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

}