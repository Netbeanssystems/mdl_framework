using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

/// <summary>
/// Summary description for JobPortalUserSession
/// </summary>
public class JobPortalUserSession : System.Web.UI.Page
{

    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Init(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        if (Session["login_id"] == null)
        {
            if (Request.Cookies["login_id"] != null)
            {
                UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
            }
            Response.Redirect("Login.aspx", false);
        }
    }
    //new code
    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, "OUT","","","");
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //new code

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

}