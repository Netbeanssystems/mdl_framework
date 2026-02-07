using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class Control_logout : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if ((Session["Id"] == null) || (Session["User_id"] == null))
            {
                if (Request.Cookies["Id"] != null)
                {
                    //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    //Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);

                    //new code
                    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "");
                   // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    // new code
                }
            }
            else
            {
                //UpdateLoginStatuslogin(Session["Id"].ToString(), "OUT");
                // new code
                UpdateLoginStatuslogin(Session["Id"].ToString(), "OUT", "");
               // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                // new code
            }
            Session.Clear();
            Session.Abandon();
            Response.Redirect("login.aspx",false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        loginStat = objlogin.Admin_checklogin_JobPortal(loginId, "OUT");
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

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
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
}
