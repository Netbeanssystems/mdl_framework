using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;

public partial class upload_call_letter : JobPortalAdminSession
{
    biztbl_post_job obj_post_job = new biztbl_post_job();
    biztbl_Reject_Remark obj_reject_remark = new biztbl_Reject_Remark();
    biztbl_Job_Audit_Trail obj_jobaudit = new biztbl_Job_Audit_Trail();
    jobportal objdal = new jobportal();
    DataTable dt;

    protected void Page_Load(object sender, EventArgs e)
    {
        //New code start
        if (Session["User_id"] == null)
        {
            Response.Redirect("login.aspx", false);
        }
        //New code end


        if (Request.QueryString["id"] != null)
        {
            if (!IsPostBack)
            {
                     
            }
        }
        else
        {
            Response.Redirect("job_post_list.aspx", false);
        }

    }  
    

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        string photo = "";
        #region posted file validation
        if (FileUpload1.HasFile)
        {
            string exxt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
            if (exxt != "")
            {
                if (exxt.ToLower() == ".xls")
                {
                    photo = getfile(FileUpload1);

                    //New code start
                    obj_jobaudit.Job_id = objdal.Decode(Request.QueryString["id"].ToString());
                    obj_jobaudit.User_id = Session["User_id"].ToString();
                    obj_jobaudit.Action = "Upload Call Letter.";
                    obj_jobaudit.Inserttbl_Job_Audit_Trail();
                    //New code end


                    lbl_message.Text = "File Uploaded Successfully.!!";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                }
                else
                {
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Text = "Invalid File Format, Upload only .xls file.";
                    lbl_message.Visible = true;
                    return;
                }
            }
        }
        else
        {
            lbl_message.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please Select File');", true);
            return;
        }
        #endregion
    }     

    private string getfile(FileUpload Filecontrol)
    {
        try
        {           
            string file = "";
            string fpath = "";
            file = Filecontrol.PostedFile.FileName;
            //Response.Write("<br>file==>" + file.ToString());
            file = Path.GetFileName(file);
            if (!file.Equals(""))
            {
                string Job_title = "";
                string Advt_no = "";
                string Job_id = "";
                obj_post_job.Id = objdal.Decode(Request.QueryString["id"].ToString());
                obj_post_job.Searchtbl_post_jobByID();
                if (obj_post_job.Dstbl_post_job.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(obj_post_job.Dstbl_post_job.Tables[0].Rows[0]["Id"].ToString()))
                    {
                        Job_id = obj_post_job.Dstbl_post_job.Tables[0].Rows[0]["Id"].ToString().Trim();
                    }
                    if (!string.IsNullOrEmpty(obj_post_job.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                    {
                        Advt_no = obj_post_job.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString();
                        Advt_no = Advt_no.Replace("/","").Trim();
                    }
                    if (!string.IsNullOrEmpty(obj_post_job.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString()))
                    {
                        Job_title = obj_post_job.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString();
                        Job_title = Job_title.Replace("/", "").Trim();
                    }
                }
                string filename = Path.GetFileNameWithoutExtension(file);
                string extenssion = Path.GetExtension(file);
                file = Job_id + "_" + Advt_no + Job_title+"_"+ extenssion;
                //Storing the uploaded file in tour folder in the project on the server
                string s_path = Server.MapPath("../writereaddata/");
                fpath = s_path + file;
                //Save file with new file name
                Filecontrol.PostedFile.SaveAs(fpath);
            }
            return file;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return "";
    }
}
