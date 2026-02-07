using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Configuration;
using Microsoft.Security.Application;

public partial class OnlinePortal_Life_Certificate : OnlinePortalUserSession
{
    #region Object Declaration
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

        try
        {
            if (!IsPostBack)
            {
                if (Session["Employee_Id"] != null)
                {
                    Bindgrid();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Logout.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Bindgrid()
    {
        try
        {
            string Where = Search();
            DataSet ds = objOnlinePortal.Online_Get_Life_Certificate_where(Where);

            gv_list.DataSource = ds;
            gv_list.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string Search()
    {
        string where = " WHERE tbl_Online_life_cerificate_year_wise.Del_sts='N' AND  tbl_Online_life_cerificate_year_wise.Status='APP' and tbl_Online_user_registration.Del_sts='N' AND  tbl_Online_user_registration.Status='APP' ";
        try
        {
            if (!string.IsNullOrEmpty(Session["Employee_Id"].ToString()))
            {
                where += "  AND Employee_id LIKE '%" + xssFilter(Session["Employee_Id"].ToString()).Trim() + "%'  ";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #endregion

    #region Common Functions
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion

    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    protected void gv_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HtmlAnchor a_Life_Certificate_File_name = (HtmlAnchor)e.Row.FindControl("a_Life_Certificate_File_name");
                Label lblLife_Certificate_File_name = (Label)e.Row.FindControl("lblLife_Certificate_File_name");

                Label lblApproval_msg = (Label)e.Row.FindControl("lblApproval_msg");
                Label lblApproval_sts = (Label)e.Row.FindControl("lblApproval_sts");
                Label lblAdmin_approval_rejection_date = (Label)e.Row.FindControl("lblAdmin_approval_rejection_date");
                Label lblLife_Certificate_upload_year = (Label)e.Row.FindControl("lblLife_Certificate_upload_year");
                Label lblRemark = (Label)e.Row.FindControl("lblRemark");

                if (!String.IsNullOrEmpty(lblLife_Certificate_File_name.Text))
                {
                    a_Life_Certificate_File_name.HRef = ConfigurationManager.AppSettings["Life_Certificate"].ToString() + lblLife_Certificate_upload_year.Text.ToString().Trim() + "/" + lblLife_Certificate_File_name.Text.ToString();
                }
                if (lblApproval_sts.Text=="Y")
                {
                    lblApproval_msg.Text = "<strong> Approved by HR Dept. <br> Date : </strong>" + lblAdmin_approval_rejection_date .Text.ToString()+ "";
                }
                else if (lblApproval_sts.Text == "R")
                {
                    lblApproval_msg.Text = "<strong>Rejected by HR Dept. <br/> Remark :</strong> " + lblRemark.Text.ToString() + "<br/><strong> Date</strong> : " + lblAdmin_approval_rejection_date.Text.ToString() + "";
                }
                else
                {
                    lblApproval_msg.Text = "<strong>Pending with HR Dept.</strong>";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}