using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;
using System.Data.SqlClient;
//using Microsoft.Office.Interop.Outlook;
//using Microsoft.Office.Interop.Outlook;
//using Microsoft.Office.Interop.Excel;

public partial class MDLJobPortal2016_Educational_details_NE : JobPortalUserSession
{
    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString);
    DataTable dt;
    jobportal objdal = new jobportal();
    biztbl_state obj_state = new biztbl_state();
    biztbl_degree obj_degree = new biztbl_degree();
    biztbl_specialization obj_spec = new biztbl_specialization();
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();
    biztbl_post_job obj_postjob = new biztbl_post_job();
    biztbl_test_center obj_test_center = new biztbl_test_center();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();

    private object CommonManager;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }

            ISFormCompleted();

            if (!IsPostBack)
            {

                string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                string Job_id = objdal.Decode(Request.QueryString["id"]);
                if (Request.QueryString["id"] != null)
                {
                    //DataSet ds = obj_JobUser.GetUserInfo_byRegId(reg_id);
                    object[] data = new object[2];
                    data[0] = reg_id;
                    data[1] = Job_id;
                    DataSet ds = obj_JobUser.GetNEUserData_by_Regid_AND_JobId(data);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        hf_Is_MDL_Employee.Value = ds.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString();
                        if (ds.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString() == "Y")
                        {
                            div_MdlEmployee_Work_Exp.Visible = true;
                        }
                        else
                        {
                            div_MdlEmployee_Work_Exp.Visible = false;
                        }
                    }

                    BindDegreeTodropdown();
                    //
                    ddl_Specialization.ClearSelection();
                    ddl_Specialization.Items.Add(new ListItem("Select", "0"));
                    //
                    bindTabs();
                    bindJobTitle();
                    BindEducationalStructure();
                    FillGrade();
                    LoadData();
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }


      //  postlist();
    }

    protected void bindTabs()
    {
        try
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            int Stage = Convert.ToInt32(strStage);

            ancPI.HRef = "job_application_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancEQ.HRef = "Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";

            //ancDUP.HRef = "Photograph_SignatureNE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";

            if (Stage > 1)
            {
                ancWE.HRef = "Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
                liWE.Attributes["class"] = "completed";
            }
            if (Stage > 2)
            {
                ancDUP.HRef = "Photograph_SignatureNE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liancDUP.Attributes["class"] = "completed";
            }

            if (Stage > 3)
            {
                ancParentI.HRef = "Parent_JobInfo_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liParentI.Attributes["class"] = "completed";
            }

            if (Request.QueryString["sts"] != null)
            {
                liEQ.Attributes["class"] = "completed";
                liWE.Attributes["class"] = "active";
                divEducationExperience.Visible = false;
                divWorkExperience.Visible = true;
            }
            else
            {
                liEQ.Attributes["class"] = "active";
                divEducationExperience.Visible = true;
                divWorkExperience.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void bindJobTitle()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                int Job_id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
                string JobName = objdal.ExecScal("SELECT Job_title FROM [dbo_mdl].[tbl_post_job] WHERE Id=" + Job_id + " ");
                lblJobName.Text = JobName.ToString();
            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #region Page Load Bind Data

    private void BindEducationalStructure()
    {
        if (Request.QueryString["id"] != null)
        {
            string Job_Id = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
            if (ds.Tables[0].Rows.Count > 0)
            {

                BindApprenticeSpecialisedTrade(ds.Tables[0].Rows[0]["ApprenticeSpecialisedTradeIds"].ToString());



                hf_SSC_minper.Value = ds.Tables[0].Rows[0]["SSC_minper"].ToString();
                hf_HSC_minper.Value = ds.Tables[0].Rows[0]["HSC_minper"].ToString();
                hf_Graduation_minper.Value = ds.Tables[0].Rows[0]["Graduation_minper"].ToString();
                hf_Diploma_minper.Value = ds.Tables[0].Rows[0]["Diploma_minper"].ToString();
                hf_Apprentice_minper.Value = ds.Tables[0].Rows[0]["Apprentice_minper"].ToString();
                hf_ITI_minper.Value = ds.Tables[0].Rows[0]["ITI_minper"].ToString();

                string isSSC = hf_SSC.Value = ds.Tables[0].Rows[0]["isSSC"].ToString();
                string isHSC = hf_HSC.Value = ds.Tables[0].Rows[0]["isHSC"].ToString();
                string isDiploma = hf_Diploma.Value = ds.Tables[0].Rows[0]["isDiploma"].ToString();
                string isGraduation = hf_Degree.Value = ds.Tables[0].Rows[0]["isGraduation"].ToString();
                string isApprentice = hf_Apprenticeship.Value = ds.Tables[0].Rows[0]["isApprentice"].ToString();
                string is_ITI = hf_ITI.Value = ds.Tables[0].Rows[0]["is_ITI"].ToString();
                if (isSSC == "Y")
                {
                    txtSSCPercentage.AutoPostBack = true;

                    tr_ssc.Visible = true;
                    rfv_txtSSC.Enabled = true;
                    rfv_txtSSCNameInstitute.Enabled = true;
                    rfv_txtSSCYearPassing.Enabled = true;
                    rfv_txtSSCSubject.Enabled = true;
                    rfv_txtSSCPercentage.Enabled = true;
                    rfv_ddlSSCClass.Enabled = true;
                    rfv_txt_SSCMediumOfPassing.Enabled = true;
                    lbl_ssc_star.Visible = true;
                }
                if (isHSC == "Y")
                {
                    txtHSCPercentage.AutoPostBack = true;

                    tr_ssc.Visible = true;
                    tr_hsc.Visible = true;

                    rfv_txtHSC.Enabled = true;
                    rfv_txtHSCNameInstitute.Enabled = true;
                    rfv_txtHSCYearPassing.Enabled = true;
                    rfv_txtHSCSubject.Enabled = true;
                    rfv_txtHSCPercentage.Enabled = true;
                    rfv_ddlHSCClass.Enabled = true;
                    rfv_txt_HSC_MediumOfPassing.Enabled = true;
                    lbl_HSC_star.Visible = true;
                }
                if (isDiploma == "Y")
                {
                    txt_Diploma_Agg_Perc.AutoPostBack = true;

                    tr_ssc.Visible = true;
                    tr_hsc.Visible = true;
                    divDiploma.Visible = true;

                    hf_Diploma.Value = "Y";
                    tblDiploma.Visible = true;
                }
                if (isGraduation == "Y")
                {
                    txt_Degree_Agg_Perc.AutoPostBack = true;

                    tr_ssc.Visible = true;
                    tr_hsc.Visible = true;
                    divDegree.Visible = true;
                    tbl_Degree.Visible = true;
                    hf_Degree.Value = "Y";
                }
                if (is_ITI == "Y")
                {
                    txtITIPercentage.AutoPostBack = true;

                    tr_ITI.Visible = true;
                    hf_ITI.Value = "Y";
                }
                if (isApprentice == "Y")
                {
                    txtApprenticePercentage.AutoPostBack = true;

                    tr_Apprenticeship.Visible = true;
                    hf_Apprenticeship.Value = "Y";
                }

                if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                {
                    //rfv_ddl_Diploma_Semester.Enabled = true;
                    //rfv_ddl_Degree_Semester.Enabled = false;
                }
            }
        }

    }

    private void FillGrade()
    {
        try
        {
            DataSet dsGrade = new DataSet();
            dsGrade = obj_JobUser.GetGradeData();

            if (dsGrade.Tables[0].Rows.Count > 0)
            {
                ddlSSCClass.Items.Add(new ListItem("Select", "0"));
                ddlHSCClass.Items.Add(new ListItem("Select", "0"));
                ddlITIClass.Items.Add(new ListItem("Select", "0"));
                ddlApprenticeClass.Items.Add(new ListItem("Select", "0"));
                //ddlDiplomaClass.Items.Add(new ListItem("Select", "Select"));
                ddlOtherClass.Items.Add(new ListItem("Select", "0"));

                ddl_Degree_Class.Items.Add(new ListItem("Select", "0"));
                ddl_Diploma_Class.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGrade.Tables[0].Rows)
                {
                    ddlSSCClass.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlHSCClass.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlITIClass.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlApprenticeClass.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    //ddlDiplomaClass.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlOtherClass.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_Degree_Class.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_Diploma_Class.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));

                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadData()
    {
        try
        {
            SetInitialRow();
            BindDataandEditgridView();
            CalculateTotalExperience();
            CheckExperienceEligibility();

            SetInitialRow_MDL_Employee();
            BindMDLEmployee();
            CalculateTotalExperienceMDL();
            CheckExperienceEligibilityMDL();
            //
            CalculateBothExperince();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void SetInitialRow()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("IsCurrentEmp", typeof(string)));
            dt.Columns.Add(new DataColumn("work_experienceID", typeof(string)));
            dt.Columns.Add(new DataColumn("Company_Name", typeof(string)));
            dt.Columns.Add(new DataColumn("Designation", typeof(string)));
            dt.Columns.Add(new DataColumn("Designationother", typeof(string)));
            dt.Columns.Add(new DataColumn("Working_From", typeof(string)));
            dt.Columns.Add(new DataColumn("Working_till", typeof(string)));
            dt.Columns.Add(new DataColumn("Duration", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["IsCurrentEmp"] = string.Empty;
            dr["work_experienceID"] = string.Empty;
            dr["Company_Name"] = string.Empty;
            dr["Designation"] = string.Empty;
            dr["Designationother"] = string.Empty;
            dr["Working_From"] = string.Empty;
            dr["Working_till"] = string.Empty;
            dr["Duration"] = string.Empty;

            dt.Rows.Add(dr);
            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable"] = dt;
            //Bind the Gridview 
            GvExperienceDetails.DataSource = dt;
            GvExperienceDetails.DataBind();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDataandEditgridView()
    {
        try
        {
            DataSet dsEdu_WorkExp = obj_JobUser.Get_Eduacational_ExperienceData_Non_Executive(objdal.Decode(Request.QueryString["reg_id"].ToString()));

            #region Bind Educational Details

            if (dsEdu_WorkExp.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Course"].ToString()))
                {
                    txtSSC.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Course"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_InstituteName"].ToString()))
                {
                    txtSSCNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_YearPassing"].ToString()))
                {
                    txtSSCYearPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_YearPassing"].ToString();

                    string[] SSCYOP = txtSSCYearPassing.Text.Split('/');
                    if (SSCYOP[2].ToString() == "1900")
                    {
                        txtSSCYearPassing.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Subject"].ToString()))
                {
                    txtSSCSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Percentage"].ToString()))
                {
                    txtSSCPercentage.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Percentage"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString()))
                {
                    ddlSSCClass.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Class"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Course"].ToString()))
                {
                    txtHSC.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Course"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_InstituteName"].ToString()))
                {
                    txtHSCNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_YearPassing"].ToString()))
                {
                    txtHSCYearPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_YearPassing"].ToString();

                    string[] HSCYearPassing = txtHSCYearPassing.Text.Split('/');
                    if (HSCYearPassing[2].ToString() == "1900")
                    {
                        txtHSCYearPassing.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Subject"].ToString()))
                {
                    txtHSCSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Percentage"].ToString()))
                {
                    txtHSCPercentage.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Percentage"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Class"].ToString()))
                {
                    ddlHSCClass.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Class"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Course"].ToString()))
                {
                    txtITI.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Course"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_InstituteName"].ToString()))
                {
                    txtITINameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_YearPassing"].ToString()))
                {
                    txtITIYearPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_YearPassing"].ToString();
                    string[] ITIYOP = txtITIYearPassing.Text.Split('/');
                    if (ITIYOP[2].ToString() == "1900")
                    {
                        txtITIYearPassing.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Subject"].ToString()))
                {
                    txtITISubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Percentage"].ToString()))
                {
                    txtITIPercentage.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Percentage"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Class"].ToString()))
                {
                    ddlITIClass.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Class"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Course"].ToString()))
                {
                    txtApprentice.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Course"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString()))
                {
                    txtApprenticeNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString()))
                {
                    txtApprenticeYearPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_YearPassing"].ToString();
                    string[] ApprenticeYOP = txtApprenticeYearPassing.Text.Split('/');
                    if (ApprenticeYOP[2].ToString() == "1900")
                    {
                        txtApprenticeYearPassing.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Subject"].ToString()))
                {
                    txtApprenticeSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Percentage"].ToString()))
                {
                    txtApprenticePercentage.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Percentage"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Class"].ToString()))
                {
                    ddlApprenticeClass.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Class"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Course"].ToString()))
                {
                    txtOtherCourse.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_Course"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                {
                    txtOtherNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_YearPassing"].ToString()))
                {
                    txtOtherYearPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_YearPassing"].ToString();
                    string[] OtherYOP = txtOtherYearPassing.Text.Split('/');
                    if (OtherYOP[2].ToString() == "1900")
                    {
                        txtOtherYearPassing.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Subject"].ToString()))
                {
                    txtOtherSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_Subject"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Percentage"].ToString()))
                {
                    txtOtherPercentage.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_Percentage"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Class"].ToString()))
                {
                    ddlOtherClass.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Class"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_academic_info"].ToString()))
                {
                    txt_edu_otherinfo.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_academic_info"].ToString();
                }

                //
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSCMediumOfPassing"].ToString()))
                {
                    txt_SSCMediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSCMediumOfPassing"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_MediumOfPassing"].ToString()))
                {
                    txt_HSC_MediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_MediumOfPassing"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MediumOfPassing"].ToString()))
                {
                    txt_ITI_MediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MediumOfPassing"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ApprenticeMediumOfPassing"].ToString()))
                {
                    txt_ApprenticeMediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ApprenticeMediumOfPassing"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_MediumOfPassing"].ToString()))
                {
                    txt_Diploma_MediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_MediumOfPassing"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_MediumOfPassing"].ToString()))
                {
                    txt_Degree_MediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Degree_MediumOfPassing"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_MediumOfPassing"].ToString()))
                {
                    txt_Other_MediumOfPassing.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_MediumOfPassing"].ToString();
                }

                //new
                #region Diploma
                //
                txt_DiplomaCourse_Name.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Course"].ToString();
                txt_Diploma_Institute_name.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_InstituteName"].ToString();
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_YearPassing"].ToString()))
                {
                    txt_Diploma_YOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_YearPassing"].ToString();
                    string[] DiplomaYOP = txt_Diploma_YOP.Text.Split('/');
                    if (DiplomaYOP[2].ToString() == "1900")
                    {
                        txt_Diploma_YOP.Text = "";
                    }
                }
                else
                {
                    txt_Diploma_YOP.Text = "";
                }

                txt_Diploma_Agg_Perc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Percentage"].ToString();
                //ddl_Diploma_Class
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Class"].ToString()))
                {
                    ddl_Diploma_Class.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Class"].ToString()).Selected = true;
                }
                //


                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString()))
                {


                    //ddl_Diploma_Semester.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString()).Selected = true;
                    //if (dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "4")
                    //{
                    //    tblDiplomaFourSem.Visible = true;
                    //    tblDiplomaSixSem.Visible = false;
                    //}
                    //else if (dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "6")
                    //{
                    //    tblDiplomaFourSem.Visible = true;
                    //    tblDiplomaSixSem.Visible = true;
                    //    Sem7.Visible = false;
                    //    Sem8.Visible = false;
                    //}
                    //else if (dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "8")
                    //{

                    //    tblDiplomaFourSem.Visible = true;
                    //    tblDiplomaSixSem.Visible = true;
                    //    Sem7.Visible = true;
                    //    Sem8.Visible = true;
                    //}
                    //else
                    //{
                    //    tblDiplomaFourSem.Visible = false;
                    //    tblDiplomaSixSem.Visible = false;
                    //}
                    ////
                    //if (dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_No_Of_Sem"].ToString() == "0")
                    //{
                    //    if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                    //    {
                    //    }
                    //}
                    //else
                    //{
                    //    if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                    //    {
                           
                    //    }
                    //}

                }

                DataSet dsDiplomaMarks = obj_JobUser.Get_User_DiplomaMarks_NE(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                if (dsDiplomaMarks.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsDiplomaMarks.Tables[0].Rows.Count; i++)
                    {
                        if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "1")
                        {
                            lbl_Diploma_Id_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem1.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "2")
                        {
                            lbl_Diploma_Id_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem2.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "3")
                        {
                            lbl_Diploma_Id_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem3.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "4")
                        {
                            lbl_Diploma_Id_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem4.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "5")
                        {
                            lbl_Diploma_Id_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem5.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "6")
                        {
                            lbl_Diploma_Id_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem6.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        //new for 7, 8 semester
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "7")
                        {
                            lbl_Diploma_Id_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem7.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        else if (dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString() == "8")
                        {
                            lbl_Diploma_Id_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Id"].ToString();
                            lbl_Diploma_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_ObtainedMark_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_obtained_Marks"].ToString();
                            txt_OutOf_Mark_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_OutOfMarks"].ToString();
                            txt_Diploma_Percentage_Sem8.Text = dsDiplomaMarks.Tables[0].Rows[i]["Diploma_Percentage"].ToString();
                        }
                        //
                    }
                }
                #endregion
                #region Bind Degree details

                //if (dsEdu_WorkExp.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString() == "6")
                //{
                //    tbl_DegreeSixSem.Visible = true;
                //    tbl_DegreeEightSem.Visible = false;
                //}
                //else if (dsEdu_WorkExp.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString() == "8")
                //{

                //    tbl_DegreeSixSem.Visible = true;
                //    tbl_DegreeEightSem.Visible = true;
                //}
                //else
                //{
                //    tbl_DegreeSixSem.Visible = false;
                //    tbl_DegreeEightSem.Visible = false;
                //}

                //
                if (dsEdu_WorkExp.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString() == "0")
                {
                    if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                    {
                        //rfv_ddl_Diploma_Semester.Enabled = true;
                        //rfv_ddl_Degree_Semester.Enabled = false;
                    }
                }
                else
                {
                    if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                    {
                        //rfv_ddl_Diploma_Semester.Enabled = false;
                        //rfv_ddl_Degree_Semester.Enabled = true;
                    }
                }


                txt_Degree_Institute_Name.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Degree_InstituteName"].ToString();

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_YearPassing"].ToString()))
                {
                    txt_Degree_YOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Degree_YearPassing"].ToString();
                    string[] Degree_YOP = txt_Degree_YOP.Text.Split('/');
                    if (Degree_YOP[2].ToString() == "1900")
                    {
                        txt_Degree_YOP.Text = "";
                    }
                }
                else
                {
                    txt_Degree_YOP.Text = "";
                }

                txt_Degree_Agg_Perc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Degree_Percentage"].ToString();
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_Class"].ToString()))
                {
                    ddl_Degree_Class.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_Class"].ToString()).Selected = true;
                }


                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_Course_Name"].ToString()))
                {
                    ddl_Degree.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_Course_Name"].ToString()).Selected = true;
                    GetUGDegreeSpecializations();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_SpecializationId"].ToString()))
                {
                    ddl_Specialization.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_SpecializationId"].ToString()).Selected = true;
                }
                #endregion
                #region Bind Degree Marks semester wise 
                DataSet dsDegreeMarks = obj_JobUser.Get_User_DegreeMarks_NE(objdal.Decode(Request.QueryString["reg_id"].ToString()));
                if (dsDegreeMarks.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsDegreeMarks.Tables[0].Rows.Count; i++)
                    {
                        if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "1")
                        {
                            lbl_Degree_Id_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem1.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "2")
                        {
                            lbl_Degree_Id_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem2.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "3")
                        {
                            lbl_Degree_Id_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem3.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "4")
                        {
                            lbl_Degree_Id_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem4.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "5")
                        {
                            lbl_Degree_Id_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem5.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "6")
                        {
                            lbl_Degree_Id_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem6.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "7")
                        {
                            lbl_Degree_Id_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem7.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                        else if (dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString() == "8")
                        {
                            lbl_Degree_Id_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Id"].ToString();
                            lbl_Degree_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Semester"].ToString();
                            txt_DegreeObtainedMark_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_obtained_Marks"].ToString();
                            txt_DegreeOutOf_Mark_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_OutOfMarks"].ToString();
                            txt_DegreePercentage_Sem8.Text = dsDegreeMarks.Tables[0].Rows[i]["Degree_Percentage"].ToString();
                        }
                    }
                }
                #endregion
                #region Degree
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString()))
                {
                    ddl_Degree_Semester.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Degree_No_Of_Sem"].ToString()).Selected = true;
                }
                #endregion
                //
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Trade_Id"].ToString()))
                {
                    ddl_ApprenticeSpecialisedTrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Apprentice_Trade_Id"].ToString()).Selected = true;
                }
            }

            #endregion

            #region Bind Work Experience Details

            if (dsEdu_WorkExp.Tables[1].Rows.Count > 0)
            {
                lblTotalDuration.Text = dsEdu_WorkExp.Tables[1].Rows[0]["Total_Duration"].ToString();
                GvExperienceDetails.DataSource = dsEdu_WorkExp.Tables[1];
                GvExperienceDetails.DataBind();
                for (int i = 0; i < dsEdu_WorkExp.Tables[1].Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[1].Rows[i]["IsCurrentEmp"].ToString()))
                    {
                        CheckBox chkIsCurEmp = (CheckBox)GvExperienceDetails.Rows[i].Cells[0].FindControl("chkIsCurEmp");
                        if (dsEdu_WorkExp.Tables[1].Rows[i]["IsCurrentEmp"].ToString().Trim() == "Y")
                        {
                            chkIsCurEmp.Checked = true;
                        }
                        else
                        {
                            chkIsCurEmp.Checked = false;
                        }
                    }
                }
                ViewState["CurrentTable"] = dsEdu_WorkExp.Tables[1];
                SetPreviousData();
            }

            #endregion

            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["IsFresher"].ToString()))
            {
                if (dsEdu_WorkExp.Tables[0].Rows[0]["IsFresher"].ToString() == "Y")
                {
                    chkFresher.Checked = true;
                    GvExperienceDetails.Visible = false;
                    lblFresher.Visible = true;
                    lblTotalDuration.Visible = false;
                }
                else
                {
                    chkFresher.Checked = false;
                    GvExperienceDetails.Visible = true;
                    lblFresher.Visible = false;


                }

                if (dsEdu_WorkExp.Tables[0].Rows[0]["IsFresher_MDL"].ToString() == "Y")
                {
                    chkFresher_MDL.Checked = true;
                    Gv_MdlEmployee.Visible = false;
                    lblFresherMDL.Visible = true;
                    lblTotalDurationMDL.Visible = false;
                }
                else
                {
                    chkFresher_MDL.Checked = false;
                    Gv_MdlEmployee.Visible = true;
                    lblFresherMDL.Visible = false;
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    protected void IbtnRemove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("work_experienceID='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.UpdateWork_Experience_NonExecutive_DelSts(index[1].ToString());
                GvExperienceDetails.DataSource = dt;
                GvExperienceDetails.DataBind();
                LoadData();
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                GvExperienceDetails.DataSource = dt;
                GvExperienceDetails.DataBind();
                SetPreviousData();
            }
            CalculateTotalExperience();
            CheckExperienceEligibility();
            CalculateBothExperince();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ImgAddNew_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void AddNewRowToGrid()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    if (dtCurrentTable.Rows.Count != 6)
                    {
                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                        dtCurrentTable.Rows.Add(drCurrentRow);
                        ViewState["CurrentTable"] = dtCurrentTable;
                        for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                        {
                            Label lblwork_experienceID = (Label)GvExperienceDetails.Rows[i].Cells[1].FindControl("lblwork_experienceID");
                            TextBox txtOrganizationName = (TextBox)GvExperienceDetails.Rows[i].Cells[2].FindControl("txtOrganizationName");
                            //TextBox txtdesignation = (TextBox)GvExperienceDetails.Rows[i].Cells[3].FindControl("txtdesignation");
                            //added by rohit 03-13-2023
                            DropDownList txtdesignation = (DropDownList)GvExperienceDetails.Rows[i].Cells[3].FindControl("txtdesignation");

                            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[i].Cells[4].FindControl("txt_From");
                            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[i].Cells[5].FindControl("txt_To");
                            Label lbl_period = (Label)GvExperienceDetails.Rows[i].Cells[6].FindControl("lbl_period");

                            if (!string.IsNullOrEmpty(lblwork_experienceID.Text))
                            {
                                dtCurrentTable.Rows[i]["work_experienceID"] = lblwork_experienceID.Text;
                            }
                            dtCurrentTable.Rows[i]["Company_Name"] = txtOrganizationName.Text;
                            //dtCurrentTable.Rows[i]["Designation"] = txtdesignation.Text;
                            //added by rohit 03-13-2023
                            dtCurrentTable.Rows[i]["Designation"] = txtdesignation.SelectedValue;
                            dtCurrentTable.Rows[i]["Working_From"] = txt_From.Text;
                            dtCurrentTable.Rows[i]["Working_till"] = txt_To.Text;
                            dtCurrentTable.Rows[i]["Duration"] = lbl_period.Text;
                        }
                        CalculateTotalExperience();
                        CheckExperienceEligibility();
                        GvExperienceDetails.DataSource = dtCurrentTable;
                        GvExperienceDetails.DataBind();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Maximum 6 Fields Allowed.');", true);
                        return;
                    }
                }
            }
            SetPreviousData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void SetPreviousData()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        CheckBox chkIsCurEmp = (CheckBox)GvExperienceDetails.Rows[i].Cells[0].FindControl("chkIsCurEmp");
                        Label lblwork_experienceID = (Label)GvExperienceDetails.Rows[i].Cells[1].FindControl("lblwork_experienceID");
                        TextBox txtOrganizationName = (TextBox)GvExperienceDetails.Rows[i].Cells[2].FindControl("txtOrganizationName");
                        //TextBox txtdesignation = (TextBox)GvExperienceDetails.Rows[i].Cells[3].FindControl("txtdesignation");
                        //added by rohit 03-13-2023
                        DropDownList txtdesignation = (DropDownList)GvExperienceDetails.Rows[i].Cells[3].FindControl("txtdesignation");
                        TextBox txtdesignationother = (TextBox)GvExperienceDetails.Rows[i].Cells[3].FindControl("txtdesignationother");
                        TextBox txt_From = (TextBox)GvExperienceDetails.Rows[i].Cells[4].FindControl("txt_From");
                        TextBox txt_To = (TextBox)GvExperienceDetails.Rows[i].Cells[5].FindControl("txt_To");
                        Label lbl_period = (Label)GvExperienceDetails.Rows[i].Cells[6].FindControl("lbl_period");

                        if (dt.Rows[i]["IsCurrentEmp"].ToString().Trim() == "Y")
                        {
                            chkIsCurEmp.Checked = true;
                        }
                        else
                        {
                            chkIsCurEmp.Checked = false;
                        }
                        lblwork_experienceID.Text = dt.Rows[i]["work_experienceID"].ToString();
                        txtOrganizationName.Text = dt.Rows[i]["Company_Name"].ToString();
                        txtdesignation.Text = dt.Rows[i]["Designation"].ToString();
                        txt_From.Text = dt.Rows[i]["Working_From"].ToString();
                        txt_To.Text = dt.Rows[i]["Working_till"].ToString();
                        lbl_period.Text = dt.Rows[i]["Duration"].ToString();
                        //added by rohit 03-13-2023
                        txtdesignationother.Text = dt.Rows[i]["Designationother"].ToString();
                        if (dt.Rows[i]["Designation"].ToString() == "Other")
                        {
                            txtdesignationother.Visible = true;
                        }
                        else
                        {
                            txtdesignationother.Visible = false;
                        }
                        //added by rohit 03-13-2023 
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void GvExperienceDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton img = (ImageButton)e.Row.FindControl("IbtnRemove");
                if (GvExperienceDetails.Rows.Count == 0)
                {
                    img.Visible = false;
                }
                //added by rohit 03-13-2023
                string ads = Session["ads"].ToString();
                DropDownList txtdesignation = (e.Row.FindControl("txtdesignation") as DropDownList);

                conn.Open();
                SqlCommand cmd = new SqlCommand("dbo_mdl.joblist", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@calltype", 2);
                cmd.Parameters.AddWithValue("@ads", ads);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                conn.Close();
                txtdesignation.DataSource = dt;
                txtdesignation.DataTextField = "Job_title";
                txtdesignation.DataValueField = "Job_title";
                txtdesignation.DataBind();
                txtdesignation.Items.Insert(0, new ListItem("--Select Post--", "0"));


            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_From_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox thisTextBox = (TextBox)sender;
            GridViewRow currentRow = (GridViewRow)thisTextBox.Parent.Parent;
            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_From") as TextBox;
            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_To") as TextBox;
            Label lbl_period = (Label)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("lbl_period") as Label;

            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                if (fromdate <= todate)
                {
                }
                else
                {
                    txt_From.Text = "";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('From Date must be less than To date');", true);
                    return;
                }

            }

            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

               
                int day = 0;
                int Totalday = Convert.ToInt32(total_exp_day(fromdate, todate, day));
                int Totaldays = Convert.ToInt32(Totalday);
                int TotalYears = (Totaldays / 365);
                int TotalMonth = (int)((Totaldays % 365) / 30.4368499);
                int RemainingDays = (int)((Totaldays % 365) % 30.4368499);
                lbl_period.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
                
                
                CalculateTotalExperience();
                CheckExperienceEligibility();
                CalculateBothExperince();
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_To_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox thisTextBox = (TextBox)sender;
            GridViewRow currentRow = (GridViewRow)thisTextBox.Parent.Parent;
            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_From") as TextBox;
            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_To") as TextBox;
            Label lbl_period = (Label)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("lbl_period") as Label;

            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                //added by rohit 03-13-2023
                DateTime ADdate = DateTime.ParseExact("20/02/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (todate > ADdate)
                {
                    txt_To.Text = "";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('To Date must be smaller than Job Application date');", true);
                }
                //added by rohit 03-13-2023

                if (fromdate <= todate)
                {
                }
                else
                {
                    txt_To.Text = "";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('To Date must be greater than From date');", true);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                int day = 0;
                int Totalday = Convert.ToInt32(total_exp_day(fromdate, todate, day));
                int Totaldays = Convert.ToInt32(Totalday);
                int TotalYears = (Totaldays / 365);
                int TotalMonth = (int)((Totaldays % 365) / 30.4368499);
                int RemainingDays = (int)((Totaldays % 365) % 30.4368499);
                lbl_period.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";

                CalculateTotalExperience();
                CheckExperienceEligibility();
                CalculateBothExperince();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkIsCurEmp_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox thisCheckBox = (CheckBox)sender;
            GridViewRow currentRow = (GridViewRow)thisCheckBox.Parent.Parent;
            CheckBox chkIsCurEmp = (CheckBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("chkIsCurEmp");
            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_From");
            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_To");
            Label lbl_period = (Label)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("lbl_period");
            if (chkIsCurEmp.Checked == true)
            {
                string date = DateTime.Today.Date.ToString("dd/MM/yyyy");
                txt_To.Text = date.ToString();
            }
            else
            {
                txt_To.Text = "";
            }
            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                int day = 0;
                int Totalday = Convert.ToInt32(total_exp_day(fromdate, todate, day));
                int Totaldays = Convert.ToInt32(Totalday);
                int TotalYears = (Totaldays / 365);
                int TotalMonth = (int)((Totaldays % 365) / 30.4368499);
                int RemainingDays = (int)((Totaldays % 365) % 30.4368499);
                lbl_period.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
            }
            CalculateTotalExperience();
            CheckExperienceEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void CalculateTotalExperience()
    {
        int dayid = 0;
        int day = 0;
        int Totalday = 0;

        #region Select Experience Reckon From and Experience Reckon To Date
        DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        string PassingFromDate = "", Experience_reckon_on = "";
        if (dsExperienceComp.Tables[0].Rows.Count > 0)
        {

            string[] date = { txtSSCYearPassing.Text.ToString(), txtHSCYearPassing.Text.ToString(), txtITIYearPassing.Text.ToString(),
                              txtApprenticeYearPassing.Text.ToString(), txtOtherYearPassing.Text.ToString(), txt_Diploma_YOP.Text.ToString(), txt_Degree_YOP.Text.ToString() };

            for (int j = 0; j < date.Length; j++)
            {
                if (!string.IsNullOrEmpty(date[j].ToString()))
                {
                    if (string.IsNullOrEmpty(PassingFromDate.ToString()))
                    {
                        PassingFromDate = date[j].ToString();
                    }

                    if (!string.IsNullOrEmpty(PassingFromDate.ToString()) && !string.IsNullOrEmpty(date[j].ToString()))
                    {
                        DateTime Passdate = DateTime.ParseExact(PassingFromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        DateTime CheckPassdate = DateTime.ParseExact(date[j].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                        if (Passdate <= CheckPassdate)
                        {
                            PassingFromDate = date[j].ToString();
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()))
            {
                Experience_reckon_on = dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString();
            }
        }

        #endregion

        for (int i = 0; i < GvExperienceDetails.Rows.Count; i++)
        {
            TextBox txt_FromTotal = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_From");
            TextBox txt_ToTotal = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_To");

            if (!string.IsNullOrEmpty(txt_FromTotal.Text.ToString()) && !string.IsNullOrEmpty(txt_ToTotal.Text.ToString()))
            {
                DateTime fromdateTotal = DateTime.ParseExact(txt_FromTotal.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todateTotal = DateTime.ParseExact(txt_ToTotal.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                #region Remove Passing Logic
                //if (!string.IsNullOrEmpty(PassingFromDate.ToString()))
                //{
                //    DateTime PassingFrom = DateTime.ParseExact(PassingFromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //    if (fromdateTotal < PassingFrom)
                //    {
                //        fromdateTotal = PassingFrom;
                //    }
                //}
                #endregion

                if (!string.IsNullOrEmpty(Experience_reckon_on.ToString()))
                {
                    DateTime Exp_reckonTo = DateTime.ParseExact(Experience_reckon_on.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    if (todateTotal > Exp_reckonTo)
                    {
                        todateTotal = Exp_reckonTo;
                    }
                }

                Totalday = Convert.ToInt32(total_exp_day(fromdateTotal, todateTotal, day));
                // Based on your comments and the following conditions
                // 1 year = 365 days
                // 1 month = 30 days 
                if (!Totalday.ToString().Contains("-"))
                {
                    if (string.IsNullOrEmpty(Totalday.ToString()))
                    {
                        int daypid = Totalday;
                        dayid = daypid;
                    }
                    else
                    {
                        dayid = Totalday + dayid;
                    }
                }
                hfDays.Value = dayid.ToString();
            }
        }

        if (!string.IsNullOrEmpty(hfDays.Value))
        {
            int Totaldays = Convert.ToInt32(hfDays.Value);
            int TotalYears = (Totaldays / 365);
            int TotalMonth = (int)((Totaldays % 365) / 30.4368499);
            int RemainingDays = (int)((Totaldays % 365) % 30.4368499);
            //added by sagar
            if (TotalMonth == 12)
            {
                TotalYears = TotalYears + 1;
                TotalMonth = 0;
            }
            //

            lblTotalDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
        }
        else
        {
            int TotalYears = 0;
            int TotalMonth = 0;
            int RemainingDays = 0;
            lblTotalDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
        }

        string TotalExperience = "UPDATE dbo_mdl.tbl_Work_Experience_NE SET Total_Duration='" + lblTotalDuration.Text.ToString() + "' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
        int TotalDuration = objdal.ExecNonQuery(TotalExperience.ToString());
    }

    private string CheckExperienceEligibility()
    {
        string WorkExperience = "";
        string Experience = lblTotalDuration.Text;
        if (string.IsNullOrEmpty(Experience))
        {
            return WorkExperience;
        }
        string[] SplitYears = Experience.Split(new string[] { "Years" }, StringSplitOptions.None);
        string[] SplitMonth = SplitYears[1].Split(new string[] { "Months" }, StringSplitOptions.None);
        string[] SplitDays = SplitMonth[1].Split(new string[] { "Days" }, StringSplitOptions.None);

        int CompYears = Convert.ToInt32(SplitYears[0].ToString().Trim());
        int CompMonths = Convert.ToInt32(SplitMonth[0].ToString().Trim());
        int CompDays = Convert.ToInt32(SplitDays[0].ToString().Trim());

        int TotalDays = ((CompYears * 365) + (CompMonths * 30) + CompDays);


        hfCompYears.Value = TotalDays.ToString();

        DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        if (dsExperienceComp.Tables[0].Rows.Count > 0)
        {
            int MinExperience = Convert.ToInt32(dsExperienceComp.Tables[0].Rows[0]["Experience_min"].ToString().Trim());
            if (CompYears >= MinExperience)
            {
                lblExperience_eligibility.Text = "Eligible";
                lblExperience_eligibility.ForeColor = Color.Yellow;
                btn_nextEducation.Text = "Next";
            }
            else
            {
                WorkExperience = "false";
                lblExperience_eligibility.Text = "Minimum Post Qualification experience required is " + MinExperience + " years";
                lblExperience_eligibility.ForeColor = Color.Red;
                btn_nextEducation.Text = "Save";
            }
        }
        return WorkExperience;
    }

    #region Button Click Events
    protected void btn_PreviousEducation_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("job_application_NE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSaveEducation_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                if (Request.QueryString["reg_id"] != null)
                {

                    #region Percentage Criteria

                    string flag = "0";
                    string strSSC = checkPercentageCriteria(hf_SSC.Value.ToString(), hf_SSC_minper.Value.ToString(), txtSSCPercentage.Text.ToString());
                    if (strSSC != "0")
                    {
                        if (strSSC == "3")
                        {
                            txtSSCPercentage.Text = "";
                            lbl_SSC_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                            lbl_SSC_eligible_msg.Visible = true;
                            lbl_SSC_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_SSC_minper.Value.ToString() + " % required.)";
                            flag = "1";
                        }
                    }
                    string strHSC = checkPercentageCriteria(hf_HSC.Value.ToString(), hf_HSC_minper.Value.ToString(), txtHSCPercentage.Text.ToString());
                    if (strHSC != "0")
                    {
                        if (strHSC == "3")
                        {
                            txtHSCPercentage.Text = "";
                            lbl_HSC_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                            lbl_HSC_eligible_msg.Visible = true;
                            lbl_HSC_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_HSC_minper.Value.ToString() + " % required.)";
                            flag = "1";
                        }
                    }
                    string strITI = checkPercentageCriteria(hf_ITI.Value.ToString(), hf_ITI_minper.Value.ToString(), txtITIPercentage.Text.ToString());
                    if (strITI != "0")
                    {
                        if (strITI == "3")
                        {
                            txtITIPercentage.Text = "";
                            lbl_ITI_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                            lbl_ITI_eligible_msg.Visible = true;
                            lbl_ITI_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_ITI_minper.Value.ToString() + " % required.)";
                            flag = "1";

                        }
                    }
                    string strApprentice = checkPercentageCriteria(hf_Apprenticeship.Value.ToString(), hf_Apprentice_minper.Value.ToString(), txtApprenticePercentage.Text.ToString());
                    if (strApprentice != "0")
                    {
                        if (strApprentice == "3")
                        {
                            txtApprenticePercentage.Text = "";
                            lbl_Apprentice_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                            lbl_Apprentice_eligible_msg.Visible = true;
                            lbl_Apprentice_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_Apprentice_minper.Value.ToString() + " % required.)";
                            flag = "1";
                        }
                    }
                    string strGraduation = checkPercentageCriteria(hf_Degree.Value.ToString(), hf_Graduation_minper.Value.ToString(), txt_Degree_Agg_Perc.Text.ToString());
                    if (strGraduation != "0")
                    {
                        if (strGraduation == "3")
                        {
                            txt_Degree_Agg_Perc.Text = "";
                            lbl_Degree_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                            lbl_Degree_eligible_msg.Visible = true;
                            lbl_Degree_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_Graduation_minper.Value.ToString() + " % required.)";
                            flag = "1";
                        }
                    }
                    string strDiploma = checkPercentageCriteria(hf_Diploma.Value.ToString(), hf_Diploma_minper.Value.ToString(), txt_Diploma_Agg_Perc.Text.ToString());
                    if (strDiploma != "0")
                    {
                        if (strDiploma == "3")
                        {
                            txt_Diploma_Agg_Perc.Text = "";
                            lbl_Diploma_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                            lbl_Diploma_eligible_msg.Visible = true;
                            lbl_Diploma_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_Diploma_minper.Value.ToString() + " % required.)";
                            flag = "1";
                        }
                    }

                    if (flag == "1")
                    {
                        return;
                    }

                    #endregion

                    object[] insertdata = InsertData();

                    string succcess = obj_JobUser.Insert_Update_Education_ExperienceData_Non_Executive(insertdata);
                    if (succcess != "0")
                    {
                        string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                        string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                        string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                        int Stage = Convert.ToInt32(strStage);
                        if (Stage > 2)
                        {
                        }
                        else
                        {
                            int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_Job_Applicants] SET Stage=2 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                        }

                        LoadData();
                        divEducationExperience.Visible = false;
                        divWorkExperience.Visible = true;
                        liEQ.Attributes["class"] = "completed";
                        liWE.Attributes["class"] = "active";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPreviousEdu_Click(object sender, EventArgs e)
    {
        try
        {
            LoadData();
            divEducationExperience.Visible = true;
            divWorkExperience.Visible = false;
            liEQ.Attributes["class"] = "active";
            liWE.Attributes["class"] = "completed";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_nextEducation_Click(object sender, EventArgs e)
    {
        try
        {
            //string WorkExperience = CheckExperienceEligibility();
            string WorkExperience = CalculateBothExperince();


            if (Page.IsValid)
            {
                if (Request.QueryString["reg_id"] != null)
                {
                    object[] insertdata = InsertData();

                    string succcess = obj_JobUser.Insert_Update_Education_ExperienceData_Non_Executive(insertdata);
                    if (succcess != "0")
                    {
                        if (WorkExperience == "false")
                        {
                            LoadData();
                            divEducationExperience.Visible = false;
                            divWorkExperience.Visible = true;
                        }
                        else
                        {
                            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                            int Stage = Convert.ToInt32(strStage);

                            if (Stage > 3)
                            {
                            }
                            else
                            {
                                int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_Job_Applicants] SET Stage=3 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                            }

                            Response.Redirect("Photograph_SignatureNE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                            //Response.Redirect("Parent_JobInfo_NE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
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
  
    private object[] InsertData()
    {
        object[] insertdata = new object[62];
        insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());

        if (!string.IsNullOrEmpty(txtSSC.Text.ToString()))
        {
            insertdata[1] = txtSSC.Text.ToString().Trim();
        }
        else
        {
            insertdata[1] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSCNameInstitute.Text.ToString()))
        {
            insertdata[2] = txtSSCNameInstitute.Text.ToString().Trim();
        }
        else
        {
            insertdata[2] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSCYearPassing.Text.ToString()))
        {
            insertdata[3] = objdal.DateConvert(txtSSCYearPassing.Text.ToString());
        }
        else
        {
            insertdata[3] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSCSubject.Text.ToString()))
        {
            insertdata[4] = txtSSCSubject.Text.ToString().Trim();
        }
        else
        {
            insertdata[4] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSCPercentage.Text.ToString()))
        {
            insertdata[5] = txtSSCPercentage.Text.ToString().Trim();
        }
        else
        {
            insertdata[5] = DBNull.Value;
        }

        if (ddlSSCClass.SelectedIndex > 0)
        {
            insertdata[6] = ddlSSCClass.SelectedValue.ToString();
        }
        else
        {
            insertdata[6] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSC.Text.ToString()))
        {
            insertdata[7] = txtHSC.Text.ToString().Trim();
        }
        else
        {
            insertdata[7] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSCNameInstitute.Text.ToString()))
        {
            insertdata[8] = txtHSCNameInstitute.Text.ToString().Trim();
        }
        else
        {
            insertdata[8] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSCYearPassing.Text.ToString()))
        {
            insertdata[9] = objdal.DateConvert(txtHSCYearPassing.Text.ToString());
        }
        else
        {
            insertdata[9] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSCSubject.Text.ToString()))
        {
            insertdata[10] = txtHSCSubject.Text.ToString().Trim();
        }
        else
        {
            insertdata[10] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSCPercentage.Text.ToString()))
        {
            insertdata[11] = txtHSCPercentage.Text.ToString().Trim();
        }
        else
        {
            insertdata[11] = DBNull.Value;
        }

        if (ddlHSCClass.SelectedIndex > 0)
        {
            insertdata[12] = ddlHSCClass.SelectedValue.ToString();
        }
        else
        {
            insertdata[12] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITI.Text.ToString()))
        {
            insertdata[13] = txtITI.Text.ToString().Trim();
        }
        else
        {
            insertdata[13] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITINameInstitute.Text.ToString()))
        {
            insertdata[14] = txtITINameInstitute.Text.ToString().Trim();
        }
        else
        {
            insertdata[14] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITIYearPassing.Text.ToString()))
        {
            if (hf_ITI.Value.ToString() == "Y")
            {
                insertdata[15] = objdal.DateConvert(txtITIYearPassing.Text.ToString());
            }
            else
            {
                insertdata[15] = DBNull.Value;
            }

        }
        else
        {
            insertdata[15] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITISubject.Text.ToString()))
        {
            insertdata[16] = txtITISubject.Text.ToString().Trim();
        }
        else
        {
            insertdata[16] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITIPercentage.Text.ToString()))
        {
            insertdata[17] = txtITIPercentage.Text.ToString().Trim();
        }
        else
        {
            insertdata[17] = DBNull.Value;
        }

        if (ddlITIClass.SelectedIndex > 0)
        {
            insertdata[18] = ddlITIClass.SelectedValue.ToString();
        }
        else
        {
            insertdata[18] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtApprentice.Text.ToString()))
        {
            insertdata[19] = txtApprentice.Text.ToString().Trim();
        }
        else
        {
            insertdata[19] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtApprenticeNameInstitute.Text.ToString()))
        {
            insertdata[20] = txtApprenticeNameInstitute.Text.ToString().Trim();
        }
        else
        {
            insertdata[20] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtApprenticeYearPassing.Text.ToString()))
        {
            if (hf_Apprenticeship.Value.ToString() == "Y")
            {
                insertdata[21] = objdal.DateConvert(txtApprenticeYearPassing.Text.ToString());
            }
            else
            {
                insertdata[21] = DBNull.Value;
            }
        }
        else
        {
            insertdata[21] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtApprenticeSubject.Text.ToString()))
        {
            insertdata[22] = txtApprenticeSubject.Text.ToString().Trim();
        }
        else
        {
            insertdata[22] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtApprenticePercentage.Text.ToString()))
        {
            insertdata[23] = txtApprenticePercentage.Text.ToString().Trim();
        }
        else
        {
            insertdata[23] = DBNull.Value;
        }

        if (ddlApprenticeClass.SelectedIndex > 0)
        {
            insertdata[24] = ddlApprenticeClass.SelectedValue.ToString();
        }
        else
        {
            insertdata[24] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_DiplomaCourse_Name.Text.ToString()))
        {
            insertdata[25] = txt_DiplomaCourse_Name.Text.ToString().Trim();
        }
        else
        {
            insertdata[25] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_Diploma_Institute_name.Text.ToString()))
        {
            insertdata[26] = txt_Diploma_Institute_name.Text.ToString().Trim();
        }
        else
        {
            insertdata[26] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_Diploma_YOP.Text.ToString()))
        {
            if (hf_Diploma.Value.ToString() == "Y")
            {
                insertdata[27] = objdal.DateConvert(txt_Diploma_YOP.Text.ToString());
            }
            else
            {
                insertdata[27] = DBNull.Value;
            }
        }
        else
        {
            insertdata[27] = DBNull.Value;
        }
        insertdata[28] = DBNull.Value;
        if (!string.IsNullOrEmpty(txt_Diploma_Agg_Perc.Text.ToString()))
        {
            insertdata[29] = txt_Diploma_Agg_Perc.Text.ToString().Trim();
        }
        else
        {
            insertdata[29] = DBNull.Value;
        }

        if (ddl_Diploma_Class.SelectedIndex > 0)
        {
            insertdata[30] = ddl_Diploma_Class.SelectedValue.ToString();
        }
        else
        {
            insertdata[30] = DBNull.Value;
        }



        if (!string.IsNullOrEmpty(txtOtherCourse.Text.ToString()))
        {
            insertdata[31] = txtOtherCourse.Text.ToString().Trim();
        }
        else
        {
            insertdata[31] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtOtherNameInstitute.Text.ToString()))
        {
            insertdata[32] = txtOtherNameInstitute.Text.ToString().Trim();
        }
        else
        {
            insertdata[32] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtOtherYearPassing.Text.ToString()))
        {
            insertdata[33] = objdal.DateConvert(txtOtherYearPassing.Text.ToString());
        }
        else
        {
            insertdata[33] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtOtherSubject.Text.ToString()))
        {
            insertdata[34] = txtOtherSubject.Text.ToString().Trim();
        }
        else
        {
            insertdata[34] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtOtherPercentage.Text.ToString()))
        {
            insertdata[35] = txtOtherPercentage.Text.ToString().Trim();
        }
        else
        {
            insertdata[35] = DBNull.Value;
        }

        if (ddlOtherClass.SelectedIndex > 0)
        {
            insertdata[36] = ddlOtherClass.SelectedValue.ToString();
        }
        else
        {
            insertdata[36] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_edu_otherinfo.Text.ToString()))
        {
            insertdata[37] = txt_edu_otherinfo.Text.ToString().Trim();
        }
        else
        {
            insertdata[37] = DBNull.Value;
        }

        #region Work_Experience Start
        HttpFileCollection Dhfc = Request.Files;
        Random objrandomDynamic = new Random();
        string Work_Experience_XMLDynamic = "<ROOT>";
        string IsCurrentEmployee = "";

        for (int Index = 0; Index < GvExperienceDetails.Rows.Count; Index++)
        {
            IsCurrentEmployee = "";
            TextBox txtOrganizationName = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txtOrganizationName");
            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_From");
            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_To");
            if (!string.IsNullOrEmpty(txtOrganizationName.ToString()) && !string.IsNullOrEmpty(txt_From.Text.ToString()) && !string.IsNullOrEmpty(txt_To.Text.ToString()))
            {
                CheckBox chkIsCurEmp = (CheckBox)GvExperienceDetails.Rows[Index].FindControl("chkIsCurEmp");
                Label lblwork_experienceID = (Label)GvExperienceDetails.Rows[Index].FindControl("lblwork_experienceID");
              //  TextBox txtdesignation = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txtdesignation"); 
              //added by rohit 
                DropDownList txtdesignation = (DropDownList)GvExperienceDetails.Rows[Index].FindControl("txtdesignation");
                TextBox txtdesignationother = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txtdesignationother");
                Label lbl_period = (Label)GvExperienceDetails.Rows[Index].FindControl("lbl_period");

                if (chkIsCurEmp.Checked == true)
                {
                    IsCurrentEmployee = "Y";
                }
                else
                {
                    IsCurrentEmployee = "N";
                }

                if (!string.IsNullOrEmpty(lblwork_experienceID.Text.ToString()))
                {
                    Work_Experience_XMLDynamic += "<Work_Experience work_experienceID='" + lblwork_experienceID.Text + "' IsCurrentEmp='" + IsCurrentEmployee.ToString() + "' Company_Name='" + RemoveSpecialChars(txtOrganizationName.Text.ToString().Replace("'", "")).Trim() 
                        + "' Designation='" + RemoveSpecialChars(txtdesignation.SelectedValue.ToString().Replace("'", "")).Trim()
                         + "' Designationother='" + RemoveSpecialChars(txtdesignationother.Text.ToString().Replace("'", "")).Trim()
                        +  "' Working_From='" + RemoveSpecialChars(objdal.DateConvert(txt_From.Text.ToString()).Replace("'", "")).Trim() + "' Working_till='" + RemoveSpecialChars(objdal.DateConvert(txt_To.Text.ToString()).Replace("'", "")).Trim() + "' Duration='" + RemoveSpecialChars(lbl_period.Text.ToString().Replace("'", "")).Trim() + "' Total_Duration='" + RemoveSpecialChars(lblTotalDuration.Text.ToString().Replace("'", "")).Trim() + "' ></Work_Experience>";
                }
                else
                {
                    Work_Experience_XMLDynamic += "<Work_Experience IsCurrentEmp='" + IsCurrentEmployee.ToString() + "' Company_Name='" + RemoveSpecialChars(txtOrganizationName.Text.ToString().Replace("'", "")).Trim()
                        + "' Designation='" + RemoveSpecialChars(txtdesignation.SelectedValue.ToString().Replace("'", "")).Trim()
                          + "' Designationother='" + RemoveSpecialChars(txtdesignationother.Text.ToString().Replace("'", "")).Trim()
                        + "' Working_From='" + RemoveSpecialChars(objdal.DateConvert(txt_From.Text.ToString()).Replace("'", "")).Trim() + "' Working_till='" + RemoveSpecialChars(objdal.DateConvert(txt_To.Text.ToString()).Replace("'", "")).Trim() + "' Duration='" + RemoveSpecialChars(lbl_period.Text.ToString().Replace("'", "")).Trim() + "' Total_Duration='" + RemoveSpecialChars(lblTotalDuration.Text.ToString().Replace("'", "")).Trim() + "' ></Work_Experience>";
                }
            }
            else
            {
                // lbl_msg.Text = "Please select Dynamic Hindi.";
            }
        }
        Work_Experience_XMLDynamic += "</ROOT>";
        #endregion Work_Experience

        if (!string.IsNullOrEmpty(Work_Experience_XMLDynamic) && chkFresher.Checked == false)
        {
            insertdata[38] = Work_Experience_XMLDynamic.Replace("&", "and");
        }
        else
        {
            insertdata[38] = "";
        }
        insertdata[39] = IpAddress();
        insertdata[40] = objdal.Decode(Request.QueryString["id"]);
        if (chkFresher.Checked)
        {
            insertdata[41] = "Y";
        }
        else
        {
            insertdata[41] = "N";
        }
        //New

        if (ddl_Diploma_Semester.SelectedIndex > 0)
        {
            insertdata[42] = ddl_Diploma_Semester.SelectedValue.ToString();
        }
        else
        {
            insertdata[42] = DBNull.Value;
        }

        //Add Diploma Semester


        string Diploma_Marks_XMLDynamic = "<ROOT>";
        if (ddl_Diploma_Semester.SelectedValue.ToString() != "0")
        {
            #region Diploma_Marks

            if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem1.Text.ToString()))
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem1.Text + "' Semester='" + lbl_Diploma_Sem1.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem1.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            else
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "1" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem1.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem2.Text.ToString()))
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem2.Text + "' Semester='" + lbl_Diploma_Sem2.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem2.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            else
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "2" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem2.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem3.Text.ToString()))
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem3.Text + "' Semester='" + lbl_Diploma_Sem3.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem3.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            else
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "3" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem3.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem4.Text.ToString()))
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem4.Text + "' Semester='" + lbl_Diploma_Sem4.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem4.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            else
            {
                Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "4" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem4.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
            }
            if (ddl_Diploma_Semester.SelectedValue.ToString() == "8")
            {
                if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem5.Text.ToString()))
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem5.Text + "' Semester='" + lbl_Diploma_Sem5.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem5.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                else
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "5" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem5.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }

                if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem6.Text.ToString()))
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem6.Text + "' Semester='" + lbl_Diploma_Sem6.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem6.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                else
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "6" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem6.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }

                //new 7,8
                if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem7.Text.ToString()))
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem7.Text + "' Semester='" + lbl_Diploma_Sem7.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem7.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                else
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "7" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem7.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem8.Text.ToString()))
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem8.Text + "' Semester='" + lbl_Diploma_Sem8.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem8.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                else
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "8" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem8.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                //
            }
            else if (ddl_Diploma_Semester.SelectedValue.ToString() == "6")
            {
                if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem5.Text.ToString()))
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem5.Text + "' Semester='" + lbl_Diploma_Sem5.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem5.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                else
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "5" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem5.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }

                if (!string.IsNullOrEmpty(lbl_Diploma_Id_Sem6.Text.ToString()))
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Diploma_Id='" + lbl_Diploma_Id_Sem6.Text + "' Semester='" + lbl_Diploma_Sem6.Text + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem6.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
                else
                {
                    Diploma_Marks_XMLDynamic += "<Diploma_Marks Semester='" + "6" + "' Diploma_obtained_Marks='" + RemoveSpecialChars(txt_ObtainedMark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_OutOfMarks='" + RemoveSpecialChars(txt_OutOf_Mark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Diploma_Percentage='" + RemoveSpecialChars(txt_Diploma_Percentage_Sem6.Text.ToString().Replace("'", "")).Trim() + "'></Diploma_Marks>";
                }
            }


            #endregion
        }

        Diploma_Marks_XMLDynamic += "</ROOT>";
        if (!string.IsNullOrEmpty(Diploma_Marks_XMLDynamic))
        {
            insertdata[43] = Diploma_Marks_XMLDynamic.Replace("&", "and");
        }
        else
        {
            insertdata[43] = "";
        }

        //Add Degree Info
        //if (!string.IsNullOrEmpty(txt_DegreeCourseName.Text.ToString()))
        //{
        //    insertdata[44] = txt_DegreeCourseName.Text.ToString().Trim();
        //}
        //else
        //{
        //    insertdata[44] = DBNull.Value;
        //}

        if (ddl_Degree.SelectedIndex > 0)
        {
            insertdata[44] = ddl_Degree.SelectedValue.ToString();
        }
        else
        {
            insertdata[44] = DBNull.Value;
        }


        if (!string.IsNullOrEmpty(txt_Degree_Institute_Name.Text.ToString()))
        {
            insertdata[45] = txt_Degree_Institute_Name.Text.ToString().Trim();
        }
        else
        {
            insertdata[45] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_Degree_YOP.Text.ToString()))
        {
            if (hf_Degree.Value.ToString() == "Y")
            {
                insertdata[46] = objdal.DateConvert(txt_Degree_YOP.Text.ToString());
            }
            else
            {
                insertdata[46] = DBNull.Value;
            }
        }
        else
        {
            insertdata[46] = DBNull.Value;
        }

        if (ddl_Degree_Semester.SelectedIndex > 0)
        {
            insertdata[47] = ddl_Degree_Semester.SelectedValue.ToString();
        }
        else
        {
            insertdata[47] = DBNull.Value;
        }

        //Add Degree Semester

        string Degree_Marks_XMLDynamic = "<ROOT>";
        if (ddl_Degree_Semester.SelectedValue.ToString() != "0")
        {
            #region Degree_Marks
            if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem1.Text.ToString()))
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem1.Text + "' Semester='" + lbl_Degree_Sem1.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem1.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            else
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "1" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem1.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem1.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem2.Text.ToString()))
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem2.Text + "' Semester='" + lbl_Degree_Sem2.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem2.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            else
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "2" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem2.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem2.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";

            }
            if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem3.Text.ToString()))
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem3.Text + "' Semester='" + lbl_Degree_Sem3.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem3.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            else
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "3" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem3.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem3.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem4.Text.ToString()))
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem4.Text + "' Semester='" + lbl_Degree_Sem4.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem4.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            else
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "4" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem4.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem4.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem5.Text.ToString()))
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem5.Text + "' Semester='" + lbl_Degree_Sem5.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem5.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            else
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "5" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem5.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem5.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";

            }
            if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem6.Text.ToString()))
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem6.Text + "' Semester='" + lbl_Degree_Sem6.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem6.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }
            else
            {
                Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "6" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem6.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem6.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
            }

            if (ddl_Degree_Semester.SelectedValue.ToString() == "8")
            {

                if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem7.Text.ToString()))
                {
                    Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem7.Text + "' Semester='" + lbl_Degree_Sem7.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem7.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
                }
                else
                {
                    Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "7" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem7.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem7.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
                }
                if (!string.IsNullOrEmpty(lbl_Degree_Id_Sem8.Text.ToString()))
                {
                    Degree_Marks_XMLDynamic += "<Degree_Marks Degree_Id='" + lbl_Degree_Id_Sem8.Text + "' Semester='" + lbl_Degree_Sem8.Text + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem8.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
                }
                else
                {
                    Degree_Marks_XMLDynamic += "<Degree_Marks Semester='" + "8" + "' Degree_obtained_Marks='" + RemoveSpecialChars(txt_DegreeObtainedMark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Degree_OutOfMarks='" + RemoveSpecialChars(txt_DegreeOutOf_Mark_Sem8.Text.ToString().Replace("'", "")).Trim() + "' Degree_Percentage='" + RemoveSpecialChars(txt_DegreePercentage_Sem8.Text.ToString().Replace("'", "")).Trim() + "'></Degree_Marks>";
                }
            }

            #endregion
        }

        Degree_Marks_XMLDynamic += "</ROOT>";
        if (!string.IsNullOrEmpty(Degree_Marks_XMLDynamic))
        {
            insertdata[48] = Degree_Marks_XMLDynamic.Replace("&", "and");
        }
        else
        {
            insertdata[48] = "";
        }


        if (!string.IsNullOrEmpty(txt_Degree_Agg_Perc.Text.ToString()))
        {
            insertdata[49] = txt_Degree_Agg_Perc.Text.ToString().Trim();
        }
        else
        {
            insertdata[49] = DBNull.Value;
        }

        if (ddl_Degree_Class.SelectedIndex > 0)
        {
            insertdata[50] = ddl_Degree_Class.SelectedValue.ToString();
        }
        else
        {
            insertdata[50] = DBNull.Value;
        }

        if (ddl_Specialization.SelectedIndex > 0)
        {
            insertdata[51] = ddl_Specialization.SelectedValue.ToString();
        }
        else
        {
            insertdata[51] = DBNull.Value;
        }
        //
        if (!string.IsNullOrEmpty(txt_SSCMediumOfPassing.Text))
        {
            insertdata[52] = txt_SSCMediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[52] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_HSC_MediumOfPassing.Text))
        {
            insertdata[53] = txt_HSC_MediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[53] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_ITI_MediumOfPassing.Text))
        {
            insertdata[54] = txt_ITI_MediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[54] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_ApprenticeMediumOfPassing.Text))
        {
            insertdata[55] = txt_ApprenticeMediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[55] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_Diploma_MediumOfPassing.Text))
        {
            insertdata[56] = txt_Diploma_MediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[56] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_Degree_MediumOfPassing.Text))
        {
            insertdata[57] = txt_Degree_MediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[57] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_Other_MediumOfPassing.Text))
        {
            insertdata[58] = txt_Other_MediumOfPassing.Text.ToString();
        }
        else
        {
            insertdata[58] = DBNull.Value;
        }

        //
        #region MDL Employee

        string MDL_Employee_XMLDynamic = "<ROOT>";
        for (int Index = 0; Index < Gv_MdlEmployee.Rows.Count; Index++)
        {

            Label lbl_Emp_Id = (Label)Gv_MdlEmployee.Rows[Index].FindControl("lbl_Emp_Id");
            Label lbl_reg_id = (Label)Gv_MdlEmployee.Rows[Index].FindControl("lbl_reg_id");
            TextBox txt_EmployeeID = (TextBox)Gv_MdlEmployee.Rows[Index].FindControl("txt_EmployeeID");
            TextBox txt_Trade = (TextBox)Gv_MdlEmployee.Rows[Index].FindControl("txt_Trade");
            //     TextBox txt_Post_Held = (TextBox)Gv_MdlEmployee.Rows[Index].FindControl("txt_Post_Held");
            //added by rohit24022023
            DropDownList txt_Post_Held = (DropDownList)Gv_MdlEmployee.Rows[Index].FindControl("txt_Post_Held");
            TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[Index].FindControl("txt_Post_Held_other");

            //added by rohit24022023
            TextBox txt_Fromdate = (TextBox)Gv_MdlEmployee.Rows[Index].FindControl("txt_Fromdate");
            TextBox txt_Todate = (TextBox)Gv_MdlEmployee.Rows[Index].FindControl("txt_Todate");
            Label lbl_period_MDL_Experience = (Label)Gv_MdlEmployee.Rows[Index].FindControl("lbl_period_MDL_Experience");


            if (!string.IsNullOrEmpty(txt_EmployeeID.Text.ToString()) && !string.IsNullOrEmpty(txt_Trade.Text.ToString()) && !string.IsNullOrEmpty(txt_Fromdate.Text.ToString()) && !string.IsNullOrEmpty(txt_Todate.Text.ToString()))
            {
                if (!string.IsNullOrEmpty(lbl_Emp_Id.Text.ToString()))
                {
                    MDL_Employee_XMLDynamic += "<MDL_Employee Emp_Id='" + lbl_Emp_Id.Text + "' MDL_EmployeeID='" + RemoveSpecialChars(txt_EmployeeID.Text.Replace("'", "")).Trim() + "' Trade='" + RemoveSpecialChars(txt_Trade.Text.Replace("'", "")).Trim() +
                        "' Post_Held='" + RemoveSpecialChars(txt_Post_Held.Text.Replace("'", "")).Trim() +
                         //ADDED BY ROHIT
                         "' txt_Post_Held_other='" + RemoveSpecialChars(txt_Post_Held_other.Text.Replace("'", "")).Trim() +
                        //ADDED BY ROHIT
                        "' Fromdate='" + objdal.DateConvert
                 
(txt_Fromdate.Text).Replace("'", "").Trim() + "' Todate='" + objdal.DateConvert(txt_Todate.Text).Replace("'", "").Trim() + "' Duration='" + RemoveSpecialChars(lbl_period_MDL_Experience.Text.ToString().Replace("'", "")).Trim() + "' Total_Duration='" + RemoveSpecialChars(lblTotalDurationMDL.Text.ToString().Replace("'", "")).Trim() + "'></MDL_Employee>";
                }
                else
                {
                    MDL_Employee_XMLDynamic += "<MDL_Employee MDL_EmployeeID='" + RemoveSpecialChars(txt_EmployeeID.Text.Replace("'", "")).Trim() + "' Trade='" + RemoveSpecialChars(txt_Trade.Text.Replace("'", "")).Trim() +
                        "' Post_Held='" + RemoveSpecialChars(txt_Post_Held.Text.Replace("'", "")).Trim() +
                        "' txt_Post_Held_other='" + RemoveSpecialChars(txt_Post_Held_other.Text.Replace("'", "")).Trim() +



                        "' Fromdate='" + objdal.DateConvert(txt_Fromdate.Text).Replace("'", "").Trim() + "' Todate='" + objdal.DateConvert(txt_Todate.Text).Replace("'", "").Trim() + "' Duration='" + RemoveSpecialChars(lbl_period_MDL_Experience.Text.ToString().Replace("'", "")).Trim() + "' Total_Duration='" + RemoveSpecialChars(lblTotalDurationMDL.Text.ToString().Replace("'", "")).Trim() + "'></MDL_Employee>";
                }
            }
            else
            {
                // lbl_msg.Text = "";
            }
        }
        MDL_Employee_XMLDynamic += "</ROOT>";

        #endregion
        //
        if (!string.IsNullOrEmpty(MDL_Employee_XMLDynamic))
        {
            insertdata[59] = MDL_Employee_XMLDynamic.Replace("&", "and");
        }
        else
        {
            insertdata[59] = "";
        }

        //
        if (ddl_ApprenticeSpecialisedTrade.SelectedValue.ToString()!="0")
        {
            insertdata[60] = ddl_ApprenticeSpecialisedTrade.SelectedValue.ToString();
        }
        else
        {
            insertdata[60] = "";
        }
        return insertdata;
    }
    #endregion

    #region Functions
    public static void TimeSpanToDate(DateTime d1, DateTime d2, out int years, out int months, out int days)
    {
        if (d1 < d2)
        {
            DateTime d3 = d2;
            d2 = d1;
            d1 = d3;
        }

        // compute difference in total months
        months = 12 * (d1.Year - d2.Year) + (d1.Month - d2.Month);

        // based upon the 'days',
        // adjust months & compute actual days difference
        if (d1.Day < d2.Day)
        {
            months--;
            days = DateTime.DaysInMonth(d2.Year, d2.Month) - d2.Day + d1.Day;
        }
        else
        {
            days = d1.Day - d2.Day;
        }
        // compute years & actual months
        years = months / 12;
        months -= years * 12;
    }

    protected string total_exp_day(DateTime fdate, DateTime tdate, int total)
    {
        DateTime dTFrom, dTo;
        int NoofDays = 0;
        string sFrom = fdate.ToString();
        string sTo = tdate.ToString();
        if (DateTime.TryParse(sFrom, out dTFrom) && DateTime.TryParse(sTo, out dTo))
        {
            TimeSpan ts = dTo.Subtract(dTFrom);
            NoofDays = ts.Days;
        }
        total = total == 0 ? 0 + NoofDays : total + NoofDays;
        return total.ToString();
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

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }
    #endregion

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void chkFresher_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            hfDays.Value = "";
            if (chkFresher.Checked)
            {
                #region Non-MDL
                GvExperienceDetails.Visible = false;
                lblTotalDuration.Visible = false;
                lblFresher.Visible = true;
                DataSet dsWork = objdal.ExecDataSet("select * from dbo_mdl.tbl_Work_Experience_NE where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsWork.Tables[0].Rows.Count > 0)
                {
                    int TotalYears = 0;
                    int TotalMonth = 0;
                    int RemainingDays = 0;
                    lblTotalDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
                    string TotalExperience = " UPDATE dbo_mdl.tbl_Work_Experience_NE SET Total_Duration='" + lblTotalDuration.Text.ToString() + "', Status='BLK', Del_sts='Y' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int TotalDuration = objdal.ExecNonQuery(TotalExperience.ToString());
                }
                DataSet dsEducation = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducatinalQualification_NE where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsEducation.Tables[0].Rows.Count > 0)
                {
                    string strFresher = " UPDATE dbo_mdl.tbl_EducatinalQualification_NE SET IsFresher='Y' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int Fresher = objdal.ExecNonQuery(strFresher.ToString());
                }

                // LoadData();
                //

                #endregion
            }
            else
            {
                #region Non MDL
                GvExperienceDetails.Visible = true;
                lblTotalDuration.Visible = true;
                lblFresher.Visible = false;
                DataSet dsEducation = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducatinalQualification_NE where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsEducation.Tables[0].Rows.Count > 0)
                {
                    string strFresher = "UPDATE dbo_mdl.tbl_EducatinalQualification_NE SET IsFresher='N' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int Fresher = objdal.ExecNonQuery(strFresher.ToString());
                }
                //  LoadData();
                #endregion
            }

            LoadDataNonMDL();


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void ISFormCompleted()
    {
        try
        {
            if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
            {
                object[] insertdata = new object[5];
                insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                DataSet ds_jobApply = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
                if (ds_jobApply.Tables[0].Rows.Count > 0)
                {
                    string IsCompleted = ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString();
                    if (IsCompleted == "C" || IsCompleted == "P")
                    {
                        Response.Redirect("logout.aspx", false);
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_Diploma_Semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Diploma_Semester.SelectedValue.ToString() != "0")
            {
                if (ddl_Diploma_Semester.SelectedValue.ToString() == "4")
                {
                    tblDiplomaFourSem.Visible = true;
                    tblDiplomaSixSem.Visible = false;
                }
                else if (ddl_Diploma_Semester.SelectedValue.ToString() == "6")
                {
                    tblDiplomaFourSem.Visible = true;
                    tblDiplomaSixSem.Visible = true;

                    Sem7.Visible = false;
                    Sem8.Visible = false;
                }
                else if (ddl_Diploma_Semester.SelectedValue.ToString() == "8")
                {
                    tblDiplomaFourSem.Visible = true;
                    tblDiplomaSixSem.Visible = true;
                    Sem7.Visible = true;
                    Sem8.Visible = true;
                }
            }
            if (ddl_Diploma_Semester.SelectedValue.ToString() == "0")
            {
                tblDiplomaFourSem.Visible = false;
                tblDiplomaSixSem.Visible = false;
                if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                {
                    //rfv_ddl_Diploma_Semester.Enabled = false;
                    //rfv_ddl_Degree_Semester.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_Degree_Semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Degree_Semester.SelectedValue.ToString() != "0")
            {
                if (ddl_Degree_Semester.SelectedValue.ToString() == "6")
                {

                    tbl_DegreeSixSem.Visible = true;
                    tbl_DegreeEightSem.Visible = false;
                }
                else if (ddl_Degree_Semester.SelectedValue.ToString() == "8")
                {

                    tbl_DegreeSixSem.Visible = true;
                    tbl_DegreeEightSem.Visible = true;
                }

                if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                {
                    //rfv_ddl_Diploma_Semester.Enabled = false;
                    //rfv_ddl_Degree_Semester.Enabled = true;
                }
            }

            if (ddl_Degree_Semester.SelectedValue.ToString() == "0")
            {

                tbl_DegreeSixSem.Visible = false;
                tbl_DegreeEightSem.Visible = false;

                if (hf_Diploma.Value.ToString() == "Y" && hf_Degree.Value.ToString() == "Y")
                {
                    //rfv_ddl_Diploma_Semester.Enabled = true;
                    //rfv_ddl_Degree_Semester.Enabled = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDegreeTodropdown()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                string Job_Id = objdal.Decode(Request.QueryString["id"].ToString());
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Degree_ids = ds.Tables[0].Rows[0]["Degree_ids"].ToString();
                    DataSet ds1 = obj_JobUser.Get_tbl_degreeNE(Degree_ids);
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        ddl_Degree.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in ds1.Tables[0].Rows)
                        {
                            ddl_Degree.Items.Add(new ListItem(dr["Degree_name"].ToString(), dr["Id"].ToString()));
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

    protected void ddl_Degree_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            GetUGDegreeSpecializations();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void GetUGDegreeSpecializations()
    {
        try
        {
            ddl_Specialization.Items.Clear();
            string Job_Id = objdal.Decode(Request.QueryString["id"].ToString());
            if (ddl_Degree.SelectedValue.ToString() != "0")
            {
                DataSet DegreeId = obj_JobUser.Get_DegreeId_by_Degree_Name(ddl_Degree.SelectedValue.ToString());
                string DegreeId1 = DegreeId.Tables[0].Rows[0]["Id"].ToString();
                //lbl_DegreeCourseDuration.Text = DegreeId.Tables[0].Rows[0]["Degree_Duration"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Specialization_ids = ds.Tables[0].Rows[0]["Specialization_ids"].ToString();
                    DataSet ds1 = obj_JobUser.Get_Specialization_Name_by_Specialization_ids(Specialization_ids, DegreeId1);
                    ddl_Specialization.ClearSelection();
                    ddl_Specialization.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in ds1.Tables[0].Rows)
                    {
                        ddl_Specialization.Items.Add(new ListItem(dr["Specialization_name"].ToString(), dr["Id"].ToString()));
                    }
                }
                else
                {
                    ddl_Specialization.ClearSelection();
                    ddl_Specialization.Items.Add(new ListItem("Select", "0"));
                }
            }
            else
            {
                ddl_Specialization.ClearSelection();
                ddl_Specialization.Items.Add(new ListItem("Select", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void txtSSCPercentage_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string str = checkPercentageCriteria(hf_SSC.Value.ToString(), hf_SSC_minper.Value.ToString(), txtSSCPercentage.Text.ToString());
            if (str != "0")
            {
                txtSSCPercentage.Text = "";
                lbl_SSC_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                lbl_SSC_eligible_msg.Visible = true;

                if (str == "1")
                {
                    lbl_SSC_eligible_msg.Text = "<br/>Percentage required.)";
                }
                else if (str == "2")
                {
                    lbl_SSC_eligible_msg.Text = "<br/>Percentage can not be greater than 100.)";
                }
                else if (str == "3")
                {
                    lbl_SSC_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_SSC_minper.Value.ToString() + " % required.)";
                }
            }
            else
            {
                lbl_SSC_eligible_msg.Visible = false;
                lbl_SSC_eligible_msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtHSCPercentage_TextChanged(object sender, EventArgs e)
    {

        try
        {
            string str = checkPercentageCriteria(hf_HSC.Value.ToString(), hf_HSC_minper.Value.ToString(), txtHSCPercentage.Text.ToString());
            if (str != "0")
            {
                txtHSCPercentage.Text = "";
                lbl_HSC_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                lbl_HSC_eligible_msg.Visible = true;

                if (str == "1")
                {
                    lbl_HSC_eligible_msg.Text = "<br/>Percentage required.)";
                }
                else if (str == "2")
                {
                    lbl_HSC_eligible_msg.Text = "<br/>Percentage can not be greater than 100.)";
                }
                else if (str == "3")
                {
                    lbl_HSC_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_HSC_minper.Value.ToString() + " % required.)";
                }
            }
            else
            {
                lbl_HSC_eligible_msg.Visible = false;
                lbl_HSC_eligible_msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtITIPercentage_TextChanged(object sender, EventArgs e)
    {

        try
        {
            string str = checkPercentageCriteria(hf_ITI.Value.ToString(), hf_ITI_minper.Value.ToString(), txtITIPercentage.Text.ToString());
            if (str != "0")
            {
                txtITIPercentage.Text = "";
                lbl_ITI_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                lbl_ITI_eligible_msg.Visible = true;

                if (str == "1")
                {
                    lbl_ITI_eligible_msg.Text = "<br/>Percentage required.)";
                }
                else if (str == "2")
                {
                    lbl_ITI_eligible_msg.Text = "<br/>Percentage can not be greater than 100.)";
                }
                else if (str == "3")
                {
                    lbl_ITI_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_ITI_minper.Value.ToString() + " % required.)";
                }
            }
            else
            {
                lbl_ITI_eligible_msg.Visible = false;
                lbl_ITI_eligible_msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtApprenticePercentage_TextChanged(object sender, EventArgs e)
    {

        try
        {
            string str = checkPercentageCriteria(hf_Apprenticeship.Value.ToString(), hf_Apprentice_minper.Value.ToString(), txtApprenticePercentage.Text.ToString());
            if (str != "0")
            {
                txtApprenticePercentage.Text = "";
                lbl_Apprentice_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                lbl_Apprentice_eligible_msg.Visible = true;

                if (str == "1")
                {
                    lbl_Apprentice_eligible_msg.Text = "<br/>Percentage required.)";
                }
                else if (str == "2")
                {
                    lbl_Apprentice_eligible_msg.Text = "<br/>Percentage can not be greater than 100.)";
                }
                else if (str == "3")
                {
                    lbl_Apprentice_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_Apprentice_minper.Value.ToString() + " % required.)";
                }
            }
            else
            {
                lbl_Apprentice_eligible_msg.Visible = false;
                lbl_Apprentice_eligible_msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_Degree_Agg_Perc_TextChanged(object sender, EventArgs e)
    {

        try
        {
            string str = checkPercentageCriteria(hf_Degree.Value.ToString(), hf_Graduation_minper.Value.ToString(), txt_Degree_Agg_Perc.Text.ToString());
            if (str != "0")
            {
                txt_Degree_Agg_Perc.Text = "";
                lbl_Degree_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                lbl_Degree_eligible_msg.Visible = true;

                if (str == "1")
                {
                    lbl_Degree_eligible_msg.Text = "<br/>Percentage required.)";
                }
                else if (str == "2")
                {
                    lbl_Degree_eligible_msg.Text = "<br/>Percentage can not be greater than 100.)";
                }
                else if (str == "3")
                {
                    lbl_Degree_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_Graduation_minper.Value.ToString() + " % required.)";
                }
            }
            else
            {
                lbl_Degree_eligible_msg.Visible = false;
                lbl_Degree_eligible_msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txt_Diploma_Agg_Perc_TextChanged(object sender, EventArgs e)
    {

        try
        {
            string str = checkPercentageCriteria(hf_Diploma.Value.ToString(), hf_Diploma_minper.Value.ToString(), txt_Diploma_Agg_Perc.Text.ToString());
            if (str != "0")
            {
                txt_Diploma_Agg_Perc.Text = "";
                lbl_Diploma_eligible_msg.Attributes.Add("style", "Color:#b64444;");
                lbl_Diploma_eligible_msg.Visible = true;

                if (str == "1")
                {
                    lbl_Diploma_eligible_msg.Text = "<br/>Percentage required.)";
                }
                else if (str == "2")
                {
                    lbl_Diploma_eligible_msg.Text = "<br/>Percentage can not be greater than 100.)";
                }
                else if (str == "3")
                {
                    lbl_Diploma_eligible_msg.Text = "<br/>Not Eligible. (Min " + hf_Diploma_minper.Value.ToString() + " % required.)";
                }
            }
            else
            {
                lbl_Diploma_eligible_msg.Visible = false;
                lbl_Diploma_eligible_msg.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string checkPercentageCriteria(string IsMandatory, string minPerRequired, string userPer)
    {
        string str = "0"; //OK
        if (IsMandatory == "Y")
        {
            if (!string.IsNullOrEmpty(minPerRequired))
            {
                if (!string.IsNullOrEmpty(userPer))
                {
                    float _userPer = float.Parse(userPer);
                    float _minPerRequired = float.Parse(minPerRequired);
                    if (_userPer > 100)
                    {
                        str = "2";//Clear textbox and show msg Perecentage can not be greater than 100.
                    }
                    else if (_userPer >= _minPerRequired)
                    {
                        str = "0";// OK 
                    }
                    else
                    {
                        str = "3";// Clear textbox and  show Not Eligible msg
                    }
                }
                else
                {
                    str = "1";//Clear Textbox and show Percentage required msg
                }
            }
            else
            {
                str = "0";//OK
            }
        }
        return str;
    }

    //MDL Employee
    private void SetInitialRow_MDL_Employee()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Emp_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("reg_id", typeof(string)));
            dt.Columns.Add(new DataColumn("MDL_EmployeeID", typeof(string)));
            dt.Columns.Add(new DataColumn("Trade", typeof(string)));

            dt.Columns.Add(new DataColumn("Post_Held", typeof(string)));
            //added by rohit 
            dt.Columns.Add(new DataColumn("txt_Post_Held_other", typeof(string)));


            dt.Columns.Add(new DataColumn("Fromdate", typeof(string)));
            dt.Columns.Add(new DataColumn("Todate", typeof(string)));
            dt.Columns.Add(new DataColumn("Duration", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Emp_Id"] = string.Empty;
            dr["reg_id"] = string.Empty;
            dr["MDL_EmployeeID"] = string.Empty;
            dr["Trade"] = string.Empty;

            dr["Post_Held"] = string.Empty;
            //added by rohit
            dr["txt_Post_Held_other"] = string.Empty;

            dr["Fromdate"] = string.Empty;
            dr["Todate"] = string.Empty;
            dr["Duration"] = string.Empty;


            dt.Rows.Add(dr);
            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable_MDL_Employee"] = dt;
            //Bind the Gridview 
            Gv_MdlEmployee.DataSource = dt;
            Gv_MdlEmployee.DataBind();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_MDL_Employee_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            DataTable dt = (DataTable)ViewState["CurrentTable_MDL_Employee"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("Emp_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.Update_MDLEmployeeDeleteStatus(index[1].ToString());
                Gv_MdlEmployee.DataSource = dt;
                Gv_MdlEmployee.DataBind();
                BindMDLEmployee();
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                Gv_MdlEmployee.DataSource = dt;
                Gv_MdlEmployee.DataBind();
                SetPreviousData_MDL_Employee();
            }

            CalculateTotalExperienceMDL();
            CheckExperienceEligibilityMDL();
            CalculateBothExperince();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_MDL_Employee_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_MDL_Employee();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_MDL_Employee()
    {
        try
        {
            if (ViewState["CurrentTable_MDL_Employee"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_MDL_Employee"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 employee details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_MDL_Employee"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lbl_Emp_Id = (Label)Gv_MdlEmployee.Rows[i].Cells[0].FindControl("lbl_Emp_Id");
                        Label lbl_reg_id = (Label)Gv_MdlEmployee.Rows[i].Cells[1].FindControl("lbl_reg_id");
                        TextBox txt_EmployeeID = (TextBox)Gv_MdlEmployee.Rows[i].Cells[2].FindControl("txt_EmployeeID");
                        TextBox txt_Trade = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Trade");
                        //added by rohit24022023
                        //  TextBox txt_Post_Held = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Post_Held");
                      
                        DropDownList txt_Post_Held = (DropDownList)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Post_Held");
                     //   TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Post_Held_other");
                        if (txt_Post_Held.SelectedValue == "0")
                        {
                            TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[i].FindControl("txt_Post_Held_other");
                            txt_Post_Held_other.Visible = false;
                        }
                        else
                        {
                            TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[i].FindControl("txt_Post_Held_other");
                            txt_Post_Held_other.Visible = false;
                        }

                        //added by rohit24022023
                        TextBox txt_Fromdate = (TextBox)Gv_MdlEmployee.Rows[i].Cells[2].FindControl("txt_Fromdate");
                        TextBox txt_Todate = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Todate");

                        Label lbl_period_MDL_Experience = (Label)Gv_MdlEmployee.Rows[i].Cells[0].FindControl("lbl_period_MDL_Experience");

                        if (!string.IsNullOrEmpty(lbl_Emp_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Emp_Id"] = lbl_Emp_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lbl_reg_id.Text))
                        {
                            dtCurrentTable.Rows[i]["reg_id"] = lbl_reg_id.Text;
                        }

                        dtCurrentTable.Rows[i]["MDL_EmployeeID"] = txt_EmployeeID.Text;
                        dtCurrentTable.Rows[i]["Trade"] = txt_Trade.Text;
                        dtCurrentTable.Rows[i]["Post_Held"] = txt_Post_Held.Text;
                     //   dtCurrentTable.Rows[i]["txt_Post_Held_other"] = txt_Post_Held_other.Text;
                        dtCurrentTable.Rows[i]["Fromdate"] = txt_Fromdate.Text;
                        dtCurrentTable.Rows[i]["Todate"] = txt_Todate.Text;
                        dtCurrentTable.Rows[i]["Duration"] = lbl_period_MDL_Experience.Text;

                    }
                    //
                    CalculateTotalExperienceMDL();
                    CheckExperienceEligibilityMDL();
                    CalculateBothExperince();
                    //
                    Gv_MdlEmployee.DataSource = dtCurrentTable;
                    Gv_MdlEmployee.DataBind();
                }
            }
            SetPreviousData_MDL_Employee();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_MdlEmployee_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            //if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
            //        || e.Row.RowState == DataControlRowState.Normal
            //        || e.Row.RowState == DataControlRowState.Selected))


            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                ImageButton img = (ImageButton)e.Row.FindControl("IbtnRemove_MDL_Employee");
                if (Gv_MdlEmployee.Rows.Count == 0)
                {
                    img.Visible = false;
                }
                //Added by rohit 24022023
                string ads = Session["ads"].ToString();
                DropDownList txt_Post_Held = (e.Row.FindControl("txt_Post_Held") as DropDownList);
                
                conn.Open();
                SqlCommand cmd = new SqlCommand("dbo_mdl.joblist", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@calltype", 2);
                cmd.Parameters.AddWithValue("@ads", ads);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                conn.Close();
                txt_Post_Held.DataSource = dt;
                txt_Post_Held.DataTextField = "Job_title";
                txt_Post_Held.DataValueField = "Job_title";
                txt_Post_Held.DataBind();
                txt_Post_Held.Items.Insert(0, new ListItem("--Select Post--", "0"));
                //Added by rohit 24022023
              
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void SetPreviousData_MDL_Employee()
    {
        try
        {
            if (ViewState["CurrentTable_MDL_Employee"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_MDL_Employee"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lbl_Emp_Id = (Label)Gv_MdlEmployee.Rows[i].Cells[0].FindControl("lbl_Emp_Id");
                        Label lbl_reg_id = (Label)Gv_MdlEmployee.Rows[i].Cells[1].FindControl("lbl_reg_id");

                        TextBox txt_EmployeeID = (TextBox)Gv_MdlEmployee.Rows[i].Cells[2].FindControl("txt_EmployeeID");
                        TextBox txt_Trade = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Trade");
                        //added by rohit24022023
                        //    TextBox txt_Post_Held = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Post_Held");
                        //TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Post_Held_other");
                        DropDownList txt_Post_Held = (DropDownList)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Post_Held");
                        //added by rohit24022023

                        TextBox txt_Fromdate = (TextBox)Gv_MdlEmployee.Rows[i].Cells[2].FindControl("txt_Fromdate");
                        TextBox txt_Todate = (TextBox)Gv_MdlEmployee.Rows[i].Cells[3].FindControl("txt_Todate");
                        Label lbl_period_MDL_Experience = (Label)Gv_MdlEmployee.Rows[i].Cells[1].FindControl("lbl_period_MDL_Experience");
                        lbl_Emp_Id.Text = dt.Rows[i]["Emp_Id"].ToString();
                        lbl_reg_id.Text = dt.Rows[i]["reg_id"].ToString();
                        txt_EmployeeID.Text = dt.Rows[i]["MDL_EmployeeID"].ToString();
                        txt_Trade.Text = dt.Rows[i]["Trade"].ToString();
                        txt_Post_Held.Text = dt.Rows[i]["Post_Held"].ToString();
                   //     txt_Post_Held_other.Text = dt.Rows[i]["txt_Post_Held_other"].ToString();
                        txt_Fromdate.Text = dt.Rows[i]["Fromdate"].ToString();
                        txt_Todate.Text = dt.Rows[i]["Todate"].ToString();

                        lbl_period_MDL_Experience.Text = dt.Rows[i]["Duration"].ToString();

                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }



   

    private void BindMDLEmployee()
    {
        try
        {
            DataSet ds = obj_JobUser.GetMDL_EmployeeData(Session["reg_id"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_MdlEmployee.DataSource = ds.Tables[0];
                Gv_MdlEmployee.DataBind();
                ViewState["CurrentTable_MDL_Employee"] = ds.Tables[0];
                SetPreviousData_MDL_Employee();
                //added by rohit
             
                //added by rohit
            }

            for (int i = 0; i < Gv_MdlEmployee.Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["Post_Held"].ToString() == "Other")
                {

                    TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[i].FindControl("txt_Post_Held_other");

                    txt_Post_Held_other.Visible = true;
                }
                else
                {

                    TextBox txt_Post_Held_other = (TextBox)Gv_MdlEmployee.Rows[i].FindControl("txt_Post_Held_other");

                    txt_Post_Held_other.Visible = false;

                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }


    }

    protected void txt_Todate_TextChanged(object sender, EventArgs e)
    {
        TextBox thisTextBox = (TextBox)sender;
        GridViewRow currentRow = (GridViewRow)thisTextBox.Parent.Parent;
        TextBox txt_Fromdate = (TextBox)Gv_MdlEmployee.Rows[currentRow.RowIndex].FindControl("txt_Fromdate") as TextBox;
        TextBox txt_Todate = (TextBox)Gv_MdlEmployee.Rows[currentRow.RowIndex].FindControl("txt_Todate") as TextBox;
        Label lbl_period_MDL_Experience = (Label)Gv_MdlEmployee.Rows[currentRow.RowIndex].FindControl("lbl_period_MDL_Experience") as Label;

        string daate = txt_Todate.Text;
        DateTime dt = DateTime.ParseExact(daate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        DateTime minDate = DateTime.ParseExact("20/02/2023", "dd/MM/yyyy", CultureInfo.InvariantCulture);

        if (dt > minDate)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "MessageBox", "alert('Experience should before ads of job');", true);
            txt_Todate.Text = "";
         //   txtgraduation_Passing.Text = "";
        }



        Calculate_MDL_Work_Duration(txt_Fromdate, txt_Todate, lbl_period_MDL_Experience);
    }

    protected void txt_Fromdate_TextChanged(object sender, EventArgs e)
    {
        TextBox thisTextBox = (TextBox)sender;
        GridViewRow currentRow = (GridViewRow)thisTextBox.Parent.Parent;
        TextBox txt_Fromdate = (TextBox)Gv_MdlEmployee.Rows[currentRow.RowIndex].FindControl("txt_Fromdate") as TextBox;
        TextBox txt_Todate = (TextBox)Gv_MdlEmployee.Rows[currentRow.RowIndex].FindControl("txt_Todate") as TextBox;
        Label lbl_period_MDL_Experience = (Label)Gv_MdlEmployee.Rows[currentRow.RowIndex].FindControl("lbl_period_MDL_Experience") as Label;

        Calculate_MDL_Work_Duration(txt_Fromdate, txt_Todate, lbl_period_MDL_Experience);
    }

    public void Calculate_MDL_Work_Duration(TextBox txt_Fromdate, TextBox txt_Todate, Label lbl_period_MDL_Experience)
    {
        try
        {
            if (!string.IsNullOrEmpty(txt_Fromdate.Text) && !string.IsNullOrEmpty(txt_Todate.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_Fromdate.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_Todate.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                if (fromdate <= todate)
                {
                }
                else
                {
                    txt_Fromdate.Text = "";
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('From Date must be less than To date');", true);
                    return;
                }
            }
            if (!string.IsNullOrEmpty(txt_Fromdate.Text) && !string.IsNullOrEmpty(txt_Todate.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_Fromdate.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_Todate.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                #region Removed Calculate Date Logic
                int day = 0;
                int Totalday = Convert.ToInt32(total_exp_day(fromdate, todate, day));
                int Totaldays = Convert.ToInt32(Totalday);
                int TotalYears = (Totaldays / 365);
                int TotalMonth = (int)((Totaldays % 365) / 30.4368499);
                int RemainingDays = (int)((Totaldays % 365) % 30.4368499);
                if (TotalMonth == 12)
                {
                    TotalYears = TotalYears + 1;
                    TotalMonth = 0;
                }
                lbl_period_MDL_Experience.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
                #endregion

                CalculateTotalExperienceMDL();
                CheckExperienceEligibilityMDL();
                CalculateBothExperince();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void CalculateTotalExperienceMDL()
    {
        int dayid = 0;
        int day = 0;
        int Totalday = 0;

        #region Select Experience Reckon From and Experience Reckon To Date

        DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        string PassingFromDate = "", Experience_reckon_on = "";
        if (dsExperienceComp.Tables[0].Rows.Count > 0)
        {

            string[] date = { txtSSCYearPassing.Text.ToString(), txtHSCYearPassing.Text.ToString(), txtITIYearPassing.Text.ToString(),
                              txtApprenticeYearPassing.Text.ToString(), txtOtherYearPassing.Text.ToString(), txt_Diploma_YOP.Text.ToString(), txt_Degree_YOP.Text.ToString() };

            for (int j = 0; j < date.Length; j++)
            {
                if (!string.IsNullOrEmpty(date[j].ToString()))
                {
                    if (string.IsNullOrEmpty(PassingFromDate.ToString()))
                    {
                        PassingFromDate = date[j].ToString();
                    }

                    if (!string.IsNullOrEmpty(PassingFromDate.ToString()) && !string.IsNullOrEmpty(date[j].ToString()))
                    {
                        DateTime Passdate = DateTime.ParseExact(PassingFromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        DateTime CheckPassdate = DateTime.ParseExact(date[j].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                        if (Passdate <= CheckPassdate)
                        {
                            PassingFromDate = date[j].ToString();
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()))
            {
                Experience_reckon_on = dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString();
            }
        }

        #endregion

        for (int i = 0; i < Gv_MdlEmployee.Rows.Count; i++)
        {
            TextBox txt_FromTotal = (TextBox)Gv_MdlEmployee.Rows[i].FindControl("txt_Fromdate");
            TextBox txt_ToTotal = (TextBox)Gv_MdlEmployee.Rows[i].FindControl("txt_Todate");

            if (!string.IsNullOrEmpty(txt_FromTotal.Text.ToString()) && !string.IsNullOrEmpty(txt_ToTotal.Text.ToString()))
            {
                DateTime fromdateTotal = DateTime.ParseExact(txt_FromTotal.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todateTotal = DateTime.ParseExact(txt_ToTotal.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                #region Removed Passing date dependancing
                //if (!string.IsNullOrEmpty(PassingFromDate.ToString()))
                //{
                //    DateTime PassingFrom = DateTime.ParseExact(PassingFromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //    if (fromdateTotal < PassingFrom)
                //    {
                //        fromdateTotal = PassingFrom;
                //    }
                //}
                #endregion 

                if (!string.IsNullOrEmpty(Experience_reckon_on.ToString()))
                {
                    DateTime Exp_reckonTo = DateTime.ParseExact(Experience_reckon_on.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    if (todateTotal > Exp_reckonTo)
                    {
                        todateTotal = Exp_reckonTo;
                    }
                }

                Totalday = Convert.ToInt32(total_exp_day(fromdateTotal, todateTotal, day));
                // Based on your comments and the following conditions
                // 1 year = 365 days
                // 1 month = 30 days 
                if (!Totalday.ToString().Contains("-"))
                {
                    if (string.IsNullOrEmpty(Totalday.ToString()))
                    {
                        int daypid = Totalday;
                        dayid = daypid;
                    }
                    else
                    {
                        dayid = Totalday + dayid;
                    }
                }
                hfDaysMDL.Value = dayid.ToString();
            }
        }

        if (!string.IsNullOrEmpty(hfDaysMDL.Value))
        {
            int Totaldays = Convert.ToInt32(hfDaysMDL.Value);
            int TotalYears = (Totaldays / 365);
            int TotalMonth = (int)((Totaldays % 365) / 30.4368499);
            int RemainingDays = (int)((Totaldays % 365) % 30.4368499);
            //added by sagar
            if (TotalMonth == 12)
            {
                TotalYears = TotalYears + 1;
                TotalMonth = 0;
            }
            //

            lblTotalDurationMDL.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
        }
        else
        {
            int TotalYears = 0;
            int TotalMonth = 0;
            int RemainingDays = 0;
            lblTotalDurationMDL.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
        }

        string TotalExperience = "UPDATE dbo_mdl.tbl_MdlEmployeeDetail SET Total_Duration='" + lblTotalDurationMDL.Text.ToString() + "' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
        int TotalDuration = objdal.ExecNonQuery(TotalExperience.ToString());
    }


    private string CheckExperienceEligibilityMDL()
    {

        string WorkExperience = "";
        string Experience = lblTotalDurationMDL.Text;
        string[] SplitYears = Experience.Split(new string[] { "Years" }, StringSplitOptions.None);
        string[] SplitMonth = SplitYears[1].Split(new string[] { "Months" }, StringSplitOptions.None);
        string[] SplitDays = SplitMonth[1].Split(new string[] { "Days" }, StringSplitOptions.None);

        int CompYears = Convert.ToInt32(SplitYears[0].ToString().Trim());
        int CompMonths = Convert.ToInt32(SplitMonth[0].ToString().Trim());
        int CompDays = Convert.ToInt32(SplitDays[0].ToString().Trim());

        int TotalDays = ((CompYears * 365) + (CompMonths * 30) + CompDays);

        hfCompYearsMDL.Value = TotalDays.ToString();

        DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        if (dsExperienceComp.Tables[0].Rows.Count > 0)
        {
            int MinExperience = Convert.ToInt32(dsExperienceComp.Tables[0].Rows[0]["Experience_min"].ToString().Trim());
            if (CompYears >= MinExperience)
            {
                lblExperience_eligibilityMDL.Text = "Eligible";
                lblExperience_eligibilityMDL.ForeColor = Color.Yellow;
                btn_nextEducation.Text = "Next";
            }
            else
            {
                WorkExperience = "false";
                lblExperience_eligibilityMDL.Text = "Minimum Post Qualification experience required is " + MinExperience + " years";
                lblExperience_eligibilityMDL.ForeColor = Color.Red;
                btn_nextEducation.Text = "Save";
            }
        }
        return WorkExperience;
    }
    //

    private string CalculateBothExperince()
    {
        string WorkExperience = "";
        DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        int MinExperience = Convert.ToInt32(dsExperienceComp.Tables[0].Rows[0]["Experience_min"].ToString().Trim());

        if (dsExperienceComp.Tables[0].Rows[0]["Is_MDL_Exp_required"].ToString() == "Y")
        {
            lblTotalExperienceRequred.Text = MinExperience + " Year (MDL Experience Mandatory)";
        }
        else
        {
            lblTotalExperienceRequred.Text = MinExperience + " Year";
        }

        int TotalEmpExp = 0;
        if (dsExperienceComp.Tables[0].Rows[0]["Is_MDL_Exp_required"].ToString() == "Y")
        {
            TotalEmpExp = int.Parse(hfCompYearsMDL.Value) / 365;
        }
        else
        {
            if (hf_Is_MDL_Employee.Value.ToString() == "Y")
            {
                TotalEmpExp = (int.Parse(hfCompYears.Value) + int.Parse(hfCompYearsMDL.Value)) / 365;
            }
            else
            {
                TotalEmpExp = int.Parse(hfCompYears.Value) / 365;
            }
        }
        if (TotalEmpExp >= MinExperience)
        {
            lblExperience_eligibilityOverAll.Text = "Eligible";
            lblExperience_eligibilityOverAll.ForeColor = Color.Yellow;
            btn_nextEducation.Text = "Next";
        }
        else
        {
            ancDUP.HRef = "#";
            ancParentI.HRef = "#";
            liancDUP.Attributes["class"] = "";
            liParentI.Attributes["class"] = "";

            WorkExperience = "false";

            lblExperience_eligibilityOverAll.Text = "Not Eligible";
            lblExperience_eligibilityOverAll.ForeColor = Color.Red;
            btn_nextEducation.Text = "Save";
        }
        return WorkExperience;
    }


    protected void chkFresher_MDL_CheckedChanged(object sender, EventArgs e)
    {
        try
        {

            hfDaysMDL.Value = "";
            if (chkFresher_MDL.Checked)
            {

                #region MDL

                Gv_MdlEmployee.Visible = false;
                lblTotalDurationMDL.Visible = false;
                lblFresherMDL.Visible = true;
                DataSet dsWorkMDL = objdal.ExecDataSet(" select * from dbo_mdl.tbl_MdlEmployeeDetail where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsWorkMDL.Tables[0].Rows.Count > 0)
                {
                    int TotalYears = 0;
                    int TotalMonth = 0;
                    int RemainingDays = 0;
                    lblTotalDurationMDL.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
                    string TotalExperience = " UPDATE dbo_mdl.tbl_MdlEmployeeDetail SET Total_Duration='" + lblTotalDurationMDL.Text.ToString() + "', Status='BLK', Del_sts='Y' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int TotalDuration = objdal.ExecNonQuery(TotalExperience.ToString());
                }
                DataSet dsEducation = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducatinalQualification_NE where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsEducation.Tables[0].Rows.Count > 0)
                {
                    string strFresher = " UPDATE dbo_mdl.tbl_EducatinalQualification_NE SET IsFresher_MDL='Y' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int Fresher = objdal.ExecNonQuery(strFresher.ToString());
                }

                //LoadData();
                #endregion
            }
            else
            {
                #region MDL
                Gv_MdlEmployee.Visible = true;
                lblTotalDurationMDL.Visible = true;
                lblFresherMDL.Visible = false;
                DataSet dsEducation = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducatinalQualification_NE where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsEducation.Tables[0].Rows.Count > 0)
                {
                    string strFresher = "UPDATE dbo_mdl.tbl_EducatinalQualification_NE SET IsFresher_MDL='N' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int Fresher = objdal.ExecNonQuery(strFresher.ToString());
                }
                // LoadData();

                #endregion
            }

            LoadDataMDL();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void LoadDataMDL()
    {
        try
        {
            SetInitialRow_MDL_Employee();
            BindMDLEmployee();
            CalculateTotalExperienceMDL();
            CheckExperienceEligibilityMDL();
            //
            CalculateBothExperince();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void LoadDataNonMDL()
    {
        try
        {
            SetInitialRow();
            BindDataandEditgridView();
            CalculateTotalExperience();
            CheckExperienceEligibility();
            //
            CalculateBothExperince();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindApprenticeSpecialisedTrade(string ApprenticeSpecialisedTradeIds)
    {
        try
        {
            if (!string.IsNullOrEmpty(ApprenticeSpecialisedTradeIds))
            {
                string where = " Where  Del_sts='N' AND Status='APP' and  Trade_Id in (" + ApprenticeSpecialisedTradeIds + ")";
                DataSet ds = objJob.Get_Apprentice_Trade_WhereClause(where);
                ddl_ApprenticeSpecialisedTrade.ClearSelection();
                ddl_ApprenticeSpecialisedTrade.Items.Add(new ListItem("Select", "0"));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ddl_ApprenticeSpecialisedTrade.Items.Add(new ListItem(dr["Apprentice_TradeName"].ToString(), dr["Trade_Id"].ToString()));
                    }
                }
            }
            else
            {
                ddl_ApprenticeSpecialisedTrade.Items.Add(new ListItem("Select", "0"));
            }
        
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //protected void Gv_MdlEmployee_RowUpdating(object sender, GridViewUpdateEventArgs e)
    //{
    //    TextBox tb = (TextBox)Gv_MdlEmployee.FindControl("txtSubscriptionStartDateStr");

    //}
    //added by rohit
    protected void txt_Post_Held_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList dropDownList = sender as DropDownList;
        GridViewRow row = (GridViewRow)dropDownList.NamingContainer;

        string id = dropDownList.SelectedValue;
        if (id == "Other")
        {

            //GridViewRow row = (GridViewRow)ddl.NamingContainer;
            int rowIndex = row.RowIndex;
            // if you want to get the reference to the other DropDown in this row
            TextBox txt_Post_Held_other = (TextBox)row.FindControl("txt_Post_Held_other");
            txt_Post_Held_other.Visible = true;
        }
        else
        {
            TextBox txt_Post_Held_other = (TextBox)row.FindControl("txt_Post_Held_other");
            txt_Post_Held_other.Visible = false;
            txt_Post_Held_other.Text = "";
        }
    }
    //added by rohit

    protected void txtdesignation_SelectedIndexChanged(object sender, EventArgs e)
    {

        DropDownList dropDownList = sender as DropDownList;
        GridViewRow row = (GridViewRow)dropDownList.NamingContainer;

        string id = dropDownList.SelectedValue;
        if (id == "Other")
        {

            //GridViewRow row = (GridViewRow)ddl.NamingContainer;
            int rowIndex = row.RowIndex;
            // if you want to get the reference to the other DropDown in this row
            TextBox txtdesignationother = (TextBox)row.FindControl("txtdesignationother");
            txtdesignationother.Visible = true;
        }
        else
        {
            TextBox txtdesignationother = (TextBox)row.FindControl("txtdesignationother");
            txtdesignationother.Visible = false;
            txtdesignationother.Text = "";
        }
    }
}
//}