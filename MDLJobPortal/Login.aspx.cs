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
using System.Linq;
using static System.Net.WebRequestMethods;
using System.Net;
using System.Net.Mail;

public partial class MDLJobPortal2016_Login : System.Web.UI.Page
{
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
    IJob_User objJobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    ILoginStatus objlogin = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper();

    string str = "";
    int attempts;
    HttpCookie myCookie;
    int rand;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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

                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_id"] != null)
                    {
                        //new code by rohit 0218
                        UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                        //new code by rohit 0218
                       // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    }
                }
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message.ToString());
            showError(ex.ToString());
        }
    }

    protected DataSet CheckLoggedInCookie()
    {
        DataSet ds = new DataSet();

        string key = "";

        try
        {
            key = Request.Cookies["Tax"].Values["keys"].ToString();
        }
        catch
        {
            key = "";
        }

        if (key != null && key != "")
        {
            ds = objJobUser.CheckLoggedInCookie(key);
        }
        return ds;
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
            else if (Request.QueryString["msg"] == "n")
            {
                NoticeFor = "2";
                hrefViewAllNonExecutiveNews.Visible = true;
                hrefViewAllExecutiveNews.Visible = false;
            }
            else
            {
                NoticeFor = "3";
                hrefViewAllNonExecutiveNews.Visible = false;
                hrefViewAllExecutiveNews.Visible = false;
                hrefViewAllNews.Visible = true;
            }
            DataSet ds = objAdmin.GetUploadNoticeApp(NoticeFor);
            if (ds.Tables[0].Rows.Count > 0)
            {
                dlNewsAdmin.DataSource = ds;
                dlNewsAdmin.DataBind();
            }
            else
            {
                lblNoNews.Visible = true;
                lblNoNews.Text = "No News Available";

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
                hrefNoticeFile.HRef = "~/MDLJobPortal/writereaddata/UploadNotice/" + lbl_NoticeFileName.Text.ToString();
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
            attempts = Convert.ToInt32(ViewState["attempts"]);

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
            Session["portal"] = "Mdljobportal";
            Session["Keys"] = obj.ToString();

            Session["ip"] = userip;
            //new code by rohit 0218
            if (Session["captchahash"] != null)
            {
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Username');", true);
            }
            else if (string.IsNullOrEmpty(HDPassword.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Password !');", true);
            }
            else
            {
                string objec = Request.Cookies["Tax"].Values["Keys"].ToString();
                DataSet dsuser = objJobUser.GetLogin_Info(username.ToString(), password.ToString());
                string email = dsuser.Tables[0].Rows[0]["primary_email"].ToString();
                if (dsuser.Tables.Count > 0)
                        {
                    if (dsuser.Tables[0].Rows.Count > 0)
                    {
                        string text = sHA512Helper.sha512hash(Session["rand"].ToString() + dsuser.Tables[0].Rows[0]["pwd"].ToString());
                        if (text == password)
                        {
                            
                                #region 
                                DataSet ds = objJobUser.GetLoginDetails(username.ToString(), password.ToString());

                            if (ds.Tables.Count > 0)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    if (ds.Tables[0].Rows[0]["IsValidate"].ToString() == "N")
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Your Email ID is not Validated');", true);
                                        return;
                                    }
                                    int attempts = objonlineportal.CheckAttempt(username.ToString(), "MdlJobportal-User", "12");

                                    if (attempts < 5)
                                    {
                                        //new code by rohit 0218
                                        UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "Mdljobportal");
                                        //new code by rohit 0218

                                        // Response.Cookies["login_id"].Value = ds.Tables[0].Rows[0]["login_id"].ToString();
                                        //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(30);
                                        string set = objJobUser.InitialiseLogin_UserCount(username.ToString());
                                        Session["Unique_Reg_Id"] = ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                                        Session["login_id"] = ds.Tables[0].Rows[0]["login_id"].ToString();
                                        Session["reg_id"] = ds.Tables[0].Rows[0]["reg_id"].ToString();
                                        string guid = Guid.NewGuid().ToString();

                                        Session["AuthToken"] = guid;
                                        Session["Pending_Vendor_Id"] = ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                                        Session["Pending_Vendor_Code"] = ds.Tables[0].Rows[0]["login_id"].ToString();

                                        // Generate OTP
                                        string otp = new Random().Next(100000, 999999).ToString();
                                        Session["LOGIN_OTP"] = otp;
                                        Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                                        // Send OTP (Email/SMS)
                                         SendOtpToVendor(email, otp);

                                        // Show OTP modal popup
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                                        // now create a new cookie with this guid value
                                        // now create a new cookie with this guid value
                                        Response.Cookies.Add(new HttpCookie("AuthToken", guid));

                                        //if (Request.QueryString["id"] != null)
                                        //{
                                        //    string id = (Request.QueryString["id"].ToString());

                                        //    string Executive_NonExecutive = "SELECT IsExecutive FROM [dbo_mdl].[tbl_post_job] WHERE Id=" + objdal.Decode(id.ToString()) + " ";
                                        //    Executive_NonExecutive = objdal.ExecScal(Executive_NonExecutive);

                                        //    if (Executive_NonExecutive.ToString().Trim() == "Y")
                                        //    {
                                        //        Response.Redirect("job_application.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()) + "&id=" + id, false);
                                        //    }
                                        //    else if (Executive_NonExecutive.ToString().Trim() == "N")
                                        //    {
                                        //        Response.Redirect("job_application_NE.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()) + "&id=" + id, false);
                                        //    }
                                        //    else
                                        //    {
                                        //      //  Response.Redirect("Dashboard.aspx", false);
                                        //        return;
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    if (!string.IsNullOrEmpty(Request.QueryString["msg"]))
                                        //    {
                                        //        if (Request.QueryString["msg"] == "e")
                                        //        {
                                        //            Response.Redirect("Executive-Opportunities.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()), false);
                                        //        }
                                        //        else
                                        //        {
                                        //            Response.Redirect("NonExecutive-Opportunities.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()), false);
                                        //        }
                                        //    }
                                        //    else
                                        //    {
                                        //        Response.Redirect("Dashboard.aspx", false);
                                        //    }
                                        //    return;
                                        //}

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
                                    string resp = objonlineportal.UpdAttempt(username.ToString(), "MdlJobportal-User", "11");
                                    lbl_attempt.Text = resp;
                                    txt_login_verify.Text = string.Empty;
                                    lbl_attempt.ForeColor = Color.Red;
                                    lbl_attempt.Visible = true;
                                }
                            }
                            else
                            {
                                FillCaptcha();
                                lbl_attempt.Text = "Please enter a valid credentials.";
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }
                                #endregion
                            
                        }
                        else {

                            string resp = objonlineportal.UpdAttempt(username.ToString(), "MdlJobportal-User", "11");
                            lbl_attempt.Text = "Please enter valid credentials.";
                            txt_login_verify.Text = string.Empty;
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }
                    }
                    else
                    {
                        FillCaptcha();

                        lbl_attempt.Text = "Please enter a valid credentials.";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
                    }
                }
                else
                {
                    FillCaptcha();
                    lbl_attempt.Text = "Please enter a valid credentials.";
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
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Mdl Job Portal</b>.<br/><br/>";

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
            var password = HDPassword.Value;
            // Move pending session to actual login session
            Session["Unique_Reg_Id"] = Session["Pending_Vendor_Id"];
            Session["login_id"] = Session["Pending_Vendor_Code"];

            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            DataSet ds = objJobUser.GetLoginDetails(username.ToString(), password.ToString());
            if (ds.Tables.Count > 0)
            {
                if (Request.QueryString["id"] != null)
                {
                    string id = (Request.QueryString["id"].ToString());

                    string Executive_NonExecutive = "SELECT IsExecutive FROM [dbo_mdl].[tbl_post_job] WHERE Id=" + objdal.Decode(id.ToString()) + " ";
                    Executive_NonExecutive = objdal.ExecScal(Executive_NonExecutive);

                    if (Executive_NonExecutive.ToString().Trim() == "Y")
                    {
                        Response.Redirect("job_application.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()) + "&id=" + id, false);
                    }
                    else if (Executive_NonExecutive.ToString().Trim() == "N")
                    {
                        Response.Redirect("job_application_NE.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()) + "&id=" + id, false);
                    }
                    else
                    {
                        Response.Redirect("Dashboard.aspx", false);
                        return;
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(Request.QueryString["msg"]))
                    {
                        if (Request.QueryString["msg"] == "e")
                        {
                            Response.Redirect("Executive-Opportunities.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()), false);
                        }
                        else
                        {
                            Response.Redirect("NonExecutive-Opportunities.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()), false);
                        }
                    }
                    else
                    {
                        Response.Redirect("Dashboard.aspx", false);
                    }
                    return;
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
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
		litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
    }
}