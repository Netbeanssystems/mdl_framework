using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for AdminPage
/// </summary>
public class AdminPage : System.Web.UI.Page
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
        // Checking admin authentication
        //if (Session["UserID"] == null)
        //{
        //    _logoutVisible = false;
        //    string url = ConfigurationManager.AppSettings["Projecturl"].ToString() + "index.aspx";
        //    Response.Redirect(url, true);
        //}
        //else
        //    _logoutVisible = true;
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
        if ((Session["Admin_id"] == null) || (Session["login_user_cat"] == null))
        {
            //string url = HttpContext.Current.Request.Url.AbsoluteUri;
            //Response.Redirect("../Control/Login.aspx?url=" + url, true);
            Response.Redirect("index.aspx", false);
        }
    }
}
