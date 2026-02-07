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
 
    IApp_User obj_JobUser = new App_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                checkSession();
            }
            DataSet ds = obj_JobUser.App_GetUserInfo_byRegId1(Session["reg_id"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                divmenu.Visible = true;
                string Person_With_Disability = ds.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                if (Person_With_Disability == "N")
                {
                    li_processing_fees.Visible = true;
                }
                else
                {
                    li_processing_fees.Visible = false;
                }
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
