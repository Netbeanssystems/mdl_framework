using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
public partial class Call_letter_personal_interview : System.Web.UI.Page
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
                {
                    BindData();
                }
                else
                {
                    Response.Redirect("Logout.aspx");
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

    private void BindData()
    {
        try
        {
            string PI_venueAddress1 = "";
            string PI_venueAddress2 = "";
            string PI_venueAddress3 = "";

            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString().Trim());
            string id = objdal.Decode(Request.QueryString["id"].ToString().Trim());
            string Where = "  Where ";
            Where += " tbl_Job_Applicants.reg_id='" + reg_id + "' And ";
            Where += " tbl_Job_Applicants.id='" + id + "' And ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["first_name"].ToString()))
                {
                    string middle_name = "";
                    string last_name = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["middle_name"].ToString()))
                    {
                        middle_name = ds.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["last_name"].ToString()))
                    {
                        last_name = ds.Tables[0].Rows[0]["last_name"].ToString().Trim();
                    }

                    lbl_CandidateName.Text = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + middle_name + " " + last_name;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString()))
                {
                    lbl_Job_title_Hindi2.Text = lbl_Job_title_Hindi1.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();

                }
                else
                {
                    lbl_Job_title_Hindi2.Text = lbl_Job_title_Hindi1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                }

                lbl_Job_title2.Text = lbl_Job_title1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                lbl_Advertisement_no1.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                lbl_Advertisement_no2.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                lbl_Job_reg_No.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                lbl_PI_date1.Text = ds.Tables[0].Rows[0]["PI_date"].ToString();
                lbl_PI_time1.Text = ds.Tables[0].Rows[0]["PI_time"].ToString();

                lbl_PI_Call_Letter_Issue_Date.Text = ds.Tables[0].Rows[0]["PI_Call_Letter_Issue_Date"].ToString();
               
               
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_venue"].ToString()))
                {
                    PI_venueAddress1 += ds.Tables[0].Rows[0]["PI_venue"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_City"].ToString()))
                {
                    PI_venueAddress1 += ds.Tables[0].Rows[0]["PI_City"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street1"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street1"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street2"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street2"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street3"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street3"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street4"].ToString()))
                {
                    PI_venueAddress3 += ds.Tables[0].Rows[0]["PI_street4"].ToString() + " ,";
                }
                PI_venueAddress3 = PI_venueAddress3.TrimEnd(',');

                lbl_PI_venueAddress1.Text = PI_venueAddress1;
                lbl_PI_venueAddress2.Text = PI_venueAddress2;
                lbl_PI_venueAddress3.Text = PI_venueAddress3;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}
