using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;

public partial class MDLJobPortal_control_Attendance_sheet : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (objdal.Decode(Request.QueryString["id"]) != null)
                {
                    string Where = "  Where  ";
                    Where += " tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "' AND ";
                    Where += " tbl_Job_Applicants.Status='APP' AND  ";
                    Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                    Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
                    Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
                    Where += " tbl_Job_Applicants.IsAccepted='Y'  ";

                    DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //lblPIDate1.Text =
                        lblPIDate.Text = ds.Tables[0].Rows[0]["PI_dateDay"].ToString() + ", " + ds.Tables[0].Rows[0]["PI_date1"].ToString();
                        lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                        lblJobTitle1.Text = lblJobTitle2.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                        lbl_PI_time.Text =ds.Tables[0].Rows[0]["PI_time"].ToString();
                        
                        gvShortlisted_list.DataSource = ds;
                        gvShortlisted_list.DataBind();
                    }
                    else
                    {
                        gvShortlisted_list.DataSource = null;
                        gvShortlisted_list.DataBind();
                    }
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
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}