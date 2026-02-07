using System;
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

public partial class control_index : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_vendor_id"] != null)
                    {
                        UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_vendor_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                        Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(-1);
                    }
                }

                FillCapctha();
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
            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    txt_username.Text = "";
                    txt_password.Text = "";

                    error_log.Visible = true;
                    lbl_error_log.Text = "Invalid Captcha!";

                    FillCapctha();
                    return;
                }
            }
            #endregion

            var username = AESEncrytDecry.DecryptStringAES(HDusername.Value);
            var password = AESEncrytDecry.DecryptStringAES(HDPassword.Value);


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
                if (dsVendor.Tables.Count > 0)
                {
                    if (dsVendor.Tables[0].Rows.Count > 0)
                    {
                        int attempts = Convert.ToInt32(dsVendor.Tables[0].Rows[0]["attemptcount"]);
                        if (dsVendor.Tables[0].Rows[0]["islocked"].ToString() == "Y")
                        {
                            lbl_error_log.Text = "Your account is already locked";
                            lbl_error_log.Visible = true;
                        }
                        else
                        {
                            #region 
                            ds = objuser.Getlogin(username.ToString(), password.ToString());
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                if (password == ds.Tables[0].Rows[0]["login_pass"].ToString())
                                {
                                    if (ds.Tables[0].Rows[0]["login_del_sts"].ToString() == "N")
                                    {
                                        if (ds.Tables[0].Rows[0]["login_sts"].ToString() == "APP")
                                        {

                                            string strlogin = CheckLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                            if (strlogin == "Y")
                                            {
                                                FillCapctha();
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                                return;
                                            }
                                            else
                                            {
                                                UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString(), "IN");
                                                Response.Cookies["login_vendor_id"].Value = ds.Tables[0].Rows[0]["login_vendor_id"].ToString();
                                                Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(30);

                                                Session["Admin_id"] = ds.Tables[0].Rows[0]["login_vendor_id"].ToString();
                                                Session["login_user_cat"] = ds.Tables[0].Rows[0]["login_user_cat"].ToString();
                                                int count = Convert.ToInt32(ds.Tables[0].Rows[0]["login_count"].ToString());
                                                count++;
                                                object[] update = new object[3];
                                                update[0] = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                update[1] = DateTime.Now.ToString();
                                                update[2] = count;
                                                string msg = objuser.Update_login(update);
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
                                    empty_text_box();
                                    error_log.Visible = true;
                                    lbl_error_log.Text = MessageModel.Invalid_user;
                                }
                            }
                            else
                            {

                                FillCapctha();
                                empty_text_box();

                                //Add code

                                string strquery = string.Empty;
                                if (attempts > 4)
                                {
                                    strquery = objuser.Lock_Vendor(attempts.ToString(), username.ToString(), password.ToString());
                                    lbl_error_log.Text = "You Reached Maximum Attempts. Your account has been locked";
                                }
                                else
                                {
                                    attempts = attempts + 1;
                                    ViewState["attempts"] = attempts;
                                    strquery = objuser.SetCountOf_Vendor_Attempt(attempts.ToString(), username.ToString());
                                    if (attempts == 5)
                                    {
                                        // islock='Y'
                                        strquery = objuser.Lock_Vendor(attempts.ToString(), username.ToString(), password.ToString());
                                        lbl_error_log.Text = "Your Account Locked";
                                    }
                                    else
                                    {
                                        lbl_error_log.Text = "User Name or Password is wrong, " + (5 - attempts) + " attempts left.";
                                    }

                                }



                            }

                            #endregion
                        }

                    }
                    else
                    {
                        FillCapctha();

                        lbl_error_log.Text = "Invalid Username Password";
                        lbl_error_log.Visible = true;
                    }
                }
                else
                {
                    FillCapctha();

                    lbl_error_log.Text = "Invalid Username Password";
                    lbl_error_log.Visible = true;
                }


            }
        }
        catch (Exception ex)
        {
          vendor.ErrorLog(ex.Message, ex.StackTrace);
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


    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_VendorPortal(loginId, loginstatus);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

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

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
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
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

    }

}
