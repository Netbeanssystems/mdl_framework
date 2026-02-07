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
using System.Data.SqlClient;
using System.Linq;
using ClosedXML.Excel;
using System.Windows.Forms;

public partial class MDLApprentice_control_Apprentice_upload_data : ApprenticePortalAdminSession
{
    jobportal objdal = new jobportal();
    IApprentice_Admin objJob = new Apprentice_Admin();
    IApp_User objUser = new App_User();
    Validate objvalid = new Validate();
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
                else
                {
                    GetJobList();
                }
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
			if(count == 0)
            {
				fileName = InsertFile();

				if (flagXls == "true")
				{
					return;
				}

				if (!string.IsNullOrEmpty(fileName))
					ImportData();
				else {
					showError("File format not supported");
					lblMessage.Text = "File format not supported";
					lblMessage.ForeColor = Color.Red;
					lblMessage.Visible = true;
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
                lbtnWtUserNamePasword.Visible = true;
                lbtnWtMarks.Visible = false;
                lbtnPIMarks.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = false;

            }
            else if (ddlUplaodType.SelectedValue.ToString() == "2")
            {
                lbtnWtMarks.Visible = true;
                lbtnWtUserNamePasword.Visible = false;
                lbtnPIMarks.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = false;

            }
            else if (ddlUplaodType.SelectedValue.ToString() == "3")
            {
                lbtnPIMarks.Visible = true;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = false;


            }
            else if (ddlUplaodType.SelectedValue.ToString() == "4")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = true;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = false;

            }
            else if (ddlUplaodType.SelectedValue.ToString() == "5")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = true;
                lbtnAllowPI.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = false;

            }
            else if (ddlUplaodType.SelectedValue.ToString() == "6")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = false;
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
                lbtnMedicalExam_appear_Candidate.Visible = true;
                lbtn_Download_Shortlist_Candidate.Visible = false;

            }
            else if (ddlUplaodType.SelectedValue.ToString() == "8")
            {
                lbtnPIMarks.Visible = false;
                lbtnWtMarks.Visible = false;
                lbtnWtUserNamePasword.Visible = false;
                lblPIVenue.Visible = false;
                lbtnPEMEExamAttendance.Visible = false;
                lbtnAllowPI.Visible = false;
                lbtnMedicalExam_appear_Candidate.Visible = false;
                lbtn_Download_Shortlist_Candidate.Visible = true;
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
        //try
        //{
            checkMemberSession();
            //DataSet dsWt = objAdmin.GetShortlistedWtUser(ddlJobList.SelectedValue.ToString());
            //
            string Where = "  Where  ";
			Where += " dbo_mdl.tbl_App_post_job.Id=" + ddlJobList.SelectedValue.ToString() + " AND tbl_App_Job_Applicants.Status = 'APP' AND tbl_App_Job_Applicants.Del_Sts = 'N' AND "; // By Roshan Dated: 30th July 2024
			if (ddlUplaodType.SelectedValue.ToString() == "1")
			{
				Where += " tbl_App_Job_Applicants.IsCompleted='C' AND tbl_App_Job_Applicants.IsAccepted='Y' "; // By Roshan Dated: 30th July 2024
			}
			else
			{
				Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
				Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
				Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
				Where += " tbl_App_Job_Applicants.sh_wt='Y' AND ";
				// Where += " tbl_App_Job_Applicants.IsCompleted='C' AND "; By Roshan Dated: 30th July 2024
				Where += " tbl_App_Job_Applicants.IsAccepted='Y' AND  ";
				Where += " (tbl_App_Job_Applicants.sh_wt !='') AND ";
				Where += " (tbl_App_Job_Applicants.wt_date !='')  ";
			}
            DataSet dsWt = objUser.App_GetApplicantFeesDetails(Where);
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
                    worksheet.Cell(1, 12).Style.Font.Bold = true;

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
                    worksheet.Cell(1, 12).Value = "Test Time";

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
        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
    }
    protected void lbtnWtMarks_Click(object sender, EventArgs e)
    {
        try
        {
            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND tbl_App_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_App_Job_Applicants.sh_wt='Y' AND tbl_App_Job_Applicants.IsCompleted='C' AND  tbl_App_Job_Applicants.IsAccepted='Y' AND";
            Where += " tbl_App_Job_Applicants.wt_date !='' AND  tbl_App_Job_Applicants.roll_no !='' AND  tbl_App_Job_Applicants.password !='' AND  tbl_App_Job_Applicants.wt_City !=''  AND  tbl_App_Job_Applicants.wt_venue !=''  AND  tbl_App_Job_Applicants.wt_street1 !='' ";
            DataSet dsWtMarks = objUser.App_GetApplicantFeesDetails(Where);
            if (dsWtMarks.Tables.Count > 0)
            {
                #region logic

                if (dsWtMarks.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "Written_Test_Appear_Candidate.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 25;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    //new field
                    worksheet.Cell(1, 5).Style.Font.Bold = true;
                    worksheet.Cell(1, 6).Style.Font.Bold = true;
                    worksheet.Cell(1, 7).Style.Font.Bold = true;
                    worksheet.Cell(1, 8).Style.Font.Bold = true;
                    worksheet.Cell(1, 9).Style.Font.Bold = true;
                    worksheet.Cell(1, 10).Style.Font.Bold = true;
                    worksheet.Cell(1, 11).Style.Font.Bold = true;
                    worksheet.Cell(1, 12).Style.Font.Bold = true;
                    worksheet.Cell(1, 13).Style.Font.Bold = true;


                    worksheet.Cell(1, 1).Value = "Candidate Name";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "Online Test Mark Paper-I";
                    worksheet.Cell(1, 4).Value = "Attendance ( Y / N )";
                    //new field
                    worksheet.Cell(1, 5).Value = "Medical examination Shortlist Status ( Y / N )";
                    worksheet.Cell(1, 6).Value = "Date (DD.MM.YYYY)";
                    worksheet.Cell(1, 7).Value = "Time(HH.MM AM/PM)";
                    worksheet.Cell(1, 8).Value = "City";
                    worksheet.Cell(1, 9).Value = "Venue";
                    worksheet.Cell(1, 10).Value = "Street 1";
                    worksheet.Cell(1, 11).Value = "Street 2";
                    worksheet.Cell(1, 12).Value = "Street 3";
                    worksheet.Cell(1, 13).Value = "Street 4";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsWtMarks.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsWtMarks.Tables[0].Rows[j]["salutation"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["first_name"].ToString() + " " + dsWtMarks.Tables[0].Rows[j]["middle_name"].ToString().Trim() + " " + dsWtMarks.Tables[0].Rows[j]["last_name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsWtMarks.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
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
                    Response.AddHeader("content-disposition", "attachment;filename=Written_Test_Appear_Candidate.xlsx");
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
            Where += " tbl_App_Job_Applicants.Status='APP' AND  tbl_App_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_App_Job_Applicants.sh_wt='Y' AND tbl_App_Job_Applicants.sh_PI='Y' AND tbl_App_Job_Applicants.IsCompleted='C' AND tbl_App_Job_Applicants.IsAccepted='Y' AND ";
            Where += " tbl_App_Job_Applicants.PI_date !=''   AND  tbl_App_Job_Applicants.PI_City !='' AND  tbl_App_Job_Applicants.PI_venue !='' AND  tbl_App_Job_Applicants.PI_street1 !=''  ";
            DataSet dsPI = objUser.App_GetApplicantFeesDetails(Where);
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
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_App_Job_Applicants.sh_PI='Y' AND ";
            Where += " tbl_App_Job_Applicants.IsCompleted='C' AND ";
            Where += " tbl_App_Job_Applicants.IsAccepted='Y' AND  ";
            Where += " (tbl_App_Job_Applicants.sh_PI !='') AND ";
            Where += " (tbl_App_Job_Applicants.PI_date !='')  ";

            DataSet dsPI = objUser.App_GetApplicantFeesDetails(Where);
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
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_App_Job_Applicants.PEME_Doc_Verify_Sts='Y'  AND ";

            Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_App_Job_Applicants.sh_final='Y'";

            DataSet dsPEME = objUser.App_GetApplicantFeesDetails(Where);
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
            Where += " tbl_App_Job_Applicants.Status='APP' AND tbl_App_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_App_Job_Applicants.sh_wt='Y' AND tbl_App_Job_Applicants.IsCompleted='C' AND  tbl_App_Job_Applicants.IsAccepted='Y' AND";
            Where += " tbl_App_Job_Applicants.wt_date is null AND  tbl_App_Job_Applicants.roll_no is null AND  tbl_App_Job_Applicants.password is null AND  tbl_App_Job_Applicants.wt_City is null  AND  tbl_App_Job_Applicants.wt_venue is null  AND  tbl_App_Job_Applicants.wt_street1 is null ";
            DataSet dsWtMarks = objUser.App_GetApplicantFeesDetails(Where);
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

    int count = 0;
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
                    var extension = objvalid.GetFileExtType(fu_UploadFile.FileBytes).ToUpper();

                    var allowedExtensionsStr = "XLSX";

                    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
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
                    else
                    {
                        count++;
                        lbl_msg.ForeColor = Color.Maroon;
                        lbl_msg.Text = "Invalid File Format";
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
    public static string CleanValue(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        return input.Replace("<", "").Replace(">", "").Trim();
    }
    #region File Import & Bulk Insert Code

    protected void ImportData()
	{
		DataSet ds = new DataSet();
		try
		{        
			string table = ""; // Assuming table name is set elsewhere
			string filePath = Server.MapPath(ConfigurationManager.AppSettings["UploadFilePath"].ToString()) + fileName;
			XLWorkbook workBook = new XLWorkbook(filePath);

			int sheetIndex = 1; // Use this if you have multiple sheets and want to keep track
			IXLWorksheet workSheet = workBook.Worksheet(1);

			DataTable dt = new DataTable("Sheet" + sheetIndex); // Create a new DataTable for each worksheet
			bool firstRow = true;

			foreach (IXLRow row in workSheet.Rows())
			{
				if (firstRow)
				{
					foreach (IXLCell cell in row.Cells())
					{
                        dt.Columns.Add(CleanValue(cell.Value.ToString()));
                    }
					firstRow = false;
				}
				else
				{
					DataRow dataRow = dt.NewRow(); // Create a new DataRow
					int i = 0;
					foreach (IXLCell cell in row.Cells())
					{
                        dataRow[i] = CleanValue(cell.Value.ToString());// Assign cell values to the DataRow
                        i++;
					}
					dt.Rows.Add(dataRow); // Add the DataRow to the DataTable
				}
			}

			ds.Tables.Add(dt); // Add the DataTable to the DataSet

			if (ds.Tables.Count > 0)
			{
				if (ds.Tables[0].Rows.Count > 0)
				{
					string conString = ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString();
					BulkInsert(ds.Tables[0], table, conString);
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
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET  login_id = @login_id,  password = @password, roll_no=@roll_no, wt_City=@wt_City,wt_venue=@wt_venue,wt_street1=@wt_street1,wt_street2=@wt_street2,wt_street3=@wt_street3,wt_street4=@wt_street4,wt_time=@wt_time,WT_Notification='Y' ,wt_Call_Letter_Issue_date=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "2")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET wt_paper1_marks=@wt_paper1_marks, wt_Attendance=@wt_Attendance,ME_Shortlist_Sts=@ME_Shortlist_Sts,ME_Date=@ME_Date,ME_Time=@ME_Time,MECity=@MECity,MEVenue=@MEVenue,ME_Street1=@ME_Street1,ME_Street2=@ME_Street2,ME_Street3=@ME_Street3,ME_Street4=@ME_Street4, ME_AddedDate=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND sh_wt = 'Y' AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "3")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET PI_marks = @PI_marks ,PI_Attendance=@PI_Attendance WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND sh_PI = 'Y' AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "4")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET PI_City=@PI_City,PI_venue=@PI_venue,PI_street1=@PI_street1,PI_street2=@PI_street2,PI_street3=@PI_street3,PI_street4=@PI_street4,PI_Notification='Y' ,PI_Call_Letter_Issue_Date=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N'";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "5")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET PEME_Exam_Attendance=@PEME_Exam_Attendance WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' And PEME_Doc_Verify_Sts='Y' ";
                }
                //
                else if (ddlUplaodType.SelectedValue.ToString() == "6")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET wt_paper1_marks=0, wt_paper2_marks=0, wt_gross_total=0, Allow_PI=@Allow_PI WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' ";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "7")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET MedicalExamMark=@MedicalExamMark, MedicalExamSts=@MedicalExamSts, Document_Verification_sts=@Document_Verification_sts, MedicalResultAddedOn=getdate() ,ME_ResultUpload_Sts='Y' WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' ";
                }
                else if (ddlUplaodType.SelectedValue.ToString() == "8")
                {
                    sql = "UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET TradeName=@TradeName, Trade_sts='Y', Trade_Added_on=getdate() WHERE Job_reg_No = @Job_reg_No AND Id = @Id AND Status = 'APP' AND Del_Sts = 'N' ";
                }
                //

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    foreach (DataRow r in dt.Rows)
                    {
                        if (ddlUplaodType.SelectedValue.ToString() == "1")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "" && r[4].ToString() != "" && r[5].ToString() != "" && r[6].ToString() != "" && r[7].ToString() != "" && r[8].ToString() != "" && r[9].ToString() != "")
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
                                cmd.Parameters.AddWithValue("@wt_time", r[11]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();

                                Shortlist_Wt_mail(r[1].ToString());

                                object[] Inserdata = new object[5];
                                Inserdata[0] = Session["User_id"].ToString();
                                Inserdata[1] = r[1].ToString();
                                Inserdata[2] = "Shortlisted for Online Test";
                                Inserdata[3] = ddlJobList.SelectedValue;
                                objJob.App_Inserttbl_Candidate_Audit_Trail(Inserdata);

                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[1].ToString() + ",";
                            }
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "2")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "")
                            {

                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@wt_paper1_marks", r[2]);
                                cmd.Parameters.AddWithValue("@wt_Attendance", r[3].ToString().ToUpper());
                                cmd.Parameters.AddWithValue("@ME_Shortlist_Sts", r[4].ToString().ToUpper());
                                if (!string.IsNullOrEmpty(r[5].ToString()))
                                {
                                    cmd.Parameters.AddWithValue("@ME_Date", objdal.DateConvert(r[5].ToString().Trim().Replace('.', '/')));
                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue("@ME_Date", string.Empty);
                                }
                                cmd.Parameters.AddWithValue("@ME_Time", r[6].ToString().ToUpper());
                                cmd.Parameters.AddWithValue("@MECity", r[7].ToString());
                                cmd.Parameters.AddWithValue("@MEVenue", r[8].ToString());
                                cmd.Parameters.AddWithValue("@ME_Street1", r[9].ToString());
                                cmd.Parameters.AddWithValue("@ME_Street2", r[10].ToString());
                                cmd.Parameters.AddWithValue("@ME_Street3", r[11].ToString());
                                cmd.Parameters.AddWithValue("@ME_Street4", r[12].ToString());
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[1].ToString() + ",";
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
                                UniqueIDs += r[1].ToString() + ",";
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
                                object[] Inserdata = new object[5];
                                Inserdata[0] = Session["User_id"].ToString();
                                Inserdata[1] = r[0].ToString();
                                Inserdata[2] = "Shortlisted for Personal Interview";
                                Inserdata[3] = ddlJobList.SelectedValue;
                                objJob.App_Inserttbl_Candidate_Audit_Trail(Inserdata);
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[1].ToString() + ",";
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
                                UniqueIDs += r[1].ToString() + ",";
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
                                UniqueIDs += r[1].ToString() + ",";
                            }
                        }
                        //
                        //Upload Medical Exam Result
                        else if (ddlUplaodType.SelectedValue.ToString() == "7")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@MedicalExamMark", r[2]);
                                cmd.Parameters.AddWithValue("@MedicalExamSts", r[3]);
                                cmd.Parameters.AddWithValue("@Document_Verification_sts", r[4]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[1].ToString() + ",";
                            }
                        }
                        //
                        //Assign Trade to Shortlist Candidate
                        else if (ddlUplaodType.SelectedValue.ToString() == "8")
                        {
                            if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "")
                            {
                                #region data
                                SqlCommand cmd = conn.CreateCommand();
                                cmd.CommandText = sql;
                                cmd.Parameters.AddWithValue("@Job_reg_No", r[1]);
                                cmd.Parameters.AddWithValue("@TradeName", r[2]);
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(ddlJobList.SelectedValue.ToString()));
                                cmd.ExecuteNonQuery();
                                #endregion
                            }
                            else
                            {
                                lblMessage.Text = "Fill data in correct format";
                                lblMessage.ForeColor = Color.Red;
                                lblMessage.Visible = true;
                                UniqueIDs += r[1].ToString() + ",";
                            }
                        }
                        //
                    }
                    connection.Dispose();
                    connection.Close();
                    //
                    if (ddlUplaodType.SelectedValue.ToString() == "1")
                    {
                        int sts = objdal.ExecNonQuery(" update [dbo_mdl].[tbl_App_post_job] set  Wt_File_Upload_Sts='Y' , Wt_File_Upload_date=GETDATE() where Id=" + ddlJobList.SelectedValue.ToString() + "");
                        //RejectedCandidateMail();
                    }
                    if (ddlUplaodType.SelectedValue.ToString() == "8")
                    {
                        int sts = objdal.ExecNonQuery(" update [dbo_mdl].[tbl_App_post_job] set  Trade_File_Upload_Sts='Y' , Trade_File_Upload_Date=GETDATE() where Id=" + ddlJobList.SelectedValue.ToString() + "");
                    }
                    //
                    if (UniqueIDs == "")
                    {
                        if (ddlUplaodType.SelectedValue.ToString() == "1")
                        {
                            lblMessage.Text = "Data updated successfully for written test. Shortlisted mail sent to respective candidates.";
                        }
                        else if (ddlUplaodType.SelectedValue.ToString() == "4")
                        {
                            lblMessage.Text = "Data updated successfully for Personal Interview. Shortlisted mail sent to respective candidates";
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
                Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
                Where += " tbl_App_Job_Applicants.sh_wt='N' AND ";
                Where += " tbl_App_Job_Applicants.IsCompleted='C' AND ";
                Where += " tbl_App_Job_Applicants.IsAccepted='R'  ";
                DataSet dsWt = objUser.App_GetApplicantFeesDetails(Where);
                //
                if (dsWt.Tables.Count > 0)
                {
                    for (int i = 0; i < dsWt.Tables[0].Rows.Count; i++)
                    {
                        Rejected_Wt_mail(dsWt.Tables[0].Rows[i]["Job_reg_No"].ToString());


                        object[] Inserdata = new object[5];
                        Inserdata[0] = Session["User_id"].ToString();
                        Inserdata[1] = dsWt.Tables[0].Rows[i]["Job_reg_No"].ToString();
                        Inserdata[2] = "Rejected for Written test";
                        Inserdata[3] = ddlJobList.SelectedValue;
                        objJob.App_Inserttbl_Candidate_Audit_Trail(Inserdata);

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
            Where += " tbl_App_Job_Applicants.Job_reg_No='" + Job_reg_No + "' And ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objUser.App_GetApplicantFeesDetails(Where);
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
                Address = Address.TrimEnd(',');
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string cc = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string subject = "Online Test Schedule for “" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "” – “" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "”";

                StringBuilder Message = new StringBuilder();
                Message.Append("<font color='#00008A' size='2'><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>");
                Message.Append("<b>Dear " + FullName + "</b><br/><br/>");
                Message.Append("This has reference to your application (“" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "”) for the post of “" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "” in MDL against Advt. No. “" + ds.Tables[0].Rows[0]["Advertisement_no"].ToString() + "”.");
                Message.Append("<br/><br/>You are provisionally shortlisted for the Online Test for the said post details of which are given below:<br/><br/>");
                Message.Append("<table style=\"font-family:'Bookman Old Style';color:#00008A;\" width='100%' border='0' cellspacing='0' cellpadding='0'>");
                Message.Append("<tr><td>Name of the Post </td><td>:" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "</td></tr>");
                Message.Append("<tr><td>Date of Online Test </td><td>:" + ds.Tables[0].Rows[0]["wt_date"].ToString() + "</td></tr>");
                Message.Append("<tr><td>Reporting Time </td><td>:" + ds.Tables[0].Rows[0]["wt_time"].ToString() + "</td></tr>");
                Message.Append("<tr><td>Venue </td><td>:" + Address + "</td></tr>");
                Message.Append("</table><br/><br/>");
                Message.Append("It is pertinent to mention that Admit Card will neither be emailed nor sent through Courier/ Postal Services.");
                Message.Append("Therefore, you are advised to download the Admit Card for the Online Test from logging into MDL Online ");
                Message.Append("Application System i.e. https://mazagondock.in/app/mdlapprentice/login.aspx ");
                Message.Append("<br/><br/>Please note that Admit Card is required to be produced on the day of Online Test for entry.");
                Message.Append("<br/><br/><br/>With Best Wishes,<br>Apprentice Training School,<br>Mazagon Dock Shipbuilders Limited<br/>Contact No: 022-2376 4149/4151/4155 <br/>");
                Message.Append("<br/><br/><br/><strong><em>* This is system generated mail please do not reply back.</em></strong> </td></tr></table> </font>");
                objdal.sendMail_Apprentice(to, from, Message.ToString(), subject, cc);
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
            Where += " tbl_App_Job_Applicants.Job_reg_No='" + Job_reg_No + "' And ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objUser.App_GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string PrimaryEmail = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string Message = "";
                Message = " You are Rejected For Online Test of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " Advertisement No- " + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += "<br/><br/> Your Job Registration Number is " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();

                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();

                string strbody = "";

                string cc = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Shortlist Status Mail";
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<b>Dear " + FullName + "</b><br/><br/><strong>" + Message + "</strong> ";
                strbody += "<br/><br/><br/>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br/><br/>";
                strbody += "<br/><br/><strong><em>* This is system generated mail please do not reply back.</em></strong> </td></tr></table>";
                objdal.sendMail_Apprentice(to, from, strbody, subject, cc);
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
            Where += " tbl_App_Job_Applicants.Job_reg_No='" + Job_reg_No + "' And ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objUser.App_GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {

                string Message = "";
                Message = "This has reference to your application " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + " for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " in MDL against Advt. No." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>You are provisionally shortlisted for Personal Interview for the said post details of which are given below :<br/><br/>";
                Message += " <table style=\"font-family:'Bookman Old Style';color:#000000;\"> ";
                Message += "<tr> <td>Name of the Post </td><td>:" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "</td> </tr>";
                Message += "<tr> <td>Date of Personal Interview </td><td>:" + ds.Tables[0].Rows[0]["PI_date"].ToString() + "</td> </tr>";
                Message += " <tr><td>Reporting Time </td><td>:" + ds.Tables[0].Rows[0]["PI_time"].ToString() + "</td> </tr>";
                Message += "<tr> <td>Venue </td><td>:" + ds.Tables[0].Rows[0]["PI_venue"].ToString() + "," + ds.Tables[0].Rows[0]["PI_City"].ToString() + ds.Tables[0].Rows[0]["PI_street1"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street2"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street3"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street4"].ToString() + "</td></tr>";
                Message += " </table> ";
                // Message += "<br/> Venue  :" + ds.Tables[0].Rows[0]["PI_venue"].ToString() + "," + ds.Tables[0].Rows[0]["PI_City"].ToString() + ds.Tables[0].Rows[0]["PI_street1"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street2"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street3"].ToString() + "," + ds.Tables[0].Rows[0]["PI_street4"].ToString() + ".";
                Message += "<br/><br/> It is pertinent to mention that call letters will neither be emailed nor sent through ";
                Message += " Courier/ Postal Services. Therefore, you are advised to download the call letter for ";
                Message += " the Personal Interview from logging into MDL Online Application System.";
                Message += " <br/> <br/> Please note that call letter is required to be produced at MDL Reception Center on ";
                Message += " the day of Personal Interview for entry. ";
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string strbody = "";
                string cc = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string subject = "Personal Interview Schedule for “" + ds.Tables[0].Rows[0]["Job_title"].ToString() + "” - “" + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + "”";
                strbody = "<font size=\"3\" color=\"#000000\"><table style=\"font-family:'Bookman Old Style';color:#000000;\" width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";
                strbody += "<b>" + FullName + ",</b><br/><br/> " + Message + "";
                strbody += "<br/><br/><br/>शुभकामनाओं सहित With Best Wishes <br/>अधिकारी भर्ती अनुभाग Apprentice Training School,<br/>माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited<br/> संपर्क क्र. Contact No: 022-2376 4149/4151/4155 <br/>";
                strbody += "</td></tr></table></font>";
                objdal.sendMail_Apprentice(to, from, strbody, subject, cc);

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
            Where += " tbl_App_Job_Applicants.Job_reg_No='" + Job_reg_No + "' And ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";

            DataSet ds = objUser.App_GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string PrimaryEmail = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string Message = "";
                Message = " This has reference to your application " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString() + " for the post of " + ds.Tables[0].Rows[0]["Job_title"].ToString() + " in MDL against Advt. No." + ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                Message += ".<br/><br/>We are unable to process your candidature further owing to following reason;<br/><br/> <b>“" + ds.Tables[0].Rows[0]["stdComment_name"].ToString().ToUpper() + "”";
                Message += "</b> <br/><br/> In case of any discrepancy in the reason for not eligible, the same may be brought to our notice within 7 days in reply to this email failing which the reason for not eligible as informed above shall be treated as final.";
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString().Trim();
                string strbody = "";
                string cc = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
                string subject = "Application status for" + ds.Tables[0].Rows[0]["Job_title"].ToString() + " – " + ds.Tables[0].Rows[0]["Job_reg_No"].ToString();

                strbody = "<font size=\"3\" color=\"#000000\"><table style=\"font-family:'Bookman Old Style';color:#000000;\" width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'>";
                strbody += "<b>" + FullName + ",</b><br/><br/>" + Message + "";
                strbody += "<br/><br/><br/>शुभकामनाओं सहित With Best Wishes <br/>अपरेंटिस ट्रेनिंग स्कूल Apprentice Training School,<br/>माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited<br/>  संपर्क क्र. Contact No: 022-2376 4149/4151/4155 <br/>";
                strbody += " </td></tr></table></font>";
              //  objdal.sendMail_Apprentice(to, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void GetJobList()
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
    protected void lbtnMedicalExam_appear_Candidate_Click(object sender, EventArgs e)
    {
        try
        {

            checkMemberSession();
            string Where = "  Where  ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  tbl_App_Job_Applicants.Del_Sts='N'  AND ";
            Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
            Where += " tbl_App_Job_Applicants.sh_wt='Y' AND tbl_App_Job_Applicants.ME_Shortlist_Sts='Y' AND tbl_App_Job_Applicants.IsCompleted='C' AND tbl_App_Job_Applicants.IsAccepted='Y' AND ";
            Where += " tbl_App_Job_Applicants.ME_Date !=''   AND  tbl_App_Job_Applicants.MECity !='' AND  tbl_App_Job_Applicants.MEVenue !='' AND  tbl_App_Job_Applicants.ME_Street1 !=''  ";

            DataSet dsME = objUser.App_GetApplicantFeesDetails(Where);
            if (dsME.Tables.Count > 0)
            {
                #region logic

                if (dsME.Tables[0].Rows.Count > 0)
                {
                    string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "MedicalExamAppearCandidate.xlsx";
                    File.Delete(path);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Sheet1");
                    var cols = worksheet.Columns();
                    cols.Width = 30;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 2).Style.Font.Bold = true;
                    worksheet.Cell(1, 3).Style.Font.Bold = true;
                    worksheet.Cell(1, 4).Style.Font.Bold = true;
                    worksheet.Cell(1, 5).Style.Font.Bold = true;

                    worksheet.Cell(1, 1).Value = "Candidate Name";
                    worksheet.Cell(1, 2).Value = "Job Registration No";
                    worksheet.Cell(1, 3).Value = "Medical Exam Marks";
                    worksheet.Cell(1, 4).Value = "Medical Status(F/U/H)";
                    worksheet.Cell(1, 5).Value = "Document Verification (Y/N)";

                    int iRowCnt = 2;
                    for (int j = 0; j < dsME.Tables[0].Rows.Count; j++)
                    {
                        worksheet.Cell(iRowCnt, 1).Value = dsME.Tables[0].Rows[j]["salutation"].ToString() + " " + dsME.Tables[0].Rows[j]["first_name"].ToString() + " " + dsME.Tables[0].Rows[j]["middle_name"].ToString().Trim() + " " + dsME.Tables[0].Rows[j]["last_name"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 2).Value = dsME.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                        worksheet.Cell(iRowCnt, 3).Value = "";
                        worksheet.Cell(iRowCnt, 4).Value = "";
                        worksheet.Cell(iRowCnt, 5).Value = "";
                        iRowCnt = iRowCnt + 1;
                    }
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=MedicalExamAppearCandidate.xlsx");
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
    protected void lbtn_Download_Shortlist_Candidate_Click(object sender, EventArgs e)
    {
        checkMemberSession();
        string Where = "  Where  ";
        Where += " tbl_App_Job_Applicants.Status='APP' AND  tbl_App_Job_Applicants.Del_Sts='N'  AND ";
        Where += " tbl_App_Job_Applicants.Id='" + ddlJobList.SelectedValue.ToString() + "' AND ";
        Where += " tbl_App_Job_Applicants.sh_wt='Y' AND tbl_App_Job_Applicants.ME_Shortlist_Sts='Y' AND tbl_App_Job_Applicants.IsCompleted='C' AND tbl_App_Job_Applicants.IsAccepted='Y' AND ";
        Where += " tbl_App_Job_Applicants.MedicalExamSts='F' AND tbl_App_Job_Applicants.ME_ResultUpload_Sts='Y' AND tbl_App_Job_Applicants.Document_Verification_sts='Y' AND tbl_App_Job_Applicants.sh_final !='R' ";
        DataSet ds = objUser.App_GetApplicantFeesDetails(Where);
        if (ds.Tables.Count > 0)
        {
            #region logic

            if (ds.Tables[0].Rows.Count > 0)
            {
                string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "FinalShortlistCandidate.xlsx";
                File.Delete(path);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Sheet1");
                var cols = worksheet.Columns();
                cols.Width = 30;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 2).Style.Font.Bold = true;
                worksheet.Cell(1, 3).Style.Font.Bold = true;

                worksheet.Cell(1, 1).Value = "Candidate Name";
                worksheet.Cell(1, 2).Value = "Job Registration No";
                worksheet.Cell(1, 3).Value = "Trade Name";

                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["salutation"].ToString() + " " + ds.Tables[0].Rows[j]["first_name"].ToString() + " " + ds.Tables[0].Rows[j]["middle_name"].ToString().Trim() + " " + ds.Tables[0].Rows[j]["last_name"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["Job_reg_No"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["TradeName"].ToString().Trim();
                    iRowCnt = iRowCnt + 1;
                }
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=FinalShortlistCandidate.xlsx");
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
}