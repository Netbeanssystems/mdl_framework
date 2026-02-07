using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using DataProvider;
using MdlVendor;
using System.Net.Mail;
using System.Net;

public partial class Publish_MDL_E_Vendor_ForgotPassword : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    IOnlinePortal_User obj_User = new OnlinePortal_User();
    DataSet ds = new DataSet();
    DAL objdal = new DAL();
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        //txtPassword.Text = "";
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
            if (Session["captcha"].ToString() != txt_login_verify.Text)
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                FillCaptcha();
                txt_login_verify.Text = "";
                Response.Redirect("ForgotPassword.aspx");
            }
            else
            {
                string tpwd = CreateRandomCode(8);
                string tpwdhashed = sHA512Helper.sha512hash(tpwd);

                int attempts = obj_User.CheckAttempt(txt_username.Text.ToString(), "Publish-User", "22");

                if (attempts < 5)
                {
                    string email_id = Server.HtmlEncode(txt_username.Text.ToString()).Replace("'", "''");
                    ds = objmethod.Forgot_Password(email_id, tpwdhashed);
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        string otp = new Random().Next(100000, 999999).ToString();
                        Session["LOGIN_OTP"] = otp;
                        Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                        // Send OTP (Email/SMS)
                        SendOtpToVendor(email_id, otp);

                        // Show OTP modal popup
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);



                        
                    }
                    else
                    {
                        lblmsg.Text = MessageModel.Error_msg;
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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Publish e-vendor Portal</b>.<br/><br/>";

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
         

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            string tpwd = CreateRandomCode(8);
            string tpwdhashed = sHA512Helper.sha512hash(tpwd);
            string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "PublishE-User", "21");
            generate_mail(ds, tpwd);
            lblmsg.Text = "Password has been sent to your registered email address." + resp;
            //lblmsg.Text = MessageModel.Success_msg;
            //lblmsg.Text = "Mail Sent. SMTP service is down now";
            txt_username.Text = "";
            txt_login_verify.Text = "";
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
    private void generate_mail(DataSet ds, string tpwd)
    {
        try
        {
            string company_name = string.Empty;
            string user_name = string.Empty;
            string Password = string.Empty;
            string comp_name = string.Empty;
            user_name = ds.Tables[0].Rows[0]["login_user_name"].ToString();
            //  Password = ds.Tables[0].Rows[0]["login_password"].ToString();
            Password = tpwd;
            comp_name = ds.Tables[0].Rows[0]["company_name"].ToString();
            string body = EmailFormat.ForgotPassword();
            body = body.Replace("@comp_name@", comp_name);
            body = body.Replace("@user_name@", user_name);
            body = body.Replace("@Password@", Password);
            objdal.sendMail(user_name, "srr@mazdock.com", body, "Forgot Password", "");
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}