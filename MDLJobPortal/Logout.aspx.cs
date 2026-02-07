using System;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLJobPortal2016_Logout : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_User objJobUser = new Job_User();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["login_id"] == null)
            {
                if (Request.Cookies["login_id"] != null)
                {
                    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_id"].Value).ToString().Trim().Replace("'", "''"), "OUT","");
                   // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                }
               
            }
            else
            {
                UpdateLoginStatuslogin(Session["login_id"].ToString(), "OUT","");
               // Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
            }
            Session.Clear();
            Session.Abandon();
            Response.Redirect("login.aspx", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void UpdateLoginStatuslogin(string loginId, string loginstatus,string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, "OUT" ,"","",Session["portal"].ToString());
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