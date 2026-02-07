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
using System.Linq;
using static System.Net.WebRequestMethods;
using System.Net;

public partial class MDLJobPortal2016_Login : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
    IJob_User objJobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    ILoginStatus objlogin = new LoginStatus();
    string str = "";
    int attempts;
    HttpCookie myCookie;
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            txtUserName.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
                //DataSet ds1 = CheckLoggedInCookie();
                //if (ds1.Tables.Count != 0)
                //{
                //    if (ds1.Tables[0].Rows.Count > 0)
                //    {
                //        if (ds1.Tables[0].Rows[0]["keys"].ToString() == Request.Cookies["Tax"].Values["keys"].ToString())
                //        {
                //            Session["Unique_Reg_Id"] = ds1.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                //            Session["login_id"] = ds1.Tables[0].Rows[0]["login_id"].ToString();
                //            Session["reg_id"] = ds1.Tables[0].Rows[0]["reg_id"].ToString();

                //            Response.Redirect("Dashboard.aspx");
                //        }
                //    }
                //}


                BindData();

                FillCapctha();


                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_id"] != null)
                    {
                        UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "","");
                        Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    }
                }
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

        //int loggedin = 0;

        if (key != null && key != "")
        {
            ds = objJobUser.CheckLoggedInCookie(key);

            //loggedin = Convert.ToInt32(ds.Tables[0].Rows[0]["logged"].ToString());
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

            attempts = Convert.ToInt32(ViewState["attempts"]);

            #region Security
            //     UpdateLoginStatuslogin( , "IN");
            // if (ds.Tables[0].Rows[0]["flag"].ToString() == "Y") {

            //  WebBrowserName = HttpContext.Current.Request.Browser.Browser;
            HttpBrowserCapabilities objBrwInfo = Request.Browser;
            //cookie
            Guid obj = Guid.NewGuid();
            string userip = Request.UserHostAddress;
            myCookie = new HttpCookie("Tax");
            myCookie.Values["brower"] = lblbrower.Text.ToString();
            myCookie.Values["IP"] = userip;
            myCookie.Values["Keys"] = obj.ToString();
            Response.Cookies.Add(myCookie);
            //cookie
            string brower = lblbrower.Text.ToString();
            Session["brower"] = brower;

            Session["ip"] = userip;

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

            // }


            #endregion
            var username = AESEncrytDecry.DecryptStringAES(HDusername.Value);
            var password = AESEncrytDecry.DecryptStringAES(HDPassword.Value);
            //DataSet  loginfi =  objlogin.User_checklogin_JobPortal(username.ToString(), "L");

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

                                    UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_id"].ToString(), "IN", obj.ToString(), lblbrower.Text.ToString());
                                    Response.Cookies["login_id"].Value = ds.Tables[0].Rows[0]["login_id"].ToString();
                                    Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(30);
                                    string set = objJobUser.InitialiseLogin_UserCount(username.ToString());
                                    Session["Unique_Reg_Id"] = ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                                    Session["login_id"] = ds.Tables[0].Rows[0]["login_id"].ToString();
                                    Session["reg_id"] = ds.Tables[0].Rows[0]["reg_id"].ToString();
                                    string guid = Guid.NewGuid().ToString();
                                    Session["AuthToken"] = guid;
                                    // now create a new cookie with this guid value
                                    Response.Cookies.Add(new HttpCookie("AuthToken", guid));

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
                                        //Response.Redirect("Dashboard.aspx", false);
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
                                //txt_login_verify_code.Text = CreateRandomtext(4);
                                //Session["captcha"] = txt_login_verify_code.Text;
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid Credentials');", true);
                                //return;

                                string strquery = string.Empty;
                                if (attempts > 14)
                                {
                                    strquery = objJobUser.LockUser(attempts.ToString(), username.ToString(), password.ToString());
                                    lbl_attempt.Text = "You Reached Maximum Attempts. Your account has been locked";
                                }
                                else
                                {
                                    attempts = attempts + 1;
                                    ViewState["attempts"] = attempts;
                                    strquery = objJobUser.SetCountOfAttempt(attempts.ToString(), username.ToString());
                                    if (attempts == 15)
                                    {
                                        // islock='Y'
                                        strquery = objJobUser.LockUser(attempts.ToString(), username.ToString(), password.ToString());
                                        lbl_attempt.Text = "Your Account Locked";
                                    }
                                    else
                                    {
                                        lbl_attempt.Text = "User Name or Password is wrong, " + (15 - attempts) + " attempts left.";
                                    }

                                }
                                // strquery = objAdmin.LockUser(attempts.ToString(), username.ToString(), Password.ToString());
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

    //new
    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string keys, string browser)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, loginstatus, keys, browser);

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //new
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

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }


    void FillCapctha()
    {
        try
        {
            txt_login_verify.Text = string.Empty;
            Random ran = new Random();
            int firstNumber = ran.Next(111, 999);
            int secondNumber = ran.Next(1, 99);
            ViewState["spam"] = firstNumber + secondNumber;
            Session["captcha"] = ViewState["spam"];
            lblcaptcha.Text = firstNumber.ToString() + "+" + secondNumber.ToString();

            //if (firstNumber > secondNumber)
            //{
            //    //     int mathss = Math.Sign(firstNumber);
            //    int sym = ran.Next(1, 9);
            //    //string maths = "+-";
            //    //string Random = "";
            //    //for (int i=1; i <=1; i++)
            //    //{
            //    //    int a = ran.Next(2);
            //    //    Random = Random + maths.ElementAt(a);
            //    //}
            //    //int Chan = Convert.ToInt32(Random); 
            //    //int[] ab = { firstNumber, Random, secondNumber };
            //    //if (sym == 1 || sym == 2 || sym == 3 || sym == 4)
            //    //{
            //    //    ViewState["spam"] = firstNumber + secondNumber;
            //    //    lblcaptcha.Text = firstNumber.ToString() + "+" + secondNumber.ToString();
            //    //}
            //    //else
            //    //{
            //    //    ViewState["spam"] = firstNumber - secondNumber;
            //    //    lblcaptcha.Text = firstNumber.ToString() + "-" + secondNumber.ToString();
            //    //}

            //}


            //Random random = new Random();
            //string combination = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //string numeric_combination = "0123456789";
            //StringBuilder captcha = new StringBuilder();
            //for (int i = 0; i < 3; i++)
            //{
            //    captcha.Append(combination[random.Next(combination.Length)]);
            //    captcha.Append(numeric_combination[random.Next(numeric_combination.Length)]);
            //}
            //Session["captcha"] = captcha.ToString();
            //imgCaptcha.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
            // FillCapctha();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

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


}