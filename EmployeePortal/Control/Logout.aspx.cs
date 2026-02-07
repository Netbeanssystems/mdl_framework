using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;

public partial class EmployeePortal_Control_Logout : System.Web.UI.Page
{
    #region Object Initialization
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objlogin = new Employee_Admin();
    LoginStatus objloginn = new LoginStatus();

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
                    //new code
                    UpdateLoginStatuslogin("", "OUT", "");
                    Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    // new code

                    //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    //Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                }
            }
            else
            {
                // new code
                UpdateLoginStatuslogin(Session["Id"].ToString(), "OUT", "");
               // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                // new code

                //UpdateLoginStatuslogin(Session["Id"].ToString(), "OUT");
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
            loginStat = objloginn.User_checklogin_JobPortal(loginId, "OUT", "", "", Session["portal"].ToString());
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    // new code by rohit 0219
    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        loginStat = objlogin.Employee_Admin_checklogin(loginId, "OUT");
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    #endregion

    #region Common Functions

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion
}