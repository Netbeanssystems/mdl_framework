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
using Microsoft.Security.Application;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using sendSMS;
using System.Net.Mail;

public partial class EmployeePortal_Login : System.Web.UI.Page
{
    #region Object Declaration
    IEmployee_AdminLogin objAdmin = new Employee_Admin();
    IEmployeePortal_User objUser = new EmployeePortal_User();
    ILoginStatus objlogin = new LoginStatus();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    SHA512Helper sHA512Helper = new SHA512Helper();
    string str = "";
    int attempts;
    int rand;
    HttpCookie myCookie;
    #endregion

    #region Page Loag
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
                if (Request.Cookies["login_id"] != null)
                {

                    //new code by rohit 0218
                    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                    //new code by rohit 0218
                    //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                }
                //  }

                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Captcha and OTP Generation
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

    public string CreateRandomOTP(int passwordLength)
    {
        string allowedChars = "0123456789";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }
    #endregion

    #region Send SMS
    public void SendSMS(string mobile, string OTP)
    {
        string username = "mdlweb.sms";
        string pin = "r64o8ktg";
        string message = OTP.ToString() + " is the OTP for MDL Employee Portal.The OTP is valid for 30 minutes. ;";
        string mnumber = mobile;
        string signature = "MDLMBI";
        string dlt_entity_id = "1001830420000011072";
        string dlt_template_id = "1007163933222879306";
        string sURL;
        sURL = "https://smsgw.sms.gov.in/failsafe/HttpLink?username=" + username + "&pin=" + pin + "&message=" + message + "&mnumber=" + mnumber + "&signature=" + signature + "&dlt_entity_id=" + dlt_entity_id + "&dlt_template_id=" + dlt_template_id;
        try
        {
            using (WebClient client = new WebClient())
            {
                string s = client.DownloadString(sURL);
                var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<TextSMS.RootObject>(s);
                //int n = responseObject.Status;
                //if (n == 3)
                //{
                //    lblMessage.Text = "Something went wrong with your credentials";
                //}
                //else
                //{
                //    lblMessage.Text = "Message Send Successfully";
                //}

                lbl_message.Text = responseObject.Status.ToString();
            }

        }
        catch (Exception ex)
        {
            lbl_message.Text = ex.ToString();
            showError(ex.ToString());
        }
    }
    #endregion

    #region Login Click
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
            Session["portal"] = "Employee";
            Session["Keys"] = obj.ToString();
            Session["ip"] = userip;
            //new code by rohit 0218

            if (Session["captcha"] != null)
            {
                //if (Session["captcha"].ToString().Trim() != txt_login_verify.Text.ToString().Trim())
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
                {
                    lbl_attempt.Text = "Invalid Captcha!";
                    lbl_attempt.Visible = true;
                    txt_login_verify.Text = string.Empty;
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
                DataSet dsuser = objUser.GetEmployeeLogin_Info(username.ToString(), password.ToString());
                string email = dsuser.Tables[0].Rows[0]["Emp_EmailID"].ToString();
                if (dsuser.Tables[0].Rows.Count > 0)
                {
                    string text = sHA512Helper.sha512hash(Session["rand"].ToString() + dsuser.Tables[0].Rows[0]["pwd"].ToString());
                    if (text == password)
                    {

                        int attempts = objonlineportal.CheckAttempt(username.ToString(), "EmployeePortal-User", "12");

                        if (attempts < 5)
                        {
                            string OTP = CreateRandomOTP(4);
                            string user_mobile = dsuser.Tables[0].Rows[0]["Emp_Mobile_no"].ToString();
                            Session["Employee_Id"] = dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString();
                            Session["Mobile"] = dsuser.Tables[0].Rows[0]["Emp_Mobile_no"].ToString();
                            object[] insertdata = new object[2];
                            insertdata[0] = dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString();
                            insertdata[1] = OTP.ToString();
                            string str = objUser.InsertOTP(insertdata);
                            if (str == "1")
                            {
                                if (dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString() == "Y")
                                {
                                    //new code by rohit 0218
                                    UpdateLoginStatuslogin(dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Employee");
                                    //new code by rohit 0218
                                    // Store pre-login session Akash
                                    Session["Pending_Vendor_Id"] = dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString();
                                    Session["Pending_Vendor_Code"] = dsuser.Tables[0].Rows[0]["Emp_Mobile_no"].ToString();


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
                                    //Response.Redirect("Dashboard.aspx", false);
                                }
                                else
                                {
									//new code by roshan 2607
                                    UpdateLoginStatuslogin(dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Employee");
                                    Response.Redirect("Change_Password.aspx", false);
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
                        string resp = objonlineportal.UpdAttempt(username.ToString(), "EmployeePortal-User", "11");
                        lbl_attempt.Text = resp;
                        txt_login_verify.Text = string.Empty;
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
                    }
                }
                else
                {
                    lbl_attempt.Text = "Invalid Username or Password";
                    txt_login_verify.Text = string.Empty;
                    lbl_attempt.ForeColor = Color.Red;
                    lbl_attempt.Visible = true;
                }
            }

                txtUserName.Text = string.Empty;
            txtPassword.Text = "";
            FillCaptcha();
        }
        catch (Exception ex)
        {
            txtUserName.Text = string.Empty;
            txtPassword.Text = "";
            showError(ex.ToString());
        }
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
            // Move pending session to actual login session
            Session["Emp_PNO"] = Session["Pending_Vendor_Id"];
            Session["Emp_Mobile_no"] = Session["Pending_Vendor_Code"];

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

    #region Common Functions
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
        Session.Remove("Mobile");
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

    // void FillCapctha()
    // {
    //     try
    //     {
    //var random = new Random();
    //         var list = new List<string> { "+", "-", "*" };
    //         int index = random.Next(list.Count);
    //         var character = list[index];

    //         txt_login_verify.Text = string.Empty;
    //         Random ran = new Random();
    //         int firstNumber = ran.Next(11, 99);
    //         int secondNumber = ran.Next(11, 99);

    //if (index == 0) {
    //             ViewState["spam"] = firstNumber + secondNumber;
    //         }

    //         if (index == 1)
    //         {
    //             ViewState["spam"] = firstNumber - secondNumber;
    //         }

    //         if (index == 2)
    //         {
    //             ViewState["spam"] = firstNumber * secondNumber;
    //         }

    //         //ViewState["spam"] = firstNumber + secondNumber;
    //         Session["captcha"] = ViewState["spam"];
    //         lblcaptcha.Text = firstNumber.ToString() + " " + character + " " + secondNumber.ToString();
    //     }
    //     catch
    //     {
    //         throw;
    //     }

    // }
    #endregion

    #region Refresh
    //protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    //{
    //    FillCapctha();
    //}
    #endregion

    #region Validate OTP
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {

            object[] insertdata = new object[2];
            insertdata[0] = Session["Employee_Id"].ToString();
           // insertdata[1] = xssFilter(txtOTP.Text.ToString());
            DataSet dsuser = objUser.ValidateOTP(insertdata);
            if (dsuser.Tables.Count > 0)
            {
                Session["Is_password_change_sts"] = dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString();

                string guid = Guid.NewGuid().ToString();
                //Session["AuthToken"] = guid;
                // now create a new cookie with this guid value 
                //Response.Cookies.Add(new HttpCookie("AuthToken", guid));

                jobportal objDal = new jobportal();
                string str = "  UPDATE [dbo_mdl].[tbl_Employee_login_user] SET flag='1' WHERE Emp_PNO='" + dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString() + "' ";
                objDal.ExecQuery(str);

                if (dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString() == "Y")
                {
                    Response.Redirect("Dashboard.aspx", false);
                }
                else
                {
                    Response.Redirect("Change_Password.aspx", false);
                }
            }
            else
            {
                lbl_attempt.Text = "OTP is Inccorrect or Expired.";
              //  txtOTP.Text = string.Empty;
                lbl_attempt.ForeColor = Color.Red;
                lbl_attempt.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Resend OTP
    protected void btn_resend_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_attempt.Visible = false;
            string OTP = CreateRandomOTP(4);
            string user_mobile = Session["Mobile"].ToString();
            object[] insertdata = new object[2];
            insertdata[0] = Session["Employee_Id"].ToString();
            insertdata[1] = OTP.ToString();
            string str = objUser.InsertOTP(insertdata);
            if (str == "1")
            {
                SendSMS(user_mobile, OTP);
                divlogin.Visible = false;
               // divOTP.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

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
  //      Image1.ImageUrl = "/control/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
		litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }
}