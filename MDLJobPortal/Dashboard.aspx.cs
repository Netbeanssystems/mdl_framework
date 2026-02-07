using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Linq;
using System.Net;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public partial class MDLJobPortal2016_Dashboard : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    string AllJobid = "";
    string flag = "";
	
	public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;
	
	
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindExecutiveJob("Y");
                btnNonExecutive.CssClass = "btn";
                btnExecutive.CssClass = "btn active";
                string userip = Request.UserHostAddress;


                string BrowserDetails = HttpContext.Current.Request.Browser.Browser;

                //cookie
                string brower1 = Request.Cookies["Tax"].Values["brower"].ToString();
                string ip = Request.Cookies["Tax"].Values["IP"].ToString();
                string key = Request.Cookies["Tax"].Values["keys"].ToString();

                if (Session["reg_id"] != null)
                {
                    Bindgrid();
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

                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lblId = (Label)e.Row.FindControl("lblId");
				Label lbl_reg_id = (Label)e.Row.FindControl("lbl_reg_id");
                Label lbl_iscompleted = (Label)e.Row.FindControl("lbl_iscompleted");
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                Label lblStage = (Label)e.Row.FindControl("lblStage");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                Label lblApp_statuswt = (Label)e.Row.FindControl("lblApp_statuswt");
                Label lblApp_statusPI = (Label)e.Row.FindControl("lblApp_statusPI");
                Label lblAppStatus = (Label)e.Row.FindControl("lblAppStatus");
                Label lblLast_date_apply = (Label)e.Row.FindControl("lblLast_date_apply");
                HtmlAnchor hrefCallletter = (HtmlAnchor)e.Row.FindControl("hrefCallletter");
                //HtmlAnchor hrefUploadChalan = (HtmlAnchor)e.Row.FindControl("hrefUploadChalan");
                //HtmlAnchor hrefdownloadChalaan = (HtmlAnchor)e.Row.FindControl("hrefdownloadChalaan");
                HtmlAnchor hrefPoliceverification = (HtmlAnchor)e.Row.FindControl("hrefPoliceverification");
                HtmlAnchor hrefUploadForm = (HtmlAnchor)e.Row.FindControl("hrefUploadForm");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");

                Label lblPEME_File = (Label)e.Row.FindControl("lblPEME_File");
                Label lblPolice_VerificationFile = (Label)e.Row.FindControl("lblPolice_VerificationFile");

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
                Label lbl_Allow_PI = (Label)e.Row.FindControl("lbl_Allow_PI");

                string Last_date_apply = lblLast_date_apply.Text.ToString();
                string roll_no = lbl_roll_no.Text.ToString();
                string login_id = lbl_login_id.Text.ToString();
                string password = lbl_password.Text.ToString();
                //
                Label lblTAStatus = (Label)e.Row.FindControl("lblTAStatus");
                HtmlAnchor hrefTAForm = (HtmlAnchor)e.Row.FindControl("hrefTAForm");
                FileUpload fu_UploadTaFile = (FileUpload)e.Row.FindControl("fu_UploadTaFile");
                Button btnTAFileSubmit = (Button)e.Row.FindControl("btnTAFileSubmit");

                Label lblTAFileName = (Label)e.Row.FindControl("lblTAFileName");
                Label lbl_IsAccepted = (Label)e.Row.FindControl("lbl_IsAccepted");

                HtmlAnchor hrefAttestation = (HtmlAnchor)e.Row.FindControl("hrefAttestation");
                HtmlAnchor hrefUploadAttestation = (HtmlAnchor)e.Row.FindControl("hrefUploadAttestation");
                Label lbluserAttestation_File_Name = (Label)e.Row.FindControl("lbluserAttestation_File_Name");
                Label lblUserAttestation_Verify_Status = (Label)e.Row.FindControl("lblUserAttestation_Verify_Status");
                Label lblAttestationSts = (Label)e.Row.FindControl("lblAttestationSts");
                HtmlAnchor hrefDownloadApp_letter = (HtmlAnchor)e.Row.FindControl("hrefDownloadApp_letter");
                //
                Label lblRe_Invite_PEME_Sts = (Label)e.Row.FindControl("lblRe_Invite_PEME_Sts");
                Label lblPEME_Verification_Sts = (Label)e.Row.FindControl("lblPEME_Verification_Sts");
                Label lblPEME_Doc_Verify_Sts = (Label)e.Row.FindControl("lblPEME_Doc_Verify_Sts");
                TextBox txt_PEMEDate = (TextBox)e.Row.FindControl("txt_PEMEDate");
                Button btn_UpdatePEMEDate = (Button)e.Row.FindControl("btn_UpdatePEMEDate");
                Label lblta = (Label)e.Row.FindControl("lblta");
                //
                Label lblPEME_Date = (Label)e.Row.FindControl("lblPEME_Date");
                Label lblPEME_Date_2 = (Label)e.Row.FindControl("lblPEME_Date_2");
                Label lblPEME_Date_3 = (Label)e.Row.FindControl("lblPEME_Date_3");
                Label lblPEME_Re_Invite_Count = (Label)e.Row.FindControl("lblPEME_Re_Invite_Count");
                //added by sagar for payment 
                HtmlAnchor hrefPay = (HtmlAnchor)e.Row.FindControl("hrefPay");
                LinkButton lbl_ProcessingFees_Id = (LinkButton)e.Row.FindControl("lbl_ProcessingFees_Id");
                Label lbl_PaymentDate = (Label)e.Row.FindControl("lbl_PaymentDate");
                HtmlAnchor hrefInstruction_File_name = (HtmlAnchor)e.Row.FindControl("hrefInstruction_File_name");
                Label lbl_Instruction_File_name = (Label)e.Row.FindControl("lbl_Instruction_File_name");
                Label lblstdComment_name = (Label)e.Row.FindControl("lblstdComment_name");
                Label lbl_WT_Instruction_File_name = (Label)e.Row.FindControl("lbl_WT_Instruction_File_name");
                //
                Label lblActivateJoiningFormLink = (Label)e.Row.FindControl("lblActivateJoiningFormLink");
                Label lblUserJoiningForm_UploadStatus = (Label)e.Row.FindControl("lblUserJoiningForm_UploadStatus");
                Label lblJoining_Id = (Label)e.Row.FindControl("lblJoining_Id");


                Label lblwrittenmarks = (Label)e.Row.FindControl("lblwrittenmarks");
                Label lbltrademarks = (Label)e.Row.FindControl("lbltrademarks");
                Label lblexpcmarks = (Label)e.Row.FindControl("lblexpcmarks");
                Label lblfinalmarks = (Label)e.Row.FindControl("lblfinalmarks");
				
				Label lblCategory = (Label)e.Row.FindControl("lblCategory");
				Label lblGeneral_fees = (Label)e.Row.FindControl("lblGeneral_fees");
				Label lblObc_fees = (Label)e.Row.FindControl("lblObc_fees");
				Label lblSt_fees = (Label)e.Row.FindControl("lblSt_fees");
				Label lblSc_fees = (Label)e.Row.FindControl("lblSc_fees");
				Label lblEWS_Category_fees = (Label)e.Row.FindControl("lblEWS_Category_fees");
				Label lblPhysical_disability_fees = (Label)e.Row.FindControl("lblPhysical_disability_fees");
				Label lblPerson_With_Disability = (Label)e.Row.FindControl("lblPerson_With_Disability");

                // added by suvarna for display scorecard
                Label lblwt_result_status = (Label)e.Row.FindControl("lblwt_result_status");
                HtmlAnchor hrefwrittentestresult = (HtmlAnchor)e.Row.FindControl("hrefwrittentestresult");

                if (!string.IsNullOrEmpty(Session["reg_id"].ToString()))
                {
                    #region redirect to preview

                    if (lbl_iscompleted.Text.ToString() == "C")
                    {

                        if (lblwrittenmarks.Text.ToString() != "9999")
                        {
                            lblwrittenmarks.Visible = true;
                            lblwrittenmarks.ForeColor = Color.Black;

                        }
                        else
                        {
                            lblwrittenmarks.Visible = true;
                            lblwrittenmarks.Text = "NA";
                        }
                        if (lbltrademarks.Text == "9999")
                        {
                            lbltrademarks.Visible = true;
                            lbltrademarks.Text = "NA";
                        }
                        else
                        {

                            lbltrademarks.Visible = true;
                        }
                        if (lblexpcmarks.Text == "9999")
                        {
                            lblexpcmarks.Visible = true;
                            lblexpcmarks.Text = "NA";
                        }
                        else
                        {
                            lblexpcmarks.Visible = true;
                        }
                        if (lblfinalmarks.Text == "9999")
                        {
                            lblfinalmarks.Visible = true;
                            lblfinalmarks.Text = "NA";
                        }
                        else
                        {

                            lblfinalmarks.Visible = true;
                        }


						if (lblCategory.Text == "General")
						{
							Session["Fees"] = lblGeneral_fees.Text;
						}
						else if (lblCategory.Text == "OBC")
						{
							Session["Fees"] = lblObc_fees.Text;
						}
						else if (lblCategory.Text == "ST")
						{
							Session["Fees"] = lblSt_fees.Text;
						}
						else if (lblCategory.Text == "SC")
						{
							Session["Fees"] = lblSc_fees.Text;
						}
						else if (lblCategory.Text == "EWS")
						{
							Session["Fees"] = lblEWS_Category_fees.Text;
						}
						else
						{
							Session["Fees"] = "";
						}

						if (lblPerson_With_Disability.Text == "Y")
						{
							Session["Fees"] = lblPhysical_disability_fees.Text;
						}

						if (!string.IsNullOrEmpty(lbl_ProcessingFees_Id.Text.ToString()))
						{
							int value = Convert.ToInt32(Session["Fees"].ToString());
							if (value > 0)
							{
								lbl_ProcessingFees_Id.Text = "Paid <br/> " + lbl_PaymentDate.Text.ToString() + "";
							}
							else
							{
								lbl_ProcessingFees_Id.Text = "Not Applicable";
								lbl_ProcessingFees_Id.Enabled = false;
							}
						}
						else
						{
							lbl_ProcessingFees_Id.Text = "Not Applicable";
							lbl_ProcessingFees_Id.Enabled = false;
						}

                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            lblLast_date_apply.Text = Last_date_apply;
                        }
                        else
                        {
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;
                        }
                        if (lblIsExecutive.Text == "Y")
                        {
                            hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
                            hrefFile.InnerText = "View Form";
                        }
                        else
                        {
                            hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "&lastdate=" +objdal.Encode(Last_date_apply)+ "";
                            hrefFile.InnerText = "View Form";
                        }
                        lblStatus.Text = "Submitted Successfully";
                        if (lbl_IsAccepted.Text == "Y")
                        {
                            if (myDate <= DateTime.Today)
                            {
                                // Start    
                                #region Application Status
                                //
                                if (lblUserJoiningForm_UploadStatus.Text == "Y")
                                {
                                    string Link = "JoiningFormPrint.aspx?JId=" + objdal.Encode(lblJoining_Id.Text.ToString());
                                    lblUserJoiningForm_UploadStatus.Text = "<br/> <a  class=\"button1\"  href=\"" + Link + "\" target=\"_blank\"> View & Download (Joining Form)  </a>";
                                    lblUserJoiningForm_UploadStatus.Visible = true;

                                    //Label lblJoining_form_sts = (Label)e.Row.FindControl("lblJoining_form_sts");
                                    //Label lblInducationMannualFilename = (Label)e.Row.FindControl("lblInducationMannualFilename");
                                    //Label lblCDARulesFilename = (Label)e.Row.FindControl("lblCDARulesFilename");
                                    //lblUserJoiningForm_UploadStatus.Visible = true;

                                    //if (lblJoining_form_sts.Text == "Y")
                                    //{
                                    //    lblUserJoiningForm_UploadStatus.Text = "<br/>Joining Form Verification Status : " + lblUserAttestation_Verify_Status.Text.ToString() + "- <a href=\"" + Link + "\" target=\"_blank\"><strong> View </strong></a>";
                                    //    if (!string.IsNullOrEmpty(lblInducationMannualFilename.Text.ToString()))
                                    //    {
                                    //        lblUserJoiningForm_UploadStatus.Text += "<br/><br/> <a href=\"writereaddata/Documents/" + lblInducationMannualFilename.Text.ToString() + "\" target=\"_blank\"><strong>View and Download Induction Manual </strong></a>";
                                    //    }
                                    //    if (!string.IsNullOrEmpty(lblCDARulesFilename.Text.ToString()))
                                    //    {
                                    //        lblUserJoiningForm_UploadStatus.Text += "<br/> <a href=\"writereaddata/Documents/" + lblCDARulesFilename.Text.ToString() + "\" target=\"_blank\"><strong> View and Download CDA Rules </strong></a>";
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    lblUserJoiningForm_UploadStatus.Text = "<br/> <a href=\"" + Link + "\" target=\"_blank\"><strong> View & Download (Joining Form) </strong></a>";
                                    //}
                                }
                                else if (lblActivateJoiningFormLink.Text == "Y")
                                {
                                    hrefUploadForm.Attributes.Add("style", "margin: 10px;");
                                    hrefUploadForm.HRef = "JoiningForm.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefUploadForm.InnerText = "Fill Joining Form";
                                    hrefUploadForm.Target = "_blank";
                                    hrefUploadForm.Visible = true;
                                }
                                if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text.ToString() == "Y" && lblUserSignedAppointment_Letter.Text != "" && lblUploadDateA_L.Text != "")
                                {
                                    hrefDownloadApp_letter.Attributes.Add("class", "button1");
                                    hrefDownloadApp_letter.Attributes.Add("style", "margin-bottom: 10px;");
                                    lblAppStatus.Text = "Medically Fit";
                                    lblAppStatus.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefDownloadApp_letter.Visible = true;
                                    hrefDownloadApp_letter.InnerHtml = "<br/>View Your Signed Appointment Letter <br/>";
                                    hrefDownloadApp_letter.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblUserSignedAppointment_Letter.Text.ToString().Trim();
                                }
                                else if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text.ToString() == "Y")
                                {
                                    lblAppStatus.Text = "Medically Fit";
                                    lblAppStatus.Visible = true;
                                    if (lblAppointment_Letter.Text.ToString().Trim() != "")
                                    {
                                        lblDownloadUplaoadSts.Visible = false;
                                        hrefDownloadApp_letter.Visible = true;
                                        hrefDownloadApp_letter.InnerHtml = "Download Appointment Letter <br/> <br/>";
                                        hrefDownloadApp_letter.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblAppointment_Letter.Text.ToString().Trim();
                                        hrefUploadSignedAppointment.Visible = true;
                                        hrefUploadSignedAppointment.HRef = "upload_appointment_letter.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    }
                                }
                                else if (lblPEME_SH_Sts.Text.ToString() == "U" && lblPEME_Exam_Attendance.Text.ToString() == "Y")
                                {
                                    lblAppStatus.Text = "PEME Exam Not Qualify. You are rejected";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblsh_final.Text.ToString() == "Y")
                                {
                                    lblAppStatus.Visible = true;
                                    Label lblPEME_upload_u_sts = (Label)e.Row.FindControl("lblPEME_upload_u_sts");
                                    if (lblPEME_upload_u_sts.Text == "Y")
                                    {
                                        lblDownloadUplaoadSts.Visible = false;
                                        lblAppStatus.Text = "PEME Exam Date : " + lblPEME_Date.Text.ToString();
                                        lblPEME_Verification_Sts.Visible = true;

                                        if (lblPEME_Doc_Verify_Sts.Text == "Y")
                                        {
                                            Label lblUserAttestation_UploadStatus = (Label)e.Row.FindControl("lblUserAttestation_UploadStatus");
                                            hrefUploadForm.Attributes.Add("style", "margin: 10px;");
                                            lblPEME_Verification_Sts.Text = "PEME Form Verified <br/><br/>";
                                            hrefUploadForm.Visible = true;
                                            hrefUploadForm.InnerText = "View and Download (PEME Form)";
                                            hrefUploadForm.Target = "_blank";
                                            hrefUploadForm.HRef = "PEME_Print.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                            if (lblUserAttestation_UploadStatus.Text == "Y")
                                            {
                                                string Link = "ViewAttestationForm.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                                lblAttestationSts.Text = "<a class=\"button1\" href=\"" + Link + "\" target=\"_blank\"><strong> View Attestation Form</strong></a>";
                                                lblAttestationSts.Visible = true;

                                                string IdentityCertificateLink = "IdentityCertificate.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                                lblAttestationSts.Text += "<br/><br/> <a class=\"button1\" href=\"" + IdentityCertificateLink + "\" target=\"_blank\"><strong>Download Identity Certificate</strong></a>";
                                                //if (!string.IsNullOrEmpty(lblUserAttestation_Verify_Status.Text.ToString()))
                                                //{
                                                //    string Link = "ViewAttestationForm.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                                //    lblAttestationSts.Text = "Attestation Form Verification Status : " + lblUserAttestation_Verify_Status.Text.ToString() + "- <a href=\"" + Link + "\" target=\"_blank\"><strong> View </strong></a>";
                                                //}
                                                //else
                                                //{
                                                //    lblAttestationSts.Text = "Attestation Form Verification Status : pending";
                                                //}
                                            }
                                            else
                                            {
                                                hrefInstruction_File_name.Visible = true;
                                                hrefInstruction_File_name.InnerText = "Upload Attestation Form";
                                                hrefInstruction_File_name.HRef = "fill_attestation_form.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                            }
                                        }
                                        else
                                        {
                                            lblPEME_Verification_Sts.Text = "PEME Document Verification Pending. <br/> <br/>";
                                        }
                                    }
                                    else
                                    {
                                        hrefCallletter.Attributes.Remove("class");
                                        lblDownloadUplaoadSts.Visible = false;
                                        lblAppStatus.Text = "Provisionally Selected For PEME Exam";
                                        lblAppStatus.Visible = true;
                                        hrefUploadForm.Visible = true;
                                        hrefUploadForm.HRef = "fill_peme_form.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    }
                                }
                                //04 03 2017
                                else if (lblsh_final.Text.ToString() == "R")
                                {
                                    lblAppStatus.Text = "Rejected For PEME Exam";
                                    lblAppStatus.Visible = true;
                                }
                                //22 03 2017  
                                //15 01 18 Directly Allow for PI Step (Shorlist Logic)
                                else if (lbl_Allow_PI.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "Y" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "" && lblPI_City.Text != "" && lblPI_venue.Text != "" && lblPI_street1.Text != "" && lblPI_date.Text != "")
                                {
                                    lblAppStatus.Text = "Provisionally Shortlisted for Personal Interview";
                                    lblAppStatus.Visible = true;
                                    hrefCallletter.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefCallletter.InnerHtml = "Download Personal Interview Call letter";

                                    hrefCallletter.HRef = "Call_letter_personal_interview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefInstruction_File_name.Visible = true;
                                    hrefInstruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_Instruction_File_name.Text.ToString();
                                }
                                //15 01 18 Directly Allow for PI Step (Reject Logic)
                                else if (lbl_Allow_PI.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "R" && roll_no == "" && login_id == "" && password == "" && lblwt_date.Text.ToString() == "")
                                {
                                    lblAppStatus.Text = "Not considered for Personal Interview";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "Y" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "" && lblPI_City.Text != "" && lblPI_venue.Text != "" && lblPI_street1.Text != "" && lblPI_date.Text != "")
                                {

                                    lblAppStatus.Text = "Provisionally Shortlisted for Personal Interview";
                                    lblAppStatus.Visible = true;
                                    hrefCallletter.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefCallletter.InnerHtml = "Download Personal Interview Call letter";

                                    hrefCallletter.HRef = "Call_letter_personal_interview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefInstruction_File_name.Visible = true;
                                    hrefInstruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_Instruction_File_name.Text.ToString();
                                }
                                //ADDED 22 03 2017
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "R" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                {
                                    lblAppStatus.Text = "Not considered for Personal Interview";
                                    lblAppStatus.Visible = true;
                                }
                                //else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && lblwt_Attendance.Text.ToString() == "N" && lblwt_result_status.Text.ToString() == "N" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                //{
                                //    lblAppStatus.Text = "Not considered for Personal Interview Because Written Test Absent ";
                                //    lblAppStatus.Visible = true;
                                //}
                                // else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && lblwt_result_status.Text.ToString() == "N" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                else if (lblApp_statuswt.Text.ToString() == "Y" && lblApp_statusPI.Text.ToString() == "N" && lblwt_result_status.Text.ToString() == "N" && lblwt_date.Text.ToString() != "")
                                {
                                    hrefCallletter.InnerHtml = "Download Written Test Call Letter";
                                    lblAppStatus.Text = "Shortlisted For WT";
                                    lblAppStatus.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefCallletter.Visible = true;
                                    hrefCallletter.HRef = "CallLetterWrittenTest.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());

                                    hrefInstruction_File_name.Visible = true;
                                    hrefInstruction_File_name.InnerText = "Download Written Test Instruction";
                                    hrefInstruction_File_name.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbl_WT_Instruction_File_name.Text.ToString();
                                }
                                //24/03/20 WT Result
                                else if (lblwt_result_status.Text.ToString() == "Y" && lblApp_statuswt.Text.ToString() == "Y" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                {
                                    lblAppStatus.Text = "Written test result is declared";
                                    lblAppStatus.Visible = true;
                                    hrefwrittentestresult.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefwrittentestresult.InnerHtml = "View Score Card";
                                    hrefwrittentestresult.HRef = "ScoreCard.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                }
                                else if (lblApp_statuswt.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "")
                                {
                                    if (!string.IsNullOrEmpty(lblstdComment_name.Text.ToString()))
                                    {
                                        lblAppStatus.Text = "Not Shortlisted for Written Test <br/>- " + lblstdComment_name.Text.ToString();
                                    }
                                    else
                                    {
                                        lblAppStatus.Text = "Not Shortlisted for Written Test";
                                    }
                                    lblAppStatus.Visible = true;
                                }
                                else
                                {
                                    lblAppStatus.Text = "NA";
                                    lblAppStatus.Visible = true;
                                }

                                //
                                #endregion
                                // End
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }
                        }
                        else
                        {
                            if (myDate <= DateTime.Today && lblApp_statuswt.Text.ToString() == "N" && roll_no == "" && login_id == "" && password == "")
                            {
                                if (!string.IsNullOrEmpty(lblstdComment_name.Text.ToString()))
                                {
                                    lblAppStatus.Text = "Not Shortlisted for Written Test <br/>- " + lblstdComment_name.Text.ToString();
                                }
                                else
                                {
                                    lblAppStatus.Text = "NA";
									//lblAppStatus.Text = "Not Shortlisted for Written Test"; Added on 10.04.24 by Sujit
                                }
                                lblAppStatus.Visible = true;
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
                        //lbl_ProcessingFees_Id.Text = "NA";
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            #region Processing Fees
                            lblStatus.Visible = true;
                            lblStatus.Text = "Processing Fee Pending";

                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            // hrefPay.Visible = true;
                            // hrefPay.HRef = "PayNow.aspx?id=" + objdal.Encode(lblId.Text.ToString());
							
							if (lblIsExecutive.Text == "Y")
							{
								hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
								hrefFile.InnerText = "Click Here to Complete";
								lblStatus.Text = "Incomplete";
							}
							else
							{
								hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
								hrefFile.InnerText = "Click Here to Complete";
								lblStatus.Text = "Incomplete";
							}

                            #endregion

                            lblLast_date_apply.Text = Last_date_apply;

                            // if (lblIsExecutive.Text == "Y")
                            // {
                                // hrefFile.HRef = "preview.aspx?id=" + objdal.Encode(lblId.Text.ToString());
                                // hrefFile.InnerText = "View Form";
                            // }
                            // else
                            // {
                                // hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
                                // hrefFile.InnerText = "View Form";
                            // }
                        }
                        else
                        {
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            //
                            lblStatus.Text = "Incomplete";
                            hrefFile.InnerText = "Last date to Apply closed";
                        }
                    }
                    else
                    {
                        lbl_ProcessingFees_Id.Text = "NA";
                        lbl_ProcessingFees_Id.Enabled = false;
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            lbl_PaymentDate.Text = "NA";
                            lbl_PaymentDate.Visible = true;

                            #region View Form column

                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            if (lblStage.Text.ToString() == "1")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "Educational_details.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                                else
                                {
                                    hrefFile.HRef = "Educational_details_NE.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                            }
                            else if (lblStage.Text.ToString() == "2")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "Educational_details.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&sts=W";
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                                else
                                {
                                    hrefFile.HRef = "Educational_details_NE.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&sts=W";
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                            }
                            else if (lblStage.Text.ToString() == "3")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "Photograph_Signature.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                                else
                                {
                                    //hrefFile.HRef = "Parent_JobInfo_NE.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.HRef = "Photograph_SignatureNE.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                            }
                            else if (lblStage.Text.ToString() == "4")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "DocumentUpload.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                                else
                                {
                                    hrefFile.HRef = "Parent_JobInfo_NE.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                            }
                            else if (lblStage.Text.ToString() == "5")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }
                                else
                                {
                                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
                                    hrefFile.InnerText = "Click Here to Complete";
                                    lblStatus.Text = "Incomplete";
                                }

                                //hrefFile.HRef = "ProcessingFees.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                //hrefFile.InnerText = "Click Here to Complete";
                                //lblStatus.Text = "Incomplete";
                            }

                            #endregion

                            lblLast_date_apply.Text = Last_date_apply;
                        }
                        else
                        {

                            if (lbl_iscompleted.Text.ToString() == "C")
                            {
                                if (lblIsExecutive.Text == "Y")
                                {
                                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "";
                                    hrefFile.InnerText = "View Form";
                                }
                                else
                                {
                                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lbl_reg_id.Text.ToString()) + "&id="+ objdal.Encode(lblId.Text.ToString()) + "&lastdate=" +objdal.Encode(Last_date_apply) +"";
                                    hrefFile.InnerText = "View Form";
                                }
                                lblStatus.Text = "Submitted Successfully";
                            }
                            else
                            {
                                hrefFile.InnerText = "Last date to Apply closed";
                                lblStatus.Text = "Incomplete";
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;

                        }
                    }
                    #endregion

                    #region Travelling Alloance Claims

                    if (lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text.ToString() == "Y" && lblUserSignedAppointment_Letter.Text != "" && lblUploadDateA_L.Text != "" && lblUserAttestation_Verify_Status.Text.ToString() == "Approved")
                    {
                        if (lblTAStatus.Text.ToString() == "N")
                        {
                            lblTAStatus.Visible = false;
                            hrefTAForm.Visible = true;
                            hrefTAForm.InnerHtml = "Download TA Form <BR/><BR/>";
                            lblta.Visible = true;
                            lblta.Text = "<BR/><BR/>";
                            fu_UploadTaFile.Visible = true;
                            btnTAFileSubmit.Visible = true;
                            hrefTAForm.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";
                        }
                        else if (lblTAStatus.Text.ToString() == "Pending")
                        {
                            lblTAStatus.Visible = true;
                            lblTAStatus.Text = "Your TA claims is Pending <br />";
                            hrefTAForm.Visible = false;
                            fu_UploadTaFile.Visible = false;
                            btnTAFileSubmit.Visible = false;
                        }
                        else if (lblTAStatus.Text.ToString() == "Approved")
                        {
                            hrefTAForm.Target = "_blank";
                            hrefTAForm.Visible = true;
                            hrefTAForm.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblTAFileName.Text.ToString().Trim();
                            hrefTAForm.InnerHtml = "View";
                            lblTAStatus.Visible = true;
                            lblTAStatus.Text = "Your TA claims is Approved-";

                            fu_UploadTaFile.Visible = false;
                            btnTAFileSubmit.Visible = false;
                        }
                        else if (lblTAStatus.Text.ToString() == "Rejected")
                        {
                            lblTAStatus.Visible = true;
                            lblTAStatus.Text = "Your TA claims is Rejected";
                            hrefTAForm.Visible = false;
                            fu_UploadTaFile.Visible = false;
                            btnTAFileSubmit.Visible = false;
                        }
                    }
                    else
                    {
                        lblTAStatus.Visible = true;
                        hrefTAForm.Visible = false;
                        fu_UploadTaFile.Visible = false;
                        btnTAFileSubmit.Visible = false;
                        lblTAStatus.Text = "NA";
                    }
                    #endregion

                    #region Attestation Form

                    //DateTime LastDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    //if (LastDate <= DateTime.Today && lblPEME_SH_Sts.Text.ToString() == "F" && lblPEME_Exam_Attendance.Text.ToString() == "Y" && lbl_iscompleted.Text.ToString() == "C" && lbl_IsAccepted.Text.ToString() == "Y")
                    //{
                    //    lblDownloadUplaoadSts.Visible = false;
                    //    Label lblUserAttestation_UploadStatus = (Label)e.Row.FindControl("lblUserAttestation_UploadStatus");
                    //    if (lblUserAttestation_UploadStatus.Text == "Y")
                    //    {
                    //        hrefAttestation.Visible = true;
                    //        hrefUploadAttestation.Visible = false;
                    //        hrefAttestation.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lbluserAttestation_File_Name.Text.ToString().Trim();
                    //        hrefAttestation.InnerHtml = "View" + "<br/><br/>";
                    //        lblUserAttestation_Verify_Status.Visible = false;
                    //        lblAttestationSts.Visible = true;
                    //        hrefAttestation.Target = "_blank";

                    //        if (lblUserAttestation_Verify_Status.Text.ToString() == "Approved")
                    //        {
                    //            //lblAttestationSts.Text = "<br/><br/>Verification of Attestation form is " + lblUserAttestation_Verify_Status.Text.ToString() + " -";
                    //            lblAttestationSts.Text = "<br/><br/>Verification of Attestation form is " + lblUserAttestation_Verify_Status.Text.ToString();
                    //            hrefAttestation.Visible = false;
                    //        }
                    //        else
                    //        {
                    //            lblAttestationSts.Text = "<br/><br/>Verification of Attestation form is " + lblUserAttestation_Verify_Status.Text.ToString() + "<br/><br/>";
                    //            hrefAttestation.Visible = false;
                    //        }

                    //    }
                    //    else
                    //    {
                    //        hrefAttestation.InnerHtml = "<br><br> Download Attestation form <br/><br/>";
                    //        hrefAttestation.Target = "_blank";
                    //        hrefAttestation.Visible = true;
                    //        hrefUploadAttestation.Visible = true;
                    //        //hrefAttestation.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";
                    //        hrefAttestation.HRef = "../writereaddata/Attestation_Form.pdf";

                    //        hrefUploadAttestation.HRef = "upload_attestation_form.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());

                    //    }
                    //}
                    #endregion

                    Label lblFinal_reject_sts = (Label)e.Row.FindControl("lblFinal_reject_sts");
                    Label lblFinal_reject_date = (Label)e.Row.FindControl("lblFinal_reject_date");
                    DateTime Last_date_Job_apply = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    //Added by sagar
                    if (Last_date_Job_apply <= DateTime.Today && lblFinal_reject_sts.Text == "Y")
                    {

                        if (!string.IsNullOrEmpty(lblstdComment_name.Text.ToString()))
                        {
                            //lblAppStatus.Text = "Not Shortlisted <br/>- " + lblstdComment_name.Text.ToString() + "<br/>(" + lblFinal_reject_date.Text + ")";
                            lblAppStatus.Text = "Not Shortlisted <br/>- " + lblstdComment_name.Text.ToString();
                        }
                        else
                        {
                            //lblAppStatus.Text = "Not Shortlisted" + "<br/>-(" + lblFinal_reject_date.Text + ")";
                            lblAppStatus.Text = "Not Shortlisted";
                        }
                        lblAppStatus.Visible = true;
                    }

                    //
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_Eligibility_Click(object sender, EventArgs e)
    {
        try
        {
            string flag = "";
            foreach (GridViewRow gr in gd_viewjob_list.Rows)
            {
                RadioButton rbtnSelect = (RadioButton)gr.FindControl("rbtnSelect");
                Label lblJobId = (Label)gr.FindControl("lblJobId");
                if (rbtnSelect.Checked)
                {
                    string reg_id = Session["reg_id"].ToString();

                    flag = "checked";

                    string s = "View_Eligibility.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblJobId.Text.ToString());
                    Server.Transfer(s, false);
                    // Response.Redirect("View_Eligibility.aspx?reg_id=" + Session["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                }
                else
                {
                    if (flag == "checked")
                    {

                    }
                    else
                    {
                        flag = "Not Checked";
                    }
                }
            }
            if (flag == "checked")
            { }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Please select Job');", true);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btnExecutive_OnClick(object sender, EventArgs e)
    {
        try
        {
            BindExecutiveJob("Y");

            btnNonExecutive.CssClass = "btn";
            btnExecutive.CssClass = "btn active";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btnNonExecutive_OnClick(object sender, EventArgs e)
    {
        try
        {
            BindExecutiveJob("N");

            btnExecutive.CssClass = "btn";
            btnNonExecutive.CssClass = "btn active";

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindExecutiveJob(string IsExecutive)
    {
        try
        {
            string AllJobId = "";
            string Where = "";
            if (IsExecutive == "s")
            {
                if (!string.IsNullOrEmpty(txtSearch.Text.ToString()))
                {
                    Where += " IsPosted='Y' ";
                }
                else
                {
                    Where += " IsExecutive='Y' AND IsPosted='Y' ";
                }
            }
            else
            {
                Where += " IsExecutive='" + IsExecutive + "' AND IsPosted='Y' ";
            }

            DataSet ds = obj_JobUser.GetJobList(Where);

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllJobId += ds.Tables[0].Rows[i]["Id"].ToString() + ",";
                }
                AllJobId = AllJobId.TrimEnd(',');
            }

            string Applied_JobId = "";

            DataSet ds_JobApplied = new DataSet();
            try
            {
                ds_JobApplied = obj_JobUser.GetAppliedJob_byRegId(Session["reg_id"].ToString());
            }
            catch
            {
                Response.Redirect("Login.aspx");
            }

            if (ds_JobApplied.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds_JobApplied.Tables[0].Rows.Count; i++)
                {
                    Applied_JobId += ds_JobApplied.Tables[0].Rows[i]["Id"].ToString() + ",";
                }
                Applied_JobId = Applied_JobId.TrimEnd(',');
            }

            string NotAppliedJobId = "";
            var AllJobids = AllJobId.ToString().Split(',');
            var Applied_JobIds = Applied_JobId.ToString().Split(',');
            var NotAppliedJobIds = AllJobids.Except(Applied_JobIds);

            foreach (string s in NotAppliedJobIds)
            {
                NotAppliedJobId += s + ",";
            }

            if (NotAppliedJobId != "")
            {

                NotAppliedJobId = NotAppliedJobId.TrimEnd(',');
                string WhereExecutive = " ";

                if (IsExecutive == "s")
                {
                    if (!string.IsNullOrEmpty(txtSearch.Text.ToString()))
                    {
                        WhereExecutive += " Job_title LIKE '%" + txtSearch.Text.ToString() + "%' AND IsPosted='Y' and Job_del_sts = 'N' and Job_sts = 'APP' AND (Job_post_date <= GETDATE())";
                    }
                    else
                    {
                        WhereExecutive += " IsExecutive='Y' AND IsPosted='Y' and Job_del_sts = 'N' and Job_sts = 'APP' AND (Job_post_date <= GETDATE())";
                    }
                }
                else
                {
                    WhereExecutive += " IsExecutive='" + IsExecutive + "' AND IsPosted='Y' and Job_del_sts = 'N' and Job_sts = 'APP' AND (Job_post_date <= GETDATE()) ";
                }

                WhereExecutive += " and convert(DATETIME, DATEADD(day,0,Last_date_apply),101)>= convert(DATETIME, getdate(), 103) ";


                DataSet dsJobNotApplied = obj_JobUser.GetJobNotApplied(NotAppliedJobId, WhereExecutive);

                if (dsJobNotApplied.Tables[0].Rows.Count > 0)
                {
                    gd_viewjob_list.DataSource = dsJobNotApplied;
                    gd_viewjob_list.DataBind();

                    lblMessage.Visible = false;
                    btn_Eligibility.Visible = true;
                    gd_viewjob_list.Visible = true;
                }
                else
                {
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "No Current Job Available.";
                    lblMessage.Visible = true;
                    btn_Eligibility.Visible = false;
                    gd_viewjob_list.Visible = false;
                }

            }
            else
            {
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Current Job Available.";
                lblMessage.Visible = true;
                btn_Eligibility.Visible = false;
                gd_viewjob_list.Visible = false;
            }
            //btnNonExecutive.CssClass = "btn";
            //btnExecutive.CssClass = "btn active";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //
    private void Bindgrid()
    {
        try
        {
            if (Session["reg_id"] != null)
            {
                DataSet ds_JobApplied = obj_JobUser.GetAppliedJob_byRegId(Session["reg_id"].ToString());
                if (ds_JobApplied.Tables[0].Rows.Count > 0)
                {
                    tblPaging.Visible = true;
                    _PageDataSource.DataSource = ds_JobApplied.Tables[0].DefaultView;
                    _PageDataSource.AllowPaging = true;
                    _PageDataSource.PageSize = gvApplied_Job.PageSize;
                    _PageDataSource.CurrentPageIndex = CurrentPage;
                    _PageDataSource.CurrentPageIndex = CurrentPage;
                    ViewState["TotalPages"] = _PageDataSource.PageCount;

                    this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                    this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                    this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                    this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                    this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                    gvApplied_Job.DataSource = _PageDataSource;
                    gvApplied_Job.DataBind();
                    gvApplied_Job.Visible = true;
                    doPaging();
                    if (_PageDataSource.PageCount == 1)
                    {
                        dlPaging.Visible = false;
                    }
                    //lblMessage.Visible = false;

                }
                else
                {
                    tblPaging.Visible = false;
                    lblAppliedJob.Visible = false;
                }
                DataSet ds_GetUserData = obj_JobUser.GetUserInfo_byRegId1(Session["reg_id"].ToString());
                if (ds_GetUserData.Tables[0].Rows.Count > 0)
                {
                    lblUsername.InnerHtml = ds_GetUserData.Tables[0].Rows[0]["first_name"].ToString();
                    lblUnique_Reg_Id.InnerHtml = ds_GetUserData.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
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
                            Bindgrid();
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Enter PEME Exam Re-Appearance Date');", true);
                        return;
                    }

                }





            }
            else if (e.CommandName == "TravellingAllonace")
            {
                GridViewRow rowSelect = (GridViewRow)(((Button)e.CommandSource).NamingContainer);
                int rowindex = rowSelect.RowIndex;

                Label lblTAStatus = (Label)gvApplied_Job.Rows[rowindex].FindControl("lblTAStatus");
                FileUpload fu_UploadTaFile = (FileUpload)gvApplied_Job.Rows[rowindex].FindControl("fu_UploadTaFile");
                Label lblJob_reg_No = (Label)gvApplied_Job.Rows[rowindex].FindControl("lblJob_reg_No");
                HtmlAnchor hrefTAForm = (HtmlAnchor)gvApplied_Job.Rows[rowindex].FindControl("hrefTAForm");
                string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/Documents/");
                string FileName = "";
                string Extension = Path.GetExtension(fu_UploadTaFile.FileName);
                if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
                    Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
                    Extension == ".pdf" || Extension == ".PDF" || Extension == ".BMP" || Extension == ".bmp" ||
                    Extension == ".DOC" || Extension == ".doc" || Extension == ".docx" || Extension == ".DOCX")
                {
                    if (fu_UploadTaFile.FileContent.Length >= 0 && fu_UploadTaFile.FileContent.Length < 700000)
                    {

                        DateTime dt = DateTime.Now;
                        string date = dt.ToString();
                        date = date.ToString().Replace("/", "");
                        date = date.ToString().Replace(":", "");
                        date = date.ToString().Replace(" ", "");
                        FileName = date + "_" + System.IO.Path.GetFileName(fu_UploadTaFile.FileName.ToString().Replace(" ", ""));
                        fu_UploadTaFile.SaveAs(filepath + "\\" + FileName.ToString());

                    }
                    else
                    {
                        flag = "true";
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('TA Upload File Size Limit Exceeds 700 KB');", true);
                    }
                }
                else
                {
                    flag = "true";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select only jpg, jpeg, bmp, png, gif, doc, docx and pdf file.');", true);
                }
                if (flag == "true")
                {
                    return;
                }

                int J = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET TAFileName='" + FileName + "' , TAStatus='Pending',TAUploadDate=getdate() WHERE Job_reg_No='" + lblJob_reg_No.Text.ToString() + "' and IsAccepted='Y' AND PEME_SH_Sts='F' AND PEME_Exam_Attendance='Y' ");
                if (J > 0)
                {
                    Bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('File Not Uploaded');", true);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    //

    #region Pagination

    #region Private Properties
    private int CurrentPage
    {
        get
        {
            object objPage = ViewState["_CurrentPage"];
            int _CurrentPage = 0;
            if (objPage == null)
            {
                _CurrentPage = 0;
            }
            else
            {
                _CurrentPage = (int)objPage;
            }
            return _CurrentPage;
        }
        set { ViewState["_CurrentPage"] = value; }
    }
    private int fistIndex
    {
        get
        {

            int _FirstIndex = 0;
            if (ViewState["_FirstIndex"] == null)
            {
                _FirstIndex = 0;
            }
            else
            {
                _FirstIndex = Convert.ToInt32(ViewState["_FirstIndex"]);
            }
            return _FirstIndex;
        }
        set { ViewState["_FirstIndex"] = value; }
    }
    private int lastIndex
    {
        get
        {

            int _LastIndex = 0;
            if (ViewState["_LastIndex"] == null)
            {
                _LastIndex = 0;
            }
            else
            {
                _LastIndex = Convert.ToInt32(ViewState["_LastIndex"]);
            }
            return _LastIndex;
        }
        set { ViewState["_LastIndex"] = value; }
    }
    #endregion

    #region PagedDataSource
    PagedDataSource _PageDataSource = new PagedDataSource();
    #endregion
    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                this.Bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void dlPaging_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {
            LinkButton lnkbtnPage = (LinkButton)e.Item.FindControl("lnkbtnPaging");
            if (lnkbtnPage.CommandArgument.ToString() == CurrentPage.ToString())
            {
                lnkbtnPage.Enabled = false;
                lnkbtnPage.Style.Add("fone-size", "25px");
                lnkbtnPage.Style.Add("fone-color", "Red");
                lnkbtnPage.ForeColor = System.Drawing.Color.Red;
                lnkbtnPage.Font.Bold = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void doPaging()
    {

        DataTable dt = new DataTable();
        try
        {
            dt.Columns.Add("PageIndex");
            dt.Columns.Add("PageText");

            fistIndex = CurrentPage - 5;


            if (CurrentPage > 5)
            {
                lastIndex = CurrentPage + 5;
            }
            else
            {
                lastIndex = 10;
            }
            if (lastIndex > Convert.ToInt32(ViewState["TotalPages"]))
            {
                lastIndex = Convert.ToInt32(ViewState["TotalPages"]);
                fistIndex = lastIndex - 10;
            }

            if (fistIndex < 0)
            {
                fistIndex = 0;
            }

            for (int i = fistIndex; i < lastIndex; i++)
            {
                DataRow dr = dt.NewRow();
                dr[0] = i;
                dr[1] = i + 1;
                dt.Rows.Add(dr);
            }

            this.dlPaging.DataSource = dt;
            this.dlPaging.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnFirst_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;//
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnNext_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage += 1;
            CurrentPage += 1;//
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnLast_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            return;
        }
        finally
        {

        }
    }
    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage -= 1;
            CurrentPage -= 1;//
            this.Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    #endregion

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            BindExecutiveJob("s");
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
	
	// Roshan

    public void Bindslipdata(string id, string regId, string jobRegNo)
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("dbo_mdl.usp_App_GetUserDatabyApplicationNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Job_Id", id);
            cmd.Parameters.AddWithValue("@Reg_Id", regId);
            cmd.Parameters.AddWithValue("@Job_Reg_No", jobRegNo);
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lbltransactionid.Text = dt.Rows[0]["PaymentId"].ToString();
                lbltrandate.Text = dt.Rows[0]["paymentdate"].ToString();
                lblbankrefrence.Text = dt.Rows[0]["TransactionId"].ToString();
                lblamount1.Text = dt.Rows[0]["Amount"].ToString();
                lbladvertisementnumber.Text = dt.Rows[0]["Advertisement_no"].ToString();
                lblapplicantname.Text = dt.Rows[0]["first_name"].ToString() + " " + dt.Rows[0]["middle_name"].ToString() + " " + dt.Rows[0]["last_name"].ToString();
                lblpostappiedfor.Text = dt.Rows[0]["Job_title"].ToString();
                lbljobregisnum.Text = dt.Rows[0]["Job_reg_No"].ToString();
                lblcategory.Text = dt.Rows[0]["Category"].ToString();
                lbldateofbirth.Text = dt.Rows[0]["date_of_birth"].ToString();
                lblapplicationsubmissiondate.Text = dt.Rows[0]["Added_On"].ToString();
                lblmobile.Text = dt.Rows[0]["mobile_no"].ToString();
                lblemailid.Text = dt.Rows[0]["primary_email"].ToString();

            }
            con.Close();
        }
    }

    protected void ProcessingFees_Click(object sender, CommandEventArgs e)
    {
		// Get the CommandArgument
		string[] commandArgs = e.CommandArgument.ToString().Split(',');

		// Extract the individual values
		string id = commandArgs[0];
		string regId = commandArgs[1];
		string jobRegNo = commandArgs[2];
        //string Job_Id = e.CommandArgument.ToString();
        Bindslipdata(id, regId, jobRegNo);
		//lbltransactionid.Text = id + ", Reg: " + regId + " Job Number: " + jobRegNo;
        // Register the startup script to call the JavaScript function
        string script = "CallPrint('ContentPlaceHolder1_divApplicantData');";
        ClientScript.RegisterStartupScript(this.GetType(), "PrintOperation", script, true);
    }

}