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


public partial class Admin_Login : System.Web.UI.Page
{
    #region Object Initialization
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    ILoginStatus objloginn = new LoginStatus();
    SHA512Helper sHA512Helper = new SHA512Helper(); //akash
    string str = "";
    int attempts;
    HttpCookie myCookie;
    //static byte[] salt = null; //akash
    //string saltstr = ""; //akash
    static readonly string securityCode = "mysaltkey";
    int rand; //akash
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
                ClearSession();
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
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["Id"] != null)
                    {
                        //new code by rohit 0218
                        // UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                        UpdateLoginStatuslogin(Session["Vendor_Id"].ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                        //new code by rohit 0218
                        //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                        // Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    #endregion

    #region Button Click Event

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            //if (Page.IsValid)
            //{
            //}
            string UserAgent = string.Empty;
            HttpRequest req = System.Web.HttpContext.Current.Request;
            UserAgent = req.Browser.Browser;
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
            Response.Cookies.Add(myCookie);
            //cookie
            string brower = objBrwInfo.Browser;
            Session["brower"] = brower;
            Session["portal"] = "BalancedAdmin";
            Session["ip"] = userip;
            //new code by rohit 0218


            if (Session["captcha"] != null)
            {
                //if (Session["captcha"].ToString() != txt_login_verify.Text)
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
                {
                    txt_username.Text = "";
                    txt_password.Text = "";

                    lbl_message.Text = "Invalid Captcha!";
                    lbl_message.Visible = true;
                    lbl_attempt.Visible = false;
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
                DataSet dsAdmin = objBCS.Online_BCS_Job_Get_Admin_Login_Info(username.ToString());
                if (dsAdmin.Tables.Count > 0)
                {

                    DataSet ds = objBCS.Online_BCS_GetAdminloginBalanceConfirmation(username.ToString(), password.ToString());
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            // string text = sHA512Helper.GethashString(ds.Tables[0].Rows[0]["Password_login"].ToString(), salt);
                            string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["Password_login"].ToString()); //akash
                            if (text == password)
                            {

                                int attempts = objonlineportal.CheckAttempt(username.ToString(), "BalanceConfirmation-Admin", "12");

                                if (attempts < 5)
                                {
                                    string strlogin = CheckLoginStatuslogin(username, password);
                                    if (strlogin == "Y")
                                    {
                                        FillCaptcha();
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                        return;
                                    }
                                    else
                                    {
                                        //new code by rohit 0218
                                        UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "BalancedAdmin");
                                        //new code by rohit 0218

                                        //UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Id"].ToString(), "IN");
                                        //Response.Cookies["Id"].Value = ds.Tables[0].Rows[0]["Id"].ToString();
                                        //Response.Cookies["Id"].Expires = DateTime.Now.AddDays(30);
                                        Session["Id"] = ds.Tables[0].Rows[0]["Id"].ToString();
                                        Session["User_id"] = ds.Tables[0].Rows[0]["Username"].ToString();
                                        Session["Login_count"] = ds.Tables[0].Rows[0]["Login_count"].ToString();
                                        Session["Employee_Id"] = ds.Tables[0].Rows[0]["Employee_Id"].ToString();
                                        Session["IsExecutive"] = ds.Tables[0].Rows[0]["IsExecutive"].ToString();
                                        Session["Login_cat"] = ds.Tables[0].Rows[0]["Login_cat"].ToString();
                                        int count = Convert.ToInt32(ds.Tables[0].Rows[0]["Login_count"]);
                                        count++;

                                        object[] Data = new object[2];
                                        Data[0] = Session["Id"].ToString();
                                        Data[1] = count.ToString();
                                        string succcess = objBCS.Online_BCS_Update_BCS_mst_login(Data);

                                        Session["Attempt_Count"] = "";
                                        string set = objBCS.Online_BCS_Initialise_Admin_Count(username.ToString());
                                        Response.Redirect("PaymentDetail.aspx", false);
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
                                string resp = objonlineportal.UpdAttempt(username.ToString(), "BalanceConfirmation-Admin", "11");
                                lbl_attempt.Text = resp;
                                txt_login_verify.Text = string.Empty;
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }

                        }
                        else
                        {
                            FillCaptcha();
                            lbl_attempt.Text = "Please enter valid credentials";
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }
                    }
                    else
                    {
                        FillCaptcha();
                        lbl_attempt.Text = "Please enter valid credentials";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
                    }
                }
                txt_username.Text = "";
                txt_password.Text = "";
                //}


            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        FillCaptcha();
        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;
    }

    #endregion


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
    //new Code by rohit 0218
    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        loginStat = objBCS.Online_BCS_Admin_checklogin(loginId, loginstatus);
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    private string CheckLoginStatuslogin(string username, string password)
    {
        string loginStat = "";
        try
        {
            loginStat = objBCS.Online_BCS_Admin_GetloginStatus(username, password);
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
        //Response.Write(error.ToString());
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
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }

    protected void imgrefress_Click1(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    private void ClearSession()
    {
        Session.Remove("Id");
        Session.Remove("User_id");
        Session.Remove("Login_count");
        Session.Remove("Login_cat");
    }
}