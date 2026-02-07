using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ClosedXML.Excel;
using System.Configuration;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web;
using System.Text;

public partial class MDLJobPortal2016_control_final_merit_list : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    string flag = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
            bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
                  //if (pageurlsts == false)
            //{
            //    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //    return;
            //}
            //if (Request.QueryString != null)
            //{
            //    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
            //    if (sts == false)
            //    {
            //        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //        return;
            //    }
            //}
            #endregion

            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
            if (Session["IsExecutive"].ToString().Trim() == "ADMINEXE")
            {
                ddlCategory.Items.Remove(ddlCategory.Items.FindByValue("N"));
            }
            else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
            {
                ddlCategory.Items.Remove(ddlCategory.Items.FindByValue("Y"));
            }

            if (!IsPostBack)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
            }
            if (Session["User_id"].ToString() == "admincmo")
            {
                btnActivateJoiningLink.Visible = false;
                btnApproveJoining.Visible = false;
                lbtn_download_excel.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Text = "";
            lblMessage.Visible = false;
            ddlJobList.Items.Clear();
            string IsExecutive = ddlCategory.SelectedValue.ToString();
            DataSet dsGetJobList = objAdmin.GetJobListForFinalMeritList(IsExecutive);
            if (dsGetJobList.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                }
            }
            else
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void btnManual_Click(object sender, EventArgs e)
    {
        try
        {
            BindData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void BindData()
    {
        try
        {
            bool IsInoutSecure1 = SecureQueryString.IsQueryStringSecure(txt_first_name.Text.ToString());
            if (IsInoutSecure1 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            bool IsInoutSecure2 = SecureQueryString.IsQueryStringSecure(txt_middle_name.Text.ToString());
            if (IsInoutSecure2 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            bool IsInoutSecure3 = SecureQueryString.IsQueryStringSecure(txt_last_name.Text.ToString());
            if (IsInoutSecure3 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }
            bool IsInoutSecure4 = SecureQueryString.IsQueryStringSecure(txt_Registration_no.Text.ToString());
            if (IsInoutSecure4 == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {
                //
                tblpaging.Visible = true;
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gvShortlisted_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gvShortlisted_list.DataSource = _PageDataSource;
                gvShortlisted_list.DataBind();
                gvShortlisted_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
                trcategary.Visible = true;
                trcategary1.Visible = true;
                lblMessage.Visible = false;
            }
            else
            {
                tblpaging.Visible = false;
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
             
                //lblMessage.Visible = true;
                //lblMessage.ForeColor = Color.Red;
                //lblMessage.Text = "Records Not Found";

                trcategary.Visible = false;
                trcategary1.Visible = false;

                ddlShortlistStatus.ClearSelection();
                ddlUserCategary.ClearSelection();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void gvShortlisted_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lblPEME_Exam_Attendance = (Label)e.Row.FindControl("lblPEME_Exam_Attendance");
                Label lblPEME_Date = (Label)e.Row.FindControl("lblPEME_Date");
                Label lblPEME_Doc_Verify_Sts = (Label)e.Row.FindControl("lblPEME_Doc_Verify_Sts");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");

                RadioButtonList rbtnFitUnfit = (RadioButtonList)e.Row.FindControl("rbtnFitUnfit");
                Label lblAppointment_Letter = (Label)e.Row.FindControl("lblAppointment_Letter");
                FileUpload fuUploadAppointmentLetter = (FileUpload)e.Row.FindControl("fuUploadAppointmentLetter");
                Button btnUploadAppointmentLetter = (Button)e.Row.FindControl("btnUploadAppointmentLetter");
                HtmlAnchor hrefAppointment = (HtmlAnchor)e.Row.FindControl("hrefAppointment");
                HtmlAnchor hrefDownloadAppointment = (HtmlAnchor)e.Row.FindControl("hrefDownloadAppointment");
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lblNotAvailSts = (Label)e.Row.FindControl("lblNotAvailSts");

                Label lblUserSignedAppointment_Letter = (Label)e.Row.FindControl("lblUserSignedAppointment_Letter");
                HtmlAnchor hrefviewSignedAppointment_Letter = (HtmlAnchor)e.Row.FindControl("hrefviewSignedAppointment_Letter");
                Label lblUploadDateA_L = (Label)e.Row.FindControl("lblUploadDateA_L");

                DropDownList ddlReplaceWith = (DropDownList)e.Row.FindControl("ddlReplaceWith");
                Label lbl_job_reg_no = (Label)e.Row.FindControl("lbl_job_reg_no");
                Label lblReplace_with = (Label)e.Row.FindControl("lblReplace_with");
                Label lbl_Replace_Sts = (Label)e.Row.FindControl("lbl_Replace_Sts");
                Label lbl_Replacement_User = (Label)e.Row.FindControl("lbl_Replacement_User");
                Label lbl_Status = (Label)e.Row.FindControl("lbl_Status");
                //
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lblTentative_Joining_Date = (Label)e.Row.FindControl("lblTentative_Joining_Date");
                
                if (lblIsExecutive.Text == "Y")
                {
                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                else
                {
                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                //
                if (lbl_Replace_Sts.Text == "Y")
                {
                    string where = " Where ";
                    where += "  dbo_mdl.tbl_Job_Applicants.Job_reg_No='" + lbl_Replacement_User.Text.ToString().Trim() + "' ";
                    DataSet ds1 = objAdmin.GetApplicantFeesDetails(where);
                    string Name1;
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        Name1 = ds1.Tables[0].Rows[0]["first_name"].ToString() + " " + ds1.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds1.Tables[0].Rows[0]["last_name"].ToString();
                        ddlReplaceWith.Enabled = false;
                        lbl_Status.Text = "This applicant has been replaced by " + lbl_Replacement_User.Text.ToString() + "- " + Name1 + " applicant";
                        lbl_Status.Visible = true;
                    }
                }
                DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasueReplaceWith(lbl_job_reg_no.Text.ToString()));
                ddlReplaceWith.Items.Add(new ListItem("Select", "0"));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string Job_reg_No = dr["Job_reg_No"].ToString() + "-" + dr["first_name"].ToString() + " " + dr["middle_name"].ToString() + " " + dr["last_name"].ToString();
                        ddlReplaceWith.Items.Add(new ListItem(Job_reg_No, dr["Job_reg_No"].ToString()));
                    }
                }
                if (lblReplace_with.Text != "")
                {
                    ddlReplaceWith.Items.FindByValue(lblReplace_with.Text.ToString().Trim()).Selected = true;
                }

                if (lblPEME_SH_Sts.Text.ToString().Trim() == "F" && lblUserSignedAppointment_Letter.Text != "" && lblUploadDateA_L.Text != "")
                {
                    hrefviewSignedAppointment_Letter.Visible = true;
                    hrefviewSignedAppointment_Letter.InnerHtml = "View Signed Appointment Letter <br/>";
                  
                    hrefviewSignedAppointment_Letter.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblUserSignedAppointment_Letter.Text.ToString().Trim();
                    lblTentative_Joining_Date.Visible = true;
                    lblUploadDateA_L.Visible = true;
                    lblTentative_Joining_Date.Text = " Tentative Joining Date " + lblTentative_Joining_Date.Text.ToString();
                    lblUploadDateA_L.Text = "<br/><br/>Updated on " + lblUploadDateA_L.Text.ToString();
                }
                else
                {
                    lblUploadDateA_L.Visible = true;
                    lblUploadDateA_L.Text = "Not Uploaded";
                }

                if (lblAppointment_Letter.Text.ToString() != "" && lblPEME_SH_Sts.Text.ToString().Trim() == "F")
                {
                    fuUploadAppointmentLetter.Visible = false;
                    btnUploadAppointmentLetter.Visible = false;
                    hrefAppointment.Visible = true;
                    hrefAppointment.HRef = "~/MDLJobPortal/writereaddata/Documents/" + lblAppointment_Letter.Text.ToString().Trim();
                }

                if (lblPEME_SH_Sts.Text.ToString().Trim() == "H")
                {
                    fuUploadAppointmentLetter.Visible = false;
                    btnUploadAppointmentLetter.Visible = false;

                    lblAppointment_Letter.Visible = true;
                    lblAppointment_Letter.Text = "Not Shortlisted";

                    rbtnFitUnfit.Items.FindByValue(lblPEME_SH_Sts.Text.ToString().Trim()).Selected = true;
                    lblPEME_SH_Sts.Text = "Hold";
                    lblNotAvailSts.Visible = true;
                    lblNotAvailSts.Text = "Not Shortlisted";
                }
                else if (lblPEME_SH_Sts.Text.ToString().Trim() == "F")
                {
                    rbtnFitUnfit.Enabled = false;
                    lblNotAvailSts.Visible = false;
                    rbtnFitUnfit.Items.FindByValue(lblPEME_SH_Sts.Text.ToString().Trim()).Selected = true;
                    lblPEME_SH_Sts.Text = "Fit";
                    hrefDownloadAppointment.Visible = true;
                    hrefDownloadAppointment.HRef = "appointment_letter.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                }
                else if (lblPEME_SH_Sts.Text.ToString().Trim() == "U")
                {
                    rbtnFitUnfit.Enabled = false;
                    fuUploadAppointmentLetter.Visible = false;
                    btnUploadAppointmentLetter.Visible = false;

                    lblAppointment_Letter.Visible = true;
                    lblAppointment_Letter.Text = "Not Shortlisted";

                    lblNotAvailSts.Visible = true;
                    lblNotAvailSts.Text = "Not Shortlisted";
                    rbtnFitUnfit.Items.FindByValue(lblPEME_SH_Sts.Text.ToString().Trim()).Selected = true;
                    lblPEME_SH_Sts.Text = "Unfit";
                }

                if (lblPEME_Exam_Attendance.Text.ToString().Trim() == "Y")
                {
                    lblPEME_Exam_Attendance.Text = "Yes";
                }
                else
                {
                    lblPEME_Exam_Attendance.Text = "No";
                }
                if (lblPEME_Doc_Verify_Sts.Text.ToString().Trim() == "Y")
                {
                    lblPEME_Doc_Verify_Sts.Text = "YES";
                }
                else
                {
                    lblPEME_Doc_Verify_Sts.Text = "NO";
                }
                //Joining Form

                Label lblActivateJoiningFormLink = (Label)e.Row.FindControl("lblActivateJoiningFormLink");
                Label lblUserJoiningForm_UploadStatus = (Label)e.Row.FindControl("lblUserJoiningForm_UploadStatus");
                Label lblJoining_Id = (Label)e.Row.FindControl("lblJoining_Id");
                Label lblJoining_form_sts = (Label)e.Row.FindControl("lblJoining_form_sts");

                if (lblUserJoiningForm_UploadStatus.Text=="Y")
                {
                    string JFUrl = "JoiningFormPrint.aspx?JId=" + objdal.Encode(lblJoining_Id.Text.ToString());
                    lblUserJoiningForm_UploadStatus.Visible = true;
                    if (lblJoining_form_sts.Text=="Y")
                    {
                        lblUserJoiningForm_UploadStatus.Text = "Joining Form <br/>Approved - <a target=\"_blank\" href=\"" + JFUrl + "\">View</a>";
                    }
                    else
                    {
                        lblUserJoiningForm_UploadStatus.Text = " <a target=\"_blank\" href=\"" + JFUrl + "\">View</a> ";
                    }
                }
                else if (lblActivateJoiningFormLink.Text=="Y")
                {
                    lblActivateJoiningFormLink.Text = "Joining Form Link Activated.";
                    lblActivateJoiningFormLink.ForeColor = System.Drawing.Color.Green;
                    lblActivateJoiningFormLink.Font.Bold = true;
                    lblActivateJoiningFormLink.Visible = true;
                }
                else
                {
                    lblActivateJoiningFormLink.Text = "Joining Form Link Not Activated";
                    lblActivateJoiningFormLink.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private string strCheckBoxId(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {
                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)dg.FindControl("lblApplicantID");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)dg.FindControl("lblApplicantID");
                        string p_id = lbl_id.Text;
                        id = id + "," + p_id + "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }

    private string strFitUnFitHold(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {

                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        RadioButtonList FitUnfit = (RadioButtonList)dg.FindControl("rbtnFitUnfit");
                        string p_id = FitUnfit.SelectedValue.ToString();
                        id = "" + p_id + "";
                    }
                    else
                    {
                        RadioButtonList FitUnfit = (RadioButtonList)dg.FindControl("rbtnFitUnfit");
                        string p_id = FitUnfit.SelectedValue.ToString();
                        id = id + "," + p_id + "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }

    private string strJobRegiNumber(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {

                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_job_reg_no = (Label)dg.FindControl("lbl_job_reg_no");
                        string p_id = lbl_job_reg_no.Text.ToString();
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_job_reg_no = (Label)dg.FindControl("lbl_job_reg_no");
                        string p_id = lbl_job_reg_no.Text.ToString();
                        id = id + "," + p_id + "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }

    protected void btnFinalShortlist_Click(object sender, EventArgs e)
    {
        try
        {
            string JobRegNo = "";
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            string FitUnFitHoldStatus = strFitUnFitHold(gvShortlisted_list);
            FitUnFitHoldStatus = FitUnFitHoldStatus.TrimEnd(',').ToString();
            string JobRegistrationNumber = strJobRegiNumber(gvShortlisted_list);
            JobRegistrationNumber = JobRegistrationNumber.TrimEnd(',').ToString();
            string ReplaceJobRegiNumber = strReplaceWith(gvShortlisted_list);
            ReplaceJobRegiNumber = ReplaceJobRegiNumber.TrimEnd(',').ToString();

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                string[] Applicant = Applicant_ID.ToString().Split(',');
                string[] FitUnFitHold = FitUnFitHoldStatus.ToString().Split(',');
                string[] JobRegNumber = JobRegistrationNumber.ToString().Split(',');
                string[] ReplaceJobRegi = ReplaceJobRegiNumber.ToString().Split(',');
                int J = 0;
                for (int i = 0; i < Applicant.Length; i++)
                {
                    string FitUnFitHold1 = FitUnFitHold[i].ToString();
                    string JobRegNumber1 = JobRegNumber[i].ToString();
                    string ReplaceJobRegi1 = ReplaceJobRegi[i].ToString();

                    if (FitUnFitHold1 == "F")
                    {
                        string sqlQuery1 = " UPDATE dbo_mdl.tbl_Job_Applicants SET Replacement_User='',Replace_with='" + ReplaceJobRegi1 + "  ', PEME_SH_Sts='" + FitUnFitHold1 + "  ',Replace_Sts='N', FinalSh_Notification='Y'  WHERE Job_reg_No='" + JobRegNumber1 + "' and  IsAccepted='Y'  AND PEME_Exam_Attendance='Y' ";
                        J = objdal.ExecNonQuery(sqlQuery1);
                        if (ReplaceJobRegi1 != "0")
                        {
                            string sqlQuery2 = " UPDATE dbo_mdl.tbl_Job_Applicants SET Replace_with='', Replacement_User='" + JobRegNumber1 + "',Replace_Sts='Y'  WHERE Job_reg_No='" + ReplaceJobRegi1 + "' and  IsAccepted='Y'  AND PEME_Exam_Attendance='Y' ";
                            int M = objdal.ExecNonQuery(sqlQuery2);
                        }
                    }
                    else
                    {
                        string sqlQuery3 = " UPDATE dbo_mdl.tbl_Job_Applicants SET Replace_with='',PEME_SH_Sts='" + FitUnFitHold1 + "  ', Replace_Sts='N', FinalSh_Notification='Y'  WHERE Job_reg_No='" + JobRegNumber1 + "' and  IsAccepted='Y'  AND PEME_Exam_Attendance='Y' ";
                        J = objdal.ExecNonQuery(sqlQuery3);
                    }

                    if (J > 0)
                    {
                        if (FitUnFitHold1 != "H")
                        {
                            generate_mail(JobRegNumber1);
                        }

                    }
                    else
                    {
                        JobRegNo += JobRegNumber1;
                    }
                }
                BindData();
                if (JobRegNo == "")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Shortlisted Successfully and Mail sent to Respective Candidate Email Id";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Shortlisted Successfully  Except Job Registration Number " + JobRegNo + " Not shortlisted";
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select first checkboxes');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgbtnShortlisted_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlCategory.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0")
            {
                object[] Data = new object[5];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = "Y";

                DataSet ds = objAdmin.GetShortlistedApplicantForFinal(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Logic

                    string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "ShortlistedForFinalList.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 18;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;
                    worksheet.Cell(1, 7).Style.Font.Bold = true;
                    worksheet.Cell(1, 8).Style.Font.Bold = true;
                    worksheet.Cell(1, 9).Style.Font.Bold = true;
                    worksheet.Cell(1, 10).Style.Font.Bold = true;
                    worksheet.Cell(1, 11).Style.Font.Bold = true;
                    worksheet.Cell(1, 12).Style.Font.Bold = true;
                    worksheet.Cell(1, 13).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Registration No";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "User Name";
                    worksheet.Cell(1, 4).Value = "Date of Birth";
                    worksheet.Cell(1, 5).Value = "Gender";
                    worksheet.Cell(1, 6).Value = "Email ID";
                    worksheet.Cell(1, 7).Value = "Alternate Email ID";
                    worksheet.Cell(1, 8).Value = "Mobile No";
                    worksheet.Cell(1, 9).Value = "Marital Status";
                    worksheet.Cell(1, 10).Value = "Nationality";
                    worksheet.Cell(1, 11).Value = "Religion";
                    worksheet.Cell(1, 12).Value = "Category";
                    worksheet.Cell(1, 13).Value = "Status";

                    int iRowCnt = 2;
                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["date_of_birth"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["primary_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["alternate_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["mobile_no"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["Marital_Status"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 10).Value = ds.Tables[0].Rows[j]["Nationality"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 11).Value = ds.Tables[0].Rows[j]["Religion"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 12).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 13).Value = ds.Tables[0].Rows[j]["Status"].ToString().Trim();
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=ShortlistedForFinalList.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();

                    #endregion
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void imgbtnNotShortlisted_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlCategory.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0")
            {
                object[] Data = new object[5];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = "N";

                DataSet ds = objAdmin.GetShortlistedApplicantForFinal(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Logic

                    string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "NotShortlistedForFinalList.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 18;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;
                    worksheet.Cell(1, 7).Style.Font.Bold = true;
                    worksheet.Cell(1, 8).Style.Font.Bold = true;
                    worksheet.Cell(1, 9).Style.Font.Bold = true;
                    worksheet.Cell(1, 10).Style.Font.Bold = true;
                    worksheet.Cell(1, 11).Style.Font.Bold = true;
                    worksheet.Cell(1, 12).Style.Font.Bold = true;
                    worksheet.Cell(1, 13).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Registration No";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "User Name";
                    worksheet.Cell(1, 4).Value = "Date of Birth";
                    worksheet.Cell(1, 5).Value = "Gender";
                    worksheet.Cell(1, 6).Value = "Email ID";
                    worksheet.Cell(1, 7).Value = "Alternate Email ID";
                    worksheet.Cell(1, 8).Value = "Mobile No";
                    worksheet.Cell(1, 9).Value = "Marital Status";
                    worksheet.Cell(1, 10).Value = "Nationality";
                    worksheet.Cell(1, 11).Value = "Religion";
                    worksheet.Cell(1, 12).Value = "Category";
                    worksheet.Cell(1, 13).Value = "Status";

                    int iRowCnt = 2;
                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["date_of_birth"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["primary_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["alternate_email"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["mobile_no"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["Marital_Status"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 10).Value = ds.Tables[0].Rows[j]["Nationality"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 11).Value = ds.Tables[0].Rows[j]["Religion"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 12).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 13).Value = ds.Tables[0].Rows[j]["Status"].ToString().Trim();
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=NotShortlistedForFinalList.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();

                    #endregion
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlUserCategary_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindData();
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

    protected void gvShortlisted_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            GridViewRow rowSelect = (GridViewRow)(((Button)e.CommandSource).NamingContainer);
            int rowindex = rowSelect.RowIndex;
            FileUpload fuUploadAppointmentLetter = (FileUpload)gvShortlisted_list.Rows[rowindex].FindControl("fuUploadAppointmentLetter");
            Label lbl_job_reg_no = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lbl_job_reg_no");
            Label lblPEME = (Label)gvShortlisted_list.Rows[rowindex].FindControl("lblPEME");

            string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/Documents/");
            string FileName = "";
            string Extension = Path.GetExtension(fuUploadAppointmentLetter.FileName);
            if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
                Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" || Extension == ".XPS" || Extension == ".xps" ||
                Extension == ".pdf" || Extension == ".PDF" || Extension == ".BMP" || Extension == ".bmp" ||
                Extension == ".DOC" || Extension == ".doc" || Extension == ".docx" || Extension == ".DOCX")
            {
                if (fuUploadAppointmentLetter.FileContent.Length >= 0 && fuUploadAppointmentLetter.FileContent.Length < 700000)
                {

                    DateTime dt = DateTime.Now;
                    string date = dt.ToString();
                    date = date.ToString().Replace("/", "");
                    date = date.ToString().Replace(":", "");
                    date = date.ToString().Replace(" ", "");
                    FileName = date + "_" + System.IO.Path.GetFileName(fuUploadAppointmentLetter.FileName.ToString().Replace(" ", ""));
                    fuUploadAppointmentLetter.SaveAs(filepath + "\\" + FileName.ToString());

                }
                else
                {
                    flag = "true";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Upload File Size Limit Exceeds 700 KB');", true);
                }
            }
            else
            {
                flag = "true";
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please select only doc,docx,jpg, jpeg, bmp, png, gif and pdf file.');", true);
            }
            if (flag == "true")
            {
                return;
            }

            int J = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET Appointment_Letter='" + FileName + "' ,AppointmentLetter_Notification='Y' , AppointmentLetter_IssueDate=getdate()  WHERE Job_reg_No='" + lbl_job_reg_no.Text.ToString() + "' and PEME_SH_Sts='" + lblPEME.Text.ToString() + "' and  IsAccepted='Y'  AND PEME_Exam_Attendance='Y' ");
            if (J > 0)
            {
                BindData();
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('File Uploaded Succesfully');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('File Not Uploaded');", true);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            DataSet ds = objAdmin.GetApplicantFeesDetails(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {

                #region Logic

                string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "ShortlistedForFinalList.xlsx";
                File.Delete(path);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Sheet1");
                var cols = worksheet.Columns();
                cols.Width = 18;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 2).Style.Font.Bold = true;
                worksheet.Cell(1, 3).Style.Font.Bold = true;
                worksheet.Cell(1, 4).Style.Font.Bold = true;
                worksheet.Cell(1, 5).Style.Font.Bold = true;
                worksheet.Cell(1, 6).Style.Font.Bold = true;
                worksheet.Cell(1, 7).Style.Font.Bold = true;
                worksheet.Cell(1, 8).Style.Font.Bold = true;
                worksheet.Cell(1, 9).Style.Font.Bold = true;
                worksheet.Cell(1, 10).Style.Font.Bold = true;
                worksheet.Cell(1, 11).Style.Font.Bold = true;
                worksheet.Cell(1, 12).Style.Font.Bold = true;
                //worksheet.Cell(1, 13).Style.Font.Bold = true;

                worksheet.Cell(1, 1).Value = "Sr.No";
                worksheet.Cell(1, 2).Value = "Candidate Full Name";
                worksheet.Cell(1, 3).Value = "Job Registration Number";
                worksheet.Cell(1, 4).Value = "Category";
                worksheet.Cell(1, 5).Value = "Gender";
                worksheet.Cell(1, 6).Value = "PEME Exam Date";
                worksheet.Cell(1, 7).Value = "Document Verify Status";
                worksheet.Cell(1, 8).Value = "PEME Exam Attendance Status";
                worksheet.Cell(1, 9).Value = "Final Shortlist Status";
                worksheet.Cell(1, 10).Value = "Upload Appointment Letter";
                worksheet.Cell(1, 11).Value = "User Signed Appointment Letter";
                worksheet.Cell(1, 12).Value = "Replacement";
                //worksheet.Cell(1, 12).Value = "Category";
                //worksheet.Cell(1, 13).Value = "Shortlisted For PEME";



                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    int Index1 = j + 1;
                    string FullName = ds.Tables[0].Rows[j]["salutation"].ToString() + " " + ds.Tables[0].Rows[j]["first_name"].ToString() + " " + ds.Tables[0].Rows[j]["middle_name"].ToString() + " " + ds.Tables[0].Rows[j]["last_name"].ToString();
                    worksheet.Cell(iRowCnt, 1).Value = Index1;
                    worksheet.Cell(iRowCnt, 2).Value = FullName;
                    worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["gender"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["PEME_Date"].ToString().Trim();
                    if (ds.Tables[0].Rows[j]["PEME_Doc_Verify_Sts"].ToString() == "Y")
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "Yes";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 7).Value = "No";
                    }

                    if (ds.Tables[0].Rows[j]["PEME_Exam_Attendance"].ToString() == "Y")
                    {
                        worksheet.Cell(iRowCnt, 8).Value = "Yes";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 8).Value = "No";
                    }
                    if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F")
                    {
                        worksheet.Cell(iRowCnt, 9).Value = "Fit";
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "U")
                    {
                        worksheet.Cell(iRowCnt, 9).Value = "Unfit";
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "H")
                    {
                        worksheet.Cell(iRowCnt, 9).Value = "Hold";
                    }
                    if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F" && ds.Tables[0].Rows[j]["Appointment_Letter"].ToString() != "")
                    {
                        worksheet.Cell(iRowCnt, 10).Value = "Uploaded";
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F")
                    {
                        worksheet.Cell(iRowCnt, 10).Value = "Not Uploaded";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 10).Value = "Not Shortlisted";
                    }

                    if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F" && ds.Tables[0].Rows[j]["UserSignedAppointment_Letter"].ToString() != "" && ds.Tables[0].Rows[j]["UploadDateA_L"].ToString() != "")
                    {
                        worksheet.Cell(iRowCnt, 11).Value = "Uploaded";
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F")
                    {
                        worksheet.Cell(iRowCnt, 11).Value = "Not Uploaded";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 11).Value = "Not Shortlisted";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["replace_with"].ToString()))
                    {
                        string where = " Where ";
                        where += "  dbo_mdl.tbl_Job_Applicants.Job_reg_No='" + ds.Tables[0].Rows[j]["replace_with"].ToString().Trim() + "' ";
                        DataSet ds1 = objAdmin.GetApplicantFeesDetails(where);
                        string Name;
                        if (ds1.Tables[0].Rows.Count > 0)
                        {
                            Name = ds1.Tables[0].Rows[0]["first_name"].ToString() + " " + ds1.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds1.Tables[0].Rows[0]["last_name"].ToString();
                        }
                        else
                        {
                            Name = "";
                        }
                        worksheet.Cell(iRowCnt, 12).Value = " Yes (With Replacement " + ds.Tables[0].Rows[j]["replace_with"].ToString() + " " + Name + ")";
                    }
                    else if (ds.Tables[0].Rows[j]["Replace_Sts"].ToString() == "Y" && (!string.IsNullOrEmpty(ds.Tables[0].Rows[j]["Replacement_User"].ToString())))
                    {
                        string where = " Where ";
                        where += "  dbo_mdl.tbl_Job_Applicants.Job_reg_No='" + ds.Tables[0].Rows[j]["Replacement_User"].ToString().Trim() + "' ";

                        DataSet ds1 = objAdmin.GetApplicantFeesDetails(where);
                        string Name;
                        if (ds1.Tables[0].Rows.Count > 0)
                        {
                            Name = ds1.Tables[0].Rows[0]["first_name"].ToString() + " " + ds1.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds1.Tables[0].Rows[0]["last_name"].ToString();
                        }
                        else
                        {
                            Name = "";
                        }
                        worksheet.Cell(iRowCnt, 12).Value = "Joining Cancel --Replacement User -" + ds.Tables[0].Rows[j]["Replacement_User"].ToString() + "-" + Name + "";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 12).Value = "";
                    }


                    iRowCnt = iRowCnt + 1;
                }

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=Final_Shortlist.xlsx");
                workbook.SaveAs(path);
                Response.TransmitFile(path);
                Response.End();

                #endregion
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                return;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlShortlistStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            BindData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private string WhereClasue()
    {
        string Where = "  Where ";
        try
        {
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y' AND ";
            Where += " tbl_Job_Applicants.PEME_Exam_Attendance='Y' ";

            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Where += " AND  tbl_Job_Applicants.Category='" + ddlUserCategary.SelectedItem.Text.ToString().Trim() + "'  ";
            }
            if (ddlShortlistStatus.SelectedValue.ToString() != "0")
            {
                Where += " AND  tbl_Job_Applicants.PEME_SH_Sts='" + ddlShortlistStatus.SelectedValue.ToString().Trim() + "'  ";
            }
            if (!string.IsNullOrEmpty(txt_first_name.Text.ToString().Trim()))
            {
                Where += " AND dbo.tbl_user_registration.first_name LIKE ('%" + txt_first_name.Text.ToString().Trim() + "%')   ";
            }
            if (!string.IsNullOrEmpty(txt_middle_name.Text.ToString().Trim()))
            {
                Where += " AND dbo.tbl_user_registration.middle_name LIKE ('%" + txt_middle_name.Text.ToString().Trim() + "%')   ";
            }
            if (!string.IsNullOrEmpty(txt_last_name.Text.ToString().Trim()))
            {
                Where += " AND dbo.tbl_user_registration.last_name LIKE ('%" + txt_last_name.Text.ToString().Trim() + "%')   ";
            }
            if (!string.IsNullOrEmpty(txt_Registration_no.Text.ToString().Trim()))
            {
                Where += " AND  tbl_Job_Applicants.Job_reg_No LIKE ('%" + txt_Registration_no.Text.ToString().Trim() + "%') ";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return Where;
    }

    private void generate_mail(string Job_reg_No)
    {
        try
        {
            string Where = "  Where ";
            Where += " tbl_Job_Applicants.Job_reg_No='" + Job_reg_No + "' And ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                StringBuilder Message = new StringBuilder();
                string subject = "";

                if (ds.Tables[0].Rows[0]["PEME_SH_Sts"].ToString() == "F")
                {

                    string JobId = ds.Tables[0].Rows[0]["Id"].ToString();
                    int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_Candidate_Audit_Trail (can_id,user_id,action,doc,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Final Shortlisted', GETDATE(), " + JobId + ")");

                    //
                    //Message = "Congratulation...!!!<br/><br/> You are Shortlisted for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " Advertisement No- " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                    subject = "Offer of Appointment - MDL";
                    Message.Append("This has reference to your Provisional Selection to the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " against advertisement no. " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString() + ".<br/>");
                    Message.Append("We are pleased to inform that, consequent to your Pre Employment Medical Examination, you have been certified Medically <strong>FIT</strong> by our Chief Medical Officer, MDL.<br/><br/>");
                    Message.Append("Offer of appointment (Original) for the said post can be downloaded by logging into MDL Online Recruitment Portal. Please sign the duplicate copy of this letter and upload the same on MDL Online Recruitment Portal alongwith the tentative date of joining. <br/><br/>");
                    Message.Append("You are advised to report for Joining with following: <br/>");
                    Message.Append(" · Original Police Verification Report  <br/>");
                    Message.Append(" · Three passport size and 02 stamp size photographs (Red Background)<br/>");
                    Message.Append(" · All Original Documents in support of your eligibility. (Date of Birth, Educational Qualification etc.)<br/>");
                    Message.Append(" · Original Relieving and Experience letter from present employer (if applicable)<br/>");
                    Message.Append(" · SC/ST/NCL Certificate, if applicable. OBC (NCL) Certificate in Central Government format which should not be more than 1 year old as on date of submission of certificate.<br/>");
                    Message.Append(" · Self Attested Photocopy of all the original documents mentioned above.<br/>");
                    Message.Append(" · PAN Card copy, Aadhar Card and 1 cancelled cheque<br/>");
                    Message.Append(" · Judicial Stamp Paper of Rs.500 (applicable for Executive Trainee post only). Stamp Paper should be purchased in Mumbai.<br/><br/>");
                    Message.Append(" Please note that use of Smart Phones is strictly prohibited in MDL premises. However, use of Mobile phone with basic features (Without Camera) is allowed.<br/>");
                    Message.Append(" In case of any queries / issues please feel free to contact the undersigned.<br/>");

                }
                else if (ds.Tables[0].Rows[0]["PEME_SH_Sts"].ToString() == "U")
                {
                    subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Shortlist Status Mail";
                    string JobId = ds.Tables[0].Rows[0]["Id"].ToString();
                    int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_Candidate_Audit_Trail (can_id,user_id,action,doc,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Rejected in Final Merit List', GETDATE(), " + JobId + ")");

                    Message.Append("You Are Not Qualify in PEME Exam for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " Advertisement No- " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString());
                    Message.Append("<br/><br/> Your Job Registration Number is " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString());
                }

                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString();

                StringBuilder strbody = new StringBuilder();


                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();

                strbody.Append("<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>");
                strbody.Append("<b>Dear " + FullName + "</b><br/><b>Registration No. " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "</b><br/><br/>" + Message.ToString() + " ");
                strbody.Append("<br /><br /><br />Regards,<br>HR Executives Recruitment Section<br/>Mazagon Dock Shipbuilders Limited.<br/><br/>");
                strbody.Append("<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>");
                objdal.sendMail(to, from, strbody.ToString(), subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //Paging
    #region Paging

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
            this.BindData();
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
    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage -= 1;
            CurrentPage -= 1;//
            this.BindData();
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
    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                this.BindData();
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
    protected void lbtnNext_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage += 1;
            CurrentPage += 1;//
            this.BindData();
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
            this.BindData();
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
    #endregion
    //
    private string WhereClasueReplaceWith(string Job_reg_No)
    {
        string Where = "  Where ";
        try
        {
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.PEME_SH_Sts='F'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.Job_reg_No !='" + Job_reg_No + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y' AND ";
            Where += " tbl_Job_Applicants.PEME_Exam_Attendance='Y' ";

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return Where;
    }
    private string strReplaceWith(GridView dgName)
    {
        string id = "";
        try
        {
            int Count = dgName.Rows.Count;
            int ch = 0;
            foreach (GridViewRow dg in dgName.Rows)
            {
                CheckBox chk = (CheckBox)dg.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        DropDownList ddlReplaceWith = (DropDownList)dg.FindControl("ddlReplaceWith");
                        string p_id = ddlReplaceWith.SelectedValue.ToString();
                        id = "" + p_id + "";
                    }
                    else
                    {
                        DropDownList ddlReplaceWith = (DropDownList)dg.FindControl("ddlReplaceWith");
                        string p_id = ddlReplaceWith.SelectedValue.ToString();
                        id = id + "," + p_id + "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;
    }

    protected void btnActivateJoiningLink_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                string[] Applicant = Applicant_ID.ToString().Split(',');
                for (int i = 0; i < Applicant.Length; i++)
                {
                    string sqlQuery1 = " UPDATE dbo_mdl.tbl_Job_Applicants SET ActivateJoiningFormLink='Y', ActivateJoiningFormDate=getdate()  WHERE  Applicant_Id=" + Applicant[i].ToString() + " and UserSignedAppointment_Letter !=''";
                    int J = objdal.ExecNonQuery(sqlQuery1);
                    if (J>0)
                    {
                        BindData();
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = " Joining Form Link Activated Successfully";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnApproveJoining_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                string[] Applicant = Applicant_ID.ToString().Split(',');
                for (int i = 0; i < Applicant.Length; i++)
                {
                    string sqlQuery1 = " UPDATE dbo_mdl.tbl_Job_Applicants SET Joining_form_sts='Y',Joining_form_sts_date=getdate()  WHERE  Applicant_Id=" + Applicant[i].ToString() + " and ActivateJoiningFormLink='Y' ";
                    int J = objdal.ExecNonQuery(sqlQuery1);
                    if (J > 0)
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = " Joining Form Approved Successfully";
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = " Joining Form Not Filled by Candidate";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvShortlisted_list_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (Session["User_id"].ToString() == "admincmo")
        {                   
                 e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
            e.Row.Cells[11].Visible = false;
        }
    }
}