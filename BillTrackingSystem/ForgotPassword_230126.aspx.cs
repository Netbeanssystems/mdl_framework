using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using Microsoft.Security.Application;

public partial class MDLJobPortal2016_ForgotPassword : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    SHA512Helper sHA512Helper = new SHA512Helper();//akash
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    lblmsg.Text = "Entered code does not match.Please Try Again.";
                    FillCaptcha();
                }
                else if (Session["captcha"].ToString() == txt_login_verify.Text)
                {

                    string tpwd = objdal.CreateRandomtext(8);//
                    string tpwdhashed = sHA512Helper.sha512hash(tpwd); //
                    string where = " Where Vendor_Code='" + txt_username.Text.ToString() + "' and Status='APP' AND Del_Sts='N'";
                    DataSet ds = objBCS.Online_BCS_Get_VendorDetail1(where, tpwdhashed);    

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        generate_mail(ds, tpwd);
                        lblmsg.Text = "Password has been sent to your registered email id " ;
                        txt_username.Text = "";
                        FillCaptcha();
                    }
                    else
                    {
                        lblmsg.Text = "Vendor Code does not exist. Please enter valid Vendor Code.";
                        FillCaptcha();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        FillCaptcha();
    }

    private void generate_mail(DataSet ds, string temppwd)
    {
        try
        {
            string strbody = "";
            string cc = "";
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string subject = "Vendor Bill Tracking System : Forgot Password";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["Vendor_Name"].ToString() + ",<br><br>Your Vendor Id and Password are as follows : <br><br>";
            strbody += "Vendor Id : " + ds.Tables[0].Rows[0]["Vendor_Code"].ToString() + "<br><br>";
            strbody += "Password : " + temppwd;
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["VENDOR_BILL_TRACK"].ToString() + "login.aspx'> Click here to login</a>";
            strbody += " or click on below link <br><br>" + ConfigurationManager.AppSettings["VENDOR_BILL_TRACK"].ToString() + "login.aspx </p>";
            strbody += "<br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>Vendor Bill Tracking System";
            strbody += "</div></td></tr></table>";

            string VendorEmailID = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
            objdal.sendMail_Online(VendorEmailID, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }

    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txt_username.Text = "";
        txt_login_verify.Text = "";
        Random res = new Random();
        String ran = "";
        string str = "abcdefghpqrstuvwxyzABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }
}