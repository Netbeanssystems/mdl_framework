using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using ClientsideEncryption;
using System.Data;
using ServiceProvider;
using Microsoft.Security.Application;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;

public partial class OnlinePortal_Login : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    ILoginStatus objlogin = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper(); //akash
    IInvalidAttemptService objinvalidAttempt = new InvalidAttemptService();
    string str = "";
    HttpCookie myCookie;
    //static byte[] salt = null; //akash
    //string saltstr = ""; //akash
    int rand; //akash
    static readonly string securityCode = "mysaltkey";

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
                BindData();
                //salt = sHA512Helper.GenerateSalt();//akash
                //saltstr = Convert.ToBase64String(salt);//akash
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
                if (Request.Cookies["login_id"] != null)
                {
                    //new code by rohit 0218
                    // UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                    UpdateLoginStatuslogin(Session["Vendor_Id"].ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                    //new code by rohit 0218

                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //[System.Web.Services.WebMethod]
    //public static string GetHashedFromHelper(string p)
    //{
    //    SHA512Helper sHA512Helper2d = new SHA512Helper();

    //    byte[] pbytes = Encoding.UTF8.GetBytes(p);

    //    byte[] hashBytes = sHA512Helper2d.ComputeSha512Hash(pbytes);

    //    string tyy = Convert.ToBase64String(hashBytes);

    //    return sHA512Helper2d.GethashString(tyy, salt);
    //}


    protected void BindData()
    {
        try
        {
            //string NoticeFor = "";
            //if (Request.QueryString["msg"] == "e")
            //{
            //    NoticeFor = "1";
            //    hrefViewAllExecutiveNews.Visible = true;
            //    hrefViewAllNonExecutiveNews.Visible = false;
            //}
            //else if (Request.QueryString["msg"] == "n")
            //{
            //    NoticeFor = "2";
            //    hrefViewAllNonExecutiveNews.Visible = true;
            //    hrefViewAllExecutiveNews.Visible = false;
            //}
            //else
            //{
            //    NoticeFor = "3";
            //    hrefViewAllNonExecutiveNews.Visible = false;
            //    hrefViewAllExecutiveNews.Visible = false;
            //    hrefViewAllNews.Visible = true;
            //}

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





    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            string UserAgent = string.Empty;
            HttpRequest req = System.Web.HttpContext.Current.Request;
            UserAgent = req.Browser.Browser;
            //if (!Page.IsValid)
            //{
            //    return;
            //}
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
            Session["portal"] = "Balance";
            Session["Keys"] = obj.ToString();

            Session["ip"] = userip;
            //new code by rohit 0218

            if (Session["captcha"] != null)
            {
                //if (Session["captcha"].ToString() != txt_login_verify.Text)
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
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
                DataSet ds = objBCS.Online_GetVendorLogin(username.ToString(), password.ToString());
                string email = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //string text = sHA512Helper.GethashString(ds.Tables[0].Rows[0]["Vendor_Password"].ToString(), salt);//akash
                        string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["Vendor_Password"].ToString()); //akash
                        if (text == password) //akash
                        {
                            int attempts = objonlineportal.CheckAttempt(username.ToString(), "BalanceConfirmation-User", "12");

                            if (attempts < 5)
                            {
                                //new code by rohit 0218
                                UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Vendor_Id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Balance");
                                //new code by rohit 0218
                                #region 
                                //Session["Vendor_Id"] = ds.Tables[0].Rows[0]["Vendor_Id"].ToString();
                                //Session["Vendor_Code"] = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                                //Response.Redirect("Dashboard.aspx", false);
                                // Store pre-login session Akash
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
                                #endregion
                            }
                            else
                            {
                                lbl_attempt.Text = "Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.";
                                txt_login_verify.Text = string.Empty;
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }


                        }
                        else
                        {
                            string resp = objonlineportal.UpdAttempt(username.ToString(), "BalanceConfirmation-User", "11");
                            lbl_attempt.Text = resp;
                            txt_login_verify.Text = string.Empty;
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;


                        }
                    }
                    else
                    {
                        FillCaptcha();
                        lbl_attempt.Text = "Please enter a valid credentials";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;

                    }
                }

                txtUserName.Text = "";
                txtPassword.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        FillCaptcha();
        rand = sHA512Helper.RandomNumber(999999999, 3567532); //akash
        Session["rand"] = rand;
    }
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Balance Confirmation</b>.<br/><br/>";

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

    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        //loginStat = objlogin.User_checklogin_JobPortal(loginId, loginstatus);
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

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
            //loginStat = objlogin.User_GetloginStatus_JobPortal(username, password);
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

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
		 litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
    }
    private void ClearSession()
    {
        Session.Remove("Vendor_Id");
        Session.Remove("Vendor_Code");
    }
    // private void ClearSession()
    // {
        // Session.Remove("Vendor_Id");
        // Session.Remove("Vendor_Code");
    // }
}