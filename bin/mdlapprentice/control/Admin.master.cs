using System;
using System.Web.UI;
using System.Web.Configuration;
using System.Configuration;
using Com.MDL.Services;
public partial class MDLJobPortal2016_control_Admin : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        checkSession();
        if (Session["Login_cat"] != null)
        {
            if (Session["Login_cat"].ToString().Trim() == "ADMIN")
            {
                divAdmin.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "HR")
            {
                divHRAdmin.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "TECH")
            {
                divTechAdmin.Visible = true;
            }
            else
            {
                Response.Redirect("Logout.aspx", false);
            }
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
