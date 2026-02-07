using System;
using System.Web.UI;
using Com.MDL.Services;

public partial class envelope : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Job_title_new"] != null && Session["Advertisement_no"] != null && Session["Job_apply_id"] != null && Session["Candidate_full_name"] != null)
            {
                Loaddata();
            }
            else
            {
                Response.Redirect("Application_print.aspx",false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Loaddata()
    {
        try
        {
            lbl_postof.Text = Session["Job_title_new"].ToString();
            lbl_ref_no.Text = Session["Advertisement_no"].ToString();
            lbl_apply_no.Text = Session["Job_apply_id"].ToString();
            lbl_name.Text = Session["Candidate_full_name"].ToString();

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

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("Application_print.aspx?id=" + objdal.Encode(Session["Job_id"].ToString()), false);
    }
}