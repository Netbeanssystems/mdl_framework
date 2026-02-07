using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Linq;
using System.Data.SqlClient;

public partial class MDLJobPortal2016_notification : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["reg_id"] != null)
                {
                    string JobId = objdal.Decode(Request.QueryString["id"]);
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"]);
                    string Type = Request.QueryString["Type"].ToString();

                    string Where = " Where ";
                    if (Type == "VL")
                    {
                        Where += "dbo_mdl.tbl_Job_Applicants.reg_Id ='" + reg_id + "' AND ";
                        Where += " dbo_mdl.tbl_post_job.Last_date_apply <= GETDATE() and ";
                        Where += "dbo_mdl.tbl_Job_Applicants.Del_Sts = 'N' AND dbo_mdl.tbl_post_job.IsPosted = 'Y' AND dbo_mdl.tbl_post_job.Job_del_sts = 'N' AND dbo_mdl.tbl_Job_Applicants.Status = 'APP' and  ";
                        Where += " (dbo_mdl.tbl_Job_Applicants.PI_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.WT_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.Joining_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.AppointmentLetter_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.TA_Notification='Y')";
                    }
                    else
                    {
                        Where += "dbo_mdl.tbl_Job_Applicants.reg_Id ='" + reg_id + "' AND ";
                        Where += "dbo_mdl.tbl_Job_Applicants.Id ='" + JobId + "' AND ";
                        Where += " dbo_mdl.tbl_post_job.Last_date_apply <= GETDATE() and ";
                        Where += "dbo_mdl.tbl_Job_Applicants.Del_Sts = 'N' AND dbo_mdl.tbl_post_job.IsPosted = 'Y' AND dbo_mdl.tbl_post_job.Job_del_sts = 'N' AND dbo_mdl.tbl_Job_Applicants.Status = 'APP' and  ";
                        Where += " (dbo_mdl.tbl_Job_Applicants.PI_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.WT_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.Joining_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.FinalSh_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.AppointmentLetter_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.TA_Notification='Y'  OR dbo_mdl.tbl_Job_Applicants.Re_Invite_PEME_Notification='Y' )";
                    }
                    DataSet ds_JobApplied = obj_JobUser.JobGetAppliedJob_Notification(Where);
                    if (ds_JobApplied.Tables[0].Rows.Count > 0)
                    {
                        gvApplied_Job.DataSource = ds_JobApplied;
                        gvApplied_Job.DataBind();
                    }
                    else
                    {
                        Response.Redirect("Dashboard.aspx");
                    }
                    DataSet ds_GetUserData = obj_JobUser.GetUserInfo_byRegId1(Session["reg_id"].ToString());
                    if (ds_GetUserData.Tables[0].Rows.Count > 0)
                    {
                        lblUsername.Text = ds_GetUserData.Tables[0].Rows[0]["first_name"].ToString();
                        lblUnique_Reg_Id.Text = ds_GetUserData.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                    }

                    UpdateStatus();
                }
                else
                {
                    Response.Redirect("Logout.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    protected void gvApplied_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {

                string JobId = objdal.Decode(Request.QueryString["id"]);
                string reg_id = objdal.Decode(Request.QueryString["reg_id"]);
                string Type = Request.QueryString["Type"].ToString();

                HtmlAnchor hrefWtCallletter = (HtmlAnchor)e.Row.FindControl("hrefWtCallletter");
                HtmlAnchor hrefPICallletter = (HtmlAnchor)e.Row.FindControl("hrefPICallletter");
                HtmlAnchor hrefApointmentCallletter = (HtmlAnchor)e.Row.FindControl("hrefApointmentCallletter");

                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblWT_Notification = (Label)e.Row.FindControl("lblWT_Notification");
                Label lblPI_Notification = (Label)e.Row.FindControl("lblPI_Notification");
                Label lblJoining_Notification = (Label)e.Row.FindControl("lblJoining_Notification");
                Label lblFinalSh_Notification = (Label)e.Row.FindControl("lblFinalSh_Notification");

                HtmlAnchor hrefPoliceverification = (HtmlAnchor)e.Row.FindControl("hrefPoliceverification");
                HtmlAnchor hrefUploadForm = (HtmlAnchor)e.Row.FindControl("hrefUploadForm");
                HtmlAnchor hrefPEMEForm = (HtmlAnchor)e.Row.FindControl("hrefPEMEForm");
                Label lblAppStatus = (Label)e.Row.FindControl("lblAppStatus");
                Label lblFinalShSts = (Label)e.Row.FindControl("lblFinalShSts");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");

                Label lblPEME_Exam_Attendance = (Label)e.Row.FindControl("lblPEME_Exam_Attendance");
                Label lblAppointment_Letter = (Label)e.Row.FindControl("lblAppointment_Letter");
                Label lblsh_final = (Label)e.Row.FindControl("lblsh_final");
                Label lblTAStatus = (Label)e.Row.FindControl("lblTAStatus");

                Label lblTA_Notification = (Label)e.Row.FindControl("lblTA_Notification");
                Label lblDownloadUplaoadSts = (Label)e.Row.FindControl("lblDownloadUplaoadSts");

                Label lblAppSts = (Label)e.Row.FindControl("lblAppSts");


                Label lbl_PInotification_sts = (Label)e.Row.FindControl("lbl_PInotification_sts");
                Label lbl_PEMEnotification_sts = (Label)e.Row.FindControl("lbl_PEMEnotification_sts");
                Label lbl_Finalnotification_sts = (Label)e.Row.FindControl("lbl_Finalnotification_sts");
                Label lblRe_Invite_PEME_Sts = (Label)e.Row.FindControl("lblRe_Invite_PEME_Sts");

                TextBox txt_PEMEDate = (TextBox)e.Row.FindControl("txt_PEMEDate");
                Button btn_UpdatePEMEDate = (Button)e.Row.FindControl("btn_UpdatePEMEDate");

                HtmlAnchor hrefInstruction_File_name = (HtmlAnchor)e.Row.FindControl("hrefInstruction_File_name");
                HtmlAnchor href_Wt_Instruction_File_name = (HtmlAnchor)e.Row.FindControl("href_Wt_Instruction_File_name");
                Label lbl_Instruction_File_name = (Label)e.Row.FindControl("lbl_Instruction_File_name");
                Label lbl_WT_Instruction_File_name = (Label)e.Row.FindControl("lbl_WT_Instruction_File_name");

                if (lblTAStatus.Text == "N")
                {
                    lblTAStatus.Text = "NA";
                }

                //TA Notification
                if (Type == "TA_Rej" && lblPEME_SH_Sts.Text.ToString() == "F" && lblTAStatus.Text.ToString() == "Rejected")
                {
                    gvApplied_Job.Columns[3].Visible = false;
                    lblTAStatus.Text = "Your TA claims is Rejected";
                }
                else if (Type == "TA_App" && lblPEME_SH_Sts.Text.ToString() == "F" && lblTAStatus.Text.ToString() == "Approved")
                {
                    gvApplied_Job.Columns[3].Visible = false;
                    lblTAStatus.Text = "Your TA claims is Approved";
                }

                #region column Application Status	Download / Uplaod
                if (Type == "PEME" && lblsh_final.Text == "Y")
                {
                    lblDownloadUplaoadSts.Visible = false;
                    lblAppStatus.Text = "Shortlisted For PEME ";
                    lblAppStatus.Visible = true;
                    hrefPEMEForm.Visible = true;
                    hrefPEMEForm.InnerHtml = "Download PEME Form <br />";
                    hrefPEMEForm.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";

                    hrefPoliceverification.Visible = true;
                    hrefPoliceverification.InnerHtml = "Download Police Verification Form <br />";
                    hrefPoliceverification.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";

                    hrefUploadForm.Visible = true;
                    hrefUploadForm.HRef = "upload_peme_form.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                }
                else if (Type == "WT" && lblWT_Notification.Text == "Y")
                {
                    lblDownloadUplaoadSts.Visible = false;

                    hrefWtCallletter.HRef = "CallLetterWrittenTest.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                    hrefWtCallletter.Visible = true;
                    lblAppSts.Visible = true;
                    lblAppSts.Text = "Shortlisted For Written Test";

                    href_Wt_Instruction_File_name.Visible = true;
                    href_Wt_Instruction_File_name.InnerText = "Download Written Test Instruction";
                    href_Wt_Instruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_WT_Instruction_File_name.Text.ToString();
                }
                else if (Type == "PI" && lblPI_Notification.Text == "Y")
                {
                    //if (lblIsExecutive.Text == "Y")
                    //{
                    //    hrefPICallletter.HRef = "Call_letter_personal_interview.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                    //}
                    //else
                    //{
                    //    hrefPICallletter.HRef = "Call_letter_personal_interviewNE.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                    //}
                    hrefPICallletter.HRef = "Call_letter_personal_interview.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                    hrefPICallletter.Visible = true;
                    lblDownloadUplaoadSts.Visible = false;
                    lblAppSts.Visible = true;
                    lblAppSts.Text = "Provisionally Shortlisted for Personal Interview";

                    hrefInstruction_File_name.Visible = true;
                    hrefInstruction_File_name.InnerText = "Download Instructions for Personal Interview";
                    hrefInstruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_Instruction_File_name.Text.ToString();
                }
                else if (Type == "FS")
                {

                    if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text == "Y")
                    {
                        lblFinalShSts.Visible = true;
                        lblFinalShSts.Text = "Final Shortlisted";
                    }
                    else if (lblPEME_SH_Sts.Text.ToString() == "U" && lblPEME_Exam_Attendance.Text == "Y")
                    {
                        lblFinalShSts.Visible = true;
                        lblFinalShSts.Text = "Not Qualified For PEME Exam";
                    }

                }
                else if (Type == "REPEME" && lblRe_Invite_PEME_Sts.Text == "Y")
                {
                    gvApplied_Job.Columns[5].Visible = false;
                    txt_PEMEDate.Visible = true;
                    btn_UpdatePEMEDate.Visible = true;

                    lblDownloadUplaoadSts.Text = "<BR/><BR/>";
                    lblAppSts.Visible = true;
                    lblAppSts.Text = "You are Re-Invited for PEME Exam";
                }
                else if (Type == "AL")
                {
                    if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text.ToString() == "Y" && lblAppointment_Letter.Text.ToString().Trim() != "")
                    {
                        lblFinalShSts.Visible = true;
                        lblFinalShSts.Text = "Final Shortlisted <br/>";

                        hrefApointmentCallletter.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblAppointment_Letter.Text.ToString().Trim();
                        hrefApointmentCallletter.Visible = true;
                        lblDownloadUplaoadSts.Visible = false;

                    }
                }
                else if (Type == "VL")
                {
                    if (lblWT_Notification.Text == "Y")
                    {
                        lblDownloadUplaoadSts.Visible = false;
                        lblAppSts.Visible = true;
                        lblAppSts.Text = "Shortlisted For Written Test. <br />";

                        hrefWtCallletter.HRef = "CallLetterWrittenTest.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                        hrefWtCallletter.Visible = true;

                        href_Wt_Instruction_File_name.Visible = true;
                        href_Wt_Instruction_File_name.InnerText = "Download Written Test Instruction";
                        href_Wt_Instruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_WT_Instruction_File_name.Text.ToString();
                    }
                    if (lblPI_Notification.Text == "Y")
                    {
                        lbl_PInotification_sts.Visible = true;
                        lbl_PInotification_sts.Text = "Shortlisted For Personal Interview.";
                        hrefPICallletter.HRef = "Call_letter_personal_interview.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);

                        hrefInstruction_File_name.InnerText = "Download Instructions for Personal Interview";
                        hrefInstruction_File_name.Visible = true;
                        hrefInstruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_Instruction_File_name.Text.ToString();
                        //if (lblIsExecutive.Text == "Y")
                        //{
                        //    hrefPICallletter.HRef = "Call_letter_personal_interview.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                        //}
                        //else
                        //{
                        //    hrefPICallletter.HRef = "Call_letter_personal_interviewNE.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);
                        //}
                        hrefPICallletter.Visible = true;
                        lblDownloadUplaoadSts.Visible = false;

                    }
                    if (lblJoining_Notification.Text == "Y")
                    {
                        if (lblsh_final.Text == "Y")
                        {
                            lbl_PEMEnotification_sts.Visible = true;
                            lbl_PEMEnotification_sts.Text = " <br /> Shortlisted For PEME.";

                            hrefPEMEForm.Visible = true;
                            hrefPEMEForm.InnerHtml = "<br />Download PEME Form <br />";
                            hrefPEMEForm.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";

                            hrefPoliceverification.Visible = true;
                            hrefPoliceverification.InnerHtml = "Download Police Verification Form <br />";
                            hrefPoliceverification.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";

                            hrefUploadForm.Visible = true;
                            hrefUploadForm.HRef = "upload_peme_form.aspx?reg_id=" + objdal.Encode(reg_id) + "&id=" + objdal.Encode(JobId);


                        }
                    }
                    if (lblFinalSh_Notification.Text == "Y")
                    {
                        if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text == "Y")
                        {
                            lbl_Finalnotification_sts.Visible = true;
                            lbl_Finalnotification_sts.Text = " <BR /> Final Shortlisted";
                        }
                        else if (lblPEME_SH_Sts.Text.ToString() == "U" && lblPEME_Exam_Attendance.Text == "Y")
                        {
                            lbl_Finalnotification_sts.Visible = true;
                            lbl_Finalnotification_sts.Text = "<BR /> Not Qualified For PEME Exam";
                        }
                    }
                    if (lblTA_Notification.Text == "Y")
                    {
                        if (lblPEME_SH_Sts.Text.ToString() == "F" && lblTAStatus.Text.ToString() == "Rejected")
                        {
                            lblTAStatus.Text = "Your TA claims is Rejected";
                        }
                        else if (lblPEME_SH_Sts.Text.ToString() == "F" && lblTAStatus.Text.ToString() == "Approved")
                        {
                            lblTAStatus.Text = "Your TA claims is Approved";
                        }
                    }
                    else
                    {
                        if (lblPEME_SH_Sts.Text.ToString() == "F" && lblTAStatus.Text.ToString() == "Pending")
                        {
                            lblTAStatus.Text = "Your TA claims is Pending";
                        }
                        else
                        {
                            lblTAStatus.Text = "NA";
                        }
                    }
                }

                #endregion

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void UpdateStatus()
    {
        try
        {

            if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null && Request.QueryString["Type"] != null)
            {

                string JobId = objdal.Decode(Request.QueryString["id"]);
                string reg_id = objdal.Decode(Request.QueryString["reg_id"]);
                string Type = Request.QueryString["Type"].ToString();

                //
                string sql = "";
                switch (Type)
                {
                    case "WT":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  WT_Notification ='V'  WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "PEME":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  Joining_Notification ='V'  WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "PI":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  PI_Notification ='V'  WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "AL":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  AppointmentLetter_Notification ='V'  WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "FS":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  FinalSh_Notification ='V'  WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "VL":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  WT_Notification ='V',PI_Notification ='V' ,Joining_Notification ='V' ,FinalSh_Notification ='V', AppointmentLetter_Notification='V' , TA_Notification='V' WHERE reg_Id ='" + reg_id + "' AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "TA_Rej":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  TA_Notification ='V'  WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "TA_App":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  TA_Notification ='V' WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    case "REPEME":
                        sql = " UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  Re_Invite_PEME_Notification ='V' WHERE reg_Id ='" + reg_id + "' AND Id ='" + JobId + "'  AND Status = 'APP' AND Del_Sts = 'N'";
                        break;
                    default:
                        sql = "";
                        break;
                }

                string connString = ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString();
                using (SqlConnection connection = new SqlConnection(connString))
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        conn.Open();
                        SqlCommand cmd = conn.CreateCommand();
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                        connection.Dispose();
                        connection.Close();
                    }
                }

            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvApplied_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "PEME_Date")
            {
                GridViewRow rowSelect = (GridViewRow)(((Button)e.CommandSource).NamingContainer);
                int rowindex = rowSelect.RowIndex;
                TextBox txt_PEMEDate = (TextBox)gvApplied_Job.Rows[rowindex].FindControl("txt_PEMEDate");
                Label lblJob_reg_No = (Label)gvApplied_Job.Rows[rowindex].FindControl("lblJob_reg_No");
                Label lblPEME_Re_Invite_Count = (Label)gvApplied_Job.Rows[rowindex].FindControl("lblPEME_Re_Invite_Count");

                string PEMEDate = objdal.DateConvert(txt_PEMEDate.Text.ToString());
                int J = 0;
                if (lblPEME_Re_Invite_Count.Text != "")
                {
                    if (!string.IsNullOrEmpty(txt_PEMEDate.Text))
                    {
                        int ReInviteCount = Convert.ToInt32(lblPEME_Re_Invite_Count.Text.ToString()) + 1;
                        if (lblPEME_Re_Invite_Count.Text == "0")
                        {
                            J = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET Re_Invite_PEME_Notification='V',Re_Invite_PEME_Sts='N' , PEME_Re_Invite_Count='" + ReInviteCount + "', PEME_Date_2='" + PEMEDate + "'   WHERE Job_reg_No='" + lblJob_reg_No.Text.ToString() + "' and IsAccepted='Y' and sh_final='Y' ");
                        }
                        else
                        {
                            J = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET Re_Invite_PEME_Notification='V',Re_Invite_PEME_Sts='N' , PEME_Re_Invite_Count='" + ReInviteCount + "', PEME_Date_3='" + PEMEDate + "'   WHERE Job_reg_No='" + lblJob_reg_No.Text.ToString() + "' and IsAccepted='Y' and sh_final='Y' ");
                        }
                        if (J > 0)
                        {
                            Response.Redirect("Dashboard.aspx", false);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Enter PEME Exam Re-Appearance Date');", true);
                        return;
                    }
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}