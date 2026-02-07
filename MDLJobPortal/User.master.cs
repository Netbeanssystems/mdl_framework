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

public partial class MDLJobPortal2016_User : System.Web.UI.MasterPage
{
    IJob_User obj_JobUser = new Job_User();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                checkSession();
                if (Session["reg_id"] != null)
                {
                    DataSet ds = obj_JobUser.GetUserInfo_byRegId(Session["reg_id"].ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string Person_With_Disability = ds.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                        if (Person_With_Disability == "N")
                        {
                            divmenu.Visible = true;
                            divmenuPH.Visible = false;
                        }
                        else
                        {
                            divmenu.Visible = false;
                            divmenuPH.Visible = true;
                        }
                    }
                }
            }

            //By Ankit 09.02.2023
            checkcookie();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void checkcookie()
    {
        HttpBrowserCapabilities objBrwInfo = Request.Browser;

        string key = Request.Cookies["Tax"].Values["keys"].ToString();
        if (!string.IsNullOrEmpty(key))
        {
            DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key,Session["portal"].ToString());

            if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
            {
               // Session.Abandon();
               // Response.Redirect("Login.aspx");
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}