using System;
using System.Web.UI;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Configuration;
using System.Web.Configuration;
public partial class control_MasterPage : System.Web.UI.MasterPage
{
    vendor vendor = new vendor();
    DataSet ds = new DataSet();
    IUserModel objuser = new UserModel();
    IMasters objmaster = new Masters_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                checkSession();

                if (Session.Count == 0)
                {
                    Response.Redirect("Logout.aspx", false);
                    return;
                }
                if (Session["login_user_cat"] == null)
                {
                    Response.Redirect("Logout.aspx", false);
                    return;
                }
                Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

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
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
     

}
