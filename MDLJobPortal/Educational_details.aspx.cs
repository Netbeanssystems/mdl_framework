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

public partial class MDLJobPortal2016_Educational_details : JobPortalUserSession
{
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

    #region Page load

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
                Session["id1"] = objdal.Decode(Request.QueryString["id"]);
				if (Session["reg_id"].ToString() == reg_id){
					if (Session["id1"] != null)
					{
						bindTabs();				
						bindJobTitle();
						BindEducationalStructure();
						BindDegreeTodropdown();
						BindPostGraduationTodropdown();
						FillGrade();
						FillEducationType();
						LoadData();
						
					}
				}
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
	
	protected override void OnLoad(EventArgs e){
		Page.Title="Educational Details :: Job Application :: MDL Job Portal :: Mazagon Dock Limited";
		base.OnLoad(e);
	}
		
    #endregion

    #region Page Load Bind Data

    protected void bindTabs()
    {
        try
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            //string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");

            string strStage = objdal.ExecScal("if exists (SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + ") begin SELECT Stage FROM " +
               "[dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " end else begin select 4 as Stage end");

            int Stage = Convert.ToInt32(strStage);

            ancPI.HRef = "job_application.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancEQ.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            if (Stage > 1)
            {
                ancWE.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
                liWE.Attributes["class"] = "completed";
            }
            if (Stage > 2)
            {
                ancPS.HRef = "Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liPS.Attributes["class"] = "completed";
            }
            if (Stage > 3)
            {
                ancUD.HRef = "DocumentUpload.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liUD.Attributes["class"] = "completed";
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

    private void BindEducationalStructure()
    {
        try
        {
            if (Session["id1"] != null)
            {
                string Job_Id = Session["id1"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //for education Qualification
                    string isSSC = ds.Tables[0].Rows[0]["isSSC"].ToString();
                    string isHSC = ds.Tables[0].Rows[0]["isHSC"].ToString();
                    string isGraduation = ds.Tables[0].Rows[0]["isGraduation"].ToString();
                    string isPostGraduation = ds.Tables[0].Rows[0]["isPostGraduation"].ToString();
                    string isDiploma = ds.Tables[0].Rows[0]["isDiploma"].ToString();

                    if (isSSC == "Y")
                    {
                        rfvSSCNameInstitute.Enabled = true;
                        rfvSSCDegree.Enabled = true;
                        rfvSSCYOP.Enabled = true;
                        rfvSSCPerc.Enabled = true;
                        rfvSSCGrade.Enabled = true;
                        rfvSSCType.Enabled = true;
                    }
                    if (isHSC == "Y")
                    {
                        rfvHSCNameInstitute.Enabled = true;
                        rfvHSCDegree.Enabled = true;
                        rfvHSCYOP.Enabled = true;
                        rfvHSCPerc.Enabled = true;
                        rfvHSCGrade.Enabled = true;
                        rfvHSCType.Enabled = true;
                    }
                    if (isGraduation == "Y")
                    {
                        rfvUGNameInstitute.Enabled = true;
                        rfvUGDegree.Enabled = true;
                        rfvUGSpec.Enabled = true;
                        rfvDegreeYOP.Enabled = true;
                        rfvUGPerc.Enabled = true;
                        rfvgraduationGrade.Enabled = true;
                        rfvGraduationType.Enabled = true;
                        hfIsDegree.Value = "Y";
                        rfvddlDegreeCourseDuration.Enabled = true;
                    }
                    if (isPostGraduation == "Y")
                    {
                        rfvPGNameInstitute.Enabled = true;
                        rfvPGDegree.Enabled = true;
                        rfvPGSpec.Enabled = true;
                        rfvPGYOP.Enabled = true;
                        rfvPGPerc.Enabled = true;
                        rfvPG_Grade.Enabled = true;
                        rfvPGType.Enabled = true;
                        hfIsPostGraduation.Value = "Y";
                        rfvddlPGCourseDuration.Enabled = true;

                    }
                    if (isDiploma == "Y")
                    {
                        rfvDiplomaNameInstitute.Enabled = true;
                        rfvdiplomaDegree.Enabled = true;
                        rfvdiplomaCourseDuration.Enabled = true;
                        rfvdiplomaYOP.Enabled = true;
                        rfvDiplomaPerc.Enabled = true;
                        rfvDiplomaGrade.Enabled = true;
                        rfvDiplomaType.Enabled = true;
                    }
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
            if (Session["id1"] != null)
            {
                string Job_Id = Session["id1"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Degree_ids = ds.Tables[0].Rows[0]["Degree_ids"].ToString();
                    DataSet ds1 = obj_JobUser.Get_Degree_ids_UG(Degree_ids);
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        ddlUGDegree.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in ds1.Tables[0].Rows)
                        {
                            ddlUGDegree.Items.Add(new ListItem(dr["Degree_name"].ToString(), dr["Id"].ToString()));
                        }
                    }
                    else
                    {
                        tr_graduation.Visible = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindPostGraduationTodropdown()
    {
        try
        {
            if (Session["id1"] != null)
            {
                //string Job_Id = "150";
                string Job_Id = Session["id1"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Degree_ids = ds.Tables[0].Rows[0]["Degree_ids"].ToString();
                    DataSet ds1 = obj_JobUser.Get_Degree_ids_PG(Degree_ids);
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        ddlPGDegree.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in ds1.Tables[0].Rows)
                        {
                            ddlPGDegree.Items.Add(new ListItem(dr["Degree_name"].ToString(), dr["Id"].ToString()));
                        }
                    }
                    else
                    {
                        tr_post_graduation.Visible = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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
                // ddl_companyType.Items.Clear();
                ddl_SSCGrade.Items.Add(new ListItem("Select", "0"));
                ddl_HSCGrade.Items.Add(new ListItem("Select", "0"));
                ddl_graduationGrade.Items.Add(new ListItem("Select", "0"));
                ddl_PG_Grade.Items.Add(new ListItem("Select", "0"));
                ddl_DiplomaGrade.Items.Add(new ListItem("Select", "0"));
                ddl_OtherGrade.Items.Add(new ListItem("Select", "0"));

                foreach (DataRow dr in dsGrade.Tables[0].Rows)
                {
                    ddl_SSCGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_HSCGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_PG_Grade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_DiplomaGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddl_OtherGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void FillEducationType()
    {
        try
        {
            DataSet dsEducationType = new DataSet();

            dsEducationType = obj_JobUser.GetEducation_Type();

            if (dsEducationType.Tables[0].Rows.Count > 0)
            {
                ddl_SSCType.Items.Add(new ListItem("Select", "0"));
                ddl_HSCType.Items.Add(new ListItem("Select", "0"));
                ddl_GraduationType.Items.Add(new ListItem("Select", "0"));
                ddl_PGType.Items.Add(new ListItem("Select", "0"));
                ddl_DiplomaType.Items.Add(new ListItem("Select", "0"));
                ddl_OtherType.Items.Add(new ListItem("Select", "0"));


                foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                {
                    ddl_SSCType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    ddl_HSCType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    ddl_GraduationType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    ddl_PGType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    ddl_DiplomaType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    ddl_OtherType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));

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
            dt.Columns.Add(new DataColumn("Company_Name", typeof(string)));//for DropDownList selected item  
            dt.Columns.Add(new DataColumn("Company_Address", typeof(string)));//for TextBox value 
            dt.Columns.Add(new DataColumn("Type_of_company", typeof(string)));//for TextBox value
            dt.Columns.Add(new DataColumn("Designation", typeof(string)));//for TextBox value
            dt.Columns.Add(new DataColumn("Working_From", typeof(string)));//for TextBox value
            dt.Columns.Add(new DataColumn("Working_till", typeof(string)));//for TextBox value
            dt.Columns.Add(new DataColumn("Duration", typeof(string)));//for TextBox value
            dt.Columns.Add(new DataColumn("Job_Profile", typeof(string)));//for TextBox value 
            dt.Columns.Add(new DataColumn("Turn_Over", typeof(string)));//for TextBox value


            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["IsCurrentEmp"] = string.Empty;
            dr["work_experienceID"] = string.Empty;
            dr["Company_Name"] = string.Empty;
            dr["Company_Address"] = string.Empty;
            dr["Type_of_company"] = string.Empty;
            dr["Designation"] = string.Empty;
            dr["Working_From"] = string.Empty;
            dr["Working_till"] = string.Empty;
            dr["Duration"] = string.Empty;
            dr["Job_Profile"] = string.Empty;
            dr["Turn_Over"] = string.Empty;

            dt.Rows.Add(dr);
            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable"] = dt;
            //Bind the Gridview 
            GvExperienceDetails.DataSource = dt;
            GvExperienceDetails.DataBind();

            DropDownList ddl_companyType = (DropDownList)GvExperienceDetails.Rows[0].Cells[3].FindControl("ddl_companyType");
            FillTypeofCompany(ddl_companyType);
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
            DataSet dsEdu_WorkExp = obj_JobUser.Get_Eduacational_And_ExperienceData(objdal.Decode(Request.QueryString["reg_id"].ToString()));

            #region Bind Educational Details

            if (dsEdu_WorkExp.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_pass_date"].ToString()))
                {
                    txtSSCYOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ssc_pass_date"].ToString();
                    string[] SSCYOP = txtSSCYOP.Text.Split('/');
                    if (SSCYOP[2].ToString() == "1900")
                    {
                        txtSSCYOP.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_perc"].ToString()))
                {
                    txtSSCPerc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ssc_perc"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_grade"].ToString()))
                {
                    if (ddl_SSCGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_grade"].ToString()) != null)
                    {
                        ddl_SSCGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_type_of_cource"].ToString()))
                {
                    if (ddl_SSCType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_type_of_cource"].ToString()) != null)
                    {
                        ddl_SSCType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ssc_type_of_cource"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_pass_date"].ToString()))
                {
                    txtHSCYOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["hsc_pass_date"].ToString();
                    string[] HSCYOP = txtHSCYOP.Text.Split('/');
                    if (HSCYOP[2].ToString() == "1900")
                    {
                        txtHSCYOP.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_perc"].ToString()))
                {
                    txtHSCPerc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["hsc_perc"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_grade"].ToString()))
                {
                    if (ddl_HSCGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_grade"].ToString()) != null)
                    {
                        ddl_HSCGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_type_of_cource"].ToString()))
                {
                    if (ddl_HSCType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_type_of_cource"].ToString()) != null)
                    {
                        ddl_HSCType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["hsc_type_of_cource"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_name"].ToString()))
                {
                    if (ddlUGDegree.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_name"].ToString()) != null)
                    {
                        ddlUGDegree.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_name"].ToString()).Selected = true;
                    }
                }
                GetUGDegreeSpecializations();
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_spe_name"].ToString()))
                {
                    if (ddlUGSpec.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_spe_name"].ToString()) != null)
                    {
                        ddlUGSpec.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_spe_name"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_pass_date"].ToString()))
                {
                    txtDegreeYOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["graduation_pass_date"].ToString();
                    string[] DegreeYOP = txtDegreeYOP.Text.Split('/');
                    if (DegreeYOP[2].ToString() == "1900")
                    {
                        txtDegreeYOP.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_perc"].ToString()))
                {
                    txtUGPerc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["graduation_perc"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_grade"].ToString()))
                {
                    if (ddl_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_grade"].ToString()) != null)
                    {
                        ddl_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_type_of_cource"].ToString()))
                {
                    if (ddl_GraduationType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_type_of_cource"].ToString()) != null)
                    {
                        ddl_GraduationType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_type_of_cource"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_name"].ToString()))
                {
                    if (ddlPGDegree.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_name"].ToString()) != null)
                    {
                        ddlPGDegree.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_name"].ToString()).Selected = true;
                    }
                }
                GetPGDegreeSpecializations();
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_spe_name"].ToString()))
                {
                    if (ddlPGSpec.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_spe_name"].ToString()) != null)
                    {
                        ddlPGSpec.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_spe_name"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_pass_date"].ToString()))
                {
                    txtPGYOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_pass_date"].ToString();
                    string[] PGYOP = txtPGYOP.Text.Split('/');
                    if (PGYOP[2].ToString() == "1900")
                    {
                        txtPGYOP.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_perc"].ToString()))
                {
                    txtPGPerc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_perc"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_grade"].ToString()))
                {
                    if (ddl_PG_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_grade"].ToString()) != null)
                    {
                        ddl_PG_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_type_of_cource"].ToString()))
                {
                    if (ddl_PGType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_type_of_cource"].ToString()) != null)
                    {
                        ddl_PGType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_type_of_cource"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["academic_info"].ToString()))
                {
                    txt_edu_otherinfo.Text = dsEdu_WorkExp.Tables[0].Rows[0]["academic_info"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_cource_name"].ToString()))
                {
                    txtOthersexam.Text = dsEdu_WorkExp.Tables[0].Rows[0]["other_cource_name"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_degree_name"].ToString()))
                {
                    txtOthersDegree.Text = dsEdu_WorkExp.Tables[0].Rows[0]["other_degree_name"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_specialization_name"].ToString()))
                {
                    txtOthersSpec.Text = dsEdu_WorkExp.Tables[0].Rows[0]["other_specialization_name"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_cource_duration"].ToString()))
                {
                    ddlOthersCourseDuration.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["other_cource_duration"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_pass_date"].ToString()))
                {
                    txtOthersYOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["other_pass_date"].ToString();

                    string[] OtherYOP = txtOthersYOP.Text.Split('/');
                    if (OtherYOP[2].ToString() == "1900")
                    {
                        txtOthersYOP.Text = "";
                    }

                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_perc"].ToString()))
                {
                    txtOther_perc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["other_perc"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_grade"].ToString()))
                {
                    if (ddl_OtherGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["other_grade"].ToString()) != null)
                    {
                        ddl_OtherGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["other_grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["other_type_of_cource"].ToString()))
                {
                    if (ddl_OtherType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["other_type_of_cource"].ToString()) != null)
                    {
                        ddl_OtherType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["other_type_of_cource"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_InstituteName"].ToString()))
                {
                    txtSSCNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_InstituteName"].ToString()))
                {
                    txtHSCNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["UG_InstituteName"].ToString()))
                {
                    txtUGNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["UG_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["PG_InstituteName"].ToString()))
                {
                    txtPGNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["PG_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_InstituteName"].ToString()))
                {
                    txtDiplomaNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_InstituteName"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_InstituteName"].ToString()))
                {
                    txtOtherNameInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_InstituteName"].ToString();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_name"].ToString()))
                {
                    txt_diplomaDegree.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_name"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Duration"].ToString()))
                {
                    ddldiplomaCourseDuration.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Duration"].ToString()).Selected = true;
                }
                //
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_Duration"].ToString()))
                {
                    ddlDegreeCourseDuration.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["graduation_Duration"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_duration"].ToString()))
                {
                    ddlPGCourseDuration.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["post_graduation_duration"].ToString()).Selected = true;
                }
                //
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_pass_date"].ToString()))
                {
                    txtdiplomaYOP.Text = dsEdu_WorkExp.Tables[0].Rows[0]["diploma_pass_date"].ToString();
                    string[] DiplomaYOP = txtdiplomaYOP.Text.Split('/');
                    if (DiplomaYOP[2].ToString() == "1900")
                    {
                        txtdiplomaYOP.Text = "";
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_perc"].ToString()))
                {
                    txtDiplomaPerc.Text = dsEdu_WorkExp.Tables[0].Rows[0]["diploma_perc"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_grade"].ToString()))
                {
                    if (ddl_DiplomaGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_grade"].ToString()) != null)
                    {
                        ddl_DiplomaGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_type_of_cource"].ToString()))
                {
                    if (ddl_DiplomaType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_type_of_cource"].ToString()) != null)
                    {
                        ddl_DiplomaType.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["diploma_type_of_cource"].ToString()).Selected = true;
                    }
                }
            }

            #endregion

            #region Bind Work Experience Details

            if (dsEdu_WorkExp.Tables[1].Rows.Count > 0)
            {
                lblTotalDuration.Text = dsEdu_WorkExp.Tables[1].Rows[0]["Total_Duration"].ToString();
                lblAllExperienceDuration.Text = dsEdu_WorkExp.Tables[1].Rows[0]["All_ExperienceDuration"].ToString();
                GvExperienceDetails.DataSource = dsEdu_WorkExp.Tables[1];
                GvExperienceDetails.DataBind();
                for (int i = 0; i < dsEdu_WorkExp.Tables[1].Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[1].Rows[i]["Type_of_company"].ToString()))
                    {
                        DropDownList ddl_companyType = (DropDownList)GvExperienceDetails.Rows[i].Cells[2].FindControl("ddl_companyType");
                        Label lblTurnOverType = (Label)GvExperienceDetails.Rows[i].Cells[9].FindControl("lblTurnOverType");
                        FillTypeofCompany(ddl_companyType);
                        ddl_companyType.Items.FindByValue(dsEdu_WorkExp.Tables[1].Rows[i]["Type_of_company"].ToString()).Selected = true;

                        if (ddl_companyType.SelectedValue.ToString() == "1")
                        {
                            lblTurnOverType.Text = "Enter Turnover";
                        }
                        if (ddl_companyType.SelectedValue.ToString() == "2" || ddl_companyType.SelectedValue.ToString() == "4")
                        {
                            lblTurnOverType.Text = "Enter Pay Scale";
                        }
                        if (ddl_companyType.SelectedValue.ToString() == "3" || ddl_companyType.SelectedValue.ToString() == "5")
                        {
                            lblTurnOverType.Text = "Enter Duration of contract ( In Years )";
                        }
                    }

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
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Button Click Events

    protected void IbtnRemove_Click(object sender, ImageClickEventArgs e)
    {
      //  try
      //  {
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
                string str = obj_JobUser.UpdateWork_ExperienceDeleteStatus(index[1].ToString());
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
            CheckWorkExperienceEligibility();
       // }
        //catch (Exception ex)
       // {
       //     showError(ex.ToString());
       // }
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

    protected void btn_PreviousJob_Click(object sender, EventArgs e)
    {
        Response.Redirect("job_application.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
    }

    protected void btnSaveEducation_Click(object sender, EventArgs e)
    {
        try
        {
            string EducationExperience = CheckEducationPercentageEligibility();

            if (Page.IsValid)
            {
                Session["reg_id"] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                if (Session["reg_id"] != null)
                {
                    object[] insertdata = InsertData();
                    string succcess = obj_JobUser.Insert_Eduacational_And_ExperienceData(insertdata);
                    if (succcess != "0")
                    {
                        string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                        string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                        if (EducationExperience == "false")
                        {
                            int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_Job_Applicants] SET Stage=1 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                            LoadData();
                            divEducationExperience.Visible = true;
                            divWorkExperience.Visible = false;
                            liEQ.Attributes["class"] = "active";
                            liWE.Attributes["class"] = "";
                            ancWE.HRef = "";
                        }
                        else
                        {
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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPreviousEdu_Click(object sender, EventArgs e)
    {
        LoadData();
        divEducationExperience.Visible = true;
        divWorkExperience.Visible = false;
        liEQ.Attributes["class"] = "active";
        liWE.Attributes["class"] = "completed";
    }

    protected void btnSaveWorkExp_Click(object sender, EventArgs e)
    {
      //  try
        //{
            string WorkExperience = CheckWorkExperienceEligibility();

            if (Page.IsValid)
            {
                Session["reg_id"] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                if (Session["reg_id"] != null)
                {
                    object[] insertdata = InsertData();
                    string succcess = obj_JobUser.Insert_Eduacational_And_ExperienceData(insertdata);
                    if (succcess != "0")
                    {
                        string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                        string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                        if (WorkExperience == "false")
                        {
                            int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_Job_Applicants] SET Stage=2 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                            LoadData();
                            divEducationExperience.Visible = false;
                            divWorkExperience.Visible = true;
                            liWE.Attributes["class"] = "active";
                            liPS.Attributes["class"] = "";
                            ancPS.HRef = "";
                        }
                        else
                        {
                            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                            int Stage = Convert.ToInt32(strStage);

                            if (Stage > 3)
                            {
                            }
                            else
                            {
                                int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_Job_Applicants] SET Stage=3 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                            }

                            Response.Redirect("Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                        }
                    }
                }
            }
       // }
       // catch (Exception ex)
       // {
      //      showError(ex.ToString());
      //  }
    }

    private object[] InsertData()
    {
        object[] insertdata = new object[50];

        insertdata[0] = Session["reg_id"].ToString();

        if (ddlUGDegree.SelectedValue.ToString() != "0")
        {
            insertdata[1] = ddlUGDegree.SelectedValue.ToString();
        }
        else
        {
            insertdata[1] = DBNull.Value;
        }

        if (ddlPGDegree.SelectedValue.ToString() != "0")
        {
            insertdata[2] = ddlPGDegree.SelectedValue.ToString();
        }
        else
        {
            insertdata[2] = DBNull.Value;
        }

        if (ddlUGSpec.SelectedValue.ToString() != "0")
        {

            insertdata[3] = ddlUGSpec.SelectedValue.ToString();
        }
        else
        {
            insertdata[3] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_diplomaDegree.Text.ToString()))
        {
            insertdata[4] = txt_diplomaDegree.Text.ToString();
        }
        else
        {
            insertdata[4] = DBNull.Value;
        }

        if (ddlPGSpec.SelectedValue.ToString() != "0")
        {
            insertdata[5] = ddlPGSpec.SelectedValue.ToString();
        }
        else
        {
            insertdata[5] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSCYOP.Text.ToString()))
        {
            insertdata[6] = objdal.DateConvert(txtSSCYOP.Text.ToString());
        }
        else
        {
            insertdata[6] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSCYOP.Text.ToString()))
        {

            insertdata[7] = objdal.DateConvert(txtHSCYOP.Text.ToString());
        }
        else
        {
            insertdata[7] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtDegreeYOP.Text.ToString()))
        {

            insertdata[8] = objdal.DateConvert(txtDegreeYOP.Text.ToString());
        }
        else
        {
            insertdata[8] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtPGYOP.Text.ToString()))
        {

            insertdata[9] = objdal.DateConvert(txtPGYOP.Text.ToString());
        }
        else
        {
            insertdata[9] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtdiplomaYOP.Text.ToString()))
        {
            insertdata[10] = objdal.DateConvert(txtdiplomaYOP.Text.ToString());
        }
        else
        {
            insertdata[10] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSCPerc.Text.ToString()))
        {
            insertdata[11] = txtSSCPerc.Text.ToString();
        }
        else
        {
            insertdata[11] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSCPerc.Text.ToString()))
        {

            insertdata[12] = txtHSCPerc.Text.ToString();
        }
        else
        {
            insertdata[12] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtUGPerc.Text.ToString()))
        {
            insertdata[13] = txtUGPerc.Text.ToString();
        }
        else
        {
            insertdata[13] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtPGPerc.Text.ToString()))
        {
            insertdata[14] = txtPGPerc.Text.ToString();
        }
        else
        {
            insertdata[14] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtDiplomaPerc.Text.ToString()))
        {
            insertdata[15] = txtDiplomaPerc.Text.ToString();
        }
        else
        {
            insertdata[15] = DBNull.Value;
        }

        if (ddl_SSCGrade.SelectedValue.ToString() != "0")
        {
            insertdata[16] = ddl_SSCGrade.SelectedValue.ToString();
        }
        else
        {
            insertdata[16] = DBNull.Value;
        }

        if (ddl_HSCGrade.SelectedValue.ToString() != "0")
        {
            insertdata[17] = ddl_HSCGrade.SelectedValue.ToString();
        }
        else
        {
            insertdata[17] = DBNull.Value;
        }

        if (ddl_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[18] = ddl_graduationGrade.SelectedValue.ToString();
        }
        else
        {
            insertdata[18] = DBNull.Value;
        }

        if (ddl_PG_Grade.SelectedValue.ToString() != "0")
        {
            insertdata[19] = ddl_PG_Grade.SelectedValue.ToString();
        }
        else
        {
            insertdata[19] = DBNull.Value;
        }

        if (ddl_DiplomaGrade.SelectedValue.ToString() != "0")
        {
            insertdata[20] = ddl_DiplomaGrade.SelectedValue.ToString();
        }
        else
        {
            insertdata[20] = DBNull.Value;
        }

        if (ddl_SSCType.SelectedValue.ToString() != "0")
        {
            insertdata[21] = ddl_SSCType.SelectedValue.ToString();
        }
        else
        {
            insertdata[21] = DBNull.Value;
        }

        if (ddl_HSCType.SelectedValue.ToString() != "0")
        {
            insertdata[22] = ddl_HSCType.SelectedValue.ToString();
        }
        else
        {
            insertdata[22] = DBNull.Value;
        }

        if (ddl_GraduationType.SelectedValue.ToString() != "0")
        {

            insertdata[23] = ddl_GraduationType.SelectedValue.ToString();
        }
        else
        {
            insertdata[23] = DBNull.Value;
        }

        if (ddl_PGType.SelectedValue.ToString() != "0")
        {
            insertdata[24] = ddl_PGType.SelectedValue.ToString();
        }
        else
        {
            insertdata[24] = DBNull.Value;
        }

        if (ddl_DiplomaType.SelectedValue.ToString() != "0")
        {
            insertdata[25] = ddl_DiplomaType.SelectedValue.ToString();
        }
        else
        {
            insertdata[25] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_edu_otherinfo.Text.ToString()))
        {
            insertdata[26] = txt_edu_otherinfo.Text.ToString();
        }
        else
        {
            insertdata[26] = DBNull.Value;
        }

        insertdata[27] = IpAddress();

        #region Work_Experience Start
        HttpFileCollection Dhfc = Request.Files;

        Random objrandomDynamic = new Random();
        string Work_Experience_XMLDynamic = "<ROOT>";
        string IsCurrentEmployee = "";

        for (int Index = 0; Index < GvExperienceDetails.Rows.Count; Index++)
        {
            IsCurrentEmployee = "";
            TextBox txt_company_name = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_company_name");
            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_From");
            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_To");
            if (!string.IsNullOrEmpty(txt_company_name.Text.ToString()) && !string.IsNullOrEmpty(txt_From.Text.ToString()) && !string.IsNullOrEmpty(txt_To.Text.ToString()))
            {
                CheckBox chkIsCurEmp = (CheckBox)GvExperienceDetails.Rows[Index].FindControl("chkIsCurEmp");
                Label lblwork_experienceID = (Label)GvExperienceDetails.Rows[Index].FindControl("lblwork_experienceID");
                TextBox txt_company_Address = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_company_Address");
                TextBox txt_designation = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_designation");
                DropDownList ddl_companyType = (DropDownList)GvExperienceDetails.Rows[Index].FindControl("ddl_companyType");
                //TextBox txt_period = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_period");
                Label lbl_period = (Label)GvExperienceDetails.Rows[Index].FindControl("lbl_period");

                TextBox txt_job_profile = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_job_profile");
                TextBox txt_turn_Over = (TextBox)GvExperienceDetails.Rows[Index].FindControl("txt_turn_Over");
                DateTime dt = DateTime.Now;
                int mil = dt.Millisecond;
                string fname = objrandomDynamic.Next(1000).ToString() + dt.Millisecond.ToString();
                fname += dt.ToString().Replace("/", "");
                fname = fname.ToString().Replace(":", "");
                fname = fname.ToString().Replace(" ", "");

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
                    Work_Experience_XMLDynamic += "<Work_Experience work_experienceID='" + lblwork_experienceID.Text + "' IsCurrentEmp='" + IsCurrentEmployee.ToString() + "' Company_Name='" + RemoveSpecialChars(txt_company_name.Text.Replace("'", "")).Trim() + "' Company_Address='" + RemoveSpecialChars(txt_company_Address.Text.Replace("'", "")).Trim() + "' Type_of_company='" + ddl_companyType.SelectedValue.ToString() + "' Designation='" + RemoveSpecialChars(txt_designation.Text.Replace("'", "")).Trim() + "' Working_From='" + objdal.DateConvert(txt_From.Text).Replace("'", "") + "' Working_till='" + objdal.DateConvert(txt_To.Text).Replace("'", "") + "' Duration='" + lbl_period.Text.Replace("'", "") + "' Job_Profile='" + RemoveSpecialChars(txt_job_profile.Text.Replace("'", "")).Trim() + "' Turn_Over='" + RemoveSpecialChars(txt_turn_Over.Text.Replace("'", "")).Trim() + "' Total_Duration='" + lblTotalDuration.Text.ToString().Replace("'", "") + "' All_ExperienceDuration='" + lblAllExperienceDuration.Text.ToString().Replace("'", "") + "' ></Work_Experience>";
                }
                else
                {
                    Work_Experience_XMLDynamic += "<Work_Experience  IsCurrentEmp='" + IsCurrentEmployee.ToString() + "' Company_Name='" + RemoveSpecialChars(txt_company_name.Text.Replace("'", "")).Trim() + "' Company_Address='" + RemoveSpecialChars(txt_company_Address.Text.Replace("'", "")).Trim() + "' Type_of_company='" + ddl_companyType.SelectedValue.ToString() + "' Designation='" + RemoveSpecialChars(txt_designation.Text.Replace("'", "")).Trim() + "' Working_From='" + objdal.DateConvert(txt_From.Text).Replace("'", "") + "' Working_till='" + objdal.DateConvert(txt_To.Text).Replace("'", "") + "' Duration='" + lbl_period.Text.Replace("'", "") + "' Job_Profile='" + RemoveSpecialChars(txt_job_profile.Text.Replace("'", "")).Trim() + "' Turn_Over='" + RemoveSpecialChars(txt_turn_Over.Text.Replace("'", "")).Trim() + "' Total_Duration='" + lblTotalDuration.Text.ToString().Replace("'", "") + "' All_ExperienceDuration='" + lblAllExperienceDuration.Text.ToString().Replace("'", "") + "' ></Work_Experience>";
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
            insertdata[28] = Work_Experience_XMLDynamic.Replace("&", "and");
        }
        else
        {
            insertdata[28] = "";
        }


        insertdata[29] = IpAddress();

        if (!string.IsNullOrEmpty(txtOthersexam.Text.ToString()))
        {
            insertdata[30] = txtOthersexam.Text.ToString();
        }
        else
        {
            insertdata[30] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtOthersDegree.Text.ToString()))
        {
            insertdata[31] = txtOthersDegree.Text.ToString();
        }
        else
        {
            insertdata[31] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtOthersSpec.Text.ToString()))
        {
            insertdata[32] = txtOthersSpec.Text.ToString();
        }
        else
        {
            insertdata[32] = DBNull.Value;
        }
        if (ddlOthersCourseDuration.SelectedIndex > 0)
        {
            insertdata[33] = ddlOthersCourseDuration.SelectedValue.ToString();
        }
        else
        {
            insertdata[33] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtOthersYOP.Text.ToString()))
        {
            insertdata[34] = objdal.DateConvert(txtOthersYOP.Text.ToString());
        }
        else
        {
            insertdata[34] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtOther_perc.Text.ToString()))
        {
            insertdata[35] = txtOther_perc.Text.ToString();
        }
        else
        {
            insertdata[35] = DBNull.Value;
        }
        if (ddl_OtherGrade.SelectedValue.ToString() != "0")
        {
            insertdata[36] = ddl_OtherGrade.SelectedValue.ToString();
        }
        else
        {
            insertdata[36] = DBNull.Value;
        }
        if (ddl_OtherType.SelectedValue.ToString() != "0")
        {
            insertdata[37] = ddl_OtherType.SelectedValue.ToString();
        }
        else
        {
            insertdata[37] = DBNull.Value;
        }
        insertdata[38] = objdal.Decode(Request.QueryString["id"]);

        if (!string.IsNullOrEmpty(txtSSCNameInstitute.Text.ToString()))
        {
            insertdata[39] = txtSSCNameInstitute.Text.ToString();
        }
        else
        {
            insertdata[39] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtHSCNameInstitute.Text.ToString()))
        {
            insertdata[40] = txtHSCNameInstitute.Text.ToString();
        }
        else
        {
            insertdata[40] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtUGNameInstitute.Text.ToString()))
        {
            insertdata[41] = txtUGNameInstitute.Text.ToString();
        }
        else
        {
            insertdata[41] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtPGNameInstitute.Text.ToString()))
        {
            insertdata[42] = txtPGNameInstitute.Text.ToString();
        }
        else
        {
            insertdata[42] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtDiplomaNameInstitute.Text.ToString()))
        {
            insertdata[43] = txtDiplomaNameInstitute.Text.ToString();
        }
        else
        {
            insertdata[43] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtOtherNameInstitute.Text.ToString()))
        {
            insertdata[44] = txtOtherNameInstitute.Text.ToString();
        }
        else
        {
            insertdata[44] = DBNull.Value;
        }

        if (ddldiplomaCourseDuration.SelectedIndex > 0)
        {
            insertdata[45] = ddldiplomaCourseDuration.SelectedValue.ToString();
        }
        else
        {
            insertdata[45] = DBNull.Value;
        }
        if (chkFresher.Checked)
        {
            insertdata[46] = "Y";
        }
        else
        {
            insertdata[46] = "N";
        }

        //
        if (ddlDegreeCourseDuration.SelectedIndex > 0)
        {
            insertdata[47] = ddlDegreeCourseDuration.SelectedValue.ToString();
        }
        else
        {
            insertdata[47] = DBNull.Value;
        }
        if (ddlPGCourseDuration.SelectedIndex > 0)
        {
            insertdata[48] = ddlPGCourseDuration.SelectedValue.ToString();
        }
        else
        {
            insertdata[48] = DBNull.Value;
        }
        //

        return insertdata;
    }

    #endregion

    #region IndexChangedEvents

    protected void ddlUGDegree_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Session["id1"] != null)
            {
                GetUGDegreeSpecializations();
                string Job_Id = Session["id1"].ToString();
                DataSet ds = objdal.ExecDataSet("select * from dbo_mdl.tbl_courseModeAgainstDegreeId where JobId='" + Job_Id.ToString() + "' and DegreeId='" + ddlUGDegree.SelectedValue.ToString() + "' ");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddl_GraduationType.Items.Clear();
                    DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducationType where ID IN (" + ds.Tables[0].Rows[0]["mode"].ToString() + ")");
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddl_GraduationType.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddl_GraduationType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                        }
                    }
                }
                else
                {
                    ddl_GraduationType.Items.Clear();
                    DataSet dsEducationType = new DataSet();
                    dsEducationType = obj_JobUser.GetEducation_Type();
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddl_GraduationType.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddl_GraduationType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                        }
                    }
                }

                DataSet dsDuration = objdal.ExecDataSet("select Duration from dbo_mdl.tbl_courseDurationAgainstDegreeId where JobId='" + Job_Id.ToString() + "' and DegreeId='" + ddlUGDegree.SelectedValue.ToString() + "' ");
                if (dsDuration.Tables[0].Rows.Count > 0)
                {
                    ddlDegreeCourseDuration.Items.Clear();
                    ddlDegreeCourseDuration.Items.Add(new ListItem("select", "0"));
                    string parameters = dsDuration.Tables[0].Rows[0]["Duration"].ToString();
                    string[] parameter = parameters.Split(',');
                    for (int i = 0; i < parameter.Length; i++)
                    {
                        parameter[i] = parameter[i].Trim();
                        ddlDegreeCourseDuration.Items.Add(new ListItem(parameter[i].ToString(), parameter[i].ToString()));
                    }
                }

            }
            txtUGPerc.Text = "";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlPGDegree_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            GetPGDegreeSpecializations();
            string Job_Id = Session["id1"].ToString();
            DataSet ds = objdal.ExecDataSet("select * from dbo_mdl.tbl_courseModeAgainstDegreeId where JobId='" + Job_Id.ToString() + "' and DegreeId='" + ddlPGDegree.SelectedValue.ToString() + "' ");
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_PGType.Items.Clear();
                DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducationType where ID IN (" + ds.Tables[0].Rows[0]["mode"].ToString() + ")");
                if (dsEducationType.Tables[0].Rows.Count > 0)
                {
                    ddl_PGType.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                    {
                        ddl_PGType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    }
                }
            }
            else
            {
                ddl_PGType.Items.Clear();
                DataSet dsEducationType = new DataSet();
                dsEducationType = obj_JobUser.GetEducation_Type();
                if (dsEducationType.Tables[0].Rows.Count > 0)
                {
                    ddl_PGType.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                    {
                        ddl_PGType.Items.Add(new ListItem(dr["Education_Type"].ToString(), dr["ID"].ToString()));
                    }
                }
            }

            DataSet dsDuration = objdal.ExecDataSet("select Duration from dbo_mdl.tbl_courseDurationAgainstDegreeId where JobId='" + Job_Id.ToString() + "' and DegreeId='" + ddlPGDegree.SelectedValue.ToString() + "' ");
            if (dsDuration.Tables[0].Rows.Count > 0)
            {
                ddlPGCourseDuration.Items.Clear();
                ddlPGCourseDuration.Items.Add(new ListItem("select", "0"));
                string parameters = dsDuration.Tables[0].Rows[0]["Duration"].ToString();
                string[] parameter = parameters.Split(',');
                for (int i = 0; i < parameter.Length; i++)
                {
                    parameter[i] = parameter[i].Trim();
                    ddlPGCourseDuration.Items.Add(new ListItem(parameter[i].ToString(), parameter[i].ToString()));
                }
            }

            txtPGPerc.Text = "";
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
                int TotalMonth = ((Totaldays % 365) / 30);
                int RemainingDays = ((Totaldays % 365) % 30);
                lbl_period.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
            }
            chkIsCurEmp.Focus();
            CalculateTotalExperience();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_companyType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList thisDropdownlist = (DropDownList)sender;
            GridViewRow currentRow = (GridViewRow)thisDropdownlist.Parent.Parent;
            DropDownList ddl_companyType = (DropDownList)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("ddl_companyType");
            Label lblTurnOverType = (Label)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("lblTurnOverType");

            if (ddl_companyType.SelectedValue.ToString() == "1")
            {
                lblTurnOverType.Text = "Enter Turnover";
            }
            if (ddl_companyType.SelectedValue.ToString() == "2" || ddl_companyType.SelectedValue.ToString() == "4")
            {
                lblTurnOverType.Text = "Enter Pay Scale";
            }
            if (ddl_companyType.SelectedValue.ToString() == "3" || ddl_companyType.SelectedValue.ToString() == "5")
            {
                lblTurnOverType.Text = "Enter Duration of contract ( In Years )";
            }
            ddl_companyType.Focus();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkFresher_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkFresher.Checked)
            {
                GvExperienceDetails.Visible = false;
                lblTotalDuration.Visible = false;
                lblAllExperienceDuration.Visible = false;
                lblFresher.Visible = true;
                DataSet dsWork = objdal.ExecDataSet("select * from dbo_mdl.tbl_Work_Experience where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsWork.Tables[0].Rows.Count > 0)
                {
                    int TotalYears = 0;
                    int TotalMonth = 0;
                    int RemainingDays = 0;
                    lblTotalDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
                    lblAllExperienceDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
                    string TotalExperience = "UPDATE dbo_mdl.tbl_Work_Experience SET Total_Duration='" + lblTotalDuration.Text.ToString() + "', All_ExperienceDuration='" + lblAllExperienceDuration.Text.ToString() + "', Status='BLK', Del_sts='Y' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int TotalDuration = objdal.ExecNonQuery(TotalExperience.ToString());
                }
                DataSet dsEducation = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducatinalQualification where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsEducation.Tables[0].Rows.Count > 0)
                {
                    string strFresher = "UPDATE dbo_mdl.tbl_EducatinalQualification SET IsFresher='Y' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int Fresher = objdal.ExecNonQuery(strFresher.ToString());
                }
                LoadData();
            }
            else
            {
                GvExperienceDetails.Visible = true;
                lblTotalDuration.Visible = true;
                lblAllExperienceDuration.Visible = true;
                lblFresher.Visible = false;
                DataSet dsEducation = objdal.ExecDataSet("select * from dbo_mdl.tbl_EducatinalQualification where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ");
                if (dsEducation.Tables[0].Rows.Count > 0)
                {
                    string strFresher = "UPDATE dbo_mdl.tbl_EducatinalQualification SET IsFresher='N' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
                    int Fresher = objdal.ExecNonQuery(strFresher.ToString());
                }
                LoadData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Text Changed Events and Work Experience

    protected void txt_From_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox thisTextBox = (TextBox)sender;
            GridViewRow currentRow = (GridViewRow)thisTextBox.Parent.Parent;
            TextBox txt_From = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_From") as TextBox;
            TextBox txt_To = (TextBox)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("txt_To") as TextBox;
            Label lbl_period = (Label)GvExperienceDetails.Rows[currentRow.RowIndex].FindControl("lbl_period") as Label;

            #region Check Here Selected date not between existing experience period
            int current = currentRow.RowIndex;
            for (int i = 0; i < GvExperienceDetails.Rows.Count; i++)
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                TextBox fromdate_text = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_From");
                TextBox todate_text = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_To");
                if (!string.IsNullOrEmpty(fromdate_text.Text) && !string.IsNullOrEmpty(todate_text.Text))
                {
                    DateTime compfromdate = DateTime.ParseExact(fromdate_text.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime comptodate = DateTime.ParseExact(todate_text.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    if (current != i)
                    {
                        if (fromdate >= compfromdate && fromdate <= comptodate)
                        {
                            txt_From.Text = "";
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('From Date can not be select between existing period');", true);
                            return;
                        }
                    }
                }
            }
            #endregion

            #region check here From date must be less than To date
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
            #endregion

            #region Check Here Calculate Work experience/Total Work Experience/Eligibility
            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                int day = 0;
                int Totalday = Convert.ToInt32(total_exp_day(fromdate, todate, day));
                int Totaldays = Convert.ToInt32(Totalday);
                int TotalYears = (Totaldays / 365);
                int TotalMonth = ((Totaldays % 365) / 30);
                int RemainingDays = ((Totaldays % 365) % 30);
                lbl_period.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";

                CalculateTotalExperience();
            }
            #endregion

            CheckWorkExperienceEligibility();

            txt_From.Focus();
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

            #region Check Here Selected date not between existing experience period
            int current = currentRow.RowIndex;
            for (int i = 0; i < GvExperienceDetails.Rows.Count; i++)
            {
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                TextBox fromdate_text = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_From");
                TextBox todate_text = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_To");
                if (!string.IsNullOrEmpty(fromdate_text.Text) && !string.IsNullOrEmpty(todate_text.Text))
                {
                    DateTime compfromdate = DateTime.ParseExact(fromdate_text.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime comptodate = DateTime.ParseExact(todate_text.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    if (current != i)
                    {
                        if (todate >= compfromdate && todate <= comptodate)
                        {
                            txt_To.Text = "";
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('To Date can not be select between existing period');", true);
                            return;
                        }
                    }
                }
            }
            #endregion

            #region check here To Date must be greater than From date
            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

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
            #endregion

            #region Check Here Calculate Work experience/Total Work Experience/Eligibility
            if (!string.IsNullOrEmpty(txt_From.Text) && !string.IsNullOrEmpty(txt_To.Text))
            {
                DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                int years = todate.Year - fromdate.Year;
                int months = todate.Month - fromdate.Month;
                int days = todate.Day - fromdate.Day;

                if (days < 0)
                {
                    months--;
                    days += DateTime.DaysInMonth(fromdate.Year, fromdate.Month);
                }

                if (months < 0)
                {
                    years--;
                    months += 12;
                }

                string periodText = $"{years} Years {months} Months {days} Days";
                lbl_period.Text = periodText;
                //DateTime fromdate = DateTime.ParseExact(txt_From.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //DateTime todate = DateTime.ParseExact(txt_To.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                //int day = 0;
                //int Totalday = Convert.ToInt32(total_exp_day(fromdate, todate, day));
                //int Totaldays = Convert.ToInt32(Totalday);
                //int TotalYears = (Totaldays / 365);
                //int TotalMonth = ((Totaldays % 365) / 30);
                //int RemainingDays = ((Totaldays % 365) % 30);
                //lbl_period.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";

                CalculateTotalExperience();
            }
            #endregion

            CheckWorkExperienceEligibility();

            txt_To.Focus();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void CalculateTotalExperience()
    {
        try
        {
            int dayid = 0;
            int day = 0;
            int Totalday = 0;
            int Alldayid = 0;

            string DegreeYOP = "";
            string PGYOP = "";

            #region Select Experience Reckon From and Experience Reckon To Date
            DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
            string ExpReckonFrom = "", PassingFromDate = "", Experience_reckon_on = "";
            if (dsExperienceComp.Tables[0].Rows.Count > 0)
            {
                string date = dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString(); //added by akash 24/08/2023
                hdndate.Value = DateTime.Parse(date).ToString("yyyy-MM-dd"); ; //added by akash 24/08/2023
                //hdndate.Value= hdndate; //added by akash 24/08/2023
                if (!string.IsNullOrEmpty(dsExperienceComp.Tables[0].Rows[0]["ExpReckonedFrom"].ToString()))
                {
                    string[] ExpReckonId = dsExperienceComp.Tables[0].Rows[0]["ExpReckonedFrom"].ToString().Split(',');

                    for (int j = 0; j < ExpReckonId.Length; j++)
                    {
                        ExpReckonId[j] = ExpReckonId[j].TrimEnd(',');
                        DataSet ds = objdal.ExecDataSet("select Degree_type from dbo_mdl.tbl_degree where Id='" + ExpReckonId[j].ToString() + "' ");
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (ds.Tables[0].Rows[0]["Degree_type"].ToString().Trim() == "P")
                            {
                                if (ddlPGDegree.SelectedValue == ExpReckonId[j].ToString())
                                {
                                    ExpReckonFrom = "Post_Graduate";
                                    if (!string.IsNullOrEmpty(txtPGYOP.Text.ToString()))
                                    {
                                        PGYOP = txtPGYOP.Text.ToString();
                                    }
                                }
                            }
                            if (string.IsNullOrEmpty(ExpReckonFrom.ToString()) && ds.Tables[0].Rows[0]["Degree_type"].ToString().Trim() == "U")
                            {
                                if (ddlUGDegree.SelectedValue == ExpReckonId[j].ToString())
                                {
                                    ExpReckonFrom = "Graduate";
                                    if (!string.IsNullOrEmpty(txtDegreeYOP.Text.ToString()))
                                    {
                                        DegreeYOP = txtDegreeYOP.Text.ToString();
                                    }
                                }
                            }
                            //added by sagar
                            if (ds.Tables[0].Rows[0]["Degree_type"].ToString().Trim() == "U")
                            {
                                if (ddlUGDegree.SelectedValue == ExpReckonId[j].ToString())
                                {
                                    if (!string.IsNullOrEmpty(txtDegreeYOP.Text.ToString()))
                                    {
                                        DegreeYOP = txtDegreeYOP.Text.ToString();
                                    }
                                }
                            }
                            // 
                        }
                    }
                    if (!string.IsNullOrEmpty(dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()))
                    {
                        Experience_reckon_on = dsExperienceComp.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString();
                    }
                }
            }
            if (!string.IsNullOrEmpty(ExpReckonFrom.ToString()))
            {
                if (DegreeYOP != "" && PGYOP != "")
                {
                    DateTime Date_DegreeYOP = DateTime.ParseExact(DegreeYOP, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime Date_PGYOP = DateTime.ParseExact(PGYOP, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    if (Date_DegreeYOP >= Date_PGYOP)
                    {
                        PassingFromDate = DegreeYOP;
                    }
                    else
                    {
                        PassingFromDate = PGYOP;
                    }
                }
                else
                {
                    if (ExpReckonFrom.ToString() == "Post_Graduate")
                    {
                        if (!string.IsNullOrEmpty(txtPGYOP.Text.ToString()))
                        {
                            PassingFromDate = txtPGYOP.Text.ToString().Trim();
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(txtDegreeYOP.Text.ToString()))
                        {
                            PassingFromDate = txtDegreeYOP.Text.ToString().Trim();
                        }
                    }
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

                    if (!string.IsNullOrEmpty(PassingFromDate.ToString()))
                    {
                        DateTime PassingFrom = DateTime.ParseExact(PassingFromDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        if (fromdateTotal < PassingFrom)
                        {
                            fromdateTotal = PassingFrom;
                        }
                    }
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
                int TotalMonth = ((Totaldays % 365) / 30);
                int RemainingDays = ((Totaldays % 365) % 30);
                if (TotalMonth == 12)
                {
                    TotalYears = TotalYears + 1;
                    TotalMonth = 0;
                }
                lblTotalDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
            }
            else
            {
                int TotalYears = 0;
                int TotalMonth = 0;
                int RemainingDays = 0;
                lblTotalDuration.Text = "" + TotalYears.ToString() + " Years " + TotalMonth.ToString() + " Months " + RemainingDays.ToString() + " Days";
            }

            #region All Experience Calculated

            for (int i = 0; i < GvExperienceDetails.Rows.Count; i++)
            {
                TextBox txt_FromTotal = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_From");
                TextBox txt_ToTotal = (TextBox)GvExperienceDetails.Rows[i].FindControl("txt_To");
                if (!string.IsNullOrEmpty(txt_FromTotal.Text.ToString()) && !string.IsNullOrEmpty(txt_ToTotal.Text.ToString()))
                {
                    DateTime fromdateTotal = DateTime.ParseExact(txt_FromTotal.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime todateTotal = DateTime.ParseExact(txt_ToTotal.Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    int AllTotalday = Convert.ToInt32(total_exp_day(fromdateTotal, todateTotal, 0));
                    if (!AllTotalday.ToString().Contains("-"))
                    {
                        if (string.IsNullOrEmpty(AllTotalday.ToString()))
                        {
                            int Alldaypid = AllTotalday;
                            Alldayid = Alldaypid;
                        }
                        else
                        {
                            Alldayid = AllTotalday + Alldayid;
                        }
                    }
                    hfAllDays.Value = Alldayid.ToString();
                }
            }

            if (!string.IsNullOrEmpty(hfAllDays.Value))
            {
                int AllTotaldays = Convert.ToInt32(hfAllDays.Value);
                int AllTotalYears = (AllTotaldays / 365);
                int AllTotalMonth = ((AllTotaldays % 365) / 30);
                int AllRemainingDays = ((AllTotaldays % 365) % 30);
                if (AllTotalMonth == 12)
                {
                    AllTotalYears = AllTotalYears + 1;
                    AllTotalMonth = 0;
                }
                lblAllExperienceDuration.Text = "" + AllTotalYears.ToString() + " Years " + AllTotalMonth.ToString() + " Months " + AllRemainingDays.ToString() + " Days";
            }
            else
            {
                int AllTotalYears = 0;
                int AllTotalMonth = 0;
                int AllRemainingDays = 0;
                lblAllExperienceDuration.Text = "" + AllTotalYears.ToString() + " Years " + AllTotalMonth.ToString() + " Months " + AllRemainingDays.ToString() + " Days";
            }

            #endregion

            string TotalExperience = "UPDATE dbo_mdl.tbl_Work_Experience SET Total_Duration='" + lblTotalDuration.Text.ToString() + "', All_ExperienceDuration='" + lblAllExperienceDuration.Text.ToString() + "' where reg_id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' ";
            int TotalDuration = objdal.ExecNonQuery(TotalExperience.ToString());
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    private string CheckWorkExperienceEligibility()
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


       // hfCompYears.Value = TotalDays.ToString();

        DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        if (dsExperienceComp.Tables[0].Rows.Count > 0)
        {
            int MinExperience = Convert.ToInt32(dsExperienceComp.Tables[0].Rows[0]["Experience_min"].ToString().Trim());
            if (CompYears >= MinExperience)
            {
                lblExperience_eligibility.Text = "Eligible";
                lblExperience_eligibility.ForeColor = Color.Yellow;
                btnSaveWorkExp.Text = "Save";
            }
            else
            {
                WorkExperience = "false";
                lblExperience_eligibility.Text = "Minimum Post Qualification experience required is " + MinExperience + " years";
                lblExperience_eligibility.ForeColor = Color.Red;
                btnSaveWorkExp.Text = "Save";
            }
        }
        return WorkExperience;


        //string WorkExperience = "";
        //string Experience = lblTotalDuration.Text;
        //string[] SplitYears = Experience.Split(new string[] { "Years" }, StringSplitOptions.None);
        //string[] SplitMonth = SplitYears[1].Split(new string[] { "Months" }, StringSplitOptions.None);
        //string[] SplitDays = SplitMonth[1].Split(new string[] { "Days" }, StringSplitOptions.None);

        //int CompYears = Convert.ToInt32(SplitYears[0].ToString().Trim());
        //int CompMonths = Convert.ToInt32(SplitMonth[0].ToString().Trim());
        //int CompDays = Convert.ToInt32(SplitDays[0].ToString().Trim());

        //DataSet dsExperienceComp = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"]));
        //if (dsExperienceComp.Tables[0].Rows.Count > 0)
        //{
        //    int MinExperience = Convert.ToInt32(dsExperienceComp.Tables[0].Rows[0]["Experience_min"].ToString().Trim());
        //    if (CompYears >= MinExperience)
        //    {
        //        lblExperience_eligibility.Text = "Eligible";
        //        lblExperience_eligibility.ForeColor = Color.Yellow;
        //        btnSaveWorkExp.Text = "Next";
        //    }
        //    else
        //    {
        //        WorkExperience = "false";
        //        lblExperience_eligibility.Text = "Minimum Post Qualification experience required is " + MinExperience + " years";
        //        lblExperience_eligibility.ForeColor = Color.Red;
        //        btnSaveWorkExp.Text = "Save";
        //    }
        //}

        //return WorkExperience;
    }

    #endregion

    private void GetUGDegreeSpecializations()
    {
        try
        {
            ddlUGSpec.Items.Clear();
            string Job_Id = Session["id1"].ToString();
            if (ddlUGDegree.SelectedValue.ToString() != "0")
            {
                DataSet DegreeId = obj_JobUser.Get_DegreeId_by_Degree_Name(ddlUGDegree.SelectedValue.ToString());
                string DegreeId1 = DegreeId.Tables[0].Rows[0]["Id"].ToString();
                lbl_DegreeCourseDuration.Text = DegreeId.Tables[0].Rows[0]["Degree_Duration"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Specialization_ids = ds.Tables[0].Rows[0]["Specialization_ids"].ToString();
                    DataSet ds1 = obj_JobUser.Get_Specialization_Name_by_Specialization_ids(Specialization_ids, DegreeId1);
                    ddlUGSpec.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in ds1.Tables[0].Rows)
                    {
                        ddlUGSpec.Items.Add(new ListItem(dr["Specialization_name"].ToString(), dr["Id"].ToString()));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void GetPGDegreeSpecializations()
    {
        try
        {
            if (Session["id1"] != null)
            {
                ddlPGSpec.Items.Clear();
                //string Job_Id = "150";
                string Job_Id = Session["id1"].ToString();
                if (ddlPGDegree.SelectedValue.ToString() != "0")
                {
                    DataSet DegreeId = obj_JobUser.Get_DegreeId_by_Degree_Name(ddlPGDegree.SelectedValue.ToString());
                    string DegreeId1 = DegreeId.Tables[0].Rows[0]["Id"].ToString();
                    lbl_PGCourseDuration.Text = DegreeId.Tables[0].Rows[0]["Degree_Duration"].ToString();
                    DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string Specialization_ids = ds.Tables[0].Rows[0]["Specialization_ids"].ToString();
                        DataSet ds1 = obj_JobUser.Get_Specialization_Name_by_Specialization_ids(Specialization_ids, DegreeId1);
                        ddlPGSpec.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in ds1.Tables[0].Rows)
                        {
                            ddlPGSpec.Items.Add(new ListItem(dr["Specialization_name"].ToString(), dr["Id"].ToString()));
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
                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;
                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblwork_experienceID = (Label)GvExperienceDetails.Rows[i].Cells[1].FindControl("lblwork_experienceID");
                        TextBox txt_company_name = (TextBox)GvExperienceDetails.Rows[i].Cells[1].FindControl("txt_company_name");
                        TextBox txt_company_Address = (TextBox)GvExperienceDetails.Rows[i].Cells[2].FindControl("txt_company_Address");
                        DropDownList ddl_companyType = (DropDownList)GvExperienceDetails.Rows[i].Cells[3].FindControl("ddl_companyType");
                        TextBox txt_designation = (TextBox)GvExperienceDetails.Rows[i].Cells[4].FindControl("txt_designation");
                        TextBox txt_From = (TextBox)GvExperienceDetails.Rows[i].Cells[5].FindControl("txt_From");
                        TextBox txt_To = (TextBox)GvExperienceDetails.Rows[i].Cells[6].FindControl("txt_To");
                        Label lbl_period = (Label)GvExperienceDetails.Rows[i].Cells[7].FindControl("lbl_period");
                        TextBox txt_job_profile = (TextBox)GvExperienceDetails.Rows[i].Cells[8].FindControl("txt_job_profile");
                        TextBox txt_turn_Over = (TextBox)GvExperienceDetails.Rows[i].Cells[9].FindControl("txt_turn_Over");

                        if (!string.IsNullOrEmpty(lblwork_experienceID.Text))
                        {
                            dtCurrentTable.Rows[i]["work_experienceID"] = lblwork_experienceID.Text;
                        }
                        dtCurrentTable.Rows[i]["Company_Name"] = txt_company_name.Text;
                        dtCurrentTable.Rows[i]["Company_Address"] = txt_company_Address.Text;
                        dtCurrentTable.Rows[i]["Type_of_company"] = ddl_companyType.SelectedValue.ToString();
                        dtCurrentTable.Rows[i]["Designation"] = txt_designation.Text;
                        dtCurrentTable.Rows[i]["Working_From"] = txt_From.Text;
                        dtCurrentTable.Rows[i]["Working_till"] = txt_To.Text;
                        dtCurrentTable.Rows[i]["Duration"] = lbl_period.Text;
                        dtCurrentTable.Rows[i]["Job_Profile"] = txt_job_profile.Text;
                        dtCurrentTable.Rows[i]["Turn_Over"] = txt_turn_Over.Text;

                    }
                    CalculateTotalExperience();
                    CheckWorkExperienceEligibility();
                    GvExperienceDetails.DataSource = dtCurrentTable;
                    GvExperienceDetails.DataBind();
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
                        TextBox txt_company_name = (TextBox)GvExperienceDetails.Rows[i].Cells[1].FindControl("txt_company_name");
                        TextBox txt_company_Address = (TextBox)GvExperienceDetails.Rows[i].Cells[2].FindControl("txt_company_Address");
                        DropDownList ddl_companyType = (DropDownList)GvExperienceDetails.Rows[i].Cells[3].FindControl("ddl_companyType");
                        TextBox txt_designation = (TextBox)GvExperienceDetails.Rows[i].Cells[4].FindControl("txt_designation");
                        TextBox txt_From = (TextBox)GvExperienceDetails.Rows[i].Cells[5].FindControl("txt_From");
                        TextBox txt_To = (TextBox)GvExperienceDetails.Rows[i].Cells[6].FindControl("txt_To");
                        Label lbl_period = (Label)GvExperienceDetails.Rows[i].Cells[7].FindControl("lbl_period");

                        TextBox txt_job_profile = (TextBox)GvExperienceDetails.Rows[i].Cells[8].FindControl("txt_job_profile");
                        TextBox txt_turn_Over = (TextBox)GvExperienceDetails.Rows[i].Cells[9].FindControl("txt_turn_Over");
                        FillTypeofCompany(ddl_companyType);

                        if (dt.Rows[i]["IsCurrentEmp"].ToString().Trim() == "Y")
                        {
                            chkIsCurEmp.Checked = true;
                        }
                        else
                        {
                            chkIsCurEmp.Checked = false;
                        }
                        lblwork_experienceID.Text = dt.Rows[i]["work_experienceID"].ToString();
                        txt_company_name.Text = dt.Rows[i]["Company_Name"].ToString();
                        txt_company_Address.Text = dt.Rows[i]["Company_Address"].ToString();
                        ddl_companyType.Items.FindByValue(dt.Rows[i]["Type_of_company"].ToString()).Selected = true;
                        txt_designation.Text = dt.Rows[i]["Designation"].ToString();
                        txt_From.Text = dt.Rows[i]["Working_From"].ToString();
                        txt_To.Text = dt.Rows[i]["Working_till"].ToString();
                        lbl_period.Text = dt.Rows[i]["Duration"].ToString();
                        txt_job_profile.Text = dt.Rows[i]["Job_Profile"].ToString();
                        txt_turn_Over.Text = dt.Rows[i]["Turn_Over"].ToString();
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
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void FillTypeofCompany(DropDownList ddl_companyType)
    {
        try
        {
            DataSet dsExperienceDetail = new DataSet();
            dsExperienceDetail = obj_JobUser.GetCompany_Type();

            if (dsExperienceDetail.Tables[0].Rows.Count > 0)
            {
                ddl_companyType.Items.Clear();
                ddl_companyType.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsExperienceDetail.Tables[0].Rows)
                {
                    ddl_companyType.Items.Add(new ListItem(dr["company_Type"].ToString(), dr["ID"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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

    private string CheckEducationPercentageEligibility()
    {
        string EducationExperience = "";
        string UGStatus = "1";
        string PGStatus = "1";
        string Percentage = "";

        #region Check Degree Percentage Eligible or not
        if (hfIsDegree.Value == "Y")
        {
            if (Session["id1"] != null)
            {
                string Eligible = "";
                string Job_Id = Session["id1"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string[] Degree_ids = ds.Tables[0].Rows[0]["Degree_ids"].ToString().Split(',');
                    StringBuilder str = new StringBuilder();
                    string[] MinPer = ds.Tables[0].Rows[0]["Percentage_min"].ToString().Split(',');

                    for (int i = 0; i < MinPer.Length; i++)
                    {
                        DataSet ds_degreeName = obj_JobUser.Get_Degree_ids(Degree_ids[i]);
                        if (ds_degreeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(txtUGPerc.Text.ToString()))
                            {
                                int UGPercbyAdmin = Convert.ToInt32(MinPer[i]);
                                double UGPerc = Convert.ToDouble(txtUGPerc.Text.ToString());
                                string degreeNamebyAdmin = ds_degreeName.Tables[0].Rows[0]["Degree_name"].ToString();
                                string degreeName = ddlUGDegree.SelectedItem.Text.ToString();
                                if (degreeNamebyAdmin == degreeName && UGPercbyAdmin <= UGPerc)
                                {
                                    lbl_UG_check_eligibility_Per.Text = "Eligible";
                                    Eligible = "Eligible";
                                    UGStatus = "1";
                                }
                                if (ddlUGDegree.SelectedValue == Degree_ids[i])
                                {
                                    Percentage = UGPercbyAdmin.ToString();
                                }
                            }
                        }
                    }
                    if (Eligible == "Eligible")
                    {
                        lbl_UG_check_eligibility_Per.Text = "Eligible";
                        UGStatus = "1";
                        Percentage = "";
                    }
                    else
                    {
                        EducationExperience = "false";
                        lbl_UG_check_eligibility_Per.Text = "Not Eligible";
                        UGStatus = "0";
                    }
                }
            }
        }
        #endregion

        #region Check Post Graduation Percentage Eligible or not
        if (hfIsPostGraduation.Value == "Y")
        {
            if (Session["id1"] != null)
            {
                string Eligible = "";
                string Job_Id = Session["id1"].ToString();
                DataSet ds = obj_JobUser.GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string[] Degree_ids = ds.Tables[0].Rows[0]["Degree_ids"].ToString().Split(',');
                    StringBuilder str = new StringBuilder();
                    string[] MinPer = ds.Tables[0].Rows[0]["Percentage_min"].ToString().Split(',');

                    for (int i = 0; i < MinPer.Length; i++)
                    {
                        DataSet ds_degreeName = obj_JobUser.Get_Degree_ids(Degree_ids[i]);
                        if (ds_degreeName.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(txtPGPerc.Text.ToString()))
                            {
                                int PGPercbyAdmin = Convert.ToInt32(MinPer[i]);
                                double PGPerc = Convert.ToDouble(txtPGPerc.Text.ToString());
                                string PGNamebyAdmin = ds_degreeName.Tables[0].Rows[0]["Degree_name"].ToString();
                                string PGName = ddlPGDegree.SelectedItem.Text.ToString();
                                if (PGNamebyAdmin == PGName && PGPercbyAdmin <= PGPerc)
                                {
                                    lbl_PGCheckEligibility_Per.Text = "Eligible";
                                    Eligible = "Eligible";
                                    PGStatus = "1";
                                }
                                if (ddlPGDegree.SelectedValue == Degree_ids[i])
                                {
                                    if (string.IsNullOrEmpty(Percentage))
                                    {
                                        Percentage = PGPercbyAdmin.ToString();
                                    }
                                }
                            }
                        }
                    }
                    if (Eligible == "Eligible")
                    {
                        lbl_PGCheckEligibility_Per.Text = "Eligible";
                        PGStatus = "1";
                    }
                    else
                    {
                        EducationExperience = "false";
                        lbl_PGCheckEligibility_Per.Text = "Not Eligible";
                        PGStatus = "0";
                    }
                }
            }
        }
        #endregion

        if (UGStatus == "1" && PGStatus == "1")
        {
            lblEducation_eligibility.Text = "Eligible";
            lblEducation_eligibility.ForeColor = Color.Yellow;
        }
        else
        {
            lblEducation_eligibility.Text = "Minimum " + Percentage + "% Required";
            lblEducation_eligibility.ForeColor = Color.Red;
            EducationExperience = "false";
        }

        return EducationExperience;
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

    #region Common Functions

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

        for (int i = 0; i < chars.Length; i++)
        {
            if (str.Contains(chars[i]))
            {
                str = str.Replace(chars[i], "");
            }
        }

        return str;
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion

}