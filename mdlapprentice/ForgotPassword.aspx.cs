using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web;
using System.Net.Mail;
using System.Net;

public partial class MDLJobPortal2016_ForgotPassword : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objapp = new App_User();
    SHA512Helper sHA512Helper = new SHA512Helper();
    IOnlinePortal_User obj_User = new OnlinePortal_User();


    // --------------------------------------------
    // Rate limitor for OTP

    private const int OTP_MAX_REQUESTS = 3;
    private const int OTP_WINDOW_MINUTES = 10;
    //  --------------------------------------------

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
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        //new change 
        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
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
            if (Session["captchahash"] != null)
            {
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
                {
                    lblmsg.Text = "Entered code does not match.Please Try Again.";
                    FillCaptcha();
                }
                else
                {
                    string tpwd = objdal.CreateRandomtext(8);

                    string tpwdhashed = sHA512Helper.sha512hash(tpwd);

                    int attempts = obj_User.CheckAttempt(txt_username.Text.ToString(), "App-User", "22");

                    if (attempts < 5)
                    {

                        DataSet ds = objapp.App_GetpasswordDetailsnew(txt_username.Text.ToString(), tpwdhashed);
                        string email = ds.Tables[0].Rows[0]["primary_email"].ToString();
                        //   DataSet ds = objapp.App_GetpasswordDetails(txt_username.Text.ToString());
                        //   DataSet ds1 = objapp.App_GetpasswordDetails(txt_username.Text.ToString());
                        if (ds.Tables[0].Rows.Count > 0)
                    {
                            string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "App-User", "21");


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

                            // email after forgot password request
                            Session["ForgotEmail"] = email;
                            Session["TempPwd"] = tpwd;
                            Session["TempPwdHash"] = tpwdhashed;
                            Session["Uid"] = txt_username.Text.Trim();


                            // Send OTP (Email/SMS)
                            SendOtpToVendor(email, otp);

                            // Show OTP modal popup
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);

                        }
                        else
                    {
                        lblmsg.Text = "Email address does not exist. Please enter valid email address.";
                        FillCaptcha();
                    }
                        //lblmsg.Text = "Success, SMTP will work on production";

                    }
                    else
                    {
                        lblmsg.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                        FillCaptcha();
                    }
                }
            }
            else
            {
                lblmsg.Text = "Incoorect Captcha.";
                FillCaptcha();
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

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Apprentice Portal</b>.<br/><br/>";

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

            //string tpwd = objdal.CreateRandomtext(8);

            //string tpwdhashed = sHA512Helper.sha512hash(tpwd);

            //DataSet ds = objapp.App_GetpasswordDetailsnew(txt_username.Text.ToString(), tpwdhashed);

            if (Session["ForgotEmail"] == null)
            {
                lblOtpError.Text = "Session expired. Try again.";
                return;
            }
            string email = Session["ForgotEmail"].ToString();
            string tpwd = Session["TempPwd"].ToString();
            string tpwdhashed = Session["TempPwdHash"].ToString();

            DataSet ds = objapp.App_GetpasswordDetailsnew(txt_username.Text.ToString(), tpwdhashed);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "App-User", "21");

                generate_mail(ds, tpwd);
                lblmsg.Text = "Password has been sent to your personal email address." + resp;
                txt_username.Text = "";
                // Response.Redirect("login.aspx");
                FillCaptcha();
            }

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
            string strbody = "";
            string cc = "";
            string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED PASSWORD RECOVERY";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + ",<br><br>Your User Id and Password are as follows : <br><br>";
            strbody += "LoginID : " + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString() + "<br><br>";
            strbody += "Password : " + tpwd;
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["MDLAPPRENTICE"].ToString() + "login.aspx'> Click here to login</a></p>";
            strbody += "<br><br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>MAZAGON DOCK SHIPBUILDERS LIMITED<br>";
            strbody += "</div></td></tr></table>";
            //objdal.MailSend(txt_username.Text, from, strbody, subject, cc);


            // testing Cira Audit

            string to = Session["ForgotEmail"].ToString();
            // string to = txtUserName.Text.Trim();
            //string from = "ananta.patil@ikf.co.in";
            from = "netbeans927@gmail.com";

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(from, "MAZAGON DOCK SHIPBUILDERS LIMITED");
                mail.To.Add(to);
                mail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Forgot Password";
                mail.Body = strbody;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient())
                {
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.EnableSsl = true;
                    //smtp.Credentials = new NetworkCredential(
                    //    "smtp@mx.ikf.co.in",
                    //    "smtp*4478"
                    //);
                    smtp.Credentials = new NetworkCredential("netbeans927@gmail.com",
                "rnnlweupujfawbqd");

                    //   smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                    smtp.Send(mail);
                }
            }


         //   objdal.sendMail_Apprentice(txt_username.Text, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}