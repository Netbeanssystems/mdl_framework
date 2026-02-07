using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class MDLJobPortal2016_ForgotPassword : System.Web.UI.Page
{
    IOnlinePortal_User obj_User = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    SHA512Helper sHA512Helper = new SHA512Helper();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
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

        //new change 
        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captchahash"].ToString() != HDcaptcha.Value)
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                FillCaptcha();
                txt_login_verify.Text = "";
            }
            else
            {
                string tpwd = objdal.CreateRandomtext(8);
                string tpwdhashed = sHA512Helper.sha512hash(tpwd);
                int attempts = obj_User.CheckAttempt(txt_username.Text.ToString(), "MdlJobportal-User", "22");

                if (attempts < 5)
                {
                    DataSet ds = obj_JobUser.GetpasswordDetailsNew(txt_username.Text.ToString(), tpwdhashed);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "MdlJobportal-User", "21");
                        generate_mail(ds, tpwd);
                        lblmsg.Text = "Password has been sent to your personal email address." + resp;
                        txt_username.Text = "";
                        txt_login_verify.Text = "";
                        FillCaptcha();
                    }
                    else
                    {
                        lblmsg.Text = "Email address does not exist. Please enter valid email address.";
                        FillCaptcha();
                        txt_login_verify.Text = "";
                    }
                }
                else
                {
                    lblmsg.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                    FillCaptcha();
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

            string from = ConfigurationManager.AppSettings["noreply"].ToString();
            string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED PASSWORD RECOVERY";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + FullName + ",<br><br>Your User Id and Password are as follows : <br><br>";
            strbody += "LoginID : " + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString() + "<br><br>";
            strbody += "Temporary Password : " + temppwd;
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "login.aspx'> Click here to login</a></p>";
            strbody += "<br><br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>MAZAGON DOCK SHIPBUILDERS LIMITED<br>";
            strbody += "</div></td></tr></table>";

            objdal.sendMail_Online(txt_username.Text.Trim(), from, strbody, subject, "");
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}