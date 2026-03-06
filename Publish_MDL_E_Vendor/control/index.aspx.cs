using System;
using System.Collections.Generic;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Security.Cryptography;
using ClientsideEncryption;
using System.Web.UI;
using System.Web;
using System.Text;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;

public partial class control_index : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    ILoginStatus objlogin = new LoginStatus();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    HttpCookie myCookie;
    SHA512Helper sHA512Helper = new SHA512Helper();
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
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_vendor_id"] != null)
                    {
                        // new code by rohit 0219
                        // UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");

                        //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_vendor_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                        //     Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(-1);
                    }
                }

                FillCaptcha();
                empty_text_box();
                Check_SQL_Injection();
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

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            #region Security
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
            Session["portal"] = "PublishVendor";


            Session["ip"] = userip;
            // new code by rohit 0219

            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    txt_username.Text = "";
                    txt_password.Text = "";

                    error_log.Visible = true;
                    lbl_error_log.Text = "Invalid Captcha!";

                    FillCaptcha();
                    return;
                }
            }
            #endregion

            var username = HDusername.Value;
            var password = HDPassword.Value;


            bool IsUsernameSecure = IsQueryStringSecure(username.ToString());
            if (IsUsernameSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            bool IsPasswordSecure = IsQueryStringSecure(password.ToString());
            if (IsPasswordSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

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
                DataSet dsVendor = objuser.Getlogin_Vendor_Info(username.ToString(), password.ToString());
                string email = dsVendor.Tables[0].Rows[0]["login_user_name"].ToString();
                if (dsVendor.Tables.Count > 0)
                {
                    if (dsVendor.Tables[0].Rows.Count > 0)
                    {
                        #region 
                        ds = objuser.Getlogin(username.ToString(), password.ToString());
                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["login_pass"].ToString());
                            if (text == password)
                            {
                                int attempts = objonlineportal.CheckAttempt(username.ToString(), "Publish-Admin", "12");

                                if (attempts < 5)
                                {

                                    if (ds.Tables[0].Rows[0]["login_del_sts"].ToString() == "N")
                                    {
                                        if (ds.Tables[0].Rows[0]["login_sts"].ToString() == "APP")
                                        {

                                            string strlogin = CheckLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                            if (strlogin == "Y")
                                            {
                                                FillCaptcha();
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                                return;
                                            }
                                            else
                                            {
                                                // new code by rohit 0219
                                                UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString(), "IN", obj.ToString(), lblbrower.Text.ToString(), "PublishVendor");
                                                // new code by rohit 0219

                                                Session["Admin_id"] = ds.Tables[0].Rows[0]["login_vendor_id"].ToString();
                                                Session["login_user_cat"] = ds.Tables[0].Rows[0]["login_user_cat"].ToString();
                                                int count = Convert.ToInt32(ds.Tables[0].Rows[0]["login_count"].ToString());
                                                count++;
                                                object[] update = new object[3];
                                                update[0] = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                update[1] = DateTime.Now.ToString();
                                                update[2] = count;
                                                //string msg = objuser.Update_login(update);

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
                                                //Genrate OTP 
                                                string otp = new Random().Next(100000, 999999).ToString();
                                                Session["LOGIN_OTP"] = otp;
                                                Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                                                // Send OTP (Email/SMS)
                                                SendOtpToVendor(email, otp);

                                                // Show OTP modal popup
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                                                //string msg = "1";
                                                //string set = objuser.Initialise_Vendor_Count(username.ToString());
                                                //if (msg == "1")
                                                //{
                                                //    if (Session["login_user_cat"].ToString() == "ADM")
                                                //    {
                                                //        Response.Redirect("dashboard.aspx", false);
                                                //    }
                                                //    else
                                                //    {
                                                //        Response.Redirect("index.aspx", false);
                                                //    }
                                                //}
                                            }
                                        }
                                        else
                                        {
                                            empty_text_box();
                                            error_log.Visible = true;
                                            lbl_error_log.Text = MessageModel.Login_sts;
                                        }
                                    }
                                    else
                                    {
                                        empty_text_box();
                                        HiddenField1.Value = HiddenField1.Value + 1;
                                        error_log.Visible = true;
                                        lbl_error_log.Text = MessageModel.Login_delsts;
                                    }

                                }
                                else
                                {
                                    lbl_error_log.Text = "Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.";
                                    lbl_error_log.Visible = true;
                                    FillCaptcha();
                                }
                            }
                            else
                            {
                                string resp = objonlineportal.UpdAttempt(username.ToString(), "Publish-Admin", "11");
                                lbl_error_log.Text = "Please enter valid credentials.";
                                lbl_error_log.Visible = true;
                                FillCaptcha();
                            }
                        }
                        else
                        {
                            FillCaptcha();
                            empty_text_box();
                        }
                        #endregion
                    }
                    else
                    {
                        FillCaptcha();

                        lbl_error_log.Text = "Please enter valid credentials.";
                        lbl_error_log.Visible = true;
                    }
                }
                else
                {
                    FillCaptcha();

                    lbl_error_log.Text = "Please enter valid credentials.";
                    lbl_error_log.Visible = true;
                }


            }
            txt_username.Text = "";
            txt_password.Text = "";
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;

    }
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Publish e-vendor portal</b>.<br/><br/>";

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
            var username = HDusername.Value;
            // Move pending session to actual login session
            Session["Vendor_Id"] = Session["Pending_Vendor_Id"];
            Session["Vendor_Code"] = Session["Pending_Vendor_Code"];

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");

            // OTP rate limit
            Session.Remove("OTP_COUNT");
            Session.Remove("OTP_WINDOW_START");
            string msg = "1";
            string set = objuser.Initialise_Vendor_Count(username.ToString());
            if (msg == "1")
            {
                if (Session["login_user_cat"].ToString() == "ADM")
                {
                    Response.Redirect("dashboard.aspx", false);
                }
                else
                {
                    Response.Redirect("index.aspx", false);
                }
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
    private void empty_text_box()
    {
        // txt_login_verify.Text = "";
        txt_password.Text = "";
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

    // new code by rohit 0219
    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string keys, string browser, string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, loginstatus, keys, browser, portal);

        }
        catch (Exception ex)
        {
            //  showError(ex.ToString());
        }
    }

    // new code by rohit 0219


    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        loginStat = objlogin.User_checklogin_VendorPortal(loginId, loginstatus);
    //    }
    //    catch (Exception ex)
    //    {
    //        vendor.ErrorLog(ex.Message, ex.StackTrace);
    //    }
    //}

    private string CheckLoginStatuslogin(string login_vendor_id)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_GetloginStatus_VendorPortal(login_vendor_id);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return loginStat;
    }

    public bool IsQueryStringSecure(string querystring)
    {
        string TextVal;
        TextVal = querystring;
        bool IsSecure = true;
        string[] strDirtyQueryString = { "xp_", ";", "'", "alert", "--", "<", ">", "<>", "script", "iframe", "/*", "*/", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "edit", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "select", "sys", "sysobjects", "syscolumns", "table", "update" };

        foreach (string item in strDirtyQueryString)
        {
            if (TextVal.IndexOf(item) != -1)
            {
                IsSecure = false;
            }
        }
        return IsSecure;
    }


    #region Get Key
    [System.Web.Services.WebMethod]
    public static string GetKey_data()
    {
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
        txt_password.Text = "";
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
        Image1.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }
}
