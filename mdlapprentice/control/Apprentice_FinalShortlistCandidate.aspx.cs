using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;
using ServiceProvider;

public partial class MDLApprentice_control_Apprentice_FinalShortlistCandidate : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApprentice_Admin objJob = new Apprentice_Admin();
    IApp_User objApp = new App_User();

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
                BindJobList();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    public void BindJobList()
    {
        try
        {
            string Where = "   and  dbo_mdl.tbl_App_post_job.IsPosted = 'Y'  AND dbo_mdl.tbl_App_post_job.Job_del_sts = 'N' AND dbo_mdl.tbl_App_post_job.Job_sts = 'APP' AND (Job_post_date <= GETDATE()) ";
            DataSet dsGetJobList = objJob.App_GetJobPostList(Where);
            if (dsGetJobList.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                }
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
            DataSet ds = objApp.App_GetApplicantFeesDetails(WhereClause());
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvShortlisted.DataSource = ds;
                gvShortlisted.DataBind();
                gvShortlisted.Visible = true;
                trcategary.Visible = true;
            }
            else
            {
                DataTable dtempty = new DataTable();
                gvShortlisted.DataSource = dtempty;
                gvShortlisted.DataBind();
                gvShortlisted.Visible = true;
                trcategary.Visible = false;
                ddlUserCategary.ClearSelection();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvShortlisted_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_ShortlistedForFinal = (Label)e.Row.FindControl("lbl_ShortlistedForFinal");
                Label lbl_MedicalExamSts = (Label)e.Row.FindControl("lbl_MedicalExamSts");
                Label lbl_Document_Verification_sts = (Label)e.Row.FindControl("lbl_Document_Verification_sts");
                Label lbl_sh_final = (Label)e.Row.FindControl("lbl_sh_final");
                Label lbl_Trade_sts = (Label)e.Row.FindControl("lbl_Trade_sts");
                Label lbl_TradeName = (Label)e.Row.FindControl("lbl_TradeName");
                if (lbl_Trade_sts.Text != "Y")
                {
                    lbl_TradeName.Text = "NA";
                }

                #region shortlist status

                if (lbl_sh_final.Text.ToString().ToUpper() == "R")
                {
                    lbl_ShortlistedForFinal.Text = "Rejected by admin";
                }
                else if (lbl_MedicalExamSts.Text.ToString().Trim().ToUpper() == "F" && lbl_Document_Verification_sts.Text.ToString().Trim().ToUpper() == "Y")
                {
                    lbl_ShortlistedForFinal.Text = "Final Shortlisted";
                }
                else if (lbl_MedicalExamSts.Text.ToString().Trim().ToUpper() != "F" || lbl_Document_Verification_sts.Text.ToString().Trim().ToUpper() != "Y")
                {
                    lbl_ShortlistedForFinal.Text = "Not Shortlisted";
                }
                else
                {
                    lbl_ShortlistedForFinal.Text = "NA";
                }
                #endregion

                #region Medical Exam Status
                if (lbl_MedicalExamSts.Text.ToString().Trim().ToUpper() == "F")
                {
                    lbl_MedicalExamSts.Text = "Fit";
                }
                else if (lbl_MedicalExamSts.Text.ToString().Trim().ToUpper() == "U")
                {
                    lbl_MedicalExamSts.Text = "Unfit";
                }
                else if (lbl_MedicalExamSts.Text.ToString().Trim().ToUpper() == "H")
                {
                    lbl_MedicalExamSts.Text = "Hold";
                }
                else
                {
                    lbl_MedicalExamSts.Text = "NA";
                }
                #endregion

                #region Document_Verification_sts
                if (lbl_Document_Verification_sts.Text.ToString().Trim().ToUpper() == "Y")
                {
                    lbl_Document_Verification_sts.Text = "Document Verified";
                }
                else if (lbl_Document_Verification_sts.Text.ToString().Trim().ToUpper() == "Y")
                {
                    lbl_Document_Verification_sts.Text = "Document not Verified";
                }
                else
                {
                    lbl_Document_Verification_sts.Text = "NA";
                }
                #endregion

                #region Preview Link
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lbl_full_name = (Label)e.Row.FindControl("lbl_full_name");
                hrefFile.InnerText = lbl_full_name.Text;
                hrefFile.HRef = "Apprentice_Preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                #endregion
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

    protected void btnShortlistForFinal_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = "";
            Applicant_ID = strCheckBoxId(gvShortlisted);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            string[] appId = Applicant_ID.Split(',');
            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_App_Job_Applicants SET MedicalExamSts='F',Document_Verification_sts='Y',sh_final='N', MedicalResultAddedOn=getdate() WHERE Applicant_Id in (" + Applicant_ID + ") ");
                for (int j = 0; j < appId.Length; j++)
                {
                    string Job_reg_No = objdal.ExecScal("SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    string JobId = objdal.ExecScal("SELECT TOP 1 Id FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_App_Candidate_Audit_Trail (can_id,user_id,action,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Final Shortlisted', " + JobId + ")");
                    //FinalShortlistMail(appId[j].ToString());
                }
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Selected candidate successfully Final shortlisted.";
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

    protected void btnRejectForFinal_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = "";
            Applicant_ID = strCheckBoxId(gvShortlisted);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();
            string[] appId = Applicant_ID.Split(',');
            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {

                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_App_Job_Applicants SET sh_final='R', sh_final_reject_date=getdate()   WHERE Applicant_Id in (" + Applicant_ID + ") ");
                for (int j = 0; j < appId.Length; j++)
                {
                    string Job_reg_No = objdal.ExecScal("SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    string JobId = objdal.ExecScal("SELECT TOP 1 Id FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_App_Candidate_Audit_Trail (can_id,user_id,action,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Final Rejected', " + JobId + ")");
                    //Final_Reject_Mail(appId[j].ToString());
                }
                if (i > 0)
                {
                    BindData();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Selected Candidate Final Rejected.";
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    //Final Shortlist Mail
    private void FinalShortlistMail(string Applicant_Id)
    {
        try
        {
            string Where = "  Where ";
            Where += " tbl_App_Job_Applicants.Applicant_Id='" + Applicant_Id + "' And ";
            Where += " tbl_App_Job_Applicants.sh_final='Y' AND  ";
            Where += " tbl_App_Job_Applicants.sh_wt='Y' AND  ";
            Where += " tbl_App_Job_Applicants.SH_PI='Y' AND  ";
            Where += " tbl_App_Job_Applicants.IsCompleted='C' AND  ";
            Where += " tbl_App_Job_Applicants.IsAccepted='Y' AND  ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objApp.App_GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();

                string Message = "";
                Message += "This has reference to your application for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " against AdvtNo." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>We are pleased to inform that you are selected for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + "<br/><br/>";
                Message += "The detailed notification regarding selection is also available on MDL website www.mazagondock.in under the head careers. Please read it carefully.";
                string strbody = "";
                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();
                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Status Mail";
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<b>Dear " + FullName + " (" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + ")</b><br /><br />" + Message + "";
                strbody += "<br /><br /><br />Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br />MDL Apprentice Section <br /><br />";
                strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </div></p></font><hr>";
                strbody += " </td></tr></table>";
                objdal.sendMail(to, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //Reject Mail PEME
    private void Final_Reject_Mail(string Applicant_Id)
    {
        try
        {
            string Where = "  Where ";
            Where += " tbl_App_Job_Applicants.Applicant_Id='" + Applicant_Id + "' And ";
            Where += " tbl_App_Job_Applicants.sh_final='R' AND  ";
            Where += " tbl_App_Job_Applicants.sh_wt='Y' AND  ";
            Where += " tbl_App_Job_Applicants.SH_PI='Y' AND  ";
            Where += " tbl_App_Job_Applicants.IsCompleted='C' AND  ";
            Where += " tbl_App_Job_Applicants.IsAccepted='Y' AND  ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objApp.App_GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();

                string Message = "";
                Message += "This has reference to your application for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " against AdvtNo." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>You are requested to refer the notification regarding " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " under “Careers” on MDL website www.mazagondock.in for details.";
                //     Message = " You are Rejected For PEME Exam of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " Advertisement No- " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                //   Message += "<br/><br/> Your Job Registration Number is " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                string strbody = "";

                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();
                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Status Mail";
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<b>Dear " + FullName + " (" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + ")</b><br /><br />" + Message + "";
                strbody += "<br /><br /><br />Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br />MDL Apprentice Section <br /><br />";
                strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </div></p><hr></font>";
                strbody += " </td></tr></table>";
                objdal.sendMail(to, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void lbtnDownloadExcel_Click(object sender, EventArgs e)
    {
        DataSet ds = objApp.App_GetApplicantFeesDetails(WhereClause());
        if (ds.Tables[0].Rows.Count > 0)
        {
            string sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + ds.Tables[0].Rows[0]["Job_title"] + "<br/><strong>Job Advertisement No -</strong>" + ds.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();
            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center>Name </TH>";
            sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
            sTHead += @"<TH vAlign=middle align=center>Category</TH>";
            sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
            sTHead += @"<TH vAlign=middle align=center>Written Test Marks</TH>";
            sTHead += @"<TH vAlign=middle align=center>Medical Exam Marks</TH>";
            sTHead += @"<TH vAlign=middle align=center>Medical Exam Status</TH>";
            sTHead += @"<TH vAlign=middle align=center>Document Verification status</TH>";
            sTHead += @"<TH vAlign=middle align=center>Trade Allocated</TH>";
            sTHead += @"<TH vAlign=middle align=center>Final shortlist status</TH>";
            sTHead += @"</TR>";

            for (int Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                string sh_finalText = "";
                if (ds.Tables[0].Rows[Index]["sh_final"].ToString().ToUpper() == "R")
                {
                    sh_finalText = "Reject by admin";
                }
                else if (ds.Tables[0].Rows[Index]["MedicalExamSts"].ToString().ToUpper() == "F" && ds.Tables[0].Rows[Index]["Document_Verification_sts"].ToString().ToUpper() == "Y")
                {
                    sh_finalText = "Final Shortlisted";
                }
                else if (ds.Tables[0].Rows[Index]["MedicalExamSts"].ToString().ToUpper() != "F" || ds.Tables[0].Rows[Index]["Document_Verification_sts"].ToString().ToUpper() != "Y")
                {
                    sh_finalText = "Not Shortlisted";
                }
                else
                {
                    sh_finalText = "NA";
                }
                int Index1 = Index + 1;

                string FullName = ds.Tables[0].Rows[Index]["salutation"].ToString() + " " + ds.Tables[0].Rows[Index]["first_name"].ToString() + " " + ds.Tables[0].Rows[Index]["middle_name"].ToString() + " " + ds.Tables[0].Rows[Index]["last_name"].ToString();
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + FullName + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["Job_reg_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["Category"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["gender"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_paper1_marks"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["MedicalExamMark"].ToString() + "</TD>");

                #region Medical Exam Status
                if (ds.Tables[0].Rows[Index]["MedicalExamSts"].ToString().ToUpper() == "F")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Fit</TD>");
                }
                else if (ds.Tables[0].Rows[Index]["MedicalExamSts"].ToString().ToUpper() == "U")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Unfit</TD>");
                }
                else if (ds.Tables[0].Rows[Index]["MedicalExamSts"].ToString().ToUpper() == "H")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Hold</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Pending</TD>");
                }
                #endregion

                #region Document_Verification_sts
                if (ds.Tables[0].Rows[Index]["Document_Verification_sts"].ToString().ToUpper() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Document Verified</TD>");
                }
                else if (ds.Tables[0].Rows[Index]["Document_Verification_sts"].ToString().ToUpper() == "N")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Not Verified</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>Pending</TD>");
                }
                #endregion

                #region Trade Column
                if (ds.Tables[0].Rows[Index]["Trade_sts"].ToString() == "Y")
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["TradeName"].ToString() + "</TD>");
                }
                else
                {
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>NA</TD>");
                }
                #endregion

                sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + sh_finalText + "</TD>");
            }

            string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls");
            oExcelWriter.WriteLine(sTable);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "CandidateList.xls", false);
        }

    }

    public string WhereClause()
    {
        string str = " Where   dbo_mdl.tbl_App_Job_Applicants.sh_wt = 'Y' AND dbo_mdl.tbl_App_Job_Applicants.IsAccepted = 'Y' AND dbo_mdl.tbl_App_Job_Applicants.ME_Shortlist_Sts='Y' AND ME_ResultUpload_Sts='Y' ";
        if (ddlJobList.SelectedValue.ToString() != "0")
        {
            str += "  AND dbo_mdl.tbl_App_Job_Applicants.Id =" + ddlJobList.SelectedValue.ToString() + "";
        }
        if (!string.IsNullOrEmpty(txtWrittenTestPaperIMarks.Text.ToString()))
        {
            str += "   AND dbo_mdl.tbl_App_Job_Applicants.wt_paper1_marks >= " + txtWrittenTestPaperIMarks.Text.ToString() + "";
        }
        if (!string.IsNullOrEmpty(txtMedicalExamMarks.Text.ToString()))
        {
            str += "   AND dbo_mdl.tbl_App_Job_Applicants.MedicalExamMark >= " + txtMedicalExamMarks.Text.ToString() + "";
        }
        if (ddlUserCategary.SelectedValue.ToString() != "0")
        {
            str += "  AND dbo_mdl.tbl_App_user_registration.Category ='" + ddlUserCategary.SelectedValue.ToString() + "'";
        }

        if (ddlShortlist.SelectedValue.ToString() != "0")
        {
            if (ddlShortlist.SelectedValue.ToString() == "1")
            {
                str += "   AND dbo_mdl.tbl_App_Job_Applicants.Document_Verification_sts='Y' and   dbo_mdl.tbl_App_Job_Applicants.MedicalExamSts='F' and dbo_mdl.tbl_App_Job_Applicants.sh_final !='R' ";
            }
            else if (ddlShortlist.SelectedValue.ToString() == "2")
            {
                str += "   AND (dbo_mdl.tbl_App_Job_Applicants.Document_Verification_sts !='Y' OR   dbo_mdl.tbl_App_Job_Applicants.MedicalExamSts !='F') ";
            }
            else if (ddlShortlist.SelectedValue.ToString() == "3")
            {
                str += " and dbo_mdl.tbl_App_Job_Applicants.sh_final ='R' ";
            }

        }


        return str;
    }

    protected void ddlJobList_SelectedIndexChanged1(object sender, EventArgs e)
    {

    }
}
