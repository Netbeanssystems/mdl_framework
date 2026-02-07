using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Data;
using System.Drawing;

public partial class MDLJobPortal2016_control_Candidate_details : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }

            if (!IsPostBack)
            {
                Bindgrid();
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
            string Where = bind_Grid_search();
            DataSet ds = objAdmin.GetCandidateDetails(Where);

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbl_title.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                gd_job_response_list.DataSource = ds.Tables[0];
                gd_job_response_list.DataBind();
                JobScheduleData();
            }
            else
            {
                DivJob.Visible = false;
                divGridview.Visible = false;
                lblMessage.Visible = true;
                lblMessage.Text = "Record Not Available";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string bind_Grid_search()
    {
        string where = " WHERE ";
        try
        {
            if (Request.QueryString["id"] != null && Request.QueryString["status"] != null)
            {
                string Id = objdal.Decode(Request.QueryString["id"]);
                if (Request.QueryString["status"].ToString().Trim() == "0")
                {
                    where += " dbo_mdl.tbl_Job_Applicants.Id=" + Id + " AND ";
                }
                else if (Request.QueryString["status"].ToString().Trim() == "1")
                {
                    where += " dbo_mdl.tbl_Job_Applicants.Id=" + Id + " AND dbo_mdl.tbl_Job_Applicants.sh_final='Y' AND ";
                }
                else if (Request.QueryString["status"].ToString().Trim() == "2")
                {
                    where += " dbo_mdl.tbl_Job_Applicants.Id=" + Id + " AND dbo_mdl.tbl_Job_Applicants.sh_final='N' AND ";
                }
            }

            where += " dbo_mdl.tbl_Job_Applicants.Status='APP' AND dbo_mdl.tbl_Job_Applicants.Del_Sts='N' ";

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    private void JobScheduleData()
    {
        try
        {
            DataSet ds = objAdmin.GetResponseDetailsByJobId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds.Tables[0].Rows.Count > 0)
            {
                string Last_date_apply = ds.Tables[0].Rows[0]["Last_date_apply"].ToString();
                DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                if (myDate >= DateTime.Today)
                {
                    lblJobsts.Text = "OPEN";
                    lbljoblastdate.Text = Last_date_apply;
                }
                else
                {
                    lblJobsts.Text = "Closed on ";
                    lbljoblastdate.Text = Last_date_apply;

                }
            }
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