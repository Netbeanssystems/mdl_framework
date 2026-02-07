using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class EmployeePortal_Control_Logout : System.Web.UI.Page
{
    #region Object Initialization
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objlogin = new Employee_Admin();
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if ((Session["Id"] == null) || (Session["User_id"] == null) || (Session["Login_cat"] == null))
            {
                if (Request.Cookies["Id"] != null)
                {
                    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                }
            }
            else
            {
                UpdateLoginStatuslogin(Session["Id"].ToString(), "OUT");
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
    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.Employee_Admin_checklogin(loginId, "OUT");
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

#endregion

    #region Common Functions

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion
}