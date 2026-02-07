using System;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;
using ClientsideEncryption;
using Microsoft.Security.Application;
using System.Text;

public partial class OnlinePortal_Control_Login : System.Web.UI.Page
{

    #region Object Initialization

    jobportal objdal = new jobportal();
    IOnline_AdminLogin objlogin = new Online_AdminLogin();
    string str = "";
    int attempts;

    #endregion

    #region Page Load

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
                //Session.Clear();
                //Session.Abandon();
                //txt_login_verify_code.Text = CreateRandomtext(4);
                //Session["captcha"] = txt_login_verify_code.Text;

                ClearSession();
                FillCapctha();
                if (Request.QueryString["s"] != null)
                {
                    //if (Request.Cookies["Id"] != null)
                    //{
                    //    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    //    Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                    //}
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

    #endregion

    #region Button Click Event

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
 

                #region Security
                if (Session["captcha"] != null)
                {
                    if (Session["captcha"].ToString() != txt_login_verify.Text)
                    {
                        txt_username.Text = "";
                        txt_password.Text = "";
                        lbl_message.Text = "Invalid Captcha!";
                        lbl_message.Visible = true;
                        //txt_login_verify_code.Text = CreateRandomtext(4);
                        //Session["captcha"] = txt_login_verify_code.Text;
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
                    DataSet dsAdmin = objlogin.Online_Get_Admin_Login_Info(username.ToString());
                    if (dsAdmin.Tables.Count > 0)
                    {
                        if (dsAdmin.Tables[0].Rows.Count > 0)
                        {
                            attempts = Convert.ToInt32(dsAdmin.Tables[0].Rows[0]["Attempt_Count"]);
                            if (dsAdmin.Tables[0].Rows[0]["islocked"].ToString() == "Y")
                            {
                                lbl_attempt.Text = "Your account is already locked";
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }
                            else
                            {
                                DataSet ds = objlogin.Online_Get_Admin_Login_Detail(username.ToString(), password.ToString());
                                if (ds.Tables.Count > 0)
                                {
                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        string strlogin = CheckLoginStatuslogin(username, password);
                                        if (strlogin == "Y")
                                        {
                                            FillCapctha();
                                            //txt_login_verify_code.Text = CreateRandomtext(4);
                                            //Session["captcha"] = txt_login_verify_code.Text;
                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                            return;
                                        }
                                        else
                                        {
                                            UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Id"].ToString(), "IN");
                                            //Response.Cookies["Id"].Value = ds.Tables[0].Rows[0]["Id"].ToString();
                                            //Response.Cookies["Id"].Expires = DateTime.Now.AddDays(30);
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
                                            string succcess = objlogin.Online_Updatetbl_login(Data);
                                            Session["Attempt_Count"] = "";
                                            string set = objlogin.Online_Initialise_Admin_Count(username.ToString());
                                            if (ds.Tables[0].Rows[0]["Login_cat"].ToString().Trim()== "ADMIN")
                                            {
                                                Response.Redirect("Employee_List.aspx", false);
                                            }
                                            else
                                            {
                                                Response.Redirect("Dashboard.aspx", false);
                                            }
                                           
                                        }
                                    }
                                    else
                                    {
                                        string strquery = string.Empty;
                                        if (attempts > 4)
                                        {
                                            strquery = objlogin.Online_Lock_Admin(attempts.ToString(), username.ToString());
                                            lbl_attempt.Text = "You Reached Maximum Attempts. Your account has been locked";
                                        }
                                        else
                                        {
                                            attempts = attempts + 1;
                                            ViewState["attempts"] = attempts;
                                            strquery = objlogin.Online_SetCountOf_Admin_Attempt(attempts.ToString(), username.ToString());
                                            if (attempts == 5)
                                            {
                                                strquery = objlogin.Online_Lock_Admin(attempts.ToString(), username.ToString());
                                                lbl_attempt.Text = "Your Account Locked";
                                            }
                                            else
                                            {
                                                lbl_attempt.Text = "User Name or Password is wrong, " + (5 - attempts) + " attempts left.";
                                            }

                                            lbl_message.Text = "";
                                        }
                                        lbl_attempt.ForeColor = Color.Red;
                                        FillCapctha();
                                        txt_login_verify.Text = string.Empty;
                                        //txt_login_verify_code.Text = CreateRandomtext(4);
                                        //Session["captcha"] = txt_login_verify_code.Text;
                                    }
                                }
                            }
                        }
                        else
                        {
                            FillCapctha();
                            //txt_login_verify_code.Text = CreateRandomtext(4);
                            //Session["captcha"] = txt_login_verify_code.Text;
                            lbl_attempt.Text = "Invalid Username Password";
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }
                    }
                    else
                    {
                        //txt_login_verify_code.Text = CreateRandomtext(4);
                        //Session["captcha"] = txt_login_verify_code.Text;
                        FillCapctha();
                        lbl_attempt.Text = "Invalid Username Password";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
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

    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.Online_Admin_checklogin_JobPortal(loginId, loginstatus);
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
            loginStat = objlogin.Online_Admin_GetloginStatus_JobPortal(username, password);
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

    protected void ImgbtnRefresh_Click(object sender, EventArgs e)
    {
        FillCapctha();
    }
    void FillCapctha()
    {
        try
        {
            txt_login_verify.Text = string.Empty;
            Random random = new Random();
            string combination = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numeric_combination = "0123456789";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 3; i++)
            {
                captcha.Append(combination[random.Next(combination.Length)]);
                captcha.Append(numeric_combination[random.Next(numeric_combination.Length)]);
            }

            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        }
        catch
        {
            throw;
        }

    }

    private void ClearSession()
    {
        Session.Remove("Id");
        Session.Remove("User_id");
        Session.Remove("Login_count");
        Session.Remove("IsExecutive");
        Session.Remove("Login_cat");
    }
}