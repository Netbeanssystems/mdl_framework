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
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public partial class MDLJobPortal2016_Dashboard : ApprenticePortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IApp_User objApp = new App_User();
    string AllJobid = "";
    string flag = "";

    public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        HttpContext.Current.Request.Cookies.Clear();

        //string userAgent = Request.Headers["User-Agent"];
        //HttpBrowserCapabilities bc = Request.Browser;
        //string browserName = bc.Browser;
        //string userversion = Request.Browser.Version;
        //string userbrower = Request.Browser.Browser;
        //string version = userbrower + " " + userversion;
        //string IP = Request.UserHostAddress;

        //string ip1= Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; ;
        //string  ip2= Request.ServerVariables["REMOTE_ADDR"];

        //IPAddress[] localIPs = Dns.GetHostAddresses(Dns.GetHostName());
        //string sessionversion = Session["web_version"].ToString();
        //string sessionip =Session["IpAddress"].ToString();

        try
         {
            if (!IsPostBack)
            { 

                string User = string.Empty;
                HttpRequest req = System.Web.HttpContext.Current.Request;

                User = req.Browser.Browser;
                string ip = Request.UserHostAddress;
               
                if (ip == Session["IP"].ToString() && User == Session["user"].ToString())
                {
                    if (Session["reg_id"] != null)
                    {
                        BindExecutiveJob("Y");
                        Bindgrid();
                    }
                    else
                    {
                        Response.Redirect("Logout.aspx", false);
                    }
                }
                else
                {
                    Response.Redirect("Logout.aspx", false);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "MessageBox", "alert('This user is Already logged');", true);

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
                Label lbl_iscompleted = (Label)e.Row.FindControl("lbl_iscompleted");
                Label lblStage = (Label)e.Row.FindControl("lblStage");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                Label lblApp_statuswt = (Label)e.Row.FindControl("lblApp_statuswt");
                Label lblApp_statusPI = (Label)e.Row.FindControl("lblApp_statusPI");
                Label lblAppStatus = (Label)e.Row.FindControl("lblAppStatus");
                Label lblLast_date_apply = (Label)e.Row.FindControl("lblLast_date_apply");
                HtmlAnchor hrefCallletter = (HtmlAnchor)e.Row.FindControl("hrefCallletter");
                HtmlAnchor hrefPoliceverification = (HtmlAnchor)e.Row.FindControl("hrefPoliceverification");
                HtmlAnchor hrefUploadForm = (HtmlAnchor)e.Row.FindControl("hrefUploadForm");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");
                Label lblPEME_File = (Label)e.Row.FindControl("lblPEME_File");
                Label lblPolice_VerificationFile = (Label)e.Row.FindControl("lblPolice_VerificationFile");
                //Label lblPEME_Exam_Attendance = (Label)e.Row.FindControl("lblPEME_Exam_Attendance");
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

                Label lbl_ME_Shortlist_Sts = (Label)e.Row.FindControl("lbl_ME_Shortlist_Sts");
                Label lbl_ME_Date = (Label)e.Row.FindControl("lbl_ME_Date");

                string Last_date_apply = lblLast_date_apply.Text.ToString();
                string roll_no = lbl_roll_no.Text.ToString();
                string login_id = lbl_login_id.Text.ToString();
                string password = lbl_password.Text.ToString();

                Label lbl_IsAccepted = (Label)e.Row.FindControl("lbl_IsAccepted");
                HtmlAnchor hrefAttestation = (HtmlAnchor)e.Row.FindControl("hrefAttestation");
                HtmlAnchor hrefUploadAttestation = (HtmlAnchor)e.Row.FindControl("hrefUploadAttestation");
                Label lbluserAttestation_File_Name = (Label)e.Row.FindControl("lbluserAttestation_File_Name");
                Label lblUserAttestation_Verify_Status = (Label)e.Row.FindControl("lblUserAttestation_Verify_Status");
                Label lblAttestationSts = (Label)e.Row.FindControl("lblAttestationSts");
                HtmlAnchor hrefDownloadApp_letter = (HtmlAnchor)e.Row.FindControl("hrefDownloadApp_letter");
                Label lblRe_Invite_PEME_Sts = (Label)e.Row.FindControl("lblRe_Invite_PEME_Sts");
                Label lblPEME_Verification_Sts = (Label)e.Row.FindControl("lblPEME_Verification_Sts");
                Label lblPEME_Doc_Verify_Sts = (Label)e.Row.FindControl("lblPEME_Doc_Verify_Sts");
                TextBox txt_PEMEDate = (TextBox)e.Row.FindControl("txt_PEMEDate");

                Label lblPEME_Re_Invite_Count = (Label)e.Row.FindControl("lblPEME_Re_Invite_Count");
                Label lblFinal_reject_sts = (Label)e.Row.FindControl("lblFinal_reject_sts");
                Label lblFinal_reject_date = (Label)e.Row.FindControl("lblFinal_reject_date");
                Label lblstdComment_name = (Label)e.Row.FindControl("lblstdComment_name");
                Label lbl_Allow_PI = (Label)e.Row.FindControl("lbl_Allow_PI");
                HtmlAnchor hrefInstruction_File_name = (HtmlAnchor)e.Row.FindControl("hrefInstruction_File_name");
                HtmlAnchor hrefPay = (HtmlAnchor)e.Row.FindControl("hrefPay");

                LinkButton lbl_ProcessingFees_Id = (LinkButton)e.Row.FindControl("lbl_ProcessingFees_Id");
                Label lbl_PaymentDate = (Label)e.Row.FindControl("lbl_PaymentDate");
                Label lblExam_Fee = (Label)e.Row.FindControl("lblExam_Fee");
                Label lbl_IsPaid = (Label)e.Row.FindControl("lbl_IsPaid");
                Label lblWt_File_Upload_Sts = (Label)e.Row.FindControl("lblWt_File_Upload_Sts");
                Label lblPI_File_Upload_Sts = (Label)e.Row.FindControl("lblPI_File_Upload_Sts");

                Label lbl_Trade_File_Upload_Sts = (Label)e.Row.FindControl("lbl_Trade_File_Upload_Sts");

                Label lbl_Trade_sts = (Label)e.Row.FindControl("lbl_Trade_sts");
                Label lbl_TradeName = (Label)e.Row.FindControl("lbl_TradeName");
                Label lbl_Trade_Added_on = (Label)e.Row.FindControl("lbl_Trade_Added_on");

                Label lbl_Document_Verification_sts = (Label)e.Row.FindControl("lbl_Document_Verification_sts");
                Label lbl_MedicalExamSts = (Label)e.Row.FindControl("lbl_MedicalExamSts");

                if (!string.IsNullOrEmpty(Session["reg_id"].ToString()))
                {
                    #region redirect to preview

                    if (lbl_iscompleted.Text.ToString() == "C")
                    {
                        #region Payment Status Logic
                        if (lbl_IsPaid.Text.ToString() == "Y")
                        {
                            if (lblExam_Fee.Text != "0")
                            {
                                //lbl_ProcessingFees_Id.Text = "Paid <br/> " + lbl_PaymentDate.Text.ToString() + "";
                                lbl_ProcessingFees_Id.Text = "COMPLETED";
                            }
                            else
                            {
                                lbl_ProcessingFees_Id.Text = "Not Applicable";
                                lbl_ProcessingFees_Id.Enabled = false;
                            }
                        }
                        else
                        {
                            lbl_ProcessingFees_Id.Text = "NA";
                            //lbl_ProcessingFees_Id.Text = "COMPLETED";
                                lbl_ProcessingFees_Id.Enabled = false;
                        }

                        #endregion

                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            lblLast_date_apply.Text = Last_date_apply;
                        }
                        else
                        {
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;
                        }

                        hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                        hrefFile.InnerText = "View Form";

                        lblStatus.Text = "Submitted Successfully";
                        if (lbl_IsAccepted.Text == "Y")
                        {
                            if (myDate <= DateTime.Today)
                            {
                                // Start 
                                #region Application Status
                                //
                                if (lbl_Trade_File_Upload_Sts.Text == "Y" && lblsh_final.Text.ToString() == "R")
                                {
                                    lblAppStatus.Text = "Final Rejected";
                                    lblAppStatus.Visible = true;
                                }
                                else if(lbl_Trade_File_Upload_Sts.Text == "Y" && lblsh_final.Text.ToString() != "R" && lbl_Trade_sts.Text.ToString() == "Y" && lbl_Document_Verification_sts.Text.ToUpper()=="Y" && lbl_MedicalExamSts.Text.ToUpper() == "F")
                                {
                                    lblAppStatus.Text = "Final Shortlisted <br> Trade Allocated:"+ lbl_TradeName.Text.ToString();
                                    lblAppStatus.Visible = true;
                                }
                                else if (lbl_Trade_File_Upload_Sts.Text == "Y" && lblsh_final.Text.ToString() != "R" && lbl_ME_Shortlist_Sts.Text.ToString() == "Y"  && (lbl_Document_Verification_sts.Text.ToUpper() != "Y" || lbl_MedicalExamSts.Text.ToUpper() != "F"))
                                {
                                    lblAppStatus.Text = "Not Shortlisted ";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lbl_ME_Shortlist_Sts.Text.ToString() == "Y")
                                {
                                    lblAppStatus.Text = "Shortlist For Medical Examination </br> Date :" + lbl_ME_Date.Text;
                                    lblAppStatus.Visible = true;
                                    hrefCallletter.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefCallletter.InnerHtml = "Download Medical Examination Call letter";
                                    hrefCallletter.HRef = "Call_letter_medical_examination.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                }
                                else if (lbl_ME_Shortlist_Sts.Text.ToString() == "N")
                                {
                                    lblAppStatus.Text = "Not Eligible For Medical Examination";
                                    lblAppStatus.Visible = true;
                                }
                                else if (lblApp_statuswt.Text.ToString() == "Y" && roll_no != "" && login_id != "" && password != "" && lblwt_date.Text.ToString() != "")
                                {
                                    hrefCallletter.InnerHtml = "Download Written Test Call Letter";
                                    lblAppStatus.Text = "Shortlisted For WT";
                                    lblAppStatus.Visible = true;
                                    lblDownloadUplaoadSts.Visible = false;
                                    hrefCallletter.Visible = true;
                                    hrefCallletter.HRef = "CallLetterWrittenTest.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                }
                                else
                                {
                                    lblAppStatus.Text = "NA";
                                    lblAppStatus.Visible = true;
                                }
                                #endregion
                                // End
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                                lblAppStatus.Visible = true;
                            }
                        }
                        else if (lbl_IsAccepted.Text == "R")
                        {
                            // 
                            lblAppStatus.Visible = true;
                            if (myDate <= DateTime.Today && lblApp_statuswt.Text.ToString() == "N")
                            {
                                if (!string.IsNullOrEmpty(lblstdComment_name.Text.ToString()))
                                {
                                    lblAppStatus.Text = "Not Shortlisted for Written Test <br/>- " + lblstdComment_name.Text.ToString();
                                }
                                else
                                {
                                    lblAppStatus.Text = "Not Shortlisted for Written Test";
                                }
                            }
                            else
                            {
                                lblAppStatus.Text = "NA";
                            }
                            //
                        }
                        else
                        {
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                        }
                    }
                    else if (lbl_iscompleted.Text.ToString() == "P")
                    {
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {
                            #region Processing Fees

                            lbl_ProcessingFees_Id.Visible = false;
                            lblStatus.Visible = true;
                            lblStatus.Text = "Exam Fee Pending";
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            hrefPay.Visible = true;
							Session["type"]="1";
							  Session["job_id"] = lblId.Text.ToString();
                           hrefPay.HRef = "../PayNow.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
						
                       // hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(Session["job_id"].ToString());
                            //hrefPay.HRef = "../PayNow.aspx";

                            #endregion

                            lblLast_date_apply.Text = Last_date_apply;
                            hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                            hrefFile.InnerText = "View Form";

                        }
                        else
                        {
                            lblLast_date_apply.Text = "Closed on " + Last_date_apply;
                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            lblStatus.Text = "Incomplete";
                            hrefFile.InnerText = "Last date to Apply closed";

                            lbl_ProcessingFees_Id.Text = "NA";
                            lbl_ProcessingFees_Id.Enabled = false;
                        }
                    }
                    else
                    {
                        lbl_ProcessingFees_Id.Text = "NA";
                        lbl_ProcessingFees_Id.Enabled = false;
                        DateTime myDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (myDate >= DateTime.Today)
                        {

                            #region View Form column

                            lblAppStatus.Text = "NA";
                            lblAppStatus.Visible = true;
                            if (lblStage.Text.ToString() == "1")
                            {

                                hrefFile.HRef = "Educational_details.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                hrefFile.InnerText = "Click Here to Complete";
                                lblStatus.Text = "Incomplete";

                            }
                            else if (lblStage.Text.ToString() == "2")
                            {

                                hrefFile.HRef = "Parent_JobInfo.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString()) + "&sts=W";
                                hrefFile.InnerText = "Click Here to Complete";
                                lblStatus.Text = "Incomplete";

                            }
                            else if (lblStage.Text.ToString() == "3")
                            {
                                hrefFile.HRef = "Photograph_Signature.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                hrefFile.InnerText = "Click Here to Complete";
                                lblStatus.Text = "Incomplete";

                            }
                            else if (lblStage.Text.ToString() == "4")
                            {
                                hrefFile.HRef = "DocumentUpload.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                hrefFile.InnerText = "Click Here to Complete";
                                lblStatus.Text = "Incomplete";

                            }
                            else if (lblStage.Text.ToString() == "5")
                            {
                                hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                hrefFile.InnerText = "Click Here to Complete";
                                lblStatus.Text = "Incomplete";
                            }

                            #endregion

                            lblLast_date_apply.Text = Last_date_apply;
                        }
                        else
                        {

                            if (lbl_iscompleted.Text.ToString() == "C")
                            {
                                hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());
                                hrefFile.InnerText = "View Form";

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

                    //#region Attestation Form

                    //DateTime LastDate = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    //if (LastDate <= DateTime.Today && lblPEME_SH_Sts.Text.ToString() == "F" && lbl_iscompleted.Text.ToString() == "C" && lbl_IsAccepted.Text.ToString() == "Y")
                    //{
                    //    lblDownloadUplaoadSts.Visible = false;
                    //    if (lbluserAttestation_File_Name.Text != "")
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
                    //            lblAttestationSts.Text = "<br/><br/>Verification of Attestation form is " + lblUserAttestation_Verify_Status.Text.ToString() + " -";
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
                    //        hrefAttestation.HRef = "../writereaddata/1014201642816PMAdvertisement%20No.%2053%20with%20Challan.pdf";
                    //        hrefUploadAttestation.HRef = "upload_attestation_form.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(lblId.Text.ToString());

                    //    }
                    //}
                    //#endregion


                    DateTime Last_date_Job_apply = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    if (Last_date_Job_apply <= DateTime.Today && lblFinal_reject_sts.Text == "Y")
                    {

                        if (!string.IsNullOrEmpty(lblstdComment_name.Text.ToString()))
                        {
                            lblAppStatus.Text = "Not Shortlisted <br/>- " + lblstdComment_name.Text.ToString() + "<br/>(" + lblFinal_reject_date.Text + ")";
                        }
                        else
                        {
                            lblAppStatus.Text = "Not Shortlisted" + "<br/>-(" + lblFinal_reject_date.Text + ")";
                        }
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
                    Response.Redirect(s, false);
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

            //btnNonExecutive.CssClass = "btn";
            btnExecutive.CssClass = "btn active";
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
            //if (IsExecutive == "s")
            //{
            //    if (!string.IsNullOrEmpty(txtSearch.Text.ToString()))
            //    {
            //        Where += " IsPosted='Y' ";
            //    }
            //    else
            //    {
            //        Where += " IsExecutive='Y' AND IsPosted='Y' ";
            //    }
            //}
            //else
            //{
            Where += " IsPosted='Y' ";
            //}

            DataSet ds = objApp.App_GetJobList(Where);

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllJobId += ds.Tables[0].Rows[i]["Id"].ToString() + ",";
                }
                AllJobId = AllJobId.TrimEnd(',');
            }

            string Applied_JobId = "";

            DataSet ds_JobApplied = objApp.App_GetAppliedJob_byRegId(Session["reg_id"].ToString());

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
                        WhereExecutive += " IsPosted='Y' and Job_del_sts = 'N' and Job_sts = 'APP' AND (Job_post_date <= GETDATE())";
                    }
                }
                else
                {
                    WhereExecutive += " IsPosted='Y' and Job_del_sts = 'N' and Job_sts = 'APP' AND (Job_post_date <= GETDATE()) ";
                }

                WhereExecutive += " and convert(DATETIME, DATEADD(day,0,Last_date_apply),101)>= convert(DATETIME, getdate(), 103) ";


                DataSet dsJobNotApplied = objApp.App_GetJobNotApplied(NotAppliedJobId, WhereExecutive);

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

    private void Bindgrid()
    {
        try
        
        {
            if (Session["reg_id"] != null)
            {
                DataSet ds_JobApplied = objApp.App_GetAppliedJob_byRegId(Session["reg_id"].ToString());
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
                DataSet ds_GetUserData = objApp.App_GetUserInfo_byRegId1(Session["reg_id"].ToString());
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

        // Register the startup script to call the JavaScript function
        string script = "CallPrint('ContentPlaceHolder1_divApplicantData');";
        ClientScript.RegisterStartupScript(this.GetType(), "PrintOperation", script, true);
    }
}