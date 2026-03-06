using ClientsideEncryption;
using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class OnlinePortal_Login : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IOnline_BTS_User objonlineportal = new Online_BTS_User();
    Job_Admin objAdmin = new Job_Admin();
    ILoginStatus objlogin = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper(); //akash
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    int rand; //akash
    string str = "";
    HttpCookie myCookie;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            txtUserName.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
                ClearSession();
                if (Session["rand"] == null) //akash
                {
                    rand = sHA512Helper.RandomNumber(999999999, 3567532);
                    Session["rand"] = rand;
                }
                else
                {
                    rand = sHA512Helper.RandomNumber(999999999, 3567532);
                    Session["rand"] = rand;
                }
                FillCaptcha();
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_id"] != null)
                    {
                        //new code by rohit 0218
                        UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");

                        //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                        //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            #region Security
            //new code by rohit 0218
            HttpBrowserCapabilities objBrwInfo = Request.Browser;
            //cookie
            Guid obj = Guid.NewGuid();
            string userip = Request.UserHostAddress;
            myCookie = new HttpCookie("Tax");
            myCookie.Values["brower"] = lblbrower.Text.ToString();
            myCookie.Values["IP"] = userip;
            myCookie.Values["Keys"] = obj.ToString();


            // 🔐 Force secure settings
            myCookie.HttpOnly = true;
            myCookie.Secure = Request.IsSecureConnection;
            myCookie.SameSite = SameSiteMode.Strict;

            // ✅ THIS IS THE IMPORTANT LINE
            myCookie.Path = "/app";   // <-- force /app here

            // Optional but good
            myCookie.Domain = Request.Url.Host;

            Response.Cookies.Add(myCookie);
            //cookie
            string brower = lblbrower.Text.ToString();
            Session["brower"] = brower;
            Session["portal"] = "Billtracking";
            Session["ip"] = userip;
            //new code by rohit 0218

            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    lbl_attempt.Text = "Invalid Captcha!";
                    lbl_attempt.Visible = true;
                    FillCaptcha();
                    return;
                }
            }
            #endregion

            var username = HDusername.Value;
            var password = HDPassword.Value;

            if (string.IsNullOrEmpty(HDusername.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter P.No.');", true);
            }
            else if (string.IsNullOrEmpty(HDPassword.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Password !');", true);
            }
            else
            {
                if (Session["captcha"].ToString() == txt_login_verify.Text)
                {

                    DataSet ds = objBCS.Online_GetVendorLogin(username.ToString(), password.ToString());
                    string email = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["Vendor_Password"].ToString()); //akash

                        if (text == password) //akash
                        {
                            //new code by rohit 0218
                            UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Vendor_Id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Billtracking");
                            //new code by rohit 0218
                            #region 
                            Session["Vendor_Id"] = ds.Tables[0].Rows[0]["Vendor_Id"].ToString();
                            Session["Vendor_Code"] = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                            Session["Pending_Vendor_Id"] = ds.Tables[0].Rows[0]["Vendor_Id"].ToString();
                            Session["Pending_Vendor_Code"] = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();

                            // Generate OTP
                            string otp = new Random().Next(100000, 999999).ToString();
                            Session["LOGIN_OTP"] = otp;
                            Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                            // Send OTP (Email/SMS)
                            SendOtpToVendor(email, otp);

                            // Show OTP modal popup
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                            //Response.Redirect("Dashboard.aspx", false);
                            #endregion
                        }
                        else
                        {
                            FillCaptcha();
                            lbl_attempt.Text = "Please enter valid credentials.";
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }
                    }
                    else
                    {
                        FillCaptcha();
                        lbl_attempt.Text = "Please enter valid credentials.";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
                    }
                }
                else
                {
                    lbl_attempt.Text = "Invalid Captcha";
                    lbl_attempt.ForeColor = Color.Red;
                    lbl_attempt.Visible = true;
                }
            }
            txtUserName.Text = "";
            txtPassword.Text = "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        FillCaptcha();
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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

            Response.Redirect("Dashboard.aspx", false);
        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }
    //new Code by rohit 0218
    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string keys, string browser, string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, loginstatus, keys, browser, portal);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //new Code by rohit 0218
    private string CheckLoginStatuslogin(string username, string password)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_GetloginStatus_JobPortal(username, password);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return loginStat;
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

    public void FillCaptcha()
    {
        txtPassword.Text = "";
        txtUserName.Text = "";
        txt_login_verify.Text = "";
        Random res = new Random();
        String ran = "";
        string str = "ABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
		  string captcha = Session["captcha"].ToString();
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
		
		litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    private void ClearSession()
    {
        Session.Remove("Vendor_Id");
        Session.Remove("Vendor_Code");
    }
}