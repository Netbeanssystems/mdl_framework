using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Online_BCSAdminSession
/// </summary>
public class Online_BCSAdminSession: System.Web.UI.Page
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    private bool _logoutVisible;
    public bool LogoutVisible
    {
        get
        {
            return _logoutVisible;
        }
    }
    protected void Page_Init(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        if ((Session["Id"] == null) || (Session["User_id"] == null))
        {
            if (Request.Cookies["Id"] != null)
            {
                UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
            }

            Response.Redirect("LogOut.aspx", false);
        }
    }

    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objBCS.Online_BCS_Admin_checklogin(loginId, "OUT");
        }
        catch (Exception ex)
        {
            jobportal.writeLog(ex.ToString(), Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
        }
    }

}