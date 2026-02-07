using System;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using Microsoft.Security.Application;
using System.Text;

public partial class BalanceConfirmation_Control_ChangePassword : Online_BCSAdminSession
{
    #region Object Initialization
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    //IApp_AdminLogin objlogin = new App_AdminLogin();
    SHA512Helper sHA512Helper = new SHA512Helper();
    int rand;

    static byte[] salt = null;
    string saltstr = "";
    static string tyy = "";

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
            if (!IsPostBack)
            {
                if (Session["rand"] == null)
                {
                    rand = sHA512Helper.RandomNumber(999999999, 3567532);
                    Session["rand"] = rand;
                }
            }
            #endregion
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (Session["User_id"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion
    //[System.Web.Services.WebMethod]
    //public static string GetHashedOnly(string p)
    //{
    //    SHA512Helper sHA512Helper2d = new SHA512Helper();

    //    byte[] pbytes = Encoding.UTF8.GetBytes(p);

    //    byte[] hashBytes = sHA512Helper2d.ComputeSha512Hash(pbytes);

    //    string str = Convert.ToBase64String(hashBytes);

    //    return Convert.ToBase64String(hashBytes);

      


    //}
    #region Button Click Events

    protected void btn_submit_Click(object sender, EventArgs e)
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
            object[] UpdatePassword = new object[5];
            UpdatePassword[0] = Session["Id"].ToString();
            UpdatePassword[1] = HDOldPassword.Value;
            UpdatePassword[2] = HDNewPassword.Value;
            UpdatePassword[3] = IpAddress();
            string Success = objBCS.Online_BCS_ChangePassword(UpdatePassword);
            if (Success == "1")
            {
                clear();
                lbl_message.Text = "Password Changed Successfully";
                lbl_message.ForeColor = Color.Maroon;
                lbl_message.Visible = true;

            }
            else if (Success == "2")
            {
                lbl_message.Text = "Old Password Incorrect. please try again.";
                lbl_message.ForeColor = Color.Maroon;
                lbl_message.Visible = true;
            }
            else
            {
                lbl_message.Text = "Password must be different than last five password";
                lbl_message.ForeColor = Color.Maroon;
                lbl_message.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    #endregion

    #region Clear Data

    private void clear()
    {
        try
        {
            txt_old_pass.Text = string.Empty;
            txt_new_pass.Text = string.Empty;
            txt_con_pass.Text = string.Empty;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    #endregion

    #region Common Functions

    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion
    //public string xssFilter(string str)
    //{
    //    return Encoder.HtmlEncode(str);
    //}
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
}