using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.IO;
using ServiceProvider;
using System.Web;
using System.Globalization;

using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using ClosedXML.Excel;

public partial class MDLJobPortal2016_control_upload_data : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    string flagXls = "";
    string fileName = "";
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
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
                ddlJobList.Items.Add(new ListItem("Select", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            fileName = InsertFile();
            if (flagXls == "true")
            {
                return;
            }
            ImportData();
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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlUplaodType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblMessage.Text = "";
            lblMessage.Visible = false;
            string aa = ddlUplaodType.SelectedValue.ToString();
            if (ddlUplaodType.SelectedValue.ToString() == "1")
            {
                lbtnWtMarks.Visible = false;
                lbtnPIMarks.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lbtnWtUserNamePasword.Visible = true;

            }
            else if (ddlUplaodType.SelectedValue.ToString() == "2")
            {
                lbtnWtUserNamePasword.Visible = false;
                lbtnPIMarks.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lbtnWtMarks.Visible = true;
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "3")
            {
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lbtnPIMarks.Visible = true;
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "4")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lblPIVenue.Visible = true;
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "5")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnPEMEExamAttendance.Visible = true;
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "6")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lbtnAllowPI.Visible = true;
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "7")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = false;
                lbtnRejectAcceptCandidate.Visible = true;
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "8")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnRejectAcceptCandidate.Visible = false;
                lbtnWtUserNamePaswordNE.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clear()
    {
        try
        {
            ddlCategory.SelectedValue = "0";
            ddlJobList.Items.Clear();
            ddlUplaodType.SelectedValue = "0";
            lbtnWtUserNamePasword.Visible = false;
            lbtnWtMarks.Visible = false;
            lbtnPIMarks.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtnWtUserNamePasword_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            //DataSet dsWt = objAdmin.GetShortlistedWtUser(ddlJobList.SelectedValue.ToString());
            //
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C' AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y' AND  ";
            Where += " (tbl_Job_Applicants.sh_wt !='') AND ";
            Where += " (tbl_Job_Applicants.wt_date !='')  ";

            DataSet dsWt = objAdmin.GetApplicantFeesDetails(Where);
            //

            if (dsWt.Tables.Count > 0)
            {
                #region Logic
                if (dsWt.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "WrittenTestUserNamePassword.xlsx";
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

                    worksheet.Cell(1, 1).Value = "Registration No";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "User Name";
                    worksheet.Cell(1, 4).Value = "Password";
                    worksheet.Cell(1, 5).Value = "Roll No";
                    worksheet.Cell(1, 6).Value = "City";
                    worksheet.Cell(1, 7).Value = "Venue";
                    worksheet.Cell(1, 8).Value = "Street 1";
                    worksheet.Cell(1, 9).Value = "Street 2";
                    worksheet.Cell(1, 10).Value = "Street 3";
                    worksheet.Cell(1, 11).Value = "Street 4";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsWt.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsWt.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsWt.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        worksheet.Cell(iRowCnt, 6).Value = "";
                        worksheet.Cell(iRowCnt, 7).Value = "";
                        worksheet.Cell(iRowCnt, 8).Value = "";
                        worksheet.Cell(iRowCnt, 9).Value = "";
                        worksheet.Cell(iRowCnt, 10).Value = "";
                        worksheet.Cell(iRowCnt, 11).Value = "";
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=WrittenTestUserNamePassword.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                    Context.ApplicationInstance.CompleteRequest();
                    return;

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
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

    protected void lbtnWtMarks_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_wt='Y' AND tbl_Job_Applicants.IsCompleted='C' AND  tbl_Job_Applicants.IsAccepted='Y' AND";
            Where += " tbl_Job_Applicants.wt_date !='' AND  tbl_Job_Applicants.roll_no !='' AND  tbl_Job_Applicants.password !='' AND  tbl_Job_Applicants.wt_City !=''  AND  tbl_Job_Applicants.wt_venue !=''  AND  tbl_Job_Applicants.wt_street1 !='' ";
            DataSet dsWtMarks = objAdmin.GetApplicantFeesDetails(Where);
            //DataSet dsWtMarks = objAdmin.GetShortlistedWtUser(ddlJobList.SelectedValue.ToString());
            if (dsWtMarks.Tables.Count > 0)
            {
                #region logic

                if (dsWtMarks.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Written_test_Marks.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 25;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;
                    worksheet.Cell(1, 7).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Candidate Name";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "Written Test Mark Paper-I";
                    worksheet.Cell(1, 4).Value = "Written Test Mark Paper-II";
                    worksheet.Cell(1, 5).Value = "Gross Total";
                    worksheet.Cell(1, 6).Value = "Attendance ( Y / N )";
                    worksheet.Cell(1, 7).Value = "Remarks";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsWtMarks.Tables[0].Rows.Count; j++)
                    {
                        //worksheet.Cell(iRowCnt, 1).Value = dsWtMarks.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 1).Value = dsWtMarks.Tables[0].Rows[j]["salutation"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["first_name"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["middle_name"].ToString().Trim() + " " + dsWtMarks.Tables[0].Rows[j]["last_name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsWtMarks.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        worksheet.Cell(iRowCnt, 6).Value = "";
                        worksheet.Cell(iRowCnt, 7).Value = "";
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=Written_test_Marks.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }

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

    protected void lbtnPIMarks_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_wt='Y' AND tbl_Job_Applicants.sh_PI='Y' AND tbl_Job_Applicants.IsCompleted='C' AND tbl_Job_Applicants.IsAccepted='Y' AND ";
            Where += " tbl_Job_Applicants.PI_date !=''   AND  tbl_Job_Applicants.PI_City !='' AND  tbl_Job_Applicants.PI_venue !='' AND  tbl_Job_Applicants.PI_street1 !=''  ";
            DataSet dsPI = objAdmin.GetApplicantFeesDetails(Where);
            //DataSet dsPI = objAdmin.GetShortlistedPIUser(ddlJobList.SelectedValue.ToString());
            if (dsPI.Tables.Count > 0)
            {
                #region logic

                if (dsPI.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Personal_Interview_Marks.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 18;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Registration No";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "Personal Interview Marks";
                    worksheet.Cell(1, 4).Value = "Attendance (Y/N)";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsPI.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsPI.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsPI.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";

                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=Personal_Interview_Marks.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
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

    protected void lblPIVenue_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();

            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_PI='Y' AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C' AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y' AND  ";
            Where += " (tbl_Job_Applicants.sh_PI !='') AND ";
            Where += " (tbl_Job_Applicants.PI_date !='')  ";

            DataSet dsPI = objAdmin.GetApplicantFeesDetails(Where);
            //DataSet dsPI = objAdmin.GetShortlistedPIUser(ddlJobList.SelectedValue.ToString());
            if (dsPI.Tables.Count > 0)
            {
                #region logic
                if (dsPI.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Personal_Interview_Venue.xlsx";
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

                    worksheet.Cell(1, 1).Value = "Job Registration No";
                    worksheet.Cell(1, 2).Value = "City";
                    worksheet.Cell(1, 3).Value = "Venue";
                    worksheet.Cell(1, 4).Value = "Street 1";
                    worksheet.Cell(1, 5).Value = "Street 2";
                    worksheet.Cell(1, 6).Value = "Street 3";
                    worksheet.Cell(1, 7).Value = "Street 4";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsPI.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsPI.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = "";
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        worksheet.Cell(iRowCnt, 6).Value = "";
                        worksheet.Cell(iRowCnt, 7).Value = "";

                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=Personal_Interview_Venue.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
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

    protected void lbtnPEMEExamAttendance_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.PEME_Doc_Verify_Sts='Y'  AND ";

            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_final='Y'";

            DataSet dsPEME = objAdmin.GetApplicantFeesDetails(Where);
            if (dsPEME.Tables.Count > 0)
            {
                #region logic
                if (dsPEME.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "PEME_Exam_Attendance.xlsx";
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

                    worksheet.Cell(1, 1).Value = "Job Registration No";
                    worksheet.Cell(1, 2).Value = "Candidate Full Name";
                    worksheet.Cell(1, 3).Value = "Category";
                    worksheet.Cell(1, 4).Value = "PEME Exam Date";
                    worksheet.Cell(1, 5).Value = "Attendance (Y/N)";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsPEME.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsPEME.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsPEME.Tables[0].Rows[j]["salutation"].ToString().Trim() + " " + dsPEME.Tables[0].Rows[j]["first_name"].ToString().Trim() + " " + dsPEME.Tables[0].Rows[j]["middle_name"].ToString().Trim() + " " + dsPEME.Tables[0].Rows[j]["last_name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = dsPEME.Tables[0].Rows[j]["Category"].ToString().Trim();
                        //worksheet.Cell(iRowCnt, 4).Value = dsPEME.Tables[0].Rows[j]["PEME_Date"].ToString().Trim();

                        if (dsPEME.Tables[0].Rows[j]["PEME_Re_Invite_Count"].ToString() == "0")
                        {
                            worksheet.Cell(iRowCnt, 4).Value = dsPEME.Tables[0].Rows[j]["PEME_Date"].ToString().Trim();
                        }
                        else if (dsPEME.Tables[0].Rows[j]["PEME_Re_Invite_Count"].ToString() == "1")
                        {
                            worksheet.Cell(iRowCnt, 4).Value = dsPEME.Tables[0].Rows[j]["PEME_Date_2"].ToString().Trim();
                        }
                        else if (dsPEME.Tables[0].Rows[j]["PEME_Re_Invite_Count"].ToString() == "2")
                        {
                            worksheet.Cell(iRowCnt, 4).Value = dsPEME.Tables[0].Rows[j]["PEME_Date_3"].ToString().Trim();
                        }
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=PEME_Exam_Attendance.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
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

    //Added by sagar
    protected void lbtnAllowPI_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_wt='Y' AND tbl_Job_Applicants.IsCompleted='C' AND  tbl_Job_Applicants.IsAccepted='Y' AND";
            Where += " tbl_Job_Applicants.wt_date is null AND  tbl_Job_Applicants.roll_no is null AND  tbl_Job_Applicants.password is null AND  tbl_Job_Applicants.wt_City is null  AND  tbl_Job_Applicants.wt_venue is null  AND  tbl_Job_Applicants.wt_street1 is null ";
            DataSet dsWtMarks = objAdmin.GetApplicantFeesDetails(Where);
            if (dsWtMarks.Tables.Count > 0)
            {
                #region logic

                if (dsWtMarks.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Allow_For_PI.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 25;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;


                    worksheet.Cell(1, 1).Value = "Job Registration No";
                    worksheet.Cell(1, 2).Value = "Eliglible For PI Status";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsWtMarks.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsWtMarks.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = "Y";
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=Allow_For_PI.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }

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
    //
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

    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_UploadFile.FileName))
            {
                string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/ShortlistCandidate/");
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_UploadFile"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".xlsx" || Extension == ".XLSX")
                        {
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                        }
                        else
                        {
                            flagXls = "true";
                            lblMessage.Visible = true;
                            lblMessage.Text = "Please select only xlsx file.";
                        }

                    }
                }
            }
            else
            {

                FileName = hfflagXls.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }

    #region File Import & Bulk Insert Code

    protected void ImportData()
    {
        string connString = "";
        string query = "";
        string table = "";
        OleDbConnection conn = new OleDbConnection();
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataAdapter da = new OleDbDataAdapter();
        DataSet ds = new DataSet();

        string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + fileName;
        string FileExten = fileName;
        try
        {
            string[] Exten = FileExten.Split('.');
            if (!string.IsNullOrEmpty(strNewPath))
            {
                if (Exten[1].Trim() == "xls")
                {
                    connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (Exten[1].Trim() == "xlsx")
                {
                    connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                }
                else
                {
                    lblMessage.Text = "Invalid file formats. Please upload file which having " + Exten[1].Trim() + " extension";
                    lblMessage.ForeColor = Color.Red;
                    return;
                }

                query = "SELECT * FROM [Sheet1$]";

                using (conn = new OleDbConnection(connString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    cmd = new OleDbCommand(query, conn);
                    da = new OleDbDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            string conString = ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString();
                            BulkInsert(ds.Tables[0], table, conString);
                        }
                    }
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            lblMessage.Text = ex.Message.ToString();
            lblMessage.ForeColor = Color.Red;
            lblMessage.Visible = true;
        }
        finally
        {
            conn.Dispose();
            conn.Close();
            cmd.Dispose();
            ds.Dispose();
            ds = null;
        }
    }

    private void BulkInsert(DataTable dt, string table, string conString)
    {
        try
        {
            string UniqueIDs = "";
            string sql = "";
            string connString = conString;
            using (SqlConnection connection = new SqlConnection(connString))
            {
                if (ddlUplaodType.SelectedValue.ToString() == "1")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  login_id = @login_id,  password = @password, roll_no=@roll_no, wt_City=@wt_City,wt_venue=@wt_venue,wt_street1=@wt_street1,wt_street2=@wt_street2,wt_street3=@wt_street3,wt_street4=@wt_street4,WT_Notification='Y' ,wt_Call_Letter_Issue_date=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "2")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET wt_paper1_marks=@wt_paper1_marks, wt_paper2_marks=@wt_paper2_marks, wt_gross_total=@wt_gross_total, wt_Attendance=@wt_Attendance,wt_Remarks=@wt_remarks,wt_resrult_status='Y' WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND sh_wt = 'Y' AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "3")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET PI_marks = @PI_marks ,PI_Attendance=@PI_Attendance WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND sh_PI = 'Y' AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "4")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET PI_City=@PI_City,PI_venue=@PI_venue,PI_street1=@PI_street1,PI_street2=@PI_street2,PI_street3=@PI_street3,PI_street4=@PI_street4,PI_Notification='Y' ,PI_Call_Letter_Issue_Date=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "5")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET PEME_Exam_Attendance=@PEME_Exam_Attendance WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' And PEME_Doc_Verify_Sts='Y' ";
                }
                //
                else if (ddlUplaodType.SelectedValue.ToString() == "6")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET wt_paper1_marks=0, wt_paper2_marks=0, wt_gross_total=0, Allow_PI=@Allow_PI WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' ";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "7")
                {
                    sql = " UPDATE dbo_mdl.tbl_Job_Applicants  SET  comment=@comment, technical_comment=@technical_comment, Standard_comment=@Standard_comment,IsAccepted=@IsAccepted,Mod_Ip=@Mod_Ip, Mod_On=GETDATE(),AddedComment_By=@AddedComment_By, sh_wt=@sh_wt, sh_PI='N', Final_reject_sts=@Final_reject_sts,Final_reject_date=@Final_reject_date WHERE	Job_reg_No = @Job_reg_No AND Status='APP' AND Del_Sts='N' AND IsCompleted='C' ";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "8")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_Job_Applicants] SET  login_id = @login_id,  password = @password, roll_no=@roll_no, wt_date=@wt_date,wt_time=@wt_time,sh_wt='Y', wt_City=@wt_City,wt_venue=@wt_venue,wt_street1=@wt_street1,wt_street2=@wt_street2,wt_street3=@wt_street3,wt_street4=@wt_street4,WT_Notification='Y' ,wt_Call_Letter_Issue_date=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' AND IsCompleted='C' AND IsAccepted='Y' ";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "9")
                {
                    sql = "Insert into tbl_WTE_Testmarks (jobRegNum,Name,Oln_WritternMarks,Trade_testMarks,Exp_Marks,Final_Marks) values (@jobRegNum,@Name,@Oln_WritternMarks,@Trade_testMarks,@Exp_Marks,@Final_Marks) ";
                }
                //
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    foreach (DataRow r in dt.Rows)
                    {
                     



                        if (ddlUplaodType.SelectedValue.ToString() == "1")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "" && r[4].ToString() != "" && r[5].ToString() != "" && r[6].ToString() != "" && r[7].ToString() != "" && r[8].ToString() != "" && r[9].ToString() != "" && r[10].ToString() != "")
                            {
                                #region data

                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Unique_reg_Id", r[0]);
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@login_id", r[2]);
                                cmd.Parameters.AddWithValue("@password", r[3]);
                                cmd.Parameters.AddWithValue("@roll_no", r[4]);
                                cmd.Parameters.AddWithValue("@wt_City", r[5]);
                                cmd.Parameters.AddWithValue("@wt_venue", r[6]);
                                cmd.Parameters.AddWithValue("@wt_street1", r[7]);
                                cmd.Parameters.AddWithValue("@wt_street2", r[8]);
                                cmd.Parameters.AddWithValue("@wt_street3", r[9]);
                                cmd.Parameters.AddWithValue("@wt_street4", r[10]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                //
                                // Shortlist_Wt_mail(r[1].ToString());
                                //
                                obj_canaudit.JobId = ddlJobList.SelectedValue;
                                obj_canaudit.Can_id = r[1].ToString();
                                obj_canaudit.User_id = Session["User_id"].ToString();
                                obj_canaudit.Action = "Shortlisted for Written test";
                                obj_canaudit.Inserttbl_Candidate_Audit_Trail();

                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "2")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Unique_reg_Id", r[0]);
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@wt_paper1_marks", r[2]);
                                cmd.Parameters.AddWithValue("@wt_paper2_marks", r[3]);
                                cmd.Parameters.AddWithValue("@wt_gross_total", r[4]);
                                cmd.Parameters.AddWithValue("@wt_Attendance", r[5].ToString().ToUpper());
                                cmd.Parameters.AddWithValue("@wt_remarks", r[6].ToString());
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "3")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Unique_reg_Id", r[0]);
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@PI_marks", r[2]);
                                cmd.Parameters.AddWithValue("@PI_Attendance", r[3]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "4")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "" && r[4].ToString() != "" && r[5].ToString() != "" && r[6].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[0]);
                                cmd.Parameters.AddWithValue("@PI_City", r[1]);
                                cmd.Parameters.AddWithValue("@PI_venue", r[2]);
                                cmd.Parameters.AddWithValue("@PI_street1", r[3]);
                                cmd.Parameters.AddWithValue("@PI_street2", r[4]);
                                cmd.Parameters.AddWithValue("@PI_street3", r[5]);
                                cmd.Parameters.AddWithValue("@PI_street4", r[6]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion

                                Shortlist_PI_mail(r[0].ToString());

                                obj_canaudit.JobId = ddlJobList.SelectedValue;
                                obj_canaudit.Can_id = r[0].ToString();
                                obj_canaudit.User_id = Session["User_id"].ToString();
                                obj_canaudit.Action = "Shortlisted for Personal Interview";
                                obj_canaudit.Inserttbl_Candidate_Audit_Trail();

                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "5")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "" && r[4].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[0]);
                                cmd.Parameters.AddWithValue("@PEME_Exam_Attendance", r[4]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        //Allow For PI
                        else if (ddlUplaodType.SelectedValue.ToString() == "6")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[0]);
                                cmd.Parameters.AddWithValue("@Allow_PI", r[1]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        //
                        //Allow For PI
                        else if (ddlUplaodType.SelectedValue.ToString() == "7")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[5].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[0]);
                                cmd.Parameters.AddWithValue("@comment", r[2]);
                                cmd.Parameters.AddWithValue("@technical_comment", r[3]);
                                if (!string.IsNullOrEmpty(r[4].ToString()))
                                {
                                    string _query = " select top 1 stdComment_Id from  dbo_mdl.tbl_mst_stdComments where stdComment_name='" + r[4].ToString().Trim() + "' ";
                                    DataSet ds_std_comment = objdal.ExecDataSet(_query);
                                    if (ds_std_comment.Tables[0].Rows.Count>0)
                                    {
                                        cmd.Parameters.AddWithValue("@Standard_comment", ds_std_comment.Tables[0].Rows[0]["stdComment_Id"].ToString());
                                    }
                                    else
                                    {
                                        cmd.Parameters.AddWithValue("@Standard_comment", "0");
                                    }
                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue("@Standard_comment", r[4]);
                                }
                                if (r[5].ToString().Trim()=="Y")
                                {
                                    cmd.Parameters.AddWithValue("@IsAccepted", "Y");
                                    cmd.Parameters.AddWithValue("@sh_wt", "Y");
                                    cmd.Parameters.AddWithValue("@Final_reject_sts", "N");
                                    cmd.Parameters.AddWithValue("@Final_reject_date", DBNull.Value);

                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue("@IsAccepted", "N");
                                    cmd.Parameters.AddWithValue("@sh_wt", "N");
                                    cmd.Parameters.AddWithValue("@Final_reject_sts", "Y");
                                    cmd.Parameters.AddWithValue("@Final_reject_date", DateTime.Now);

                                }
                                cmd.Parameters.AddWithValue("@Mod_Ip", IpAddress());
                                cmd.Parameters.AddWithValue("@AddedComment_By", Session["User_id"].ToString());
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        else if(ddlUplaodType.SelectedValue.ToString() == "8")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "" && r[4].ToString() != "" && r[5].ToString() != "" && r[6].ToString() != "" && r[7].ToString() != "" && r[8].ToString() != "" && r[9].ToString() != "" && r[10].ToString() != "" && r[11].ToString() != "" && r[12].ToString() != "")
                            {
                                #region data

                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Unique_reg_Id", r[0]);
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@login_id", r[2]);
                                cmd.Parameters.AddWithValue("@password", r[3]);
                                cmd.Parameters.AddWithValue("@roll_no", r[4]);
                                cmd.Parameters.AddWithValue("@wt_date", r[5]);
                                cmd.Parameters.AddWithValue("@wt_time", r[6].ToString().Replace("_",":"));
                                cmd.Parameters.AddWithValue("@wt_City", r[7]);
                                cmd.Parameters.AddWithValue("@wt_venue", r[8]);
                                cmd.Parameters.AddWithValue("@wt_street1", r[9]);
                                cmd.Parameters.AddWithValue("@wt_street2", r[10]);
                                cmd.Parameters.AddWithValue("@wt_street3", r[11]);
                                cmd.Parameters.AddWithValue("@wt_street4", r[12]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                //
                                Shortlist_Wt_mail(r[1].ToString());
                                //
                                obj_canaudit.JobId = ddlJobList.SelectedValue;
                                obj_canaudit.Can_id = r[1].ToString();
                                obj_canaudit.User_id = Session["User_id"].ToString();
                                obj_canaudit.Action = "Shortlisted for Written test";
                                obj_canaudit.Inserttbl_Candidate_Audit_Trail();

                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }
                        if (ddlUplaodType.SelectedValue.ToString() == "9")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "" && r[4].ToString() != "" && r[5].ToString() != "")
                            {
                                #region data

                                //SqlCommand cmd = conn.CreateCommand();
                                //cmd.CommandText = sql;

                                SqlCommand cmd = new SqlCommand("usp_WTE_Testmarks  ", conn);
                                cmd.CommandType = CommandType.StoredProcedure;
                                
                                cmd.Parameters.AddWithValue("@jobRegNum", r[0]);
                                cmd.Parameters.AddWithValue("@Name", r[1]);
                                cmd.Parameters.AddWithValue("@Oln_WritternMarks", r[2]);
                                cmd.Parameters.AddWithValue("@Trade_testMarks", r[3]);
                                cmd.Parameters.AddWithValue("@Exp_Marks", r[4]);
                                cmd.Parameters.AddWithValue("@Final_Marks", r[5]);
                                cmd.Parameters.AddWithValue("@Category", ddlCategory.SelectedValue);
                                cmd.Parameters.AddWithValue("@JobList",ddlJobList.SelectedValue);
                                cmd.Parameters.AddWithValue("@Uplaodtype", ddlUplaodType.SelectedValue);
                                cmd.ExecuteNonQuery();

								//
								// Shortlist_Wt_mail(r[1].ToString());
								//
								obj_canaudit.JobId = ddlJobList.SelectedValue;
								obj_canaudit.Can_id = r[1].ToString();
								obj_canaudit.User_id = Session["User_id"].ToString();
								obj_canaudit.Action = "Shortlisted for Written test";
								obj_canaudit.Inserttbl_Candidate_Audit_Trail();
								#endregion

							}
							else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[0].ToString() + ",";
                            }
                        }

                    }
                    connection.Dispose();
                    connection.Close();

                    if (UniqueIDs == "")
                    {
                       // RejectedCandidateMail();

                        if (ddlUplaodType.SelectedValue.ToString() == "1" || ddlUplaodType.SelectedValue.ToString() == "8")
                        {
                            lblMessage.Text = "Data updated successfully for written test. Shortlisted  mail sent to respective candidates.";
                            //lblMessage.Text = "Data updated successfully for written test. Shortlisted and Rejection mail sent to respective candidates.";
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "4")
                        {
                            lblMessage.Text = "Data updated successfully for Personal Interview. Shortlisted and Rejection mail sent to respective candidates";
                        }
                        else
                        {
                            lblMessage.Text = "Data updated successfully.";
                        }
                    }
                    else
                    {
                        UniqueIDs = UniqueIDs.TrimEnd(',');
                        lblMessage.Text = "Data updated successfully. Except " + UniqueIDs + " Record not Updated";
                    }
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            lblMessage.Text = ex.Message.ToString();
            lblMessage.ForeColor = Color.Red;
            lblMessage.Visible = true;
        }
        finally
        {
            dt.Dispose();
        }
    }

    #endregion

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    private void RejectedCandidateMail()
    {
        try
        {
            if (ddlUplaodType.SelectedValue.ToString() == "1")
            {
                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
                Where += " tbl_Job_Applicants.sh_wt='N' AND ";
                Where += " tbl_Job_Applicants.IsCompleted='C' AND ";
                Where += " tbl_Job_Applicants.IsAccepted='N' and Final_reject_sts='Y' ";

                DataSet dsWt = objAdmin.GetApplicantFeesDetails(Where);
                //
                if (dsWt.Tables.Count > 0)
                {
                    for (int i = 0; i < dsWt.Tables[0].Rows.Count; i++)
                    {
                       //  Rejected_Wt_mail(dsWt.Tables[0].Rows[i]["Job_reg_No"].ToString());

                        obj_canaudit.JobId = ddlJobList.SelectedValue;
                        obj_canaudit.Can_id = dsWt.Tables[0].Rows[i]["Job_reg_No"].ToString();
                        obj_canaudit.User_id = Session["User_id"].ToString();
                        obj_canaudit.Action = "Rejected for Written test";
                        obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                    }
                }
            }
            else if (ddlUplaodType.SelectedValue.ToString() == "4")
            {
                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
                Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
                Where += " tbl_Job_Applicants.sh_PI='R' AND ";
                Where += " tbl_Job_Applicants.IsCompleted='C' AND ";
                Where += " tbl_Job_Applicants.IsAccepted='N' and  tbl_Job_Applicants.login_id !='' and  tbl_Job_Applicants.password !='' ";

                DataSet dsWt = objAdmin.GetApplicantFeesDetails(Where);
                //
                if (dsWt.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsWt.Tables[0].Rows.Count; i++)
                    {
                      //  Rejected_PI_mail(dsWt.Tables[0].Rows[i]["Job_reg_No"].ToString());
                        obj_canaudit.JobId = ddlJobList.SelectedValue;
                        obj_canaudit.Can_id = dsWt.Tables[0].Rows[i]["Job_reg_No"].ToString();
                        obj_canaudit.User_id = Session["User_id"].ToString();
                        obj_canaudit.Action = "Rejected for Personal Interview";
                        obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                    }
                }
                else
                {
                    string Where1 = "  Where  ";
                    Where1 += " tbl_Job_Applicants.Status='APP' AND  ";
                    Where1 += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                    Where1 += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
                    Where1 += " tbl_Job_Applicants.IsCompleted='C' AND ";
                    Where1 += " tbl_Job_Applicants.IsAccepted='N' AND tbl_Job_Applicants.Final_reject_sts='Y' and  tbl_Job_Applicants.login_id is null and  tbl_Job_Applicants.password is null ";

                    DataSet dsPI_Rejected = objAdmin.GetApplicantFeesDetails(Where1);
                    if (dsPI_Rejected.Tables.Count > 0)
                    {
                        for (int i = 0; i < dsPI_Rejected.Tables[0].Rows.Count; i++)
                        {
                           // Rejected_PI_mail(dsPI_Rejected.Tables[0].Rows[i]["Job_reg_No"].ToString());
                            obj_canaudit.JobId = ddlJobList.SelectedValue;
                            obj_canaudit.Can_id = dsPI_Rejected.Tables[0].Rows[i]["Job_reg_No"].ToString();
                            obj_canaudit.User_id = Session["User_id"].ToString();
                            obj_canaudit.Action = "Rejected for Personal Interview";
                            obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Shortlist_Wt_mail(string Job_reg_No)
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
                string Address = "";

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["wt_City"].ToString()))
                {
                    Address += ds.Tables[0].Rows[0]["wt_City"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["wt_venue"].ToString()))
                {
                    Address += ds.Tables[0].Rows[0]["wt_venue"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["wt_street1"].ToString()))
                {
                    Address += ds.Tables[0].Rows[0]["wt_street1"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["wt_street2"].ToString()))
                {
                    Address += ds.Tables[0].Rows[0]["wt_street2"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["wt_street3"].ToString()))
                {
                    Address += ds.Tables[0].Rows[0]["wt_street3"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["wt_street4"].ToString()))
                {
                    Address += ds.Tables[0].Rows[0]["wt_street4"].ToString() + " ,";
                }
                Address= Address.TrimEnd(',');
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();

                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();


                if (ddlCategory.SelectedValue.ToString()=="N")
                {
                      cc = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                      from = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                }
                string subject = "Written Test Schedule for “"+ ds.Tables[0].Rows[0]["Job_title"].ToString() + "” – “"+ ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "”";

                StringBuilder Message = new StringBuilder();
                Message.Append("<font color='#00008A' size='2'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>");
                Message.Append("<b>Dear " + FullName + "</b><br/><br/>");
                Message.Append("This has reference to your application (“" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "”) for the post of “" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "” in MDL against Advt. No. “" + ds.Tables[0].Rows[0]["Advertisement_no"].ToString() + "”.");
                Message.Append("<br/><br/>You are provisionally shortlisted for the Written Test for the said post details of which are given below:<br/><br/>");
                Message.Append("<table style=\"font-family:'Bookman Old Style';color:#00008A;\" width='100%' border='0' cellspacing='0' cellpadding='0'>");
                Message.Append("<tr><td>Name of the Post </td><td>:" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "</td></tr>");
                Message.Append("<tr><td>Date of Written Test </td><td>:" + ds.Tables[0].Rows[0]["wt_date"].ToString() + "</td></tr>");
                Message.Append("<tr><td>Exam Time </td><td>:" + ds.Tables[0].Rows[0]["wt_time"].ToString() + "</td></tr>");
                Message.Append("<tr><td>Venue </td><td>:" + Address + "</td></tr>");
                Message.Append("</table><br/><br/>");
                Message.Append("It is pertinent to mention that Admit Card will neither be emailed nor sent through Courier/ Postal Services.");
                Message.Append("Therefore, you are advised to download the Admit Card for the Written Test by logging into MDL Online ");
                Message.Append("Application System.");
                Message.Append("<br/><br/>Please note that Admit Card is required to be produced on the day of Written Test for entry, during document verification and during Trade Test.");

                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    Message.Append("<br/><br/><br/>With Best Wishes,<br> Non Executives Recruitment Section,<br>Mazagon Dock Shipbuilders Limited<br/>Contact No: 02223764125/4123<br/>");
                }
                else
                {
                    Message.Append("<br/><br/><br/>With Best Wishes,<br>Executives Recruitment Section,<br>Mazagon Dock Shipbuilders Limited<br/>Contact No: 02223764108/4174<br/>");
                }
                Message.Append("<br/><br/><br/><strong><em>* This is system generated mail please do not reply back.</em></strong> </td></tr></table> </font>");
                //objdal.sendMail(to, from, Message.ToString(), subject, cc);

                objdal.sendMail_Online(to, from, Message.ToString(), subject, cc);
                

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Rejected_Wt_mail(string Job_reg_No)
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
                string PrimaryEmail = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string Message = "";
                Message = " This has reference to your application " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + " for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " in MDL against Advt. No." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>We are unable to process your candidature further owing to following reason;<br/><br/> <b>“" + ds.Tables[0].Rows[0]["stdComment_name"].ToString().ToUpper() + "”";
                Message += "</b> <br/><br/> In case of any discrepancy in the reason for not eligible, the same may be brought to our notice within 10 days in reply to this email failing which the reason for not eligible as informed above shall be treated as final.";
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string strbody = "";

                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();

                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    cc = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                    from = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                }

                string subject = "Application status for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " – " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString();

                strbody = "<font size=\"3\" color=\"#000000\"><table style=\"font-family:'Bookman Old Style';color:#000000;\" width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";
                strbody += "<b>" + FullName + ",</b><br/><br/>" + Message + "";
                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    strbody += "<br/><br/><br/>With Best Wishes,<br> Non Executives Recruitment Section,<br>Mazagon Dock Shipbuilders Limited<br/>Contact No: 02223764125/4123<br/>";
                }
                else
                {
                    strbody += "<br/><br/><br/>शुभकामनाओं सहित With Best Wishes <br/>अधिकारी भर्ती अनुभाग Executives Recruitment Section,<br/>माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited<br/>  संपर्क क्र. Contact No: 02223764108/4174<br/>";
                }
                strbody += " </td></tr></table></font>";
                //  objdal.sendMail(to, from, strbody, subject, cc);

                 objdal.sendMail_Online(to, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Shortlist_PI_mail(string Job_reg_No)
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

                string Message = "";
                Message = "This has reference to your application " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + " for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " in MDL against Advt. No." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>You are provisionally shortlisted for Personal Interview for the said post details of which are given below :<br/><br/>";
                Message += " <table style=\"font-family:'Bookman Old Style';color:#000000;\"> ";
                Message += "<tr> <td>Name of the Post </td><td>:" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "</td> </tr>";
                Message += "<tr> <td>Date of Personal Interview </td><td>:" + ds.Tables[0].Rows[0]["PI_date"].ToString() + "</td> </tr>";
                Message += " <tr><td>Reporting Time </td><td>:" + ds.Tables[0].Rows[0]["PI_time"].ToString() + "</td> </tr>";
                Message += "<tr> <td>Venue </td><td>:" + ds.Tables[0].Rows[0]["PI_venue"].ToString() + "," + ds.Tables[0].Rows[0]["PI_City"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street1"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street2"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street3"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street4"].ToString() + "</td></tr>";
                Message += " </table> ";
               // Message += "<br/> Venue  :" + ds.Tables[0].Rows[0]["PI_venue"].ToString() + "," + ds.Tables[0].Rows[0]["PI_City"].ToString() + ds.Tables[0].Rows[0]["PI_street1"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street2"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street3"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street4"].ToString() + ".";
                Message += "<br/><br/> It is pertinent to mention that call letters will neither be emailed nor sent through ";
                Message += " Courier/ Postal Services. Therefore, you are advised to download the call letter and instructions for ";
                Message += " the Personal Interview from logging into MDL Online Application System.";
                Message += " <br/> <br/> Please note that call letter is required to be produced at MDL Reception Center on ";
                Message += " the day of Personal Interview for entry. ";
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string strbody = "";

                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();

                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    cc = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                    from = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                }

                string subject = "Personal Interview Schedule for “" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "” - “" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "”";
                strbody = "<font size=\"3\" color=\"#000000\"><table style=\"font-family:'Bookman Old Style';color:#000000;\" width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";
                strbody += "<b>" + FullName + ",</b><br/><br/> " + Message + "";

                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    strbody += "<br/><br/><br/>With Best Wishes,<br> Non Executives Recruitment Section,<br>Mazagon Dock Shipbuilders Limited<br/>Contact No: 02223764125/4123<br/>";
                }
                else
                {
                    strbody += "<br/><br/><br/>शुभकामनाओं सहित With Best Wishes <br/>अधिकारी भर्ती अनुभाग Executives Recruitment Section,<br/>माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited<br/> संपर्क क्र. Contact No: 02223764108/4174<br/>";
                }
                strbody += "</td></tr></table></font>";
                //objdal.sendMail(to, from, strbody, subject, cc);
                objdal.sendMail_Online(to, from, strbody, subject, cc);

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Rejected_PI_mail(string Job_reg_No)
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
                string PrimaryEmail = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string Message = "";
                Message = " This has reference to your application " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + " for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " in MDL against Advt. No." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>We are unable to process your candidature further owing to following reason;<br/><br/> <b>“" + ds.Tables[0].Rows[0]["stdComment_name"].ToString().ToUpper()+ "”";
                Message += "</b> <br/><br/> In case of any discrepancy in the reason for not eligible, the same may be brought to our notice within 10 days in reply to this email failing which the reason for not eligible as informed above shall be treated as final.";
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string strbody = "";

                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();

                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    cc = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                    from = ConfigurationManager.AppSettings["MDLNonexecutive"].ToString();
                }

                string subject = "Application status for " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " – " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString();

                strbody = "<font size=\"3\" color=\"#000000\"><table style=\"font-family:'Bookman Old Style';color:#000000;\" width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";
                strbody += "<b>" + FullName + ",</b><br/><br/>" + Message + "";
            

                if (ddlCategory.SelectedValue.ToString() == "N")
                {
                    strbody += "<br/><br/><br/>With Best Wishes,<br> Non Executives Recruitment Section,<br>Mazagon Dock Shipbuilders Limited<br/>Contact No: 02223764125/4123<br/>";
                }
                else
                {
                    strbody += "<br/><br/><br/>शुभकामनाओं सहित With Best Wishes <br/>अधिकारी भर्ती अनुभाग Executives Recruitment Section,<br/>माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited<br/>  संपर्क क्र. Contact No: 02223764108/4174<br/>";
                }

                strbody += " </td></tr></table></font>";
                // objdal.sendMail(to, from, strbody, subject, cc);

                objdal.sendMail_Online(to, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }



    protected void lbtnRejectAcceptCandidate_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C' and tbl_post_job.Last_date_apply<getdate()  ";
            DataSet dsWtMarks = objAdmin.GetApplicantFeesDetails(Where);
            if (dsWtMarks.Tables.Count > 0)
            {
                #region logic

                if (dsWtMarks.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Accept_Reject_Candidate.xlsx";
                    File.Delete(path);
                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 25;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Job Registration No";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 3).Value = "HR Scrutiny Comments";
                    worksheet.Cell(1, 4).Value = "Technical Scrutiny Comments";
                    worksheet.Cell(1, 5).Value = "Standard Comments";
                    worksheet.Cell(1, 6).Value = "Accept / Reject (Y/N)";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsWtMarks.Tables[0].Rows.Count; j++)
                    {

                        string FullName = dsWtMarks.Tables[0].Rows[j]["salutation"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["first_name"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["middle_name"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["last_name"].ToString();
                        worksheet.Cell(iRowCnt, 1).Value = dsWtMarks.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = FullName;
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        worksheet.Cell(iRowCnt, 6).Value = "";

                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=Accept_Reject_Candidate.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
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
    //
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
    //


    protected void lbtnWtUserNamePaswordNE_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_Job_Applicants.sh_wt='Y' AND ";
            Where += " tbl_Job_Applicants.IsCompleted='C' AND ";
            Where += " tbl_Job_Applicants.IsAccepted='Y'    ";

            DataSet dsWt = objAdmin.GetApplicantFeesDetails(Where);

            if (dsWt.Tables.Count > 0)
            {
                #region Logic
                if (dsWt.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "WrittenTestUserNamePassword_Non_Executive.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 20;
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
                    worksheet.Cell(1, 4).Value = "Password";
                    worksheet.Cell(1, 5).Value = "Roll No";
                    worksheet.Cell(1, 6).Value = "Date (MM/DD/YYYY)";
                    worksheet.Cell(1, 7).Value = "Time";
                    worksheet.Cell(1, 8).Value = "City";
                    worksheet.Cell(1, 9).Value = "Venue";
                    worksheet.Cell(1, 10).Value = "Street 1";
                    worksheet.Cell(1, 11).Value = "Street 2";
                    worksheet.Cell(1, 12).Value = "Street 3";
                    worksheet.Cell(1, 13).Value = "Street 4";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsWt.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsWt.Tables[0].Rows[j]["Unique_reg_Id"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsWt.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        worksheet.Cell(iRowCnt, 6).Value = "";
                        worksheet.Cell(iRowCnt, 7).Value = "";
                        worksheet.Cell(iRowCnt, 8).Value = "";
                        worksheet.Cell(iRowCnt, 9).Value = "";
                        worksheet.Cell(iRowCnt, 10).Value = "";
                        worksheet.Cell(iRowCnt, 11).Value = "";
                        worksheet.Cell(iRowCnt, 12).Value = "";
                        worksheet.Cell(iRowCnt, 13).Value = "";
                        iRowCnt = iRowCnt + 1;
                    }

                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=WrittenTestUserNamePassword_Non_Executive.xlsx");
                    workbook.SaveAs(path);
                    Response.TransmitFile(path);
                    Response.End();
                    Context.ApplicationInstance.CompleteRequest();
                    return;

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                    return;
                }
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
}