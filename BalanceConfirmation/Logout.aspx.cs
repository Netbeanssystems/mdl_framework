using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;

public partial class BalanceConfirmation_Logout : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    ILoginStatus objlogin = new LoginStatus();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Vendor_Id"] == null)
            {
                if (Request.Cookies["Vendor_Id"] != null)
                {
                    //new code by rohit 0218
                    UpdateLoginStatuslogin(Session["Vendor_Id"].ToString().Trim().Replace("'", "''"), "OUT", "");
                   // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    //new code by rohit 0218
                }
            }
            else
            {
                // new code by rohit 0218
                UpdateLoginStatuslogin(Session["Vendor_Id"].ToString(), "OUT", "");
              //  Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                // new code by rohit 0218
            }
            Session.Clear();
            Session.Abandon();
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
        }
    }
    // new code by rohit 0219

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}