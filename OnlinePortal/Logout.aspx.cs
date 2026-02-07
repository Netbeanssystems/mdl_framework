using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class OnlinePortal_Logout : OnlinePortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User objJobUser = new Job_User();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] == null && Session["Employee_Id"] == null)
            {
                if (Session["Employee_Id"] != null)
                {
                    //new code by rohit 0218
                    UpdateLoginStatuslogin(Session["Employee_Id"].ToString().Trim().Replace("'", "''"), "OUT", "");
                    
                    //new code by rohit 0218
                    // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                }
            }
            else
            {
                // new code by rohit 0218
                UpdateLoginStatuslogin(Session["login_id"].ToString(), "OUT", "");
                //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                // new code by rohit 0218
                //  Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
            }
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }
        catch (Exception ex)
        {
            Response.Redirect("Login.aspx", false);
            showError(ex.ToString());
        }
    }


    // new code by rohit 0219
    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, "OUT", "", "", Session["portal"].ToString());
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    // new code by rohit 0219
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}