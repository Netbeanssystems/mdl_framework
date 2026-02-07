using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class EmployeePortal_Logout : EmployeePortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User objJobUser = new Job_User();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] == null && Session["Employee_Id"] == null)
            {
                if (Request.Cookies["login_id"] != null)
                {
                    Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                }
            }
            else
            {
                Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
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
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}