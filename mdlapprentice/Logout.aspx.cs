using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLJobPortal2016_Logout : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    ILoginStatus objlogin = new LoginStatus();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
		    Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            if (Session["login_id"] == null)
            {
               // if (Request.Cookies["login_id"] != null)
                //{
                    //new code by rohit 0218
                  //  UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "");
					
					     UpdateLoginStatuslogin( "", "OUT", "");
					
                   // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    //new code by rohit 0218


                    //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
               // }
            }
            else
            {
                //new code by rohit 0218
                UpdateLoginStatuslogin(Session["Id"].ToString(), "OUT", "");
               // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                //new code by rohit 0218

                //UpdateLoginStatuslogin(Session["login_id"].ToString(), "OUT");
                //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
            }
            Response.Redirect("login.aspx", false);
        }
        catch (Exception ex)
        {
            Response.Redirect("login.aspx", false);

            showError(ex.ToString());
        }
    }

    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        loginStat = objApp.App_User_checklogin_JobPortal(loginId, "OUT");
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}