using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for OnlinePortalUserSession
/// </summary>
public class OnlinePortalUserSession : System.Web.UI.Page
{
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

        if (Session["reg_id"] == null || Session["Employee_Id"] == null)
        {
            if (Request.Cookies["Id"] != null)
            {
                //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
            }
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Logout.aspx", false);
        }
    }
}