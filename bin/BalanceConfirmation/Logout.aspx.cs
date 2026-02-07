using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class BalanceConfirmation_Logout : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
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