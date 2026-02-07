using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;
using System.IO;

public partial class control_Logout : Session
{
    LoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();

            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
            }

            if (Request.Cookies["AuthToken"] != null)
            {
                Response.Cookies["AuthToken"].Value = string.Empty;
                Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
            }
            //new code
            UpdateLoginStatuslogin(Session["Login_id"].ToString().Trim().Replace("'", "''"), "OUT", "");
           // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
            // new code

            Response.Redirect("Login.aspx", false);
        }
        catch (Exception ex)
        {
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

            Response.Redirect("Login.aspx", false);
        }
    // new code by rohit 0219

	}
    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}