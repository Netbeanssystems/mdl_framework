using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.IO;
using ClosedXML.Excel;
public partial class MDLJobPortal2016_control_shortlist_forPI : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                ddlJobList.Items.Add(new ListItem("Select", "0"));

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
            DataSet dsGetJobList = objAdmin.GetJobListByIsExecutive(IsExecutive);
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            ddlUserCategary.ClearSelection();
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Bindgrid()
    {
        if (ddlCategory.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0"
            && !string.IsNullOrEmpty(txtEligibilityPaperI.Text.ToString()) && !string.IsNullOrEmpty(txtEligibilityPaperII.Text.ToString())
            && !string.IsNullOrEmpty(txtEligibilityGrossTotal.Text.ToString()))
        {
            object[] Data = new object[5];
            string JobId = ddlJobList.SelectedValue.ToString();
            int wt_paperI_marks = Convert.ToInt32(txtEligibilityPaperI.Text.ToString().Trim());
            int wt_paperII_marks = Convert.ToInt32(txtEligibilityPaperII.Text.ToString().Trim());
            int wt_grosstotal_marks = Convert.ToInt32(txtEligibilityGrossTotal.Text.ToString().Trim());

            Data[0] = JobId.ToString().Trim();
            Data[1] = wt_paperI_marks.ToString().Trim();
            Data[2] = wt_paperII_marks.ToString().Trim();
            Data[3] = wt_grosstotal_marks.ToString().Trim();

            DataSet ds = objAdmin.GetShortlistforPI(Data);

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMessage.Visible = false;
                trcategary.Visible = true;
                tblPaging.Visible = true;

                //lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gvShortlisted_WT_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gvShortlisted_WT_list.DataSource = _PageDataSource;
                gvShortlisted_WT_list.DataBind();
                gvShortlisted_WT_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
                lblMessage.Visible = false;
                //
            }
            else
            {
                trcategary.Visible = false;
                DataTable dtempty = new DataTable();
                gvShortlisted_WT_list.DataSource = dtempty;
                gvShortlisted_WT_list.DataBind();

                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
            }
        }
    }

    protected void gvShortlisted_WT_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                Label lbl_ShortlistedPI = (Label)e.Row.FindControl("lbl_ShortlistedPI");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                Label lblIsExecutive = (Label)e.Row.FindControl("lblIsExecutive");

                Label lblregid = (Label)e.Row.FindControl("lblregid");
                Label lblid = (Label)e.Row.FindControl("lblid");
                Label lbl_IsCompleted = (Label)e.Row.FindControl("lbl_IsCompleted");

                Label lblPI_date = (Label)e.Row.FindControl("lblPI_date");
                Label lblPI_time = (Label)e.Row.FindControl("lblPI_time");
                Label lblPI_City = (Label)e.Row.FindControl("lblPI_City");
                Label lblPI_venue = (Label)e.Row.FindControl("lblPI_venue");
                Label lblPI_street1 = (Label)e.Row.FindControl("lblPI_street1");

                if (lbl_ShortlistedPI.Text.ToString().Trim()== "Y")
                {
                    lbl_ShortlistedPI.Text = "Shortlisted";
                }
                else if(lbl_ShortlistedPI.Text.ToString().Trim() == "R")
                {
                    lbl_ShortlistedPI.Text = "Rejected";
                }
                else
                {
                    lbl_ShortlistedPI.Text = "Pending";
                }

                if (lblIsExecutive.Text == "Y")
                {
                    hrefFile.HRef = "preview.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_IsCompleted.Text.ToString()); ;
                }
                else
                {
                    hrefFile.HRef = "PreviewNE.aspx?reg_id=" + objdal.Encode(lblregid.Text.ToString()) + "&id=" + objdal.Encode(lblid.Text.ToString()) + "&isCompleted=" + objdal.Encode(lbl_IsCompleted.Text.ToString()); ;
                }

                if ((lblPI_date.Text.ToString() == "" && lblPI_time.Text.ToString() == ""))
                {
                    lblPI_date.Text = "Date and Time not added";
                    lblPI_date.Visible = true;
                    lblPI_time.Visible = false;
                }
                if (lblPI_City.Text.ToString() != "" && lblPI_venue.Text.ToString() != "" && lblPI_street1.Text.ToString() != "")
                {
                    lblPI_venue.Visible = true;
                }
                else
                {
                    lblPI_City.Text = "Not Uploaded";
                    lblPI_City.Visible = true;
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

    protected void btnShortlistForPI_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_WT_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery("UPDATE dbo_mdl.tbl_Job_Applicants SET sh_PI='Y'  WHERE Applicant_Id in (" + Applicant_ID + ") ");
                if (i > 0)
                {
                   
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "selected candidate successfully shortlisted for Personal Interview";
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

    protected void btnRejectedForPI_Click(object sender, EventArgs e)
    {
        try
        {
            string Applicant_ID = strCheckBoxId(gvShortlisted_WT_list);
            Applicant_ID = Applicant_ID.TrimEnd(',').ToString();

            string[] appId = Applicant_ID.Split(',');

            if (!string.IsNullOrEmpty(Applicant_ID.ToString()))
            {
                int i = objdal.ExecNonQuery(" UPDATE dbo_mdl.tbl_Job_Applicants SET sh_PI='R'  WHERE Applicant_Id in (" + Applicant_ID + ") ");
                if (i > 0)
                {
                    for (int j = 0; j < appId.Length; j++)
                    {
                        string Job_reg_No = objdal.ExecScal(" SELECT TOP 1 Job_reg_No FROM dbo_mdl.tbl_Job_Applicants  where Applicant_Id =" + appId[j]);
                        string JobId = objdal.ExecScal(" SELECT TOP 1 Id FROM dbo_mdl.tbl_Job_Applicants  where Applicant_Id =" + appId[j]);
                        int k = objdal.ExecNonQuery("INSERT INTO dbo_mdl.tbl_Candidate_Audit_Trail (can_id,user_id,action,doc,Job_Id) VALUES ('" + Job_reg_No + "', '" + Session["User_id"].ToString() + "','Rejected for Personal Interview', GETDATE(), " + JobId + ")");
                    }
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Selected Candidate  Rejected for Personal Interview";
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
            if (ddlCategory.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0"
            && !string.IsNullOrEmpty(txtEligibilityPaperI.Text.ToString()) && !string.IsNullOrEmpty(txtEligibilityPaperII.Text.ToString())
            && !string.IsNullOrEmpty(txtEligibilityGrossTotal.Text.ToString()))
            {
                object[] Data = new object[5];
                string JobId = ddlJobList.SelectedValue.ToString();
                int wt_paperI_marks = Convert.ToInt32(txtEligibilityPaperI.Text.ToString().Trim());
                int wt_paperII_marks = Convert.ToInt32(txtEligibilityPaperII.Text.ToString().Trim());
                int wt_grosstotal_marks = Convert.ToInt32(txtEligibilityGrossTotal.Text.ToString().Trim());

                string Where = " Where ";
                Where += "dbo_mdl.tbl_Job_Applicants.Id='" + JobId + "'  AND ";
                Where += "dbo_mdl.tbl_Job_Applicants.wt_paper1_marks >='" + wt_paperI_marks + "'  AND ";
                Where += "dbo_mdl.tbl_Job_Applicants.wt_paper2_marks >='" + wt_paperII_marks + "'  AND ";
                Where += "dbo_mdl.tbl_Job_Applicants.wt_gross_total >='" + wt_grosstotal_marks + "'  AND ";
                Where += "dbo_mdl.tbl_Job_Applicants.sh_wt ='Y'  AND ";
                Where += "dbo_mdl.tbl_Job_Applicants.IsAccepted ='Y' ";
                if (ddlUserCategary.SelectedValue.ToString() != "0")
                {
                    Where += " AND dbo_mdl.tbl_Job_Applicants.Category ='" + ddlUserCategary.SelectedValue.ToString() + "'  ";
                }

                DataSet ds = objAdmin.GetShortlistforPIDetail(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblMessage.Visible = false;
                    trcategary.Visible = true;
                    gvShortlisted_WT_list.DataSource = ds.Tables[0];
                    gvShortlisted_WT_list.DataBind();
                }
                else
                {
                    trcategary.Visible = false;
                    DataTable dtempty = new DataTable();
                    gvShortlisted_WT_list.DataSource = dtempty;
                    gvShortlisted_WT_list.DataBind();

                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "No Record(s) Found.";
                    lblMessage.Visible = true;
                }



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

                DataSet ds = objAdmin.GetShortlistApplicantForPI(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Logic

                    string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "ShortlistedForPersonalInterviewList.xlsx";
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
                    Response.AddHeader("content-disposition", "attachment;filename=ShortlistedForPersonalInterviewList.xlsx");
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
                Data[1] = "R";

                DataSet ds = objAdmin.GetShortlistApplicantForPI(Data);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Logic

                    string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "NotShortlistedForPersonalInterviewList.xlsx";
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
                    Response.AddHeader("content-disposition", "attachment;filename=NotShortlistedForPersonalInterviewList.xlsx");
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    //
    protected void lbtnBriefProfile_OnClick(object sender, EventArgs e)
    {
        try
        {
            //string url = "briefprofile_candidate.aspx?id=" + objdal.Encode(ddlJobList.SelectedValue.ToString());
            //Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
            if (ddlCategory.SelectedValue.ToString() == "Y")
            {
                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
                Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
                Where += " tbl_Job_Applicants.IsAccepted='Y'  ";
                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    string url = "briefprofile_candidate.aspx?id=" + objdal.Encode(ddlJobList.SelectedValue.ToString());
                    Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Record Not Found');", true);
                    return;
                }


            }
            else if (ddlCategory.SelectedValue.ToString() == "N")
            {

                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
                Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
                Where += " tbl_Job_Applicants.IsAccepted='Y'  ";

                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    string url = "briefprofile_candidate_ne.aspx?id=" + objdal.Encode(ddlJobList.SelectedValue.ToString());
                    Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Record Not Found');", true);
                    return;
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void lbtnAssessmentSheet_OnClick(object sender, EventArgs e)
    {
        try
        {
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
            Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y'  ";

            DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string url = "assessment_sheet.aspx?id=" + objdal.Encode(ddlJobList.SelectedValue.ToString());
                Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Record Not Found');", true);
                return;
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


    protected void lbtnAttendanceSheet_Click(object sender, EventArgs e)
    {
        string Where = "  Where  ";
        Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
        Where += " tbl_Job_Applicants.Status='APP' AND  ";
        Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
        Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
        Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
        Where += " tbl_Job_Applicants.IsAccepted='Y'  ";
        DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
        if (ds.Tables[0].Rows.Count > 0)
        {
            string url = "Attendance_sheet.aspx?id=" + objdal.Encode(ddlJobList.SelectedValue.ToString());
            Response.Write("<script> window.open( '" + url + "','_blank' ); </script>");
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Record Not Found');", true);
            return;
        }
    }
}