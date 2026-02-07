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

public partial class MDLApprentice_control_Apprentice_FinalShortlist : ApprenticePortalAdminSession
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

    protected void ddlJobList_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlJobList.SelectedValue != "0")
            {
                tr_Excel.Visible = true;
            }
            else
            {
                tr_Excel.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkWrittenMarkApplicable_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Visible = false;
            if (chkWrittenMarkApplicable.Checked)
            {
                trPaperI.Visible = true;
                trPaperII.Visible = true;
                trGrossTotal.Visible = true;
                gvShortlisted_list.Visible = false;
                gvShortlistedPI.Visible = false;
                trcategary.Visible = false;
            }
            else
            {
                trPaperI.Visible = false;
                trPaperII.Visible = false;
                trGrossTotal.Visible = false;
                gvShortlisted_list.Visible = false;
                gvShortlistedPI.Visible = false;
                trcategary.Visible = false;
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
            if (chkWrittenMarkApplicable.Checked)
            {
                BindData();
            }
            else
            {
                BindDataOnlyPI();
            }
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
            if (ddlJobList.SelectedValue.ToString() != "0"
                && !string.IsNullOrEmpty(txtWrittenTestPaperIMarks.Text.ToString()) && !string.IsNullOrEmpty(txtWrittenTestPaperIIMarks.Text.ToString())
                && !string.IsNullOrEmpty(txtWrittenTestGrossMarks.Text.ToString()) && !string.IsNullOrEmpty(txtWrittenTestGrossOutofMarks.Text.ToString())
                && !string.IsNullOrEmpty(txtPersonalTestMarks.Text.ToString()))
            {
                object[] Data = new object[6];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = Convert.ToInt32(txtWrittenTestPaperIMarks.Text.ToString().Trim());
                Data[2] = Convert.ToInt32(txtWrittenTestPaperIIMarks.Text.ToString().Trim());
                Data[3] = Convert.ToInt32(txtWrittenTestGrossMarks.Text.ToString().Trim());
                Data[4] = Convert.ToInt32(txtPersonalTestMarks.Text.ToString().Trim());
                if (ddlUserCategary.SelectedValue.ToString() != "0")
                {
                    Data[5] = ddlUserCategary.SelectedValue.ToString();
                }
                else
                {
                    Data[5] = "0";
                }

                DataSet ds = objJob.App_GetApplicantForFinalByManual(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvShortlisted_list.Columns[7].HeaderText = "Gross Total Marks / " + txtWrittenTestGrossOutofMarks.Text + " ";
                    gvShortlisted_list.Columns[9].HeaderText = "PI Test Marks / 100";

                    double GrossOutof = ((Convert.ToDouble(txtWrittenTestGrossOutofMarks.Text.ToString().Trim()) * 50) / 100);
                    double PIOutof = ((100 * 15) / 100);
                    double TotalOutof = Math.Round((GrossOutof + PIOutof));
                    gvShortlisted_list.Columns[12].HeaderText = "Overall Percentage ( WT + PI ) / " + TotalOutof + " ";

                    gvShortlisted_list.DataSource = ds.Tables[0];
                    gvShortlisted_list.DataBind();
                    gvShortlisted_list.Visible = true;
                    trcategary.Visible = true;
                    lblMessage.Visible = false;
                }
                else
                {
                    DataTable dtempty = new DataTable();
                    gvShortlisted_list.DataSource = dtempty;
                    gvShortlisted_list.DataBind();
                    trcategary.Visible = false;
                    ddlUserCategary.ClearSelection();
                }
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Please Enter Marks";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void BindDataOnlyPI()
    {
        try
        {
            if (ddlJobList.SelectedValue.ToString() != "0"
                && !string.IsNullOrEmpty(txtPersonalTestMarks.Text.ToString()))
            {
                object[] Data = new object[5];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = Convert.ToInt32(txtPersonalTestMarks.Text.ToString().Trim());
                if (ddlUserCategary.SelectedValue.ToString() != "0")
                {
                    Data[2] = ddlUserCategary.SelectedValue.ToString();
                }
                else
                {
                    Data[2] = "0";
                }

                DataSet ds = objJob.App_GetApplicantForFinalOnlyPI(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvShortlistedPI.Visible = true;
                    gvShortlistedPI.DataSource = ds.Tables[0];
                    gvShortlistedPI.DataBind();
                    gvShortlistedPI.Visible = true;
                    trcategary.Visible = true;
                    lblMessage.Visible = false;
                }
                else
                {
                    gvShortlistedPI.Visible = true;
                    DataTable dtempty = new DataTable();
                    gvShortlistedPI.DataSource = dtempty;
                    gvShortlistedPI.DataBind();
                    trcategary.Visible = false;
                    ddlUserCategary.ClearSelection();
                }
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Please Enter Marks";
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
                Label lbl_ShortlistedForFinal = (Label)e.Row.FindControl("lbl_ShortlistedForFinal");
                if (lbl_ShortlistedForFinal.Text.ToString().Trim() == "Y")
                {
                    lbl_ShortlistedForFinal.Text = "Shortlisted";
                }
                else if (lbl_ShortlistedForFinal.Text.ToString().Trim() == "R")
                {
                    lbl_ShortlistedForFinal.Text = "Rejected";
                }
                else
                {
                    lbl_ShortlistedForFinal.Text = "Pending";
                }
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lbl_full_name = (Label)e.Row.FindControl("lbl_full_name");
                hrefFile.InnerText = lbl_full_name.Text;
                hrefFile.HRef = "Apprentice_Preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                //
                #region Calculate PI Percentage
                Label lbl_pi_marks = (Label)e.Row.FindControl("lbl_pi_marks");
                Label lbl_PIPercentage = (Label)e.Row.FindControl("lbl_PIPercentage");
                double PImarks = Convert.ToDouble(lbl_pi_marks.Text.ToString().Trim());
                //double PI_Percentage = Math.Round(((PImarks * 15) / 100));
                double PI_Percentage = (PImarks * 15) / 100;
                lbl_PIPercentage.Text = PI_Percentage.ToString();

                #endregion

                #region Calculate Total Percentage

                Label lbl_wt_grossTotalPercentage = (Label)e.Row.FindControl("lbl_wt_grossTotalPercentage");
                double GrossTotalPer = Convert.ToDouble(lbl_wt_grossTotalPercentage.Text.ToString().Trim());
                //double TotalPercentage = Math.Round((GrossTotalPer + PI_Percentage));
                double TotalPercentage = GrossTotalPer + PI_Percentage;

                Label lbl_TotalMarks = (Label)e.Row.FindControl("lbl_TotalMarks");
                lbl_TotalMarks.Text = TotalPercentage.ToString();

                #endregion
                #region Calculate Overall Percentage
                double GrossOutof = ((Convert.ToDouble(txtWrittenTestGrossOutofMarks.Text.ToString().Trim()) * 50) / 100);
                double PIOutof = ((100 * 15) / 100);
                double TotalOutof = Math.Round((GrossOutof + PIOutof));
                //double OverAllPercentage = Math.Round(((TotalPercentage / TotalOutof) * 100));
                double OverAllPercentage = Math.Round((Double)((TotalPercentage / TotalOutof) * 100), 2);
                Label lbl_OverallPercentage = (Label)e.Row.FindControl("lbl_OverallPercentage");
                lbl_OverallPercentage.Text = OverAllPercentage.ToString();

                #endregion

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gvShortlistedPI_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_ShortlistedForFinal = (Label)e.Row.FindControl("lbl_ShortlistedForFinal");
                if (lbl_ShortlistedForFinal.Text.ToString().Trim() == "Y")
                {
                    lbl_ShortlistedForFinal.Text = "Shortlisted";
                }
                else if (lbl_ShortlistedForFinal.Text.ToString().Trim() == "R")
                {
                    lbl_ShortlistedForFinal.Text = "Rejected";
                }
                else
                {
                    lbl_ShortlistedForFinal.Text = "Pending";
                }

                //
                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lbl_full_name = (Label)e.Row.FindControl("lbl_full_name");
                hrefFile.InnerText = lbl_full_name.Text;
                hrefFile.HRef = "Apprentice_Preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString());
                //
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
            if (chkWrittenMarkApplicable.Checked)
            {
                Applicant_ID = strCheckBoxId(gvShortlisted_list);
            }
            else
            {
                Applicant_ID = strCheckBoxId(gvShortlistedPI);
            }
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            string[] appId = Applicant_ID.Split(',');

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery("UPDATE dbo_mdl.tbl_App_Job_Applicants SET sh_final='Y', sh_final_shortlist_date=getdate(), Joining_Notification='Y' WHERE Applicant_Id in (" + Applicant_ID + ") ");

                for (int j = 0; j < appId.Length; j++)
                {
                    string Job_reg_No = objdal.ExecScal("SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    string JobId = objdal.ExecScal("SELECT TOP 1 Id FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_App_Candidate_Audit_Trail (can_id,user_id,action,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Final Shortlisted', " + JobId + ")");
                    FinalShortlistMail(appId[j].ToString());
                }

                if (i > 0)
                {
                    if (chkWrittenMarkApplicable.Checked)
                    {
                        BindData();
                    }
                    else
                    {
                        BindDataOnlyPI();
                    }
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Selected candidate successfully Final shortlisted. & Shortlisted mail sent to respective candidate.";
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
            if (chkWrittenMarkApplicable.Checked)
            {
                Applicant_ID = strCheckBoxId(gvShortlisted_list);
            }
            else
            {
                Applicant_ID = strCheckBoxId(gvShortlistedPI);
            }
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            string[] appId = Applicant_ID.Split(',');

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {

                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_App_Job_Applicants SET sh_final='R'  WHERE Applicant_Id in (" + Applicant_ID + ") ");
                for (int j = 0; j < appId.Length; j++)
                {
                    string Job_reg_No = objdal.ExecScal("SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    string JobId = objdal.ExecScal("SELECT TOP 1 Id FROM dbo_mdl.tbl_App_Job_Applicants  where Applicant_Id =" + appId[j]);
                    int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_App_Candidate_Audit_Trail (can_id,user_id,action,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Final Rejected', " + JobId + ")");
                    Final_Reject_Mail(appId[j].ToString());
                }
                if (i > 0)
                {
                    if (chkWrittenMarkApplicable.Checked)
                    {
                        BindData();
                    }
                    else
                    {
                        BindDataOnlyPI();
                    }
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Selected Candidate Final Rejected. & Rejection mail sent to respective candidates";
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



    protected void ddlUserCategary_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkWrittenMarkApplicable.Checked)
            {
                BindData();
            }
            else
            {
                BindDataOnlyPI();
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
                //Message += ".<br/><br/>We are pleased to inform that you are provisionally selected for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " and are required to undergo Pre Employment Medical Examination (PEME) at MDL Mumbai.<br/><br/>";
                //Message += "Please download the Pre Employment Medical Examination Form, Attestation Form for Police Verification by logging to your MDL Online Recruitment System.";
                //Message += "After completing these forms, upload the scanned copy of the same on the system and confirm your date for appearing for PEME.<br/><br/>";
                //Message += "You are required to bring filled PEME Form and 4 Attestation Forms in Original while reporting for PEME.";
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
        if (chkWrittenMarkApplicable.Checked)
        {
            object[] Data = new object[6];
            Data[0] = ddlJobList.SelectedValue.ToString();
            Data[1] = Convert.ToInt32(txtWrittenTestPaperIMarks.Text.ToString().Trim());
            Data[2] = Convert.ToInt32(txtWrittenTestPaperIIMarks.Text.ToString().Trim());
            Data[3] = Convert.ToInt32(txtWrittenTestGrossMarks.Text.ToString().Trim());
            Data[4] = Convert.ToInt32(txtPersonalTestMarks.Text.ToString().Trim());
            if (ddlUserCategary.SelectedValue.ToString() != "0")
            {
                Data[5] = ddlUserCategary.SelectedValue.ToString();
            }
            else
            {
                Data[5] = "0";
            }

            DataSet ds = objJob.App_GetApplicantForFinalByManual(Data);
            if (ds.Tables[0].Rows.Count > 0)
            {
                #region Logic
                double GrossOutof = ((Convert.ToDouble(txtWrittenTestGrossOutofMarks.Text.ToString().Trim()) * 50) / 100);
                double PIOutof = ((100 * 15) / 100);
                double TotalOutof = Math.Round((GrossOutof + PIOutof));

                string sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + ds.Tables[0].Rows[0]["Job_title"] + "<br/><strong>Job Advertisement No -</strong>" + ds.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
                string sTableEnd = @"</table></BODY></HTML>";
                string sTHead = "<TR>";
                StringBuilder sTableData = new StringBuilder();

                sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
                sTHead += @"<TH vAlign=middle align=center>Name </TH>";
                sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
                sTHead += @"<TH vAlign=middle align=center>Category</TH>";
                sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
                sTHead += @"<TH vAlign=middle align=center>Paper-I Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Paper-I Marks (50%)</TH>";
                sTHead += @"<TH vAlign=middle align=center>Paper-II Marks</TH>";
                sTHead += @"<TH vAlign=middle align=center>Paper-II Marks (50%)</TH>";
                sTHead += @"<TH vAlign=middle align=center>Gross Total Marks / " + txtWrittenTestGrossOutofMarks.Text + "</TH>";
                sTHead += @"<TH vAlign=middle align=center>Gross Total Marks(50 %)</TH>";
                sTHead += @"<TH vAlign=middle align=center>PI Test Marks / 100</TH>";
                sTHead += @"<TH vAlign=middle align=center>PI Test Marks (15%)</TH>";
                sTHead += @"<TH vAlign=middle align=center>Total Percentage ( WT + PI )</TH>";
                sTHead += @"<TH vAlign=middle align=center>Overall Percentage ( WT + PI ) / " + TotalOutof + "</TH>";
                sTHead += @"<TH vAlign=middle align=center>Final Shortlist Status</TH>";
                sTHead += @"</TR>";

                for (int Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
                {

                    #region Calculate PI Percentage
                    double PImarks = Convert.ToDouble(ds.Tables[0].Rows[Index]["PI_marks"].ToString());
                    double PI_Percentage = ((PImarks * 15) / 100);
                    //PI Test Marks (15%)
                    string PIPercentage = PI_Percentage.ToString();
                    #endregion

                    #region Calculate Total Percentage
                    double GrossTotalPer = Convert.ToDouble(ds.Tables[0].Rows[Index]["wt_gross_marksPer"].ToString());
                    double TotalPercentage = Math.Round((Double)((GrossTotalPer + PI_Percentage)), 2);
                    //Total Percentage ( WT + PI )
                    string TotalMarks = TotalPercentage.ToString();

                    #endregion

                    #region Calculate Overall Percentage

                    double GrossOutof1 = ((Convert.ToDouble(txtWrittenTestGrossOutofMarks.Text.ToString().Trim()) * 50) / 100);
                    double PIOutof1 = ((100 * 15) / 100);
                    double TotalOutof1 = Math.Round((GrossOutof1 + PIOutof1));
                    double OverAllPercentage = Math.Round((Double)((TotalPercentage / TotalOutof1) * 100), 2);
                    //Overall Percentage ( WT + PI ) / 22
                    string OverallPercentage = OverAllPercentage.ToString();

                    #endregion

                    string sh_final = ds.Tables[0].Rows[Index]["sh_final"].ToString();
                    string sh_finalText = "";
                    if (sh_final == "Y")
                    {
                        sh_finalText = "Shortlisted";
                    }
                    else if (sh_final == "R")
                    {
                        sh_finalText = "Rejected";
                    }
                    else
                    {
                        sh_finalText = "Pending";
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
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_paper1_marksPer"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_paper2_marks"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_paper2_marksPer"].ToString() + "</TD>");

                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_gross_total"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_gross_marksPer"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["PI_marks"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + PIPercentage + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + TotalMarks + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + OverallPercentage + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + sh_finalText + "</TD>");
                    sTableData.Append(@"</TR>");
                }
                string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;

                System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls");
                oExcelWriter.WriteLine(sTable);
                oExcelWriter.Close();
                Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "CandidateList.xls", false);
                #endregion
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                return;
            }
        }
        else
        {

            if (ddlJobList.SelectedValue.ToString() != "0"
              && !string.IsNullOrEmpty(txtPersonalTestMarks.Text.ToString()))
            {
                object[] Data = new object[5];
                Data[0] = ddlJobList.SelectedValue.ToString();
                Data[1] = Convert.ToInt32(txtPersonalTestMarks.Text.ToString().Trim());
                if (ddlUserCategary.SelectedValue.ToString() != "0")
                {
                    Data[2] = ddlUserCategary.SelectedValue.ToString();
                }
                else
                {
                    Data[2] = "0";
                }

                DataSet ds = objJob.App_GetApplicantForFinalOnlyPI(Data);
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
                    sTHead += @"<TH vAlign=middle align=center>Paper-I Marks</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Paper-II Marks</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Gross Marks</TH>";
                    sTHead += @"<TH vAlign=middle align=center>PI Marks</TH>";
                    sTHead += @"<TH vAlign=middle align=center>Final Shortlist Status</TH>";
                    sTHead += @"</TR>";

                    for (int Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
                    {
                        string sh_final = ds.Tables[0].Rows[Index]["sh_final"].ToString();
                        string sh_finalText = "";
                        if (sh_final == "Y")
                        {
                            sh_finalText = "Shortlisted";
                        }
                        else if (sh_final == "R")
                        {
                            sh_finalText = "Rejected";
                        }
                        else
                        {
                            sh_finalText = "Pending";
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
                        sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_paper2_marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["wt_gross_total"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + ds.Tables[0].Rows[Index]["PI_marks"].ToString() + "</TD>");
                        sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + sh_finalText + "</TD>");
                    }

                    string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
                    System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls");
                    oExcelWriter.WriteLine(sTable);
                    oExcelWriter.Close();
                    Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "CandidateList.xls", false);
                }


            }

        }
    }
}