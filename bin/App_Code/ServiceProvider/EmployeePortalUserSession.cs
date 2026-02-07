using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for EmployeePortalAdminSession
/// </summary>
public class EmployeePortalUserSession : System.Web.UI.Page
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

        if (Session["Employee_Id"] == null)
        {            
            Response.Redirect("Logout.aspx", false);
        }
    }
}