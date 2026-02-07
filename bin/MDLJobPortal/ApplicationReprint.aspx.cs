using System;
using System.Web.UI;
using Com.MDL.Services;
using System.Drawing;

public partial class ApplicationReprint : System.Web.UI.Page
{
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Login_id"] != null)
        {

        }
        else
        {
            Response.Redirect("logout.aspx", false);
            return;
        }


        txtdob.Attributes.Add("ReadOnly", "ReadOnly");
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
    }
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            try
            {
                string reg_no = txt_ref_no.Text.ToString();
                obj_jobapply.Job_apply_id = reg_no;
                obj_jobapply.Candidate_DOB = objdal.DateConvert(txtdob.Text);
                obj_jobapply.Searchtbl_job_applyByRefID();
                if (obj_jobapply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    int id = Convert.ToInt32(obj_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["id"].ToString());
                    lblMessage.Visible = false;
                    Response.Redirect("Application_print.aspx?id=" + objdal.Encode(id.ToString()), "_blank", "menubar = 0, scrollbars = 1, width = 960, height = 600, top = 10");
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Invalid Job Registration Number or Last date of Job Application is over or Email validation is not done yet.";
                }
            }
            catch (Exception ex)
            {
                showError(ex.ToString());
            }
        }
    }
}
