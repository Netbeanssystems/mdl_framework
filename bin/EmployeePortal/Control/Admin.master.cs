using System;
using System.Web.UI;
using System.Web.Configuration;
using System.Configuration;
using Com.MDL.Services;

public partial class EmployeePortal_Control_Admin : System.Web.UI.MasterPage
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
            else if (Session["Login_cat"].ToString().Trim() == "PF")
            {
                divPf.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "HR")
            {
                divHr.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "PAYROLL")
            {
                divPayroll.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "HRSBC")
            {
                divHrsbc.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "OTHER")
            {
                divOther.Visible = true;
            }
            else
            {
                Response.Redirect("Logout.aspx", false);
            }
        }
        else
        {
            Response.Redirect("Login.aspx");
        }

        //if (Session["User_id"] == null || (Session["Login_cat"] == null))
        //{
        //    Response.Redirect("Logout.aspx", false);
        //    return;
        //}
        //else
        //{
        //    if (Session["Login_cat"].ToString().Trim() != "ADMIN")
        //    {
        //        Response.Redirect("Logout.aspx", false);
        //        return;
        //    }
        //}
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
