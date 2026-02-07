using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Net;
using System.Text;
public partial class _Default : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_post_job obj_post_Post = new biztbl_post_job();
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();
    IJob_User objuser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
           
            if (Session["Login_id"] == null)
            {
                Response.Redirect("Welcome.aspx", false);
            }

            if (!IsPostBack)
            {
                bindInstructionData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        } 
    }
    private void bindInstructionData()
    {
        try
        {
            DataSet ds = objuser.GetJobPostDetails(objdal.Decode(Request.QueryString["id"]));
            string instruction = ds.Tables[0].Rows[0]["JobInstructions"].ToString();
            jobInstruction.InnerHtml = instruction;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        } 
    }

    protected void btn_accept_click(object sender, EventArgs e)
    {
        try
        {
            if (chk_accept.Checked)
            {
                string id = Request.QueryString["id"].ToString();

                if (Request.QueryString["id"] != null)
                {
                    string Executive_NonExecutive = "SELECT IsExecutive FROM [dbo_mdl].[tbl_post_job] WHERE Id=" + objdal.Decode(id.ToString()) + " ";
                    Executive_NonExecutive = objdal.ExecScal(Executive_NonExecutive);

                    if (Executive_NonExecutive.ToString().Trim() == "Y")
                    {
                        Response.Redirect("job_application.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + id, false);
                    }
                    else if (Executive_NonExecutive.ToString().Trim() == "N")
                    {
                        Response.Redirect("job_application_NE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + id, false);
                    }
                    else
                    {
                        Response.Redirect("Dashboard.aspx", false);
                        return;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Select checkbox to accept Terms and Conditions !! ');", true);
                return;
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