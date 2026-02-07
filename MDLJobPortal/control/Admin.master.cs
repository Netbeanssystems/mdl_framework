using System;
using System.Web.UI;
using System.Web.Configuration;
using System.Configuration;
using Com.MDL.Services;
using System.Data;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ServiceProvider;

public partial class MDLJobPortal2016_control_Admin : System.Web.UI.MasterPage
{
    ILoginStatus objlogin = new LoginStatus();


    // ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
		 Page.ClientScript.RegisterStartupScript(
     this.GetType(),
     "SessionExpireAlert",
     "setSessionTimeout(" + (Session.Timeout * 60) + ");",
     true
 );
      //  checkcookie();
        // new code by rohit 0219

        checkSession();
        if (Session["Login_cat"] != null)
        {
            if (Session["Login_cat"].ToString().Trim() == "ADMITS")
            {
                if (Session["IsExecutive"].ToString().Trim() == "Y")
                {
                    divExecutive.Visible = true;
                    divNonExecutive.Visible = false;
                    divTech.Visible = true;
                    divJobs.Visible = false;
                    divlogout.Visible = true;
                }
                else
                {
                    divExecutive.Visible = false;
                    divNonExecutive.Visible = true;
                    divTech.Visible = true;
                    divJobs.Visible = false;
                    divlogout.Visible = true;
                }
            }
            else if (Session["Login_cat"].ToString().Trim() == "ADMHR")
            {
                if (Session["IsExecutive"].ToString().Trim() == "Y")
                {
                    divExecutive.Visible = true;
                    divNonExecutive.Visible = false;
                    divTech.Visible = true;
                    divJobs.Visible = false;
                    divlogout.Visible = true;
                }
                else
                {
                    divExecutive.Visible = false;
                    divNonExecutive.Visible = true;
                    divTech.Visible = true;
                    divJobs.Visible = false;
                    divlogout.Visible = true;
                }
            }
            else if (Session["Login_cat"].ToString().Trim() == "ADMINCSO")
            {
                divTech.Visible = false;
                divJobs.Visible = false;
                divlogout.Visible = true;
                divNE.Visible = false;
                divCSO.Visible = true;
            }
            else if (Session["Login_cat"].ToString().Trim() == "ADMINCMO")
            {
                divTech.Visible = false;
                divJobs.Visible = false;
                divlogout.Visible = true;
                divNE.Visible = false;
                divCMO.Visible = true;
            }
            else if (Session["IsExecutive"].ToString().Trim() == "ADMINEXE")
            {
                divTech.Visible = false;
                divJobs.Visible = true;
                divlogout.Visible = true;
                divEx.Visible = true;
            }
            else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
            {
                divTech.Visible = false;
                divJobs.Visible = true;
                divlogout.Visible = true;
                divNE.Visible = true;
            }
            else
            {
                divTech.Visible = false;
                divJobs.Visible = true;
                divlogout.Visible = true;
                divAll.Visible = true;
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

    // new code by rohit 0219
    public void checkcookie()
    {
        try
        {
            HttpBrowserCapabilities objBrwInfo = Request.Browser;
            string key = Request.Cookies["Tax"].Values["keys"].ToString();
            string portal = Session["portal"].ToString();
            if (!string.IsNullOrEmpty(key) || portal != "")
            {
                DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key, portal);

                if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
                {
                    Session.Abandon();
                    Response.Redirect("Login.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
        catch
        {
            Response.Redirect("Login.aspx");
        }
    }

    // new code by rohit 0219
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}