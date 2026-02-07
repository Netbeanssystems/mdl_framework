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

public partial class MDLJobPortal2016_control_job_post_report : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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
            // DataSet dsGetJobList = objAdmin.GetJobListForFinalMeritList(IsExecutive);
            DataSet dsGetJobList = objAdmin.GetJobListByIsExecutive(IsExecutive);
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
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Bindgrid()
    {
        try
        {
            DataSet ds = objAdmin.GetApplicantJobReport(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {

                tblPaging.Visible = true;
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
                lblMessage.Visible = false;

                trcategary.Visible = true;
            }
            else
            {
                gvShortlisted_list.DataSource = null;
                gvShortlisted_list.DataBind();
                trcategary.Visible = false;
                tblPaging.Visible = false;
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
                Label lblPerson_With_Disability = (Label)e.Row.FindControl("lblPerson_With_Disability");
                Label lblJoining_Discipline = (Label)e.Row.FindControl("lblJoining_Discipline");
                Label lblDateOfRemitance = (Label)e.Row.FindControl("lblDateOfRemitance");
                Label lblPEME_SH_Sts = (Label)e.Row.FindControl("lblPEME_SH_Sts");
                Label lblPEME_Exam_Attendance = (Label)e.Row.FindControl("lblPEME_Exam_Attendance");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                Label lblReplace_Sts = (Label)e.Row.FindControl("lblReplace_Sts");
                Label lblReplacement_User = (Label)e.Row.FindControl("lblReplacement_User");



                if (lblPEME_Exam_Attendance.Text == "N")
                {
                    lblPEME_Exam_Attendance.Text = "No";
                }
                else
                {
                    lblPEME_Exam_Attendance.Text = "Yes";
                }

                if (lblPEME_SH_Sts.Text == "F")
                {
                    lblPEME_SH_Sts.Text = "FIT";
                    if (lblReplace_Sts.Text == "N")
                    {
                        lblStatus.Text = "JOINED";
                    }
                    else
                    {
                        lblStatus.Text = "CANCELLED (Replacement Candidate Job Registration Number " + lblReplacement_User.Text + " )";

                    }

                }
                else if (lblPEME_SH_Sts.Text == "U")
                {
                    lblPEME_SH_Sts.Text = "Un-FIT";
                    lblStatus.Text = "CANCELLED";
                }
                else
                {
                    lblPEME_SH_Sts.Text = "Hold";
                }

                if (lblPerson_With_Disability.Text == "Y")
                {
                    lblPerson_With_Disability.Visible = true;
                    lblPerson_With_Disability.Text = "PWD";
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
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            DataSet ds = objAdmin.GetApplicantJobReport(WhereClasue());
            if (ds.Tables[0].Rows.Count > 0)
            {
                #region Logic

                string path = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + "JobPostReport.xlsx";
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
                worksheet.Cell(1, 14).Style.Font.Bold = true;
                worksheet.Cell(1, 15).Style.Font.Bold = true;
                worksheet.Cell(1, 16).Style.Font.Bold = true;
                worksheet.Cell(1, 17).Style.Font.Bold = true;
                worksheet.Cell(1, 18).Style.Font.Bold = true;
                worksheet.Cell(1, 19).Style.Font.Bold = true;
                worksheet.Cell(1, 20).Style.Font.Bold = true;
                worksheet.Cell(1, 21).Style.Font.Bold = true;
                worksheet.Cell(1, 22).Style.Font.Bold = true;
                worksheet.Cell(1, 23).Style.Font.Bold = true;
                worksheet.Cell(1, 24).Style.Font.Bold = true;
                worksheet.Cell(1, 25).Style.Font.Bold = true;
                worksheet.Cell(1, 26).Style.Font.Bold = true;
                worksheet.Cell(1, 27).Style.Font.Bold = true;
                worksheet.Cell(1, 28).Style.Font.Bold = true;
                worksheet.Cell(1, 29).Style.Font.Bold = true;




                worksheet.Cell(1, 1).Value = "Sr.No";
                worksheet.Cell(1, 2).Value = "Advertisement No";
                worksheet.Cell(1, 3).Value = "Open";
                worksheet.Cell(1, 4).Value = "Close";
                worksheet.Cell(1, 5).Value = "DD/ Challan";
                worksheet.Cell(1, 6).Value = "Post Name";
                worksheet.Cell(1, 7).Value = "Discipline";
                worksheet.Cell(1, 8).Value = "Total Applications";
                worksheet.Cell(1, 9).Value = "Eligible";
                worksheet.Cell(1, 10).Value = "Not Eligible";
                worksheet.Cell(1, 11).Value = "Appeared for test";
                worksheet.Cell(1, 12).Value = "Called for interview";
                worksheet.Cell(1, 13).Value = "Attended interview";
                worksheet.Cell(1, 14).Value = "Interview from";
                worksheet.Cell(1, 15).Value = "Interview To";
                worksheet.Cell(1, 16).Value = "Name";
                worksheet.Cell(1, 17).Value = "Job Registration No.";

                worksheet.Cell(1, 18).Value = "Category";
                worksheet.Cell(1, 19).Value = "Status";
                worksheet.Cell(1, 20).Value = "Waitlist Called";
                worksheet.Cell(1, 21).Value = "Medical Attended";
                worksheet.Cell(1, 22).Value = "Medical Fitness";
                worksheet.Cell(1, 23).Value = "Appointment letter issue date";
                worksheet.Cell(1, 24).Value = "Date of joining as per Appointment letter";
                worksheet.Cell(1, 25).Value = "1st Extension";
                worksheet.Cell(1, 26).Value = "2nd Extension";
                worksheet.Cell(1, 27).Value = "3nd Extension";
                worksheet.Cell(1, 28).Value = "DOJ";
                worksheet.Cell(1, 29).Value = "Personal No.";
                worksheet.Cell(1, 30).Value = "PWD / MINORITY";

                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    int Index1 = j + 1;
                    string FullName = ds.Tables[0].Rows[j]["salutation"].ToString() + " " + ds.Tables[0].Rows[j]["first_name"].ToString() + " " + ds.Tables[0].Rows[j]["middle_name"].ToString() + " " + ds.Tables[0].Rows[j]["last_name"].ToString();
                    worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Sr_No"].ToString();
                    worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Advertisement_no"].ToString();
                    worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["Job_post_date"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["Last_date_apply1"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["DateOfRemitance"].ToString().Trim();


                    worksheet.Cell(iRowCnt, 6).Value = ds.Tables[0].Rows[j]["Job_title"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 7).Value = ds.Tables[0].Rows[j]["Joining_Discipline"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 8).Value = ds.Tables[0].Rows[j]["TotalApplicantsCount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 9).Value = ds.Tables[0].Rows[j]["GetEligibleCount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 10).Value = ds.Tables[0].Rows[j]["GetNotEligibleCount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 11).Value = ds.Tables[0].Rows[j]["GetAppeared_For_WT"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 12).Value = ds.Tables[0].Rows[j]["GetInterviewCallCount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 13).Value = ds.Tables[0].Rows[j]["GetAttended_InterviewCount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 14).Value = ds.Tables[0].Rows[j]["Intfrom_Date"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 15).Value = ds.Tables[0].Rows[j]["Int_To_Date"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 16).Value = FullName;
                    worksheet.Cell(iRowCnt, 17).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();

                    worksheet.Cell(iRowCnt, 18).Value = ds.Tables[0].Rows[j]["Category"].ToString().Trim();

                    if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "F")
                    {
                        worksheet.Cell(iRowCnt, 22).Value = "FIT";
                        if (ds.Tables[0].Rows[j]["Replace_Sts"].ToString() == "N")
                        {
                            worksheet.Cell(iRowCnt, 19).Value = "JOINED";
                        }
                        else
                        {
                            worksheet.Cell(iRowCnt, 19).Value = "CANCELLED (Replacement Candidate Job Registration Number " + ds.Tables[0].Rows[j]["Replacement_User"].ToString() + ")";
                        }
                    }
                    else if (ds.Tables[0].Rows[j]["PEME_SH_Sts"].ToString() == "U")
                    {
                        worksheet.Cell(iRowCnt, 22).Value = "Un-FIT";
                        worksheet.Cell(iRowCnt, 19).Value = "CANCELLED";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 22).Value = "Hold";
                    }

                    worksheet.Cell(iRowCnt, 20).Value = "";

                    if (ds.Tables[0].Rows[j]["PEME_Exam_Attendance"].ToString() == "Y")
                    {
                        worksheet.Cell(iRowCnt, 21).Value = "Yes";
                    }
                    else
                    {
                        worksheet.Cell(iRowCnt, 21).Value = "No";
                    }

                    worksheet.Cell(iRowCnt, 23).Value = ds.Tables[0].Rows[j]["AppointmentLetter_IssueDate"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 24).Value = ds.Tables[0].Rows[j]["Actual_Joining_Date"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 25).Value = ds.Tables[0].Rows[j]["PEME_Date"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 26).Value = ds.Tables[0].Rows[j]["PEME_Date_2"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 27).Value = ds.Tables[0].Rows[j]["PEME_Date_3"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 28).Value = ds.Tables[0].Rows[j]["Tentative_Joining_Date"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 29).Value = ds.Tables[0].Rows[j]["Personal_Number"].ToString().Trim();


                    if (ds.Tables[0].Rows[j]["Person_With_Disability"].ToString() == "Y")
                    {
                        worksheet.Cell(iRowCnt, 30).Value = "PWD";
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
            Where += " tbl_Job_Applicants.Del_Sts='N' ";

            if (ddlCategory.SelectedValue.ToString() != "0")
            {
                Where += " AND  dbo_mdl.tbl_post_job.IsExecutive='" + ddlCategory.SelectedValue.ToString().Trim() + "'   ";
            }
            if (ddlJobList.SelectedValue.ToString() != "0")
            {
                Where += " AND  dbo_mdl.tbl_post_job.Id='" + ddlJobList.SelectedValue.ToString().Trim() + "'  ";
            }
            if (ddl_Shortlist_Sts.SelectedValue.ToString() != "0")
            {
                if (ddl_Shortlist_Sts.SelectedValue.ToString() == "2")
                {
                    Where += " AND tbl_Job_Applicants.PEME_SH_Sts='F'  AND  tbl_Job_Applicants.Replace_Sts='N' ";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return Where;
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

}