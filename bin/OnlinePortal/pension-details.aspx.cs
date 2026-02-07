using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class OnlinePortal_pension_details : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            BindData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindData()
    {
        try
        {
            DataSet dsUserDetails = objJob.Online_GetUpdateContactRequestUserList(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {

                lblPensionID.Text = ":"+ CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PensionID"].ToString());
                lblCorpusAmount.Text = ":" + CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["CorpusAmount"].ToString());
                lblAnnuityAmount.Text = ":" + CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["AnnuityAmount"].ToString());
                lblCurrentRateOfInterest.Text = ":" + CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["CurrentRateOfInterest"].ToString());
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
      

    }
    private string Search()
    {
        string where = "";
        try
        {
            if (Session["reg_id"] != null)
            {
                where += "  dbo_mdl.tbl_Online_user_registration.reg_Id like " + Session["reg_id"].ToString() + " AND ";
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }

            where += " dbo_mdl.tbl_Online_user_registration.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string CheckTStringIsNullOrEmptyFunction(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()))
        {
            return CommonModel.Strings.HtmlDecode(value.ToString());
        }
        else
        {
            return "NA";
        }
    }
}