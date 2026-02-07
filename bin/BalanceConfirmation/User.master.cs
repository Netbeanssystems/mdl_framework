using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using Com.MDL.Services;
using System.Web.Configuration;
using System.Configuration;


public partial class BalanceConfirmation_User : System.Web.UI.MasterPage
{
    IJob_User obj_JobUser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            checkSession();
            if (Session["Vendor_Id"] == null && Session["Vendor_Code"] == null)
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Login.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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
            showError(ex.ToString());
        }
    }


    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}
