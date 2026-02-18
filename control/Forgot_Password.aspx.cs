using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;
//using System.Web.Mail;
using Com.MDL.Services;
using System.Drawing;
using System.Net.Mail;
using System.Net;

public partial class control_Forgot_Password : System.Web.UI.Page
{
    IOnlinePortal_User obj_User = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    ILogin objlogin = new Login();
    SHA512Helper sHA512Helper = new SHA512Helper();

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
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captchahash"].ToString() != HDcaptcha.Value)
            {
                lbl_error.Text = "Entered code does not match.Please Try Again.";

                FillCaptcha();
                txt_login_verify.Text = "";
                txtUserName.Text = "";
            }
            else
            {
                string tpwd = objdal.CreateRandomtext(8);
                string tpwdhashed = sHA512Helper.sha512hash(tpwd);

                int attempts = obj_User.CheckAttempt(txtUserName.Text.ToString(), "Control", "22");

                if (attempts < 50)
                {

                    DataSet ds = objlogin.GetForgotPasswordNew(txtUserName.Text.ToString().Trim(), tpwdhashed);
                    string email = ds.Tables[0].Rows[0]["Login_EmailID"].ToString();
                    if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                            string resp = obj_User.UpdAttempt(txtUserName.Text.ToString(), "Control", "21");
                            //SendMail(ds, tpwd);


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

                            Session["ForgotEmail"] = txtUserName.Text.Trim();
                            Session["TempPwd"] = tpwd;
                            Session["TempPwdHash"] = tpwdhashed;


                            // Send OTP (Email/SMS)
                            SendOtpToVendor(email, otp);

                            // Show OTP modal popup
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                        }
                    else
                    {
                        error.Visible = true;
                        lbl_error.Text = "Please Enter valid Email ID";

                        FillCaptcha();
                    }
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "Please Enter valid Email ID";
                    FillCaptcha();
                }
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                    lbl_error.ForeColor = Color.Red;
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
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Control Portal</b>.<br/><br/>";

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
            //DataSet ds = objlogin.GetForgotPasswordNew(txtUserName.Text.ToString().Trim(), tpwdhashed);

            if (Session["ForgotEmail"] == null)
            {
                lblOtpError.Text = "Session expired. Try again.";
                return;
            }



            string email = Session["ForgotEmail"].ToString();
            string tpwd = Session["TempPwd"].ToString();
            string tpwdhashed = Session["TempPwdHash"].ToString();

            DataSet ds = objlogin.GetForgotPasswordNew(email, tpwdhashed);

            string resp = obj_User.UpdAttempt(txtUserName.Text.ToString(), "Control", "21");
            SendMail(ds, tpwd);
            success.Visible = true;
            lbl_success.Text = "Password send on your register Email ID" + resp;
            lbl_success.ForeColor = Color.Red;
            //lbl_success.Text = "Success. SMTP will work on production server";


            Session.Remove("ForgotEmail");
            Session.Remove("TempPwd");
            Session.Remove("TempPwdHash");
            Session.Remove("Uid");

        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }
    private void SendMail(DataSet ds, string tpwd)
    {
        try
        {
            string strbody = "";
            strbody += "<table width='100%' cellpadding='0' cellspacing='0'>";
            strbody += "<tr><td>Dear " + ds.Tables[0].Rows[0]["Login_Name"] + "</td></tr>";
            strbody += "<tr><td>";
            strbody += "As per your forgot password request, your credentials are as follows:<br/><br/>";
            strbody += "<b>User Name :</b> " + ds.Tables[0].Rows[0]["Login_EmailID"] + "<br/>";
            strbody += "<b>Temporary Password :</b> " + tpwd + "<br/><br/>";
            strbody += "</td></tr>";

            strbody += "<tr><td>";
            strbody += "<a href='http://192.168.2.179/MDL_Tender/control/login.aspx'>";
            strbody += "Click here to login</a>";
            strbody += "</td></tr>";
            strbody += "</table>";

            strbody += "<br/><br/>";
            strbody += "<table style='font-family:Verdana;font-size:10pt;'>";
            strbody += "<tr><td>With Regards,<br/><br/>";
            strbody += "<b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br/></td></tr>";
            strbody += "<tr><td>";
            strbody += "<img src='http://localhost:50000/MDL_Tender/images/logo.jpg' height='39' width='102'/>";
            strbody += "</td></tr>";
            strbody += "</table>";


            string to = Session["ForgotEmail"].ToString();
            // string to = txtUserName.Text.Trim();
            //string from = "ananta.patil@ikf.co.in";
            string from = "netbeans927@gmail.com";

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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //private void SendMail(DataSet ds,string tpwd)
    //{
    //    string strbody = "";
    //    strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
    //    strbody += "<tr><td align='left' valign='top'>Dear " + ds.Tables[0].Rows[0]["Login_Name"].ToString() + "</td></tr>";
    //    strbody += "<tr><td align='left' valign='top'>As per forgot password request your credentials are as follow <br/>User Name :- " + ds.Tables[0].Rows[0]["Login_EmailID"].ToString() + "<br/> Temporary Password :- " + tpwd + "<br/></td></tr>";
    //    strbody += "<br/><tr><td><p><a href='http://192.168.2.179/MDL_Tender/control/login.aspx'>Click here to login..</a></b> </p> </td></tr>";
    //    strbody += "</table>";
    //    strbody += "<br /><br /><table style='font-family: Verdana; font-size: 10pt;'><tbody>";
    //    strbody += "<tr><td>With Regards,<br /> <br /> <b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /></td></tr><tr><td><img height='39'";
    //    strbody += "src='http://localhost:50000/MDL_Tender/images/logo.jpg' v:shapes='_x0000_i1026' width='102' alt='' /></td></tr>";
    //    strbody += "</tbody></table>";

    //    string to = txtUserName.Text.ToString().Trim();
    //    string from = "ananta.patil@ikf.co.in";
    //    string smtpserver = "180.92.170.191";
    //    int smtpserverport = 25;
    //    string sendusername = "smtp@mx.ikf.co.in";
    //    string sendpassword = "smtp*4478";
    //    string CC = "";
    //    string BCC = "";
    //    int Add = 1;
    //    int sendusing = 2;
    //    MailMessage myMail = new MailMessage();
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserver", smtpserver);
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserverport", smtpserverport);
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusing", sendusing);
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", Add);
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusername", sendusername);
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendpassword", sendpassword);
    //    myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpusessl", "false");
    //    myMail.Cc = CC;
    //    myMail.Bcc = BCC;
    //    myMail.To = "" + to.ToString() + "";
    //    myMail.From = from;
    //    myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
    //    myMail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Forgot Password";
    //    myMail.Body = strbody.ToString();
    //    SmtpMail.Send(myMail);
    //}

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txtUserName.Text = "";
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

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }
}