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

public partial class MDLJobPortal2016_control_AppliedJob : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    string flag = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["reg_id"] != null)
                {
                    BindAppliedJob();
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

                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lblFormSts = (Label)e.Row.FindControl("lblFormSts");

                Label lblId = (Label)e.Row.FindControl("lblId");
                Label lbl_iscompleted = (Label)e.Row.FindControl("lbl_iscompleted");
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblStage = (Label)e.Row.FindControl("lblStage");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                Label lblApp_statuswt = (Label)e.Row.FindControl("lblApp_statuswt");
                Label lblApp_statusPI = (Label)e.Row.FindControl("lblApp_statusPI");
                Label lblAppStatus = (Label)e.Row.FindControl("lblAppStatus");
                Label lblLast_date_apply = (Label)e.Row.FindControl("lblLast_date_apply");
                HtmlAnchor hrefCallletter = (HtmlAnchor)e.Row.FindControl("hrefCallletter");
                HtmlAnchor hrefUploadChalan = (HtmlAnchor)e.Row.FindControl("hrefUploadChalan");
                HtmlAnchor hrefdownloadChalaan = (HtmlAnchor)e.Row.FindControl("hrefdownloadChalaan");
                HtmlAnchor hrefPoliceverification = (HtmlAnchor)e.Row.FindControl("hrefPoliceverification");

                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");

                Label lblPEME_File = (Label)e.Row.FindControl("lblPEME_File");
                Label lblPolice_VerificationFile = (Label)e.Row.FindControl("lblPolice_VerificationFile");
                Label lblPEME_Date = (Label)e.Row.FindControl("lblPEME_Date");
                Label lblPEME_Exam_Attendance = (Label)e.Row.FindControl("lblPEME_Exam_Attendance");

                Label lbl_roll_no = (Label)e.Row.FindControl("lbl_roll_no");
                Label lbl_login_id = (Label)e.Row.FindControl("lbl_login_id");
                Label lbl_password = (Label)e.Row.FindControl("lbl_password");

                Label lblsh_final = (Label)e.Row.FindControl("lblsh_final");

                Label lblPI_City = (Label)e.Row.FindControl("lblPI_City");
                Label lblPI_venue = (Label)e.Row.FindControl("lblPI_venue");
                Label lblPI_street1 = (Label)e.Row.FindControl("lblPI_street1");
                Label lblAppointment_Letter = (Label)e.Row.FindControl("lblAppointment_Letter");
                Label lblPI_marks = (Label)e.Row.FindControl("lblPI_marks");

                HtmlAnchor hrefUploadSignedAppointment = (HtmlAnchor)e.Row.FindControl("hrefUploadSignedAppointment");

                Label lblUserSignedAppointment_Letter = (Label)e.Row.FindControl("lblUserSignedAppointment_Letter");
                Label lblUploadDateA_L = (Label)e.Row.FindControl("lblUploadDateA_L");
                Label lblPI_date = (Label)e.Row.FindControl("lblPI_date");
                Label lblwt_date = (Label)e.Row.FindControl("lblwt_date");

                Label lblDownloadUplaoadSts = (Label)e.Row.FindControl("lblDownloadUplaoadSts");
                Label lblPI_Attendance = (Label)e.Row.FindControl("lblPI_Attendance");
                Label lblwt_Attendance = (Label)e.Row.FindControl("lblwt_Attendance");

                string Last_date_apply = lblLast_date_apply.Text.ToString();
                string roll_no = lbl_roll_no.Text.ToString();
                string login_id = lbl_login_id.Text.ToString();
                string password = lbl_password.Text.ToString();
                //
                Label lblTAStatus = (Label)e.Row.FindControl("lblTAStatus");
                HtmlAnchor hrefTAForm = (HtmlAnchor)e.Row.FindControl("hrefTAForm");

                Label lblTAFileName = (Label)e.Row.FindControl("lblTAFileName");
                Label lbl_IsAccepted = (Label)e.Row.FindControl("lbl_IsAccepted");
                Label lblUploadStatus = (Label)e.Row.FindControl("lblUploadStatus");
                Label lblTaUploadSts = (Label)e.Row.FindControl("lblTaUploadSts");
                Label lbl_Allow_PI = (Label)e.Row.FindControl("lbl_Allow_PI");
             
                //

                if (!string.IsNullOrEmpty(Request.QueryString["reg_id"]))
                {
                    #region redirect to preview

                    if (lbl_iscompleted.Text.ToString() == "C")
                    {
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            lblLast_date_apply.Text = "Open on " + Last_date_apply;
                        }
                        else
                        {
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;
                        }
                        if (lblIsExecutive.Text == "Y")
                        {
                            hrefFile.HRef = "preview.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_iscompleted.Text.ToString());
                            hrefFile.InnerText = "View Form";
                        }
                        else
                        {
                            hrefFile.HRef = "PreviewNE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_iscompleted.Text.ToString());
                            hrefFile.InnerText = "View Form";
                        }
                        lblStatus.Text = "Completed";
                        if (lbl_IsAccepted.Text == "Y")
                        {
                            if (myDate <= DateTime.Today)
                            {
                                #region Application Status

                                if (lblPEME_SH_Sts.Text.ToString() == "F")
                                {
                                    lblAppStatus.Text = "Final Shortlisted";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblPEME_SH_Sts.Text.ToString() == "U")
                                {
                                    lblAppStatus.Text = "Rejected Because PEME Exam Not Qualify";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblsh_final.Text.ToString() == "Y")
                                {
                                    lblAppStatus.Text = "Shortlisted For PEME";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblsh_final.Text.ToString() == "R")
                                {
                                    lblAppStatus.Text = "Rejected For PEME Exam";
                                    lblAppStatus.Visible = true;
                                }
                                //15 01 18 Directly Allow for PI Step (Shortlist Logic)
                                else if (lbl_Allow_PI.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "Y" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "" && lblPI_City.Text != "" && lblPI_venue.Text != "" && lblPI_street1.Text != "" && lblPI_date.Text != "")
                                {
                                    lblAppStatus.Text = "Shortlisted For PI";
                                    lblAppStatus.Visible = true;
                                }
                                //15 01 18 Directly Allow for PI Step (Reject Logic)
                                else if (lbl_Allow_PI.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "R" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "")
                                {
                                    lblAppStatus.Text = "Rejected for PI";
                                    lblAppStatus.Visible = true;
                                }

                                //
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "Y" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                {
                                    if (lblPI_date.Text.ToString() != "" && lblPI_City.Text != "" && lblPI_venue.Text != "" && lblPI_street1.Text != "")
                                    {
                                        lblAppStatus.Text = "Shortlisted For PI";
                                        lblAppStatus.Visible = true;
                                    }
                                    else
                                    {
                                        lblAppStatus.Text = "Shortlisted For WT";
                                        lblAppStatus.Visible = true;
                                    }

                                }
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "R" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                {
                                    string Where = "  Where  ";
                                    Where += " dbo_mdl.tbl_Job_Applicants.sh_PI='Y' AND dbo_mdl.tbl_Job_Applicants.PI_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblId.Text.ToString() + "' order by tbl_Job_Applicants.PI_date desc ";
                                    DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        lblAppStatus.Text = "Rejected for Personal Interview";
                                        lblAppStatus.Visible = true;
                                    }
                                    else
                                    {
                                        lblAppStatus.Text = "Shortlisted For WT";
                                        lblAppStatus.Visible = true;
                                    }
                                }
                                //
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && lblwt_Attendance.Text.ToString() == "N" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "" && (lblPI_City.Text == "" && lblPI_venue.Text == "" && lblPI_street1.Text == ""))
                                {
                                    string Where = "  Where  ";
                                    Where += " dbo_mdl.tbl_Job_Applicants.sh_PI='Y' AND dbo_mdl.tbl_Job_Applicants.PI_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblId.Text.ToString() + "' order by tbl_Job_Applicants.PI_date desc ";
                                    DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        lblAppStatus.Text = "Rejected for Personal Interview Because Written Test Absent";
                                        lblAppStatus.Visible = true;
                                    }
                                    else
                                    {
                                        lblAppStatus.Text = "Shortlisted For WT";
                                        lblAppStatus.Visible = true;
                                    }
                                }
                                //
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                {
                                    lblAppStatus.Text = "Shortlisted For WT";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblApp_statuswt.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "")
                                {
                                    string Where = "  Where  ";
                                    Where += " dbo_mdl.tbl_Job_Applicants.sh_wt='Y' AND dbo_mdl.tbl_Job_Applicants.wt_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblId.Text.ToString() + "' order by tbl_Job_Applicants.wt_date desc ";
                                    DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        lblAppStatus.Text = "Rejected for Written Test";
                                        lblAppStatus.Visible = true;
                                    }
                                }
                                else
                                {
                                    lblAppStatus.Text = "NA";
                                    lblAppStatus.Visible = true;
                                }

                                #endregion
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }


                            //Application Status region 07 04 2017 

                            //End Application Status region 07 04 2017 
                        }
                        else
                        {
                            //
                            if (myDate <= DateTime.Today && lblApp_statuswt.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "")
                            {
                                string Where = "  Where  ";
                                Where += " dbo_mdl.tbl_Job_Applicants.sh_wt='Y' AND dbo_mdl.tbl_Job_Applicants.wt_date!='' AND dbo_mdl.tbl_Job_Applicants.id='" + lblId.Text.ToString() + "' order by tbl_Job_Applicants.wt_date desc ";
                                DataSet ds = objJob.GetApplicantFeesDetails(Where);
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    lblAppStatus.Text = "Rejected for Written Test";
                                    lblAppStatus.Visible = true;
                                }
                                else
                                {
                                    lblAppStatus.Text = "NA";
                                    lblAppStatus.Visible = true;
                                }
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }
                            //
                        }
                    }
                    else if (lbl_iscompleted.Text.ToString() == "P")
                    {
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            #region Processing Fees
                            hrefUploadChalan.Visible = false;

                            lblStatus.Visible = false;
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;

                            //   hrefdownloadChalaan.HRef = "Download_Challan.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString());
                            hrefdownloadChalaan.InnerText = "Payment Pending";
                            hrefdownloadChalaan.Visible = true;

                            #endregion

                            lblLast_date_apply.Text = "Open on " + Last_date_apply;

                            if (lblIsExecutive.Text == "Y")
                            {
                                hrefFile.HRef = "preview.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_iscompleted.Text.ToString());
                                hrefFile.InnerText = "View Form";
                            }
                            else
                            {
                                hrefFile.HRef = "PreviewNE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_iscompleted.Text.ToString());
                                hrefFile.InnerText = "View Form";
                            }
                        }
                        else
                        {
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            //
                            lblStatus.Text = "Incompleted";
                            hrefFile.InnerText = "Last date to Apply closed";
                        }
                    }
                    else
                    {
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {

                            #region View Form column

                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            if (lblStage.Text.ToString() == "1")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Educational Qualification";
                                    lblStatus.Text = "Incompleted";
                                }
                                else
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Educational Qualification";
                                    lblStatus.Text = "Incompleted";
                                }
                            }
                            else if (lblStage.Text.ToString() == "2")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Work Experience";
                                    lblStatus.Text = "Incompleted";
                                }
                                else
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Work Experience";
                                    lblStatus.Text = "Incompleted";
                                }
                            }
                            else if (lblStage.Text.ToString() == "3")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Upload Photograph Signature";
                                    lblStatus.Text = "Incompleted";
                                }
                                else
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Parent Job Info";
                                    lblStatus.Text = "Incompleted";
                                }
                            }
                            else if (lblStage.Text.ToString() == "4")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {

                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Upload Document";
                                    lblStatus.Text = "Incompleted";
                                }
                                else
                                {
                                    hrefFile.Visible = false;
                                    lblFormSts.Visible = true;
                                    lblFormSts.Text = "Current Step-Final Submit";

                                    lblStatus.Text = "Incompleted";
                                }
                            }
                            else if (lblStage.Text.ToString() == "5")
                            {
                                hrefFile.Visible = false;
                                lblFormSts.Visible = true;
                                lblFormSts.Text = "Current Step-Final Submit";

                                lblStatus.Text = "Incompleted";

                                //hrefFile.HRef = "ProcessingFees.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                //hrefFile.InnerText = "Click Here to Complete";
                                //lblStatus.Text = "Incompleted";
                            }

                            #endregion

                            lblLast_date_apply.Text = "Open on " + Last_date_apply;
                        }
                        else
                        {

                            if (lbl_iscompleted.Text.ToString() == "C")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "preview.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_iscompleted.Text.ToString());
                                    hrefFile.InnerText = "View Form";
                                }
                                else
                                {
                                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_iscompleted.Text.ToString());
                                    hrefFile.InnerText = "View Form";
                                }
                                lblStatus.Text = "Completed";
                            }
                            else
                            {
                                hrefFile.InnerText = "Last date to Apply closed";
                                lblStatus.Text = "InCompleted";
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;

                        }
                    }
                    #endregion

                    #region Travelling Alloance Claims

                    if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text.ToString() == "Y" && lbl_iscompleted.Text.ToString() == "C" && lbl_IsAccepted.Text.ToString() == "Y")
                    {
                        if (lblTAStatus.Text.ToString() == "N")
                        {
                            lblTAStatus.Visible = false;
                            hrefTAForm.Visible = true;
                            hrefTAForm.HRef = "~/MDLJobPortal/writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";

                            lblTaUploadSts.Visible = true;
                            lblTaUploadSts.Text = "TA Form Upload is Pending";
                        }
                        else if (lblTAStatus.Text.ToString() == "Pending")
                        {
                            lblTAStatus.Visible = true;
                            lblTAStatus.Text = "Your TA claims Status is Pending <br />";
                            hrefTAForm.Visible = true;
                            hrefTAForm.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblTAFileName.Text.ToString().Trim();
                            hrefTAForm.InnerHtml = "View Your TA Form";


                        }
                        else if (lblTAStatus.Text.ToString() == "Approved")
                        {
                            lblTAStatus.Visible = true;
                            lblTAStatus.Text = "Your TA claims is Approved";
                            hrefTAForm.Visible = false;


                        }
                        else if (lblTAStatus.Text.ToString() == "Rejected")
                        {
                            lblTAStatus.Visible = true;
                            lblTAStatus.Text = "Your TA claims is Rejected";
                            hrefTAForm.Visible = false;
                        }
                    }
                    else
                    {
                        lblTAStatus.Visible = true;
                        hrefTAForm.Visible = false;
                        lblTAStatus.Text = "NA";
                    }
                    #endregion

                    Label lblFinal_reject_sts = (Label)e.Row.FindControl("lblFinal_reject_sts");
                    Label lblFinal_reject_date = (Label)e.Row.FindControl("lblFinal_reject_date");
                    DateTime Last_date_Job_apply = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    //Added by sagar
                    if (Last_date_Job_apply <= DateTime.Today && lblFinal_reject_sts.Text == "Y")
                    {
                        lblAppStatus.Text = "Final Rejected <br/> " + lblFinal_reject_date.Text;
                        lblAppStatus.Visible = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindAppliedJob()
    {
        try
        {
            if (Request.QueryString["reg_id"] != null && Request.QueryString["IsExe"] != null)
            {
                string reg_id = objdal.Decode(Request.QueryString["reg_id"]).ToString();
                //DataSet ds_JobApplied = obj_JobUser.GetAppliedJob_byRegId(reg_id);

                string Where = "  Where  ";
                Where += "  dbo_mdl.tbl_Job_Applicants.reg_id='" + reg_id + "' AND  dbo_mdl.tbl_post_job.IsExecutive='" + Request.QueryString["IsExe"].ToString() + "'";
                DataSet ds_JobApplied = obj_JobUser.GetAppliedJobDetails(Where);
                if (ds_JobApplied.Tables[0].Rows.Count > 0)
                {
                    gvApplied_Job.DataSource = ds_JobApplied;
                    gvApplied_Job.DataBind();
                }
                DataSet ds_GetUserData = obj_JobUser.GetUserInfo_byRegId1(reg_id);
                if (ds_GetUserData.Tables[0].Rows.Count > 0)
                {
                    lblUsername.Text = ds_GetUserData.Tables[0].Rows[0]["first_name"].ToString();
                    lblUnique_Reg_Id.Text = ds_GetUserData.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}