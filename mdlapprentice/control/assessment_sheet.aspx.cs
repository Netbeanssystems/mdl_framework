using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;

public partial class MDLApprentice_control_assessment_sheet : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (objdal.Decode(Request.QueryString["id"]) != null)
                {
                    string Where = "  Where  ";
                    Where += " tbl_App_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "' AND ";
                    Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
                    Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
                    Where += " tbl_App_Job_Applicants.sh_PI='Y' AND ";
                    Where += " tbl_App_Job_Applicants.sh_wt='Y' AND ";
                    Where += " tbl_App_Job_Applicants.IsAccepted='Y'  ";

                    DataSet ds = objApp.App_GetApplicantFeesDetails(Where);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblJobTitle1.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                        lblJobTitle2.Text= lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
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