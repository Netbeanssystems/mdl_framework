using System;
using System.Web;
using System.Web.UI;
using Com.MDL.Services;
using System.Drawing;

public partial class Validate : System.Web.UI.Page
{
	jobportal objdal = new jobportal();
    biztbl_job_apply obj_tbl_jobapply = new biztbl_job_apply();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string de_id_code = Request.QueryString["id"];
            string id_code = objdal.Decode(de_id_code);
            string de_ref_code = Request.QueryString["ref"];
            string ref_code  = objdal.Decode(de_ref_code);
            
            if (id_code != null && ref_code !=null)
            {
                    string ref_no = "";
                    string full_name = "";
                    string str = "";
                    string adv_no = "";
                    string job_title = "";
                    string com_email = "";
                    obj_tbl_jobapply.Job_apply_id = ref_code;
                    obj_tbl_jobapply.Com_email = id_code;
                    obj_tbl_jobapply.Selecttbl_job_applyByRefID();
                    if (obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Job_apply_id"].ToString()))
                        {
                            ref_no = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Job_apply_id"].ToString();
                        }
                        if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_full_name"].ToString()))
                        {
                            full_name = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_full_name"].ToString();
                        }
                        if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString()))
                        {
                            job_title = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString();
                        }
                        if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                        {
                            adv_no = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Advertisement_no"].ToString();
                        }
                        if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Com_email"].ToString()))
                        {
                            com_email = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Com_email"].ToString();
                        }
                        Session["Flags"] = "1";

                        if (ref_code.Trim() == ref_no.Trim() && id_code.Trim() == com_email.Trim())
                        {
                            obj_tbl_jobapply.Job_apply_id = ref_no;
                            obj_tbl_jobapply.Com_email = com_email;
                            obj_tbl_jobapply.Updatetbl_job_apply_validation();
                            if (obj_tbl_jobapply.Success == 1)
                            {
                                if (full_name != null)
                                {
                                    str = full_name;
                                    str = "Dear " + str;
                                }
                                else
                                {
                                    str = "Dear Candidate";
                                }
                                string body = "<font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>" + str.ToString() + ",</br></br>Your application has been submitted successfully.</br></br>Job Adv No is " + adv_no + ".</br></br>You have applied for the post of " + job_title + ".</br></br>Your registration no is </font><font Color='Maroon' size='2' face='Verdana, Arial, Helvetica, sans-serif'>" + ref_no + "</font><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                                body += "<br/><br/>Kindly use this registration number to login and take a print of your application.</br></br>";
                                body += "Keep it for further reference. We will get back to you soon. Thank you!</font>";
                                lbl_message.Text = body.ToString();
                                Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                            }
                        }
                        else
                        {
                            lbl_message.Visible = true;
                            lbl_message.ForeColor = Color.Maroon;
                            lbl_message.Text = "Invalid Job Validation Link.!!";
                        }
                    }
                    else
                    {

                        lbl_message.Visible = true;
                        lbl_message.ForeColor = Color.Maroon;
                        lbl_message.Text = "Invalid Job Validation Link or Last date of Job Application is over.";
                    }
                
            }
            else
            {
                Response.Redirect("job.aspx");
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
