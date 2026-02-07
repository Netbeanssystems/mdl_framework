using System;
using System.Data;
using System.Web.Security;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.UI;

/// <summary>
/// Summary description for VendorPortalUserSession
/// </summary>
public class VendorPortalUserSession : System.Web.UI.Page
{
    ILoginStatus objlogin = new LoginStatus();

    protected void Page_Init(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        if (Session["login_vendor_id"] == null)
        {
            if (Request.Cookies["login_vendor_id"] != null)
            {
                UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_vendor_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(-1);
            }
            Response.Redirect("index.aspx", false);
        }
    }
    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_VendorPortal(loginId, "OUT");
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}