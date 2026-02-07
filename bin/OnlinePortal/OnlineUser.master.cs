using System;
using System.Web.UI;
using ServiceProvider;
using Com.MDL.Services;
using System.Web.Configuration;
using System.Configuration;
public partial class OnlinePortal_OnlineUser : System.Web.UI.MasterPage
{
    IJob_User obj_JobUser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            checkSession();
            if (Session["Employee_Id"] != null)
            {

            }
            else
            {
                Response.Redirect("Logout.aspx");
            }

            if (Session["Is_password_change_sts"].ToString() == "Y")
            {
                div_menu.Visible = true;
            }
            else
            {
                string fileName = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string[] Pagename = fileName.Split('.');
                string page = Pagename[0].ToString();
                if (page.ToLower()== "changepassword" || page.ToLower()== "contact_us")
                {

                }
                else
                {
                    Response.Redirect("Logout.aspx", false);
                }

                div_menuforget.Visible = true;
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
