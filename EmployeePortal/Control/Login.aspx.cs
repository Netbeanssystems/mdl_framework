using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;
using ClientsideEncryption;
using Microsoft.Security.Application;
using System.Text;
using System.Web.UI.WebControls;
using System.Web;
using System.Net.Mail;
using System.Net;

public partial class EmployeePortal_Control_Login : System.Web.UI.Page
{
    #region Object Initialization
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objlogin = new Employee_Admin();
    ILoginStatus objloginn = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper();

    string str = "";
    int attempts;
    HttpCookie myCookie;
    int rand;

    #endregion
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
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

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
                FillCaptcha();
                if (Request.QueryString["s"] != null)
                {
                    //new code by rohit 0218
                    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                    //new code by rohit 0218

                    //    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    //    Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                }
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

    #region Button Click Event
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
            Session["portal"] = "EmployeeAdmin";
            Session["ip"] = userip;
            Session["Keys"] = obj.ToString();
            //new code by rohit 0218

            if (Session["captchahash"] != null)
            {
                // if (Session["captcha"].ToString() != txt_login_verify.Text)
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
                {
                    txt_username.Text = "";
                    txt_password.Text = "";
                    lbl_message.Text = "Invalid Captcha!";
                    lbl_message.Visible = true;
                    FillCaptcha();
                    return;
                }
            }

            #endregion

            var username = HDusername.Value;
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
                DataSet dsAdmin = objlogin.Employee_Get_Admin_Login_Info(username.ToString());
                string email = dsAdmin.Tables[0].Rows[0]["Email_Id"].ToString();
                if (dsAdmin.Tables.Count > 0)
                {
                    
                            DataSet ds = objlogin.Employee_Get_Admin_Login_Detail(username.ToString(), password.ToString());
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["Password_login"].ToString());
                            if (text == password)
                            {
                                int attempts = objonlineportal.CheckAttempt(username.ToString(), "Employee-Admin", "12");

                                if (attempts < 5)
                                {
                                    string strlogin = CheckLoginStatuslogin(username, password);
                                    if (strlogin == "Y")
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                        return;
                                    }
                                    else
                                    {
                                        //new code by rohit 0218
                                        UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "EmployeeAdmin");
                                        //new code by rohit 0218

                                        // Store pre-login session Akash
                                        Session["Pending_Vendor_Id"] = ds.Tables[0].Rows[0]["Id"].ToString();
                                        Session["Pending_Vendor_Code"] = ds.Tables[0].Rows[0]["Username"].ToString();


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

                                        Session["Id"] = ds.Tables[0].Rows[0]["Id"].ToString();
                                        Session["User_id"] = ds.Tables[0].Rows[0]["Username"].ToString();
                                        Session["Login_count"] = ds.Tables[0].Rows[0]["Login_count"].ToString();
                                        Session["IsExecutive"] = ds.Tables[0].Rows[0]["IsExecutive"].ToString();
                                        Session["Login_cat"] = ds.Tables[0].Rows[0]["Login_cat"].ToString();
                                        int count = Convert.ToInt32(ds.Tables[0].Rows[0]["Login_count"]);
                                        count++;

                                        object[] Data = new object[2];
                                        Data[0] = Session["Id"].ToString();
                                        Data[1] = count.ToString();
                                        string succcess = objlogin.Employee_Updatetbl_login(Data);
                                        Session["Attempt_Count"] = "";
                                        string set = objlogin.Employee_Initialise_Admin_Count(username.ToString());
                                        if (ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim() == "ADMIN" ||
                                            ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim() == "HR" ||
                                            ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim() == "HRSBC")
                                        {
                                           // Response.Redirect("Employee_List.aspx", false);
                                        }
                                        else if (ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim() == "PF")
                                        {
                                            Response.Redirect("PF_List.aspx", false);
                                        }
                                        else if (ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim() == "PAYROLL")
                                        {
                                            Response.Redirect("Form16_List.aspx", false);
                                        }
                                        else if (ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim() == "OTHER")
                                        {
                                            Response.Redirect("Procedure_List.aspx", false);
                                        }
                                        else
                                        {
                                            Response.Redirect("Logout.aspx", false);
                                        }
                                    }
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
                                string resp = objonlineportal.UpdAttempt(username.ToString(), "Employee-Admin", "11");
                                lbl_attempt.Text = resp;
                                txt_login_verify.Text = string.Empty;
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }

                        }
                       
                    }
                    
                }
                else
                {
                    lbl_attempt.Text = "Please enter a valid login credentials";
                    lbl_attempt.ForeColor = Color.Red;
                    lbl_attempt.Visible = true;
                }
            }
            txt_username.Text = "";
            txt_password.Text = "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;
        FillCaptcha();
    }
    #endregion



    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Employee Portal</b>.<br/><br/>";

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
            Session["Id"] = Session["Pending_Vendor_Id"];
            Session["Username"] = Session["Pending_Vendor_Code"];

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            // OTP rate limit
            Session.Remove("OTP_COUNT");
            Session.Remove("OTP_WINDOW_START");

            Response.Redirect("Employee_List.aspx", false);
        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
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
            string link = "http://www.mazagondock.gov.in/newsite2010/MDLApprentice/control/Validate_attempt.aspx?id=" + en_id + "&email=" + en_email;
            string subject = "MAZAGON DOCK LIMITED JOB APPLICATION - ADMIN SECTION";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br/><br/>Dear Admin,<br/><br/>Your Account has been locked.</font><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += ". Kindly click on the following link to unlock your account.";
            strbody += "<br /><br /><a href='http://www.mazagondock.gov.in/newsite2010/MDLApprentice/control/Validate_attempt.aspx?id=" + en_id + "&email=" + en_email + "' target='_blank'><font color='#375480' size='2' face='Tahoma'>CLICK HERE TO UNLOCK</font></a>";
            strbody += "<br /> <br />Or Copy Paste the link given below into your browser address bar to unlock you account and complete the process.!!";
            strbody += "<br /><br />" + link;
            strbody += "<br/><br/><br/>Thanks & Regards,<br/><br/>MAZAGON DOCK LIMITED - ADMIN SECTION. <br/></div></td></tr></table>";
            //objdal.sendMail(email, from, strbody, subject, cc);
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
            loginStat = objloginn.User_checklogin_JobPortal(loginId, loginstatus, keys, browser, portal);

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string CheckLoginStatuslogin(string username, string password)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.Employee_Admin_GetloginStatus(username, password);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return loginStat;
    }

    #region Common Function
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    #endregion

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
        Image1.ImageUrl = "../../control/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }

    private void ClearSession()
    {
        Session.Remove("Id");
        Session.Remove("User_id");
        Session.Remove("Login_count");
        Session.Remove("IsExecutive");
        Session.Remove("Login_cat");
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }
}