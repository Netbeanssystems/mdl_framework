using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using ServiceProvider;
using System.Data;
using DataProvider;
using System.Text;
using System.Security.Cryptography;
using ClientsideEncryption;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System.Drawing;
using System.Net.Mail;
using System.Net;

public partial class control_Login : System.Web.UI.Page
{
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    ILogin objlogin = new Login();
    ILoginStatus objloginn = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper();
    IInvalidAttemptService objinvalidAttempt = new InvalidAttemptService();


    // new code by rohit 0219
    HttpCookie myCookie;
    int rand;
    // --------------------------------------------
    // Rate limitor for OTP

    private const int OTP_MAX_REQUESTS = 3;
    private const int OTP_WINDOW_MINUTES = 10;
    //  --------------------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            txtUserName.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");

            if (!IsPostBack)
            {
                if (Session["rand"] == null)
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

                // new code by rohit 0219
                //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
            }

            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            //NOTE: Keep this Session and Auth Cookie check
            //condition in your Master Page Page_Load event
            if (Session["Login_id"] != null && Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null)
            {
                if (!Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
                {
                    Response.Write("Sorry..You can not login");
                }
                else
                {
                    //lblMessage.Text = "Congratulations !, you are logged in.";
                }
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
            //if (Session["captcha"].ToString() == txt_login_verify.Text.ToString())
            if (Session["captchahash"].ToString() == HDcaptcha.Value)
            {
                // new code by rohit 0219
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
                Session["portal"] = "SuperAdmin";
                Session["Keys"] = obj.ToString();
                Session["ip"] = userip;
                // new code by rohit 0219

                var username = HDusername.Value;
                var password = txtPassword.Text;

                if (string.IsNullOrEmpty(HDusername.Value))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Username');", true);
                }
                else if (string.IsNullOrEmpty(password))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Password !');", true);
                }
                else
                {
                    DataSet ds = objlogin.GetLoginDetails(username.ToString(), password.ToString());
                    string email = ds.Tables[0].Rows[0]["Login_EmailID"].ToString();

                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["Login_Password"].ToString());
							
                            if (text == password)
                            {
                                int attempts = objonlineportal.CheckAttempt(username.ToString(), "Control", "12");

                                if (attempts < 5)
                                {
                                   // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + ds.Tables[0].Rows[0]["Login_Category"].ToString() + "');", true);

                                    if (ds.Tables[0].Rows[0]["Login_Category"].ToString().Trim() == "ADM")
                                    {
                                        // new code by rohit 0219
                                        UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Login_id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "SuperAdmin");

                                        // new code by rohit 0219
                                        Session["Login_id"] = ds.Tables[0].Rows[0]["Login_id"].ToString();
                                        Session["Login_Name"] = ds.Tables[0].Rows[0]["Login_Name"].ToString();
                                        Session["Login_Category"] = ds.Tables[0].Rows[0]["Login_Category"].ToString();

                                        string guid = Guid.NewGuid().ToString();
                                        Session["AuthToken"] = guid;
                                        // now create a new cookie with this guid value
                                        Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                                        // Store pre-login session Akash
                                        Session["Login_EmailID"] = ds.Tables[0].Rows[0]["Login_id"].ToString();
                                        Session["Pending_Vendor_Code"] = ds.Tables[0].Rows[0]["Login_Name"].ToString();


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
                                        SendOtpToVendor(email, otp);

                                        // Show OTP modal popup
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                                        //if (Request.QueryString["url"] != null)
                                        //{
                                        //    Response.Redirect(Request.QueryString["url"].ToString(), false);
                                        //    return;
                                        //}
                                        //else
                                        //{
                                        //  //  Response.Redirect("Notification.aspx", false);
                                        //    return;
                                        //}
                                    }
									else{
										lbl_attempt.Text = " Test";
                                    txt_login_verify.Text = string.Empty;
                                    lbl_attempt.ForeColor = Color.Red;
                                    error.Visible = true;
									}
                                }
                                else
                                {
                                    lbl_attempt.Text = "Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.";
                                    txt_login_verify.Text = string.Empty;
                                    lbl_attempt.ForeColor = Color.Red;
                                    error.Visible = true;
                                }
                            }
                            else
                            {

                                string resp = objonlineportal.UpdAttempt(username.ToString(), "Control", "11");
                                lbl_attempt.Text = resp;
                                txt_login_verify.Text = string.Empty;
                                lbl_attempt.ForeColor = Color.Red;
                                error.Visible = true;
                            }
                        }
                        else
                        {
                            error.Visible = true;
                            lbl_error.Text = "Please enter valid credentials.";
                        }
                    }
                    else
                    {
                        error.Visible = true;
                        lbl_error.Text = "Please enter valid credentials.";
                    }
                }
            }
            else
            {
                lbl_error.Text = "Please Enter Valid Verification Code.";
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;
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
            // Move pending session to actual login session
            //Session["Login_id"] = Session["Pending_Vendor_Id"];
            //Session["Login_Name"] = Session["Pending_Vendor_Code"];

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            // OTP rate limit
            Session.Remove("OTP_COUNT");
            Session.Remove("OTP_WINDOW_START");
            if (Request.QueryString["url"] != null)
            {
                Response.Redirect(Request.QueryString["url"].ToString(), false);
                return;
            }
            else
            {
                  Response.Redirect("Notification.aspx", false);
                return;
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
    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string keys, string browser, string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objloginn.User_checklogin_JobPortal(loginId, loginstatus, keys, browser, portal);

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    // new code by rohit 0219
    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string getMD5(string text)
    {
        MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
        md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));
        byte[] result = md5.Hash;
        StringBuilder str = new StringBuilder();
        for (int i = 0; i < result.Length; i++)
        {
            str.Append(result[i].ToString("X2"));
        }
        return str.ToString();
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txtPassword.Text = "";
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