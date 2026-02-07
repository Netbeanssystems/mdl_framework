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

public partial class MDLJobPortal_ScoreCard : JobPortalUserSession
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
                if (Session["reg_id"] != null)
                {
                    BindData();
                }
                else
                {
                    Response.Redirect("Logout.aspx", false);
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
            if (Session["reg_id"] != null)
            {
                int id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"].ToString()));
                object[] getdata = new object[2];
                getdata[0] = Session["reg_id"].ToString();
                getdata[1] = id;
                DataSet ds_Score = obj_JobUser.GetScoreCardWrittenTest(getdata);
                if (ds_Score.Tables[0].Rows.Count > 0)
                {
                    lbl_Job_title.Text = ds_Score.Tables[0].Rows[0]["Job_title"].ToString();
                    lblJobId.Text = ds_Score.Tables[0].Rows[0]["Job_reg_No"].ToString();
                    string Candidate_name = ds_Score.Tables[0].Rows[0]["salutation"].ToString() + " " + ds_Score.Tables[0].Rows[0]["first_name"].ToString() + " " + ds_Score.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds_Score.Tables[0].Rows[0]["last_name"].ToString();
                    lblName.Text = Candidate_name;
                    //lblUniqueId.Text = ds_Score.Tables[0].Rows[0]["Job_title"].ToString();
                    lblMarksI.Text = ds_Score.Tables[0].Rows[0]["wt_paper1_marks"].ToString()+" / 100";
                    lblMarksII.Text = ds_Score.Tables[0].Rows[0]["wt_paper2_marks"].ToString()+" / 70";
                    double marks_obtained = Convert.ToDouble(ds_Score.Tables[0].Rows[0]["wt_paper1_marks"].ToString()) + Convert.ToDouble(ds_Score.Tables[0].Rows[0]["wt_paper2_marks"].ToString());
                    lblMarksTotal.Text = ds_Score.Tables[0].Rows[0]["wt_gross_total"].ToString() + " / 170";
                    lblRemarks.Text = ds_Score.Tables[0].Rows[0]["wt_Remarks"].ToString();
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

    //protected void gvScoreCard_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    Label lblMarks = (Label)e.Row.FindControl("lblMarks");
    //    Label lbl_marksPartI = (Label)e.Row.FindControl("lbl_marksPartI");
    //    Label lbl_marksPartII = (Label)e.Row.FindControl("lbl_marksPartII");
    //    Label lbl_marksTotal = (Label)e.Row.FindControl("lbl_marksTotal");

    //    int Marks_PartI = Convert.ToInt32(lbl_marksPartI.Text);
    //    int Marks_PartII = Convert.ToInt32(lbl_marksPartII.Text);
    //    int Marks_GrossTotal = Convert.ToInt32(lbl_marksTotal.Text);
    //    int Total_marks_obtained = Marks_PartI + Marks_PartII;

    //    lblMarks.Text = (Total_marks_obtained.ToString() + " / " + Marks_GrossTotal.ToString()); 
    //}
}
 