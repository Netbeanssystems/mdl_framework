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
    IApp_User objApp = new App_User();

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
            DataSet ds = objApp.App_GetJobPostDetails(objdal.Decode(Request.QueryString["id"]));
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
                string id = objdal.Decode(Request.QueryString["id"].ToString());
                string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());

                if (Request.QueryString["id"] != null)
                {
                    //int shipment = objdal.ExecNonQuery(" INSERT INTO [dbo_mdl].[tbl_App_Shipment] (Job_id, Reg_id) VALUES ( " + id + ", " + reg_id + " ) ");
                    Response.Redirect("job_application.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"].ToString(), false);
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