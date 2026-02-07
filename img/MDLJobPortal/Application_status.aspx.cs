using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Data;
using System.Drawing;
using System.Configuration;
using System.Data.OleDb;

public partial class Application_status : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_post_job obj_postjob = new biztbl_post_job();
    biztbl_job_apply obj_tbl_jobapply =new biztbl_job_apply();
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (!IsPostBack)
            {

                Panel1.Visible = false;
            }
            else
            {
                // Response.Redirect("", false);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void btn_chk_status_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    private void Bindgrid()
    {
        DataTable dt;
        try
        {
            string id = "";
            obj_tbl_jobapply.Job_apply_id = txt_app_id.Text;
            obj_tbl_jobapply.Com_email = txt_email.Text;
            obj_tbl_jobapply.Selecttbl_job_applyByRefID();
            if (obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Id_status"].ToString().Trim()))
                {
                    Session["Id_status"] = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Id_status"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Id"].ToString().Trim()))
                {
                    id = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Id"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Validate"].ToString().Trim()))
                {
                    string Validate = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Validate"].ToString().Trim();
                    if (Validate == "N")
                    {
                        lnk_validation_agn.Visible = true;
                        lbl_message.Visible = true;
                    }
                }
                dt = obj_tbl_jobapply.Dstbl_job_apply.Tables[0];
                grdvw_appl_status.DataSource = dt;
                grdvw_appl_status.DataBind();
                grdvw_appl_status.Visible = true;
                Panel1.Visible = true;
                lblMessage.Visible = false;
                Call_letter(id);            

            }
            else
            {
                Panel1.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString().Trim());
        }
    }

    protected void grdvw_appl_status_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Modify"))
        {
            string Last_date_apply = "";
            int status_id = Convert.ToInt32(e.CommandArgument.ToString().Trim());
            GridViewRow row;
            row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
            Label lblid = (Label)grdvw_appl_status.Rows[row.RowIndex].FindControl("lblid");
            Session["jobid"] = lblid.Text;
            Session["Job_id"] = objdal.Encode(lblid.Text.ToString().Trim());
            Session["id"] = lblid.Text;
            obj_postjob.Id = lblid.Text;
            obj_postjob.Searchtbl_post_jobByID();
            if (obj_postjob.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                {
                    Session["Advid"] = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString().Trim()))
                {
                    Session["Jobtitle"] = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString().Trim()))
                {
                    Last_date_apply  = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString().Trim();
                }

                //New Code
                DateTime dateNow = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                DateTime dateLast = Convert.ToDateTime(Convert.ToDateTime(Last_date_apply).ToShortDateString());
                //if (DateTime.Now <= Convert.ToDateTime(Last_date_apply))
                if (dateNow<=dateLast)
                {
                    Session["isupdate"] = "1";                  //To check thi session variables comes from update form
                    Session["App_id"] = txt_app_id.Text;        // Get Application Id(job_apply_id) from user
                    Session["Email"] = txt_email.Text;          //Get email id of user to validate the records

                    Response.Redirect("job_application.aspx");
                }
                else
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "You can't edit your application now, as last date of job post is over.!!!";
                    lblMessage.Visible = true;
                }
                
            }
        }
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString().Trim(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    protected void gd_search_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                
                
                Label lbl_validate = (Label)e.Row.FindControl("lbl_Validate");
                if (lbl_validate.Text == "N")
                {
                    lbl_validate.Text = "NO";
                    lbl_validate.CssClass = "Block";
                }
                if (lbl_validate.Text == "Y")
                {
                    lbl_validate.Text = "YES";
                    lbl_validate.CssClass = "Approve";
                }
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                if (lbl_status.Text == "BLK")
                {
                    lbl_status.CssClass = "Block";
                }
                if (lbl_status.Text == "APP")
                {
                    lbl_status.CssClass = "Approve";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString().Trim());
        }
    }

    protected void lnk_validation_agn_Click(object sender, EventArgs e)
    {       
        try
        {
            string ref_no = txt_app_id.Text;
            validate_mail(ref_no);
        }
        catch (Exception ex)
        {
            showError(ex.ToString().Trim());
        }
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Mail Sent Successfully');", true);
    }

    private void validate_mail(string ref_no)
    {
        try
        {
            string strbody = "";
            string alternate_email = ConfigurationManager.AppSettings["cc"].ToString().Trim();
            string Advertisement_no = "";
            string Job_title = "";
            string id_code = txt_email.Text;
            string en_id_code = objdal.Encode(id_code);
            string en_ref_no = objdal.Encode(ref_no);
            obj_tbl_jobapply.Job_apply_id = txt_app_id.Text;
            obj_tbl_jobapply.Com_email = txt_email.Text;
            obj_tbl_jobapply.Selecttbl_job_applyByRefID();
            if (obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Com_alternate_email"].ToString().Trim()))
                {
                    alternate_email = alternate_email +";"+ obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Com_alternate_email"].ToString().Trim();
                }

                if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                {
                    Advertisement_no = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim();
                }

                if (!string.IsNullOrEmpty(obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString().Trim()))
                {
                    Job_title = obj_tbl_jobapply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString().Trim();
                }
            }
            alternate_email = alternate_email.Trim(';');
            string from = ConfigurationManager.AppSettings["from"].ToString().Trim();
            string link = "http://www.mazagondock.gov.in/newsite2010/MDL_Jobportal/validate.aspx?id=" + en_id_code + "&ref=" + en_ref_no;
            string subject = "MAZAGON DOCK LIMITED JOB APPLICATION";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br/><br/>Dear Candidate,<br/><br/>Your application has been submitted successfully and it has to be Validated for further processing.!!<br/><br/>Job Advertisement Number is " + Advertisement_no + ".<br/><br/>You have applied for a post of, " + Job_title + ".<br/><br/>Your registration number is </font><font Color='Maroon' size='2' face='Verdana, Arial, Helvetica, sans-serif'>" + ref_no + "</font><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += ". Kindly click on the following link to complete your job application validation.";
            strbody += "<br /><br /><a href='http://www.mazagondock.gov.in/newsite2010/MDL_Jobportal/validate.aspx?id=" + en_id_code + "&ref=" + en_ref_no + "' target='_blank'><font color='#375480' size='2' face='Tahoma'>CLICK HERE TO VALIDATE </font></a>";
            strbody += "<br /> <br />Or Copy Paste the link given below into your browser address bar to complete your application validation process.!!";
            strbody += "<br /><br />" + link;
            strbody += "<br/><br/><br/>Thanks & Regards,<br/><br/>MAZAGON DOCK LIMITED. <br/></div></td></tr></table>";
            //Response.Write(strbody);
            //objdal.MailSend(txt_email.Text, from, strbody, subject, alternate_email);            
            objdal.sendMail(txt_email.Text, from, strbody, subject, alternate_email);            
        }
        catch (Exception ex)
        {
            showError(ex.ToString().Trim());
        }
    }

    private void Call_letter(string id)
    {
        try
        {
            lbl_message.ForeColor = Color.Maroon;
            lbl_message.Text = "Call letter has not been generated yet.";
            lbl_message.Visible = true;
            DataTable dt;
            string Job_title = "";
            string Advt_no = "";
            obj_postjob.Id = id;
            obj_postjob.Searchtbl_post_jobByID();
            if (obj_postjob.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                {
                    Advt_no = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim();
                    Advt_no = Advt_no.Replace("/", "").Trim();
                }
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString().Trim()))
                {
                    Job_title = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString().Trim();
                    Job_title = Job_title.Replace("/", "").Trim();
                }
            }
            string FileName = id + "_" + Advt_no + Job_title + "_";
            string Extension = ".xls";
            string FilePath = Server.MapPath("writereaddata/")+ FileName;
            dt = Import_To_Grid(FilePath, Extension);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string Job_apply_id = dr["Job Apply Id"].ToString().Trim();
                    if (txt_app_id.Text == Job_apply_id)
                    {
                        if (string.IsNullOrEmpty((dr["Date of Personal interview Call letter (dd/mm/yyyy)"].ToString().Trim())))
                        {
                            if (string.IsNullOrEmpty((dr["Date of written test Call letter (dd/mm/yyyy)"].ToString().Trim())))
                            {

                            }
                            else
                            {
                               // DateTime dt1 = DateTime.ParseExact(dr["Date of written test (dd/mm/yyyy)"].ToString().Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                             //   if (dt1.AddDays(1) > DateTime.Now.Date)
                             //   {
                                    lbtn_personal_interview.Visible = false;
                                    lbtn_written_test.Visible = true;
                                    lbl_message.Visible = false;
                              //  }
                              //  else
                              //  {
                              //      lbtn_written_test.Visible = false;
                               //     lbtn_personal_interview.Visible = false;
                               //     lbl_message.Text = "Date of written test Call letter has been over.";
                                //    lbl_message.Visible = true;
                              //  }
                                return;
                            }
                        }
                        else
                        {
                            //DateTime dt1 = DateTime.ParseExact(dr["Date of Personal interview (dd/mm/yyyy)"].ToString().Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            //if (dt1.AddDays(1) > DateTime.Now.Date)
                            //{
                                lbtn_written_test.Visible = false;
                                lbtn_personal_interview.Visible = true;
                                lbl_message.Visible = false;
                            //}
                            //else
                            //{
                            //    lbtn_written_test.Visible = false;
                            //    lbtn_personal_interview.Visible = false;
                            //    lbl_message.Text = "Date of Personal interview Call letter has been over.";
                            //    lbl_message.Visible = true;
                            //}
                            return;
                        }
                    }
                    else
                    {
                        lbtn_written_test.Visible = false;
                        lbtn_personal_interview.Visible = false;
                        lbl_message.ForeColor = Color.Maroon;
                        lbl_message.Text = "You have not been shortlisted for the further selection process.";
                        lbl_message.Visible = true;
                        lnk_validation_agn.Visible = false;
                    }
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString().Trim());
        }
    }


    private DataTable Import_To_Grid(string FilePath, string Extension)
    {
        string conStr = "";
        switch (Extension)
        {
            case ".xls": //Excel 97-03
                conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                break;
            case ".xlsx": //Excel 07
                conStr = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                break;
        }
        conStr = String.Format(conStr, FilePath);
        OleDbConnection connExcel = new OleDbConnection(conStr);
        OleDbCommand cmdExcel = new OleDbCommand();
        OleDbDataAdapter oda = new OleDbDataAdapter();
        DataTable dt = new DataTable();
        cmdExcel.Connection = connExcel;
        //Get the name of First Sheet
        connExcel.Open();
        DataTable dtExcelSchema;
        dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString().Trim();
        SheetName = SheetName.Replace("'", "");
        //SheetName = SheetName + "A3:EP";
        connExcel.Close();
        //Read Data from First Sheet
        connExcel.Open();
        cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";
        oda.SelectCommand = cmdExcel;
        oda.Fill(dt);
        connExcel.Close();        
        return dt;
    }
    protected void lbtn_written_test_Click(object sender, EventArgs e)
    {
        string Advt_id = objdal.Encode(txt_app_id.Text);
        string com_email = objdal.Encode(txt_email.Text);
        string email = com_email;
        string ids = Advt_id;
        Response.Redirect("Call_letter_written_test.aspx?id=" + ids + "&email=" + email);
    }
    protected void lbtn_personal_interview_Click(object sender, EventArgs e)
    {
        string Advt_id = objdal.Encode(txt_app_id.Text);
        string com_email = objdal.Encode(txt_email.Text);
        string email = com_email;
        string ids = Advt_id;
        Response.Redirect("Call_letter_personal_interview.aspx?id=" + ids + "&email=" + email);
    }
}