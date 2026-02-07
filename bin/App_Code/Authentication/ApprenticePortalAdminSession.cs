using System;
using System.Collections.Generic;
using System.Linq;
using System.Web; 
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;


/// <summary>
/// Summary description for ApprenticePortalAdminSession
/// </summary>
public class ApprenticePortalAdminSession : System.Web.UI.Page
{
    IApp_AdminLogin objlogin = new App_AdminLogin();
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
            loginStat = objlogin.App_Admin_checklogin_ApprenticePortal(loginId, "OUT");
        }
        catch (Exception ex)
        {
            jobportal.writeLog(ex.ToString(), Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
        }
    }

}