using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;

public partial class MDLApprentice_control_Logout : System.Web.UI.Page
{
    #region Object Initialization

    jobportal objdal = new jobportal();
    IApp_AdminLogin objlogin = new App_AdminLogin();

    #endregion

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if ((Session["Id"] == null) || (Session["User_id"] == null))
            {
                if (Request.Cookies["Id"] != null)
                {
                    //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                }
            }
            else
            {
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

    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            //loginStat = objlogin.App_Admin_checklogin_JobPortal(loginId, "OUT");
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