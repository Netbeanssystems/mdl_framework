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
using System.Text;

public partial class MDLJobPortal2016_Login : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
    IJob_User objJobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();

    ILoginStatus objlogin = new LoginStatus();

    IApp_User objapp = new App_User();

    string str = "";
    int attempts;

    protected void Page_Load(object sender, EventArgs e)
    {
        //  System.Web.HttpBrowserCapabilities;
        // string IP = Request.UserHostAddress;
        string WebBrowserName = string.Empty;
        try

        {
            WebBrowserName = HttpContext.Current.Request.Browser.Browser;
            //HttpContext.Current.Request.Cookies.Clear();
            //string UserAgent = string.Empty;
            ////HttpRequest req = System.Web.HttpContext.Current.Request;
            //UserAgent = req.Browser.Browser;
            //Session["user"] = UserAgent;
            //string IP = Request.UserHostAddress;
            //Session["IP"] = IP;
            txtUserName.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
 
                BindData();
                FillCapctha();
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_id"] != null)
                    {
                        UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                        Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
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

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            //string userversion = Request.Browser.Version;
            //string userbrower = Request.Browser.Browser;
            //string version = userbrower + " " + userversion;
            string UserAgent = string.Empty;
            HttpRequest req = System.Web.HttpContext.Current.Request;
            UserAgent = req.Browser.Browser;
            Session["user"] = UserAgent;
            string IP = Request.UserHostAddress;
            Session["IP"] = IP;
            attempts = Convert.ToInt32(ViewState["attempts"]);

            #region Security

            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    lbl_attempt.Text = "Invalid Captcha!";
                    lbl_attempt.Visible = true;

                    FillCapctha();
                    return;
                }
            }

            #endregion
            var username = AESEncrytDecry.DecryptStringAES(HDusername.Value);
            var password = AESEncrytDecry.DecryptStringAES(HDPassword.Value);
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
                if (dsuser.Tables.Count > 0)
                {
                    if (dsuser.Tables[0].Rows.Count > 0)
                    {
                        attempts = Convert.ToInt32(dsuser.Tables[0].Rows[0]["attemptcount"]);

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
                                    if (ds.Tables[0].Rows[0]["IsValidate"].ToString() == "N")
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Your Email ID is not Validated');", true);
                                        return;
                                    }


                                    UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_id"].ToString(), "IN");
                                    Response.Cookies["login_id"].Value = ds.Tables[0].Rows[0]["login_id"].ToString();
                                    Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(30);

                                    string set = objapp.App_InitialiseLogin_UserCount(username.ToString());

                                    Session["Unique_Reg_Id"] = ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                                    Session["login_id"] = ds.Tables[0].Rows[0]["login_id"].ToString();
                                    Session["reg_id"] = ds.Tables[0].Rows[0]["reg_id"].ToString();
                                    string guid = Guid.NewGuid().ToString();
                                    Session["AuthToken"] = guid;
                                    Session["web_version"] = UserAgent;
                                    Session["IpAddress"] = IP;
                                    // now create a new cookie with this guid value
                                    Response.Cookies.Add(new HttpCookie("AuthToken", guid));

                                    //if (!string.IsNullOrEmpty(Request.QueryString["msg"]))
                                    //{
                                    //    if (Request.QueryString["msg"] == "e")
                                    //    {
                                    //        Response.Redirect("Executive-Opportunities.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()), false);
                                    //    }
                                    //    else
                                    //    {
                                    //        Response.Redirect("NonExecutive-Opportunities.aspx?reg_id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_id"].ToString()), false);
                                    //    }
                                    //}
                                    //else
                                    //{
                                        Response.Redirect("Dashboard.aspx", false);
                                        return;
                                    //}
                                    //return;
                                }
                                else
                                {
                                    //txt_login_verify_code.Text = CreateRandomtext(4);
                                    //Session["captcha"] = txt_login_verify_code.Text;
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Your Email ID is not Validated');", true);
                                    //return;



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
                                        lbl_attempt.Text = "User Name or Password is wrong, " + (5 - attempts) + " attempts left.";
                                    }

                                }

                                lbl_attempt.ForeColor = Color.Red;

                                FillCapctha();

                            }
                            #endregion
                        }
                    }
                    else
                    {
                        FillCapctha();

                        lbl_attempt.Text = "Invalid Username Password";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
                    }
                }
                else
                {
                    FillCapctha();

                    lbl_attempt.Text = "Invalid Username Password";
                    lbl_attempt.ForeColor = Color.Red;
                    lbl_attempt.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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

    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objapp.App_User_checklogin_JobPortal(loginId, loginstatus);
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

    void FillCapctha()
    {
        try
        {
            txt_login_verify.Text = string.Empty;
            Random random = new Random();
            string combination = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            string numeric_combination = "0123456789@#";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 3; i++)
            {
                captcha.Append(combination[random.Next(combination.Length)]);
                captcha.Append(numeric_combination[random.Next(numeric_combination.Length)]);
            }
            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }
}