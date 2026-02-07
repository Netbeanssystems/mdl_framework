using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Linq;

public partial class MDLJobPortal_control_ScoreCard : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    string AllJobid = "";
    string flag = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"]!=null && Request.QueryString["reg_id"] != null)
                {
                    BindData();
                }
            }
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
            object[] getdata = new object[2];
            getdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            getdata[1] = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet ds_Score = obj_JobUser.GetScoreCardWrittenTest(getdata);
            if (ds_Score.Tables[0].Rows.Count > 0)
            {
                lbl_Job_title.Text = ds_Score.Tables[0].Rows[0]["Job_title"].ToString();
                lblJobId.Text = ds_Score.Tables[0].Rows[0]["Job_reg_No"].ToString();
                string Candidate_name = ds_Score.Tables[0].Rows[0]["salutation"].ToString() + " " + ds_Score.Tables[0].Rows[0]["first_name"].ToString() + " " + ds_Score.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds_Score.Tables[0].Rows[0]["last_name"].ToString();
                lblName.Text = Candidate_name;
                //lblUniqueId.Text = ds_Score.Tables[0].Rows[0]["Job_title"].ToString();
                lblMarksI.Text = ds_Score.Tables[0].Rows[0]["wt_paper1_marks"].ToString() + " / 100";
                lblMarksII.Text = ds_Score.Tables[0].Rows[0]["wt_paper2_marks"].ToString() + " / 70";
                double marks_obtained = Convert.ToDouble(ds_Score.Tables[0].Rows[0]["wt_paper1_marks"].ToString()) + Convert.ToDouble(ds_Score.Tables[0].Rows[0]["wt_paper2_marks"].ToString());
                lblMarksTotal.Text = ds_Score.Tables[0].Rows[0]["wt_gross_total"].ToString() + " / 170";
                lblRemarks.Text = ds_Score.Tables[0].Rows[0]["wt_Remarks"].ToString();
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