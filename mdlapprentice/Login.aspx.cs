using System;
using System.Collections.Generic;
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
using System.Text;
using System.Net.Mail;
using System.Net;

public partial class MDLJobPortal2016_Login : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
    IJob_User objJobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    ILoginStatus objlogin = new LoginStatus();


    IApp_User objapp = new App_User();
    SHA512Helper sHA512Helper = new SHA512Helper();

    string str = "";
    int attempts;
    HttpCookie myCookie;

    static readonly string securityCode = "mysaltkey";

    static byte[] salt = null;
    string saltstr = "";
    int rand;
   // --------------------------------------------
    // Rate limitor for OTP

    private const int OTP_MAX_REQUESTS = 3;
    private const int OTP_WINDOW_MINUTES = 10;
  //  --------------------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        string WebBrowserName = string.Empty;
        try

        {
            WebBrowserName = HttpContext.Current.Request.Browser.Browser;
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

                BindData();
                FillCaptcha();
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_id"] != null)
                    {
                        //new code by rohit 0218
                        UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                        //new code by rohit 0218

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
            string NoticeFor = "";
            if (Request.QueryString["msg"] == "e")
            {
                NoticeFor = "1";
                hrefViewAllExecutiveNews.Visible = true;
                hrefViewAllNonExecutiveNews.Visible = false;
            }

            DataSet ds = objapp.App_GetUploadNoticeApp(NoticeFor);
            if (ds.Tables[0].Rows.Count > 0)
            {
                dlNewsAdmin.DataSource = ds;
                dlNewsAdmin.DataBind();
            }
            else
            {
                hrefViewAllExecutiveNews.Visible = false;
                hrefViewAllNews.Visible = false;
                hrefViewAllNonExecutiveNews.Visible = false;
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
                hrefNoticeFile.HRef = "~/MDLApprentice/writereaddata/UploadNotice/" + lbl_NoticeFileName.Text.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string CreateRandomtext(int passwordLength)
    {
        string allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }


    [System.Web.Services.WebMethod]
    public static string CreateSHAHash(string p)
    {
        System.Security.Cryptography.SHA512Managed sha512 = new System.Security.Cryptography.SHA512Managed();

        Byte[] EncryptedSHA512 = sha512.ComputeHash(System.Text.Encoding.UTF8.GetBytes(string.Concat(p, securityCode)));

        sha512.Clear();
        return Convert.ToBase64String(EncryptedSHA512);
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
            // Move pending session to actual login session
            Session["Unique_Reg_Id"] = Session["Pending_Vendor_Id"];
            Session["login_id"] = Session["Pending_Vendor_Code"];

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
    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            string UserAgent = string.Empty;
            HttpRequest req = System.Web.HttpContext.Current.Request;
            UserAgent = req.Browser.Browser;
            Session["user"] = UserAgent;
            string IP = Request.UserHostAddress;
            Session["IP"] = IP;
            attempts = Convert.ToInt32(ViewState["attempts"]);

            #region Security

            //new code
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
            string brower = objBrwInfo.Browser;
            Session["brower"] = brower;
            Session["portal"] = "Mdljobaprenrice";
            Session["Keys"] = obj.ToString();

            Session["ip"] = userip;
            //new code by rohit

            //if (Session["captchahash"] != null)
            //{
            //    if (Session["captchahash"].ToString() != HDcaptcha.Value.ToString())
            //    {
            //        lbl_attempt.Text = "Invalid Captcha!";
            //        lbl_attempt.Visible = true;
            //        FillCaptcha();
            //        return;
            //    }
            //}

            if (Session["captcha"] == null ||
               !string.Equals(Session["captcha"].ToString(),
                   txt_login_verify.Text,
                   StringComparison.Ordinal))
            {
                lbl_attempt.Text = "Invalid Captcha!";
                lbl_attempt.Visible = true;
                FillCaptcha();
                return;
            }


            #endregion
            var username = txtUserName.Text;
            var password = HDPassword.Value;


            if (string.IsNullOrEmpty(HDusername.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Username');", true);
            }
            else if (string.IsNullOrEmpty(HDPassword.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Password !');", true);
            }
            else
            {
                DataSet dsuser = objapp.App_GetLogin_Info(username.ToString(), password.ToString());
                string email = dsuser.Tables[0].Rows[0]["primary_email"].ToString();
                if (dsuser.Tables.Count > 0)
                {
                    //if (dsuser.Tables[0].Rows.Count > 0)
                    //{


                        int attempts = objonlineportal.CheckAttempt(username.ToString(), "OnlinePortal-User", "12");

                        if (attempts < 5)
                        {
                            if (dsuser.Tables[0].Rows[0]["islocked"].ToString() == "Y")
                            {
                                lbl_attempt.Text = "Your account is already locked";
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }
                            else
                            {
                                #region 
                                DataSet ds = objapp.App_GetLoginDetails(username.ToString(), password.ToString());
                                if (ds.Tables.Count > 0)
                                {
                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        //     string text1 = sHA512Helper.GethashString(ds.Tables[0].Rows[0]["pwd"].ToString(), salt);

                                        string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["pwd"].ToString());


                                        if (text == password)
                                        {
                                            int attempt = objonlineportal.CheckAttempt(username.ToString(), "App-User", "12");

                                            if (attempt < 5)
                                            {


                                                if (ds.Tables[0].Rows[0]["IsValidate"].ToString() == "N")
                                                {
                                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Your Email ID is not Validated');", true);
                                                    return;
                                                }

                                                //new code by rohit 0218
                                                UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Mdljobaprenrice");
                                                //new code by rohit 0218
                                                //UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_id"].ToString(), "IN");
                                                // Response.Cookies["login_id"].Value = ds.Tables[0].Rows[0]["login_id"].ToString();
                                                // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(30);

                                                string set = objapp.App_InitialiseLogin_UserCount(username.ToString());
                                            Session["Pending_Vendor_Id"] = ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                                            Session["Pending_Vendor_Code"] = ds.Tables[0].Rows[0]["login_id"].ToString();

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
                                            Session["Unique_Reg_Id"] = ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                                                Session["login_id"] = ds.Tables[0].Rows[0]["login_id"].ToString();
                                                Session["reg_id"] = ds.Tables[0].Rows[0]["reg_id"].ToString();
                                                string guid = Guid.NewGuid().ToString();
                                                Session["AuthToken"] = guid;
                                                Session["web_version"] = UserAgent;
                                                Session["IpAddress"] = IP;
                                                // now create a new cookie with this guid value
                                                Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                                             //   Response.Redirect("Dashboard.aspx", false);
                                                return;
                                            }
                                            else
                                            {
                                                lbl_attempt.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                                                txt_login_verify.Text = string.Empty;
                                                lbl_attempt.ForeColor = Color.Red;
                                                lbl_attempt.Visible = true;
                                            }
                                        }
                                        else
                                        {
                                        //lbl_attempt.Text = "User Name or Password is wrong, " + (5 - attempts) + " attempts left.";
                                        string resp = objonlineportal.UpdAttempt(username.ToString(), "App-User", "11");
                                        lbl_attempt.Text = "Please enter valid credentials.";
                                        txt_login_verify.Text = string.Empty;
                                        lbl_attempt.ForeColor = Color.Red;
                                        lbl_attempt.Visible = true;
                                    }
                                    }
                                    else
                                    {


                                    }
                                }
                                else
                                {
                                    string strquery = string.Empty;
                                    if (attempts > 4)
                                    {
                                        strquery = objapp.App_LockUser(attempts.ToString(), username.ToString(), password.ToString());
                                        lbl_attempt.Text = "You Reached Maximum Attempts. Your account has been locked";
                                    }
                                    else
                                    {
                                        attempts = attempts + 1;
                                        ViewState["attempts"] = attempts;
                                        strquery = objapp.App_SetCountOfAttempt(attempts.ToString(), username.ToString());
                                        if (attempts == 5)
                                        {
                                            // islock='Y'
                                            strquery = objapp.App_LockUser(attempts.ToString(), username.ToString(), password.ToString());
                                            lbl_attempt.Text = "Your Account Locked";
                                        }
                                        else
                                        {
                                            lbl_attempt.Text = "Please enter valid credentials.";
											lbl_attempt.ForeColor = Color.Red;
											lbl_attempt.Visible = true;
                                        }

                                    }

                                    //  FillCapctha();

                                }
                                #endregion
                            }
                        }
                        else
                        {
                            lbl_attempt.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                            txt_login_verify.Text = string.Empty;
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }
                 }
                 else
                 {
                        string resp = objonlineportal.UpdAttempt(username.ToString(), "OnlinePortal-User", "11");
                        lbl_attempt.Text = resp;
                        txt_login_verify.Text = string.Empty;
                        lbl_attempt.ForeColor = Color.Red;
                     lbl_attempt.Visible = true;
                 }
                //}
                //else
                //{
                //    FillCaptcha();

                //    lbl_attempt.Text = "Please enter valid credentials.";
                //    lbl_attempt.ForeColor = Color.Red;
                //    lbl_attempt.Visible = true;
                //}
            }
            FillCaptcha();
            txtUserName.Text = "";
            txtPassword.Text = "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    private void lock_mail(string email, int id)
    {
        try
        {
            string strbody = "";
            string alternate_email = ConfigurationManager.AppSettings["cc"].ToString();
            string en_id = objdal.Encode(Convert.ToString(id));

            string en_email = objdal.Encode(email);
            string cc = alternate_email;
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string link = "http://www.mazagondock.gov.in/newsite2010/MDL_Jobportal/control/Validate_attempt.aspx?id=" + en_id + "&email=" + en_email;
            string subject = "MAZAGON DOCK LIMITED JOB APPLICATION - ADMIN SECTION";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br/><br/>Dear Admin,<br/><br/>Your Account has been locked.</font><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += ". Kindly click on the following link to unlock your account.";
            strbody += "<br /><br /><a href='http://www.mazagondock.gov.in/newsite2010/MDL_Jobportal/control/Validate_attempt.aspx?id=" + en_id + "&email=" + en_email + "' target='_blank'><font color='#375480' size='2' face='Tahoma'>CLICK HERE TO UNLOCK</font></a>";
            strbody += "<br /> <br />Or Copy Paste the link given below into your browser address bar to unlock you account and complete the process.!!";
            strbody += "<br /><br />" + link;
            strbody += "<br/><br/><br/>Thanks & Regards,<br/><br/>MAZAGON DOCK LIMITED - ADMIN SECTION. <br/></div></td></tr></table>";
            objdal.sendMail(email, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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

    #region Get Key
    [System.Web.Services.WebMethod]
    public static string GetKey_data()
    {
        //string returnValue = "8080808080808080";
        string returnValue = ConfigurationManager.AppSettings["AES_Key"].ToString();
        return returnValue;
    }
    #endregion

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
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        //new change 
        string captcha = Session["captcha"].ToString();
   //      string captchahash = sHA512Helper.sha512hash(captcha);
  //      Session["captchahash"] = captchahash;
 //    litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";

    }
}