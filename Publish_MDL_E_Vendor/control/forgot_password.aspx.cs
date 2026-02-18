using System;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.UI;
using Com.MDL.Services;
using System.Net.Mail;
using System.Net;

public partial class forgot_password : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();

    jobportal objdal = new jobportal();
    SHA512Helper sHA512Helper = new SHA512Helper();

    DataSet ds = new DataSet();
    // --------------------------------------------
    // Rate limitor for OTP

    private const int OTP_MAX_REQUESTS = 3;
    private const int OTP_WINDOW_MINUTES = 10;
    //  --------------------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("../Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captcha"].ToString() != txt_login_verify.Text)
            {
                txt_email.Text = "";
                error.Visible = true;
                lbl_error.Text = "Invalid Captcha!";
                FillCaptcha();
                Response.Redirect("Forgot_Password.aspx");
            }

            string tpwd = objdal.CreateRandomtext(8);
            string tpwdhashed = sHA512Helper.sha512hash(tpwd);

            string email_id = Server.HtmlEncode(txt_email.Text.ToString()).Replace("'", "''");
            ds = objmethod.Forgot_Password(email_id, tpwdhashed);

            int attempts = objonlineportal.CheckAttempt(txt_email.Text.ToString(), "Publish-Admin", "22");

            if (attempts < 5)
            {

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //btn_submit.Enabled = false;
                    //msg.Visible = false;
                    //btn.Visible = false;
                    //Email.Visible = false;
                    //success.Visible = true;
                    //lbl_success.Text = MessageModel.Success_msg;

                    // ----------------------------------------------------------------------------
                    // OTP rate limit
                    int otpCount = Session["OTP_COUNT"] == null ? 0 : (int)Session["OTP_COUNT"];
                    DateTime otpWindowStart = Session["OTP_WINDOW_START"] == null
                        ? DateTime.Now
                        : (DateTime)Session["OTP_WINDOW_START"];

                    if ((DateTime.Now - otpWindowStart).TotalMinutes > OTP_WINDOW_MINUTES)
                    {
                        otpCount = 0;
                        otpWindowStart = DateTime.Now;
                    }

                    if (otpCount >= OTP_MAX_REQUESTS)
                    {
                        lbl_attempt.Text = "OTP request limit exceeded. Please try again later.";
                        lbl_attempt.Visible = true;
                        return;
                    }

                    Session["OTP_COUNT"] = otpCount + 1;
                    Session["OTP_WINDOW_START"] = otpWindowStart;


                    // ----------------------------------------------------------------------------

                    // Generate OTP
                    string otp = new Random().Next(100000, 999999).ToString();
                    Session["LOGIN_OTP"] = otp;
                    Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                    // Send OTP (Email/SMS)
                    SendOtpToVendor(email_id, otp);

                    // Show OTP modal popup
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);


                    //string company_name = string.Empty;
                    //string user_name = string.Empty;
                    //string Password = string.Empty;
                    //string comp_name = string.Empty;
                    //user_name = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                    //Password = ds.Tables[0].Rows[0]["login_password"].ToString();
                    //comp_name = ds.Tables[0].Rows[0]["company_name"].ToString();
                    //string body = EmailFormat.ForgotPassword();
                    //body = body.Replace("@comp_name@", comp_name);
                    //body = body.Replace("@user_name@", user_name);
                    //body = body.Replace("@Password@", Password);
                    //string resp = objonlineportal.UpdAttempt(txt_email.Text.ToString(), "Publish-Admin", "21");
                    //objEmail.SendActivationMailWithAttachment(user_name, "Mazagon Dock Limited", body, "Forgot Password", "", "");
                    //lbl_success.Text = "Password has been sent to your registered email address." + resp;
                    //txt_email.Text = "";
                    //txt_login_verify.Text = "";
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Error_msg;
                    FillCaptcha();
                }
            }
            else
            {
                lbl_error.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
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
            // OTP rate limit
            Session.Remove("OTP_COUNT");
            Session.Remove("OTP_WINDOW_START");

            string tpwd = objdal.CreateRandomtext(8);
            string tpwdhashed = sHA512Helper.sha512hash(tpwd);

            string email_id = Server.HtmlEncode(txt_email.Text.ToString()).Replace("'", "''");
            ds = objmethod.Forgot_Password(email_id, tpwdhashed);
            string company_name = string.Empty;
            string user_name = string.Empty;
            string Password = string.Empty;
            string comp_name = string.Empty;
            user_name = ds.Tables[0].Rows[0]["login_user_name"].ToString();
            Password = ds.Tables[0].Rows[0]["login_password"].ToString();
            comp_name = ds.Tables[0].Rows[0]["company_name"].ToString();
            string body = EmailFormat.ForgotPassword();
            body = body.Replace("@comp_name@", comp_name);
            body = body.Replace("@user_name@", user_name);
            body = body.Replace("@Password@", Password);
            string resp = objonlineportal.UpdAttempt(txt_email.Text.ToString(), "Publish-Admin", "21");
            objEmail.SendActivationMailWithAttachment(user_name, "Mazagon Dock Limited", body, "Forgot Password", "", "");
            lbl_success.Text = "Password has been sent to your registered email address." + resp;
            txt_email.Text = "";
            txt_login_verify.Text = "";
        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }
    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txt_email.Text = "";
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
        Image1.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }
}
