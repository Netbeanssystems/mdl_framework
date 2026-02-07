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

public partial class MDLJobPortal_control_Reports : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    string flagXls = "";
    string fileName = "";
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
    IJob_User objuser = new Job_User();

    string where = "";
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
                    ddl_category.Items.Remove(ddl_category.Items.FindByValue("N"));
                }
                else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
                {
                    ddl_category.Items.Remove(ddl_category.Items.FindByValue("Y"));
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
        checkMemberSession();
        string Where = bind_Excel_search();
        
        if (ddl_Reports.SelectedValue == "1")
        {
            DataSet dsGetJobList = objAdmin.GetApplicantsCountsAdvertisement(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls";
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData_forAdvertisement("CandidateList.xls", "List of Candidate", "", dsGetJobList);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "CandidateList.xls", false);
        }
        else
        {
            DataSet dsGetJobList = objAdmin.GetApplicantSelectionReports(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls";
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("CandidateList.xls", "List of Candidate", "", dsGetJobList);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString()) + "CandidateList.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["WtUserNamePwdFile"].ToString() + "CandidateList.xls", false);
        }
    }
    public string bind_Excel_search()
    {
        where = " Where ";
        try
        {
            if (Request.QueryString["id"] != null)
            {
                //where += "  tbl_Job_Applicants.Status = 'APP' and tbl_Job_Applicants.Del_Sts = 'N' and ";
                return "0";
            }
            if (ddl_Reports.SelectedValue.ToString() != "0")
            {
                if (ddl_Reports.SelectedValue.ToString() == "1")
                {
                    where += "  ";
                }
                if (ddl_Reports.SelectedValue.ToString() == "2")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y' and tbl_Job_Applicants.IsAccepted='Y' and";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "3")
                {
                    where += " tbl_Job_Applicants.IsAccepted='N' and ";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "4")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y' and ";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "5")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='N'  and ";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "6")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='F' and ";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "7")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='U' and ";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "8")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='F' and  tbl_Job_Applicants.sh_final='Y' and ";
                }
                else if (ddl_Reports.SelectedValue.ToString() == "9")
                {
                    where += " tbl_Job_Applicants.sh_wt='Y'  and  tbl_Job_Applicants.sh_PI='Y'  and tbl_Job_Applicants.PEME_SH_Sts='F' and  tbl_Job_Applicants.sh_final='N' and ";
                }
            }
            if (ddl_category.SelectedValue.ToString() != "Select")
            {
                where += " tbl_post_job.IsExecutive='" + ddl_category.SelectedValue.ToString() + "' and ";
            }

            //Search

            if (ddlJobList.SelectedValue.ToString() != "0")
            {
                where += " dbo_mdl.tbl_post_job.Id=" + ddlJobList.SelectedValue + "  and ";
            }
            if (!string.IsNullOrEmpty(txtAdvertiseNo.Text.ToString()))
            {
                where += " tbl_user_registration.Adv_Ref_No = " + txtAdvertiseNo.Text.ToString() + " and ";
            }
            if (!string.IsNullOrEmpty(txt_job_reg_no.Text.ToString()))
            {
                where += " tbl_user_registration.Job_reg_No " + txt_job_reg_no.Text.ToString() + " and ";
            }
            if ((ddl_castecategory.SelectedValue.ToString() != "Select"))
            {
                where += " tbl_Job_Applicants.Category ='" + ddl_castecategory.SelectedValue.ToString() + "' and ";
            }
            #region From & To Date

            if (!string.IsNullOrEmpty(txtFrom_date.Text) && string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and ";
            }
            if (string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)=convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103) and ";
            }
            if (!string.IsNullOrEmpty(txtFrom_date.Text) && !string.IsNullOrEmpty(txtTo_date.Text))
            {
                where += " convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)>= convert(datetime,convert(varchar(50),'" + txtFrom_date.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),tbl_user_registration.Added_On,103),103)<= convert(datetime,convert(varchar(50),'" + txtTo_date.Text.ToString() + "',103),103) and ";
            }
            where += "  tbl_Job_Applicants.Status = 'APP' and tbl_Job_Applicants.Del_Sts = 'N' and ";
            #endregion

            if (!where.Trim().Equals(""))
            {
                where = where.Substring(0, where.Length - 4);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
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
    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet dsGetJobList)
    {
        try
        {
            int Index;
            int colspan = dsGetJobList.Tables[0].Rows.Count;
            string sTableStart="", sTableEnd="", sTHead="", sTable="";
            StringBuilder sTableData = new StringBuilder();
            if (dsGetJobList.Tables[0].Rows.Count > 0)
            {
                sTableStart = @"<HTML><BODY><br/><strong>Job Title - </strong>" + dsGetJobList.Tables[0].Rows[0]["Job_title"] + "<br/><strong>Job Advertisement No -</strong>" + dsGetJobList.Tables[0].Rows[0]["Advertisement_no"] + "<br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
                sTableEnd = @"</table></BODY></HTML>";
                sTHead = "<TR>";
                // StringBuilder sTableData = new StringBuilder();

                sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Registration Number</TH>";
                sTHead += @"<TH vAlign=middle align=center>User ID</TH>";
                sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
                sTHead += @"<TH vAlign=middle align=center>Job Title</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Full Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Gender</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Marital Status</TH>";
                sTHead += @"<TH vAlign=middle align=center>Category</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate DOB</TH>";
                sTHead += @"<TH vAlign=middle align=center>Age As On</TH>";
                sTHead += @"<TH vAlign=middle align=center>Accept Status</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Father Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Husband Name</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Nationality</TH>";
                sTHead += @"<TH vAlign=middle align=center>State of Domicile</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Email</TH>";
                sTHead += @"<TH vAlign=middle align=center>Alternate Email</TH>";
                sTHead += @"<TH vAlign=middle align=center>Candidate Mobile No</TH>";
                sTHead += @"<TH vAlign=middle align=center>Alternate Mobile No</TH>";
                sTHead += @"<TH vAlign=middle align=center>Physical Disibility</TH>";
                sTHead += @"<TH vAlign=middle align=center>Disibility Type</TH>";
                sTHead += @"<TH vAlign=middle align=center>Disibility Percentage</TH>";
                sTHead += @"<TH vAlign=middle align=center>Is Selected for Written Test</TH>";
                sTHead += @"<TH vAlign=middle align=center>Is Selected for Personal Interview</TH>";
                sTHead += @"<TH vAlign=middle align=center>Is Selected for PEME</TH>";
                sTHead += @"<TH vAlign=middle align=center>Is Selected for Final</TH>";

                sTHead += @"</TR>";
                for (Index = 0; Index <= dsGetJobList.Tables[0].Rows.Count - 1; Index++)
                {
                    int Index1 = Index + 1;
                    string FullName = dsGetJobList.Tables[0].Rows[Index]["salutation"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["first_name"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["middle_name"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["last_name"].ToString();
                    sTableData.Append(@"<TR style='background:#FFFFFF'>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + dsGetJobList.Tables[0].Rows[Index]["Sr_No"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + dsGetJobList.Tables[0].Rows[Index]["reg_Id"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Unique_Reg_Id"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Job_reg_No"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Job_title"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + FullName + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["gender"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Marital_Status"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Category"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["date_of_birth"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Age_As_On"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["IsAccepted"].ToString() + "</TD>");
                    string fathername = dsGetJobList.Tables[0].Rows[Index]["Father_salutation"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["Father_First_Name"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["Father_Middle_Name"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["Father_Last_Name"].ToString();
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + fathername + "</TD>");
                    string husbandname = dsGetJobList.Tables[0].Rows[Index]["Husband_Salutation"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["Husband_First_Name"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["Husband_Middle_Name"].ToString() + " " + dsGetJobList.Tables[0].Rows[Index]["Husband_Last_Name"].ToString();
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + husbandname + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Nationality"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["State_of_Domicile"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["primary_email"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["alternate_email"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["mobile_no"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["alternate_mobile_no"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Person_With_Disability"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Disability_Type"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Disability_Percentage"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["sh_wt"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["sh_PI"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["PEME_SH_Sts"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["sh_final"].ToString() + "</TD>");

                    sTableData.Append(@"</TR>");
                }

                if (System.IO.File.Exists(StrFileName))
                {
                    System.IO.File.Delete(StrFileName);
                }
                sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            }
            else
            {
                sTable = "0";
            }
            return sTable;
        }
        catch (Exception ex)
        {
            return "0";
        }
    }
    private string DownloadToExcelData_forAdvertisement(string StrFileName, string StrFileHeader, string p_3, DataSet dsGetJobList)
    {
        try
        {
            int Index;
            int colspan = dsGetJobList.Tables[0].Rows.Count;
            string sTableStart = "", sTableEnd = "", sTHead = "", sTable = "";
            StringBuilder sTableData = new StringBuilder();
            if (dsGetJobList.Tables[0].Rows.Count > 0)
            {
                sTableStart = @"<HTML><BODY><br/><strong>Number of Candidates Applied Job wise Report</strong><br/><br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
                sTableEnd = @"</table></BODY></HTML>";
                sTHead = "<TR>";
                // StringBuilder sTableData = new StringBuilder();

                sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
                sTHead += @"<TH vAlign=middle align=center>Job Registration Number</TH>";
                sTHead += @"<TH vAlign=middle align=center>Job Title</TH>";
                sTHead += @"<TH vAlign=middle align=center>Advertisement Number</TH>";
                sTHead += @"<TH vAlign=middle align=center>Total applied Candidate</TH>";
                sTHead += @"<TH vAlign=middle align=center>Shortlisted for Written Test</TH>";
                sTHead += @"<TH vAlign=middle align=center>Rejected for Written Test</TH>";
                sTHead += @"<TH vAlign=middle align=center>Shortlisted for PI</TH>";
                sTHead += @"<TH vAlign=middle align=center>Rejected for PI</TH>";
                sTHead += @"<TH vAlign=middle align=center>Shortlisted for PEME</TH>";
                sTHead += @"<TH vAlign=middle align=center>Rejected for PEME</TH>";
                sTHead += @"<TH vAlign=middle align=center>Selected for Joining</TH>";
                sTHead += @"<TH vAlign=middle align=center>Rejected for Joining</TH>";

                sTHead += @"</TR>";
                for (Index = 0; Index <= dsGetJobList.Tables[0].Rows.Count - 1; Index++)
                {
                    int Index1 = Index + 1;
                    sTableData.Append(@"<TR style='background:#FFFFFF'>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + Index1 + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='12%'>" + dsGetJobList.Tables[0].Rows[Index]["Id"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Job_title"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Advertisement_no"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["total_applied"].ToString() + "</TD>");

                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Shortlisted_writtentest"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Rejected_writtentest"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["shortlisted_PI"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["Rejected_PI"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["shotlisted_PEME"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["rejected_PEME"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["shortlisted_final"].ToString() + "</TD>");
                    sTableData.Append(@"<TD vAlign=middle align=left width='8%'>" + dsGetJobList.Tables[0].Rows[Index]["rejected_final"].ToString() + "</TD>");
                    sTableData.Append(@"</TR>");
                }

                if (System.IO.File.Exists(StrFileName))
                {
                    System.IO.File.Delete(StrFileName);
                }
                sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            }
            else
            {
                sTable = "0";
            }
            return sTable;
        }
        catch (Exception ex)
        {
            return "0";
        }
    }
    protected void ddl_category_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        lblMessage.Visible = false;
        ddlJobList.Items.Clear();
        string IsExecutive = ddl_category.SelectedValue.ToString();
        DataSet dsGetJobList = objAdmin.GetJobListByIsExecutive(IsExecutive);
        if (dsGetJobList.Tables[0].Rows.Count > 0)
        {
            ddlJobList.Items.Add(new ListItem("Select", "0"));
            foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
            {
                ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
            }
        }
        ddl_castecategory.SelectedValue = "Select";
        txtFrom_date.Text = string.Empty;
        txtTo_date.Text = string.Empty;
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    protected void ddl_Reports_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Reports.SelectedValue == "1")
        {            
            rqfv_ddlJobList.Enabled = false;
            span_job.Visible = false;
            ClearData();
        }
        else
        {
            
            rqfv_ddlJobList.Enabled = true;
            span_job.Visible = true;
            ClearData();
        }
    }
    public void ClearData()
    {
        ddl_category.SelectedValue = "0";
        ddlJobList.SelectedValue = "0";        
        ddl_castecategory.SelectedValue = "Select";
        txtAdvertiseNo.Text = string.Empty;
        txt_job_reg_no.Text = string.Empty;
        txtFrom_date.Text = string.Empty;
        txtTo_date.Text = string.Empty;
    }
    protected void gd_job_applicant_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {       
    }
}