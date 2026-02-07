using System;
using System.Collections.Generic;
using System.Web.UI;
using Com.MDL.Services;
using System.Configuration;
using System.Text;
using ServiceProvider;
using System.Net.Mail;
using System.Net;

public partial class control_forgot_password : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    SHA512Helper sHA512Helper = new SHA512Helper();
    IOnlinePortal_User obj_User = new OnlinePortal_User();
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (HDcaptcha.Value.ToString().Equals(Session["captchahash"].ToString()))
            {
                biztbl_login obj_login = new biztbl_login();
                obj_login.Email = txt_username.Text;

                obj_login.Searchtbl_loginEmailId();
                int attempts = obj_User.CheckAttempt(txt_username.Text.ToString(), "MdlJobportal-Admin", "22");

                if (attempts < 5)
                {
                    if (obj_login.Dstbl_login.Tables[0].Rows.Count > 0)
                    {
                        string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "MdlJobportal-Admin", "21");
                        string password = obj_login.Dstbl_login.Tables[0].Rows[0]["Password_login"].ToString();
                        string Employee_name = obj_login.Dstbl_login.Tables[0].Rows[0]["Employee_name"].ToString();
                        string Username = obj_login.Dstbl_login.Tables[0].Rows[0]["Username"].ToString();

                        // Generate OTP
                        string otp = new Random().Next(100000, 999999).ToString();
                        Session["LOGIN_OTP"] = otp;
                        Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                        // Send OTP (Email/SMS)
                        SendOtpToVendor(txt_username.Text, otp);

                        // Show OTP modal popup
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                    }
                    else
                    {
                        lblmsg.Text = "Email address does not exist. Please enter valid email address.";
                        FillCaptcha();
                        txt_code.Text = "";
                    }

                }
                else
                {
                    lblmsg.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                    FillCaptcha();
                }
               
            }
            else
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                FillCaptcha();
                txt_code.Text = "";
            }
            }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Mdl Job Portal</b>.<br/><br/>";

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

            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            biztbl_login obj_login = new biztbl_login();
            string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "MdlJobportal-Admin", "21");
            string password = obj_login.Dstbl_login.Tables[0].Rows[0]["Password_login"].ToString();
            string Employee_name = obj_login.Dstbl_login.Tables[0].Rows[0]["Employee_name"].ToString();
            string Username = obj_login.Dstbl_login.Tables[0].Rows[0]["Username"].ToString();

            generate_mail(password, Employee_name, Username);
            lblmsg.Text = "Password has been sent to your personal email address.";
            txt_username.Text = "";
            txt_code.Text = "";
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
    private void generate_mail(string password, string Employee_name, string Username)
    {
        try
        {
            string strbody = "";
            string cc = ConfigurationManager.AppSettings["CC"].ToString();
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string subject = "MAZAGON DOCK LIMITED PASSWORD RECOVERY";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + Employee_name + ",<br><br>Password you had requested for Username :" + Username + ", is : " + password;
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "control/login.aspx'> Click here to login</a></p>";
            strbody += "<br><br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>MAZAGON DOCK LIMITED<br>";
            strbody += "</div></td></tr></table>";
            objdal.sendMail(txt_username.Text, from, strbody, subject, cc);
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

        //new change 
        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }
}