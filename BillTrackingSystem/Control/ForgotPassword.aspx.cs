using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using Microsoft.Security.Application;
using System.Collections.Generic;
using System.Net.Mail;
using System.Net;

public partial class BillTrackingSystem_Control_ForgotPassword : System.Web.UI.Page
{

    IOnline_BTS_AdminLogin objBTS = new Online_BTS_AdminLogin();
    jobportal objdal = new jobportal();
    SHA512Helper sHA512Helper = new SHA512Helper();//akash
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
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

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string CreateRandomCode(int codeCount)
    {
        string allChar = "0,1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
        string[] allCharArray = allChar.Split(',');
        string randomCode = "";
        int temp = -1;

        Random rand = new Random();
        for (int i = 0; i < codeCount; i++)
        {
            if (temp != -1)
            {
                rand = new Random(i * temp * ((int)DateTime.Now.Ticks));
            }
            int t = rand.Next(36);
            if (temp != -1 && temp == t)
            {
                return CreateRandomCode(codeCount);
            }
            temp = t;
            randomCode += allCharArray[t];
        }
        return randomCode;
    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captcha"].ToString() != txt_code.Text)
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                FillCaptcha();
            }
            else if (Session["captcha"].ToString() == txt_code.Text)
            {
                //DataSet ds = objBTS.Online_BTS_Get_Admin_Login_Info(txt_username.Text.ToString());
                string tpwd = objdal.CreateRandomtext(8);
                string tpwdhashed = sHA512Helper.sha512hash(tpwd); //

                DataSet ds = objBTS.Online_BTS_Get_Admin_Login_Info1(txt_username.Text.ToString(), tpwdhashed);//
                string email = ds.Tables[0].Rows[0]["Email_Id"].ToString();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Session["Pending_Vendor_Id"] = ds.Tables[0].Rows[0]["Vendor_Id"].ToString();
                    Session["Pending_Vendor_Code"] = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();

                    // Generate OTP
                    string otp = new Random().Next(100000, 999999).ToString();
                    Session["LOGIN_OTP"] = otp;
                    Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);


                    SendOtpToVendor(email, otp);

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                }
                else
                {
                    lblmsg.Text = "Username does not exist. Please enter valid username.";
                    FillCaptcha();
                }
                // lblmsg.Text = "Success, SMTP will work on production";
                // txt_username.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        FillCaptcha();
    }
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Bill Tracking System</b>.<br/><br/>";

        strbody += "Please use the OTP below to complete the verification process:<br/><br/>";

        strbody += "<b style='font-size:18px; color:#000;'>" + otp + "</b><br/><br/>";

        strbody += "Please do not share it with anyone.<br/><br/>";

        strbody += "Regards,<br/>";
        strbody += "Mazagon Dock Shipbuilders Limited<br/>";


        strbody += "</div></td></tr></table>";


        try
        {
            MailMessage msg = new MailMessage();

            // FROM
            msg.From = new MailAddress("netbeans927@gmail.com", "MAZAGON DOCK SHIPBUILDERS LIMITED");

            msg.To.Add(new MailAddress(email));



            msg.Subject = subject;
            msg.Body = strbody;
            msg.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;

            smtp.Credentials = new NetworkCredential("netbeans927@gmail.com",
                "rnnlweupujfawbqd");

            smtp.Send(msg);
        }
        catch (Exception ex)
        {
            throw;
        }
    }


    protected void btnVerifyOtp_Click(object sender, EventArgs e)
    {
        string enteredOtp = Request.Form["txtOtp"];
        string sessionOtp = Session["LOGIN_OTP"]?.ToString();
        DateTime expire = Convert.ToDateTime(Session["OTP_Expire"]);

        if (DateTime.Now > expire)
        {
            lblOtpError.Text = "OTP expired. Please login again.";
            lblOtpError.Visible = true;
            return;
        }

        if (enteredOtp == sessionOtp)
        {
            // Move pending session to actual login session
            Session["Vendor_Id"] = Session["Pending_Vendor_Id"];
            Session["Vendor_Code"] = Session["Pending_Vendor_Code"];

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");

            string tpwd = objdal.CreateRandomtext(8);
            string tpwdhashed = sHA512Helper.sha512hash(tpwd); //

            DataSet ds = objBTS.Online_BTS_Get_Admin_Login_Info1(txt_username.Text.ToString(), tpwdhashed);

            generate_mail(ds, tpwd);
            lblmsg.Text = "Success, SMTP will work on production";
            txt_username.Text = "";
            FillCaptcha();
        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }
    private void generate_mail(DataSet ds, string temppwd)
    {
        try
        {
            string strbody = "";
            string cc = "";
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string subject = "Vendor Bill Tracking System: Forgot Password";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["Employee_name"].ToString() + ",<br><br>Your Username and Password are as follows : <br><br>";
            strbody += "Username : " + ds.Tables[0].Rows[0]["Username"].ToString() + "<br><br>";
            strbody += "Password : " + temppwd;
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["VENDOR_BILL_TRACK"].ToString() + "control/login.aspx'> Click here to login</a>";
            strbody += " or click on below link <br><br>" + ConfigurationManager.AppSettings["VENDOR_BILL_TRACK"].ToString() + "control/login.aspx </p>";
            strbody += "<br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>Vendor Bill Tracking System";
            strbody += "</div></td></tr></table>";

            string EmailID = "akashprajapatig220@gmail.com";
            objdal.sendMail_Online(EmailID, from, strbody, subject, cc);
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
        txt_code.Text = "";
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
        Image1.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }
}