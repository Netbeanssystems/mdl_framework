using System;
using System.Web.UI;
using System.Web.Configuration;
using System.Configuration;
using Com.MDL.Services;
using System.Web.UI.WebControls;
using System.Data;
using System.Web;

public partial class EmployeePortal_Employee : System.Web.UI.MasterPage
{
    LoginStatus objlogin = new LoginStatus();

    protected void Page_Load(object sender, EventArgs e)
    {
		 Page.ClientScript.RegisterStartupScript(
     this.GetType(),
     "SessionExpireAlert",
     "setSessionTimeout(" + (Session.Timeout * 60) + ");",
     true
 );
     //   checkcookie();
    }

    // new code by rohit 0219
    public void checkcookie()
    {
        try
        {
            HttpBrowserCapabilities objBrwInfo = Request.Browser;

            string key = "";
            key = Request.Cookies["Tax"].Values["keys"].ToString();
            string portal = Session["portal"].ToString();
            if (!string.IsNullOrEmpty(key) || portal != "")
            {
                DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key, portal);

                if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
                {
                    Session.Abandon();
                    Response.Redirect("Login.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
        catch
        {
            Response.Redirect("Login.aspx");
        }
    }
    // new code by rohit 0219


    private void checkSession()
    {
        try
        {
            Session["Reset"] = true;
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~/Web.Config");
            SessionStateSection section = (SessionStateSection)config.GetSection("system.web/sessionState");
            int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SessionAlert", "SessionExpireAlert(" + timeout + ");", true);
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
}