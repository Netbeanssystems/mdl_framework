using System;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using ClientsideEncryption;
using System.Data;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Mail;
using System.Net;

public partial class OnlinePortal_Login : System.Web.UI.Page
{
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    string str = "";
    int attempts;
    ILoginStatus objlogin = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper();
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
                ClearSession();
                BindData();
                FillCaptcha();

                if (Request.QueryString["s"] != null)
                {
                    if (Session["Employee_Id"] != null)
                    {
                        //new code by rohit 0218
                        UpdateLoginStatuslogin(Session["Employee_Id"].ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void BindData()
    {
        try
        {
            string Where = " where Status='APP' AND Del_sts='N' and NoticeFor='1' and  ToDate >=GETDATE() ";
            DataSet ds = objJob.GetUploadNoticeDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                dlNewsAdmin.DataSource = ds;
                dlNewsAdmin.DataBind();
            }
            else
            {
                div_nonews.Visible = true;
                hrefViewAllNews.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void dlNewsAdmin_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {
            Label lbl_Notice_Id = (Label)e.Item.FindControl("lbl_Notice_Id");
            Label lbl_NoticeFileName = (Label)e.Item.FindControl("lbl_NoticeFileName");
            HiddenField hfNewimg = (HiddenField)e.Item.FindControl("hfNewimg");
            ImageButton imgbtnNew = (ImageButton)e.Item.FindControl("imgbtnNew");
            if (hfNewimg.Value.Trim() == "1")
            {
                imgbtnNew.Visible = true;
            }
            else
            {
                imgbtnNew.Visible = false;
            }
            if (!string.IsNullOrEmpty(lbl_NoticeFileName.Text.ToString()))
            {
                HtmlAnchor hrefNoticeFile = (HtmlAnchor)e.Item.FindControl("hrefNoticeFile");
                hrefNoticeFile.HRef = ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"] + lbl_NoticeFileName.Text.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string CreateRandomtext(int passwordLength)
    {
        string allowedChars = "0123456789ABCDEFGHJKLMNOPQRSTUVWXYZ";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }
        return new string(chars);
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
            myCookie.Values["brower"] = objBrwInfo.Browser;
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
            Session["brower"] = objBrwInfo.Browser;
            Session["portal"] = "Online";
            Session["Keys"] = obj.ToString();
            Session["ip"] = userip;
            //new code by rohit 0218
            if (Session["captchahash"] != null)
            {
                //if (Session["captcha"].ToString().Trim() != txt_login_verify.Text.ToString().Trim())
                if (Session["captchahash"].ToString() != HiddenField1.Value)
                {
                    lbl_attempt.Text = "Invalid Captcha!";
                    lbl_attempt.Visible = true;
                    txt_login_verify.Text = string.Empty;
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
                DataSet dsuser = objonlineportal.GetLogin_Info(username.ToString(), password.ToString());
                string email = dsuser.Tables[0].Rows[0]["primary_email"].ToString();
                if (dsuser.Tables[0].Rows.Count > 0)
                {

                    string text = sHA512Helper.sha512hash(Session["rand"].ToString() + dsuser.Tables[0].Rows[0]["pwd"].ToString());
                    if (text == password)
                    {
                        int attempts = objonlineportal.CheckAttempt(username.ToString(), "OnlinePortal-User", "12");

                        if (attempts < 50)
                        {
                            //new code by rohit 0218
                            UpdateLoginStatuslogin(dsuser.Tables[0].Rows[0]["login_id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Online");
                            //new code by rohit 0218    

                            Session["Is_password_change_sts"] = dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString();
                            Session["reg_id"] = dsuser.Tables[0].Rows[0]["reg_id"].ToString();
                            Session["Employee_Id"] = dsuser.Tables[0].Rows[0]["Employee_Id"].ToString();
                            string guid = Guid.NewGuid().ToString();

                            jobportal objDal = new jobportal();
                            string str = "  UPDATE [dbo_mdl].[tbl_Online_login_user] SET flag='1' WHERE reg_id='" + dsuser.Tables[0].Rows[0]["reg_id"].ToString() + "' ";
                            objDal.ExecQuery(str);
                            Session["Pending_Vendor_Id"] = dsuser.Tables[0].Rows[0]["reg_id"].ToString();
                            Session["Pending_Vendor_Code"] = dsuser.Tables[0].Rows[0]["Employee_Id"].ToString();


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
                            if (dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString() == "Y")
                            {
                             //   Response.Redirect("Dashboard.aspx", false);
                            }
                            else
                            {
                               // Response.Redirect("ChangePassword.aspx", false);
                            }
                            return;
                        }
                        else {
                            lbl_attempt.Text = "Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.";
                            txt_login_verify.Text = string.Empty;
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }
                    }
                    else
                    {
                        string resp = objonlineportal.UpdAttempt(username.ToString(), "OnlinePortal-User","11");
                        lbl_attempt.Text = resp;
                        txt_login_verify.Text = string.Empty;
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;           
                    }
                }
                else
                {
                    FillCaptcha();
                    //lbl_attempt.Text = "Please enter a valid credentials";
                    txt_login_verify.Text = string.Empty;
                    //lbl_attempt.ForeColor = Color.Red;
                    //lbl_attempt.Visible = true;
                }
            }

            txtUserName.Text = "";
            txtPassword.Text = string.Empty;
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

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Online Portal</b>.<br/><br/>";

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
            lblOtpError.Visible = false;
            // Move pending session to actual login session
            Session["reg_id"] = Session["Pending_Vendor_Id"];
            Session["Employee_Id"] = Session["Pending_Vendor_Code"];

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            // OTP rate limit
            Session.Remove("OTP_COUNT");
            Session.Remove("OTP_WINDOW_START");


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
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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

    #region Get Key
    [System.Web.Services.WebMethod]
    public static string GetKey_data()
    {
        //string returnValue = "8080808080808080";
        string returnValue = ConfigurationManager.AppSettings["AES_Key"].ToString();
        return returnValue;
    }
    #endregion

    private void ClearSession()
    {
        Session.Remove("reg_id");
        Session.Remove("Employee_Id");
        Session.Remove("AuthToken");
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
        string str = "ABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
         Image1.ImageUrl = "/app/control/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        //     Image1.ImageUrl = "/control/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
		  litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
    }
}