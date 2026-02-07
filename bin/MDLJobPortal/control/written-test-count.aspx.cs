using Com.MDL.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_control_written_test_count : JobPortalAdminSession
{
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlJobList.Items.Clear();
            ddlJobList.Items.Add(new ListItem("Select", "0"));
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string Where = " where dbo_mdl.tbl_post_job.Id='"+ddlJobList.SelectedValue.ToString()+"' and dbo_mdl.tbl_Job_Applicants.IsCompleted='C' and dbo_mdl.tbl_Job_Applicants.IsAccepted='Y' ";
        Where += "  AND  dbo_mdl.tbl_post_job.Job_sts='APP' and  dbo_mdl.tbl_post_job.Job_del_sts='N' AND dbo_mdl.tbl_Job_Applicants.Status='APP' and dbo_mdl.tbl_Job_Applicants.Del_Sts='N' ";
        Where += "   AND  dbo_mdl.tbl_Job_Applicants.login_id !='' and dbo_mdl.tbl_Job_Applicants.password !='' AND  dbo_mdl.tbl_Job_Applicants.wt_street1 !='' ";

        DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
        if (ds.Tables[0].Rows.Count > 0)
        {
            lblmsg.Text = "Following are the written test upload count";

            divWtInfo.Visible = true;
            lblCount.Text = ds.Tables[0].Rows.Count.ToString();
            lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
        }
        else
        {
            lblmsg.Text = "No Detail Found";
            divWtInfo.Visible = false;
        }
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindJobList();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void BindJobList()
    {
       
        ddlJobList.Items.Clear();
        ddlJobList.Items.Add(new ListItem("Select", "0"));
        string IsExecutive = ddlCategory.SelectedValue.ToString();
        DataSet dsGetJobList = objAdmin.GetJobListByIsExecutive(IsExecutive);
        if (dsGetJobList.Tables[0].Rows.Count > 0)
        {

            foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
            {
                ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
            }
        }
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
}