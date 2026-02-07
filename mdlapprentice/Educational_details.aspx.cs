using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;
using System.Text;
using System.Globalization;

public partial class MDLJobPortal2016_Educational_details : ApprenticePortalUserSession
{
    DataTable dt;

    jobportal objdal = new jobportal();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    IApp_User objApp = new App_User();
    IApp_AdminMasters objMst = new App_AdminMasters();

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
						ViewState["txtITI_Marks"] = "";
						ViewState["txtSSC_Marks"] = "";
						bindTabs();
						bindJobTitle();                    
						FillGrade();
						BindTrades();
						BindEducationalStructure();
						BindCourseType();
						BindEducationMode();
						BindInstructorPostApplied();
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

    #endregion

    #region Page Load Bind Data

    private void BindInstructorPostApplied()
    {
        try
        {
            string strTrade_Ids = objdal.ExecScal("SELECT Trade_Ids FROM  [dbo_mdl].[tbl_App_post_job] where Id=" + objdal.Decode(Request.QueryString["id"]));

            DataSet dsTrade = objdal.ExecDataSet("SELECT Trade_Id,Education_Id, Trade_Name FROM [dbo_mdl].[tbl_App_MstTrade] WHERE Trade_Id IN (" + strTrade_Ids + ")");
            if (dsTrade.Tables[0].Rows.Count > 0)
            {
                ddl_PostApplied.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsTrade.Tables[0].Rows)
                {
                    ddl_PostApplied.Items.Add(new ListItem(dr["Trade_Name"].ToString(), dr["Trade_Id"].ToString()));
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
                ddlVIII_graduationGrade.Items.Add(new ListItem("Select", "0"));
                ddlSSC_graduationGrade.Items.Add(new ListItem("Select", "0"));
                ddlITI_graduationGrade.Items.Add(new ListItem("Select", "0"));
                ddlgraduation_Grade.Items.Add(new ListItem("Select", "0"));
                ddlDiploma_Grade.Items.Add(new ListItem("Select", "0"));
                ddlHSC_graduationGrade.Items.Add(new ListItem("Select", "0"));
                //ddlExcellence_Grade.Items.Add(new ListItem("Select", "0"));

                ddlAddExam1_graduationGrade.Items.Add(new ListItem("Select", "0"));
                ddlAddExam2_graduationGrade.Items.Add(new ListItem("Select", "0"));

                foreach (DataRow dr in dsGrade.Tables[0].Rows)
                {
                    ddlVIII_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlSSC_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlITI_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlgraduation_Grade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlDiploma_Grade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlHSC_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));

                    //ddlInstructor_Grade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    //ddlExcellence_Grade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlAddExam1_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                    ddlAddExam2_graduationGrade.Items.Add(new ListItem(dr["Grade"].ToString(), dr["ID"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindTrades()
    {
        try
        {
            string strTrade_Ids = objdal.ExecScal("SELECT Trade_Ids FROM  [dbo_mdl].[tbl_App_post_job] where Id=" + objdal.Decode(Request.QueryString["id"]));
            if (!string.IsNullOrEmpty(strTrade_Ids))
            {
                DataSet dsTrade = objdal.ExecDataSet("SELECT Trade_Id,Education_Id, Trade_Name FROM [dbo_mdl].[tbl_App_MstTrade] WHERE Trade_Id IN (" + strTrade_Ids + ")");

                if (dsTrade.Tables[0].Rows.Count > 0)
                {
                    ddlVIII_Trade.Items.Add(new ListItem("Select", "0"));
                    ddlSSC_Trade.Items.Add(new ListItem("Select", "0"));
                    ddlITI_Trade.Items.Add(new ListItem("Select", "0"));
                    ddlGraduation_Trade.Items.Add(new ListItem("Select", "0"));
                    ddlDiploma_Trade.Items.Add(new ListItem("Select", "0"));
                    //ddlInstructor_Trade.Items.Add(new ListItem("Select", "0"));
                    //ddlExcellence_Trade.Items.Add(new ListItem("Select", "0"));

                    foreach (DataRow dr in dsTrade.Tables[0].Rows)
                    {
                        if (dr["Education_Id"].ToString() == "1")
                        {
                            ddlSSC_Trade.Items.Add(new ListItem(dr["Trade_Name"].ToString(), dr["Trade_Id"].ToString()));
                            tr_SSC.Visible = true;
                        }
                        else if (dr["Education_Id"].ToString() == "2")
                        {
                            ddlITI_Trade.Items.Add(new ListItem(dr["Trade_Name"].ToString(), dr["Trade_Id"].ToString()));
                            tr_ITI.Visible = true;
                        }
                        else if (dr["Education_Id"].ToString() == "4" || dr["Education_Id"].ToString() == "5")
                        {
                            ddlSSC_Trade.Visible = false;
                        }
                        else if (dr["Education_Id"].ToString() == "6")
                        {
                            // ddlInstructor_Trade.Items.Add(new ListItem(dr["Trade_Name"].ToString(), dr["Trade_Id"].ToString()));
                            //tr_Instructor.Visible = true;

                            //txtSSC_Marks.Visible = false;
                            //lbl_txtSSC_Marks_check_eligibility_Per.Visible = false;
                            //txt_graduationSSC_Marks.Visible = true;
                            //td_attempt.Visible = false;
                            //tdSSC_attempt.Visible = false;
                            //tdITI_Attempt.Visible = false;
                            //lbl_trade.Text = "Branch of Engineering or Diploma";
                            //ddlSSC_Trade.Visible = false;



                        }
                        //else if (dr["Education_Id"].ToString() == "7")
                        //{
                        //    //ddlExcellence_Trade.Items.Add(new ListItem(dr["Trade_Name"].ToString(), dr["Trade_Id"].ToString()));
                        //    //tr_graduation.Visible = true;
                        //    tr_SSC.Visible = true;                        
                        //    txtgraduation_Marks.Visible = false;
                        //    lbl_txtgraduation_Marks_check_eligibility_Per.Visible = false;
                        //    td_attempt.Visible = false;
                        //    tdSSC_attempt.Visible = false;
                        //    tdITI_Attempt.Visible = false;
                        //    //lbl_trade.Text = "Branch of Engineering or Diploma";
                        //    //txtSSC_Marks.Visible = false;
                        //    //lbl_txtSSC_Marks_check_eligibility_Per.Visible = false;
                        //    //txt_graduationSSC_Marks.Visible = true;
                        //    ddlSSC_Trade.Visible = false;
                        //    td_trade.Visible = false;
                        //    tr_VIII.Visible = true;
                        //    ddlSSC_Mode.Items.Clear();
                        //    DataSet ds_SSCMode = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode");
                        //    if (ds_SSCMode.Tables[0].Rows.Count > 0)
                        //    {
                        //        ddlSSC_Mode.Items.Add(new ListItem("Select", "0"));
                        //        foreach (DataRow dr_SSC in ds_SSCMode.Tables[0].Rows)
                        //        {
                        //            ddlSSC_Mode.Items.Add(new ListItem(dr_SSC["Education_Mode"].ToString().Trim(), dr_SSC["EducationMode_ID"].ToString()));
                        //        }
                        //    }
                        //}
                        else
                        {
                            ddlVIII_Trade.Items.Add(new ListItem(dr["Trade_Name"].ToString(), dr["Trade_Id"].ToString()));
                            tr_VIII.Visible = true;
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

    protected void bindTabs()
    {
        try
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            int Stage = Convert.ToInt32(strStage);

            ancPI.HRef = "job_application.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancEQ.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            if (Stage > 0)
            {
                ancEQ.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            }
            if (Stage > 1)
            {
                ancPaI.HRef = "Parent_JobInfo.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
            }
            if (Stage > 2)
            {
                ancPS.HRef = "Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            }
            if (Stage > 3)
            {
                ancUD.HRef = "DocumentUpload.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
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
                string JobName = objdal.ExecScal("SELECT Job_title FROM [dbo_mdl].[tbl_App_post_job] WHERE Id=" + Job_id + " ");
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
                DataSet ds = objApp.App_GetjobpostdatabyId(Job_Id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string isVIII = ds.Tables[0].Rows[0]["isVIII"].ToString();
                    string isSSC = ds.Tables[0].Rows[0]["isSSC"].ToString();
                    string is_ITI = ds.Tables[0].Rows[0]["is_ITI"].ToString();
                    string is_Graduation = ds.Tables[0].Rows[0]["isGraduation"].ToString();
                    string isDiploma = ds.Tables[0].Rows[0]["isDiploma"].ToString();
                    string is_Instructor = ds.Tables[0].Rows[0]["is_Instructor"].ToString();
                    string is_Excellence = ds.Tables[0].Rows[0]["is_Excellence"].ToString();

                    if (isVIII == "Y")
                    {
                        rfd_txtVIII_Institute.Enabled = true;
                        rfd_txtVIII_Admission.Enabled = true;
                        rfd_txtVIII_Passing.Enabled = true;
                        rfd_ddlVIII_Trade.Enabled = true;
                        rfd_txtVIII_Marks.Enabled = true;
                        rfd_ddlVIII_Mode.Enabled = true;
                        rfd_graduationGrade.Enabled = true;
                        rfd_ddlVIII_PassedAttempt.Enabled = true;
                    }
                    if (isSSC == "Y")
                    {
                        td_obtainedmarks.Visible = true;
                        td_totalmarks.Visible = true;
                        td_sscObtainedmarks.Visible = true;
                        td_sscTotalmarks.Visible = true;
                        rfd_txtSSC_obtainedMarks.Enabled = true;
                        rfd_txtSSC_TotalMarks.Enabled = true;
                        rfd_txtSSC_Institute.Enabled = true;
                        rfd_txtSSC_Admission.Enabled = true;
                        rfd_txtSSC_Passing.Enabled = true;
                        rfd_ddlSSC_Trade.Enabled = true;
                        //rfd_txtSSC_Marks.Enabled = true;
                        rfd_ddlSSC_Mode.Enabled = true;
                        rfd_ddlSSC_graduationGrade.Enabled = true;
                        rfd_ddlSSC_PassedAttempt.Enabled = true;
                    }
                    if (is_ITI == "Y")
                    {
                        td_obtainedmarks.Visible = true;
                        td_totalmarks.Visible = true;
                        td_ITIObtainedmarks.Visible = true;
                        td_ITITotalmarks.Visible = true;
                        rfd_txtITI_obtainedMarks.Enabled = true;
                        rfd_txtITI_TotalMarks.Enabled = true;
                        rfd_txtITI_Institute.Enabled = true;
                        rfd_txtITI_Admission.Enabled = true;
                        rfd_txtITI_Passing.Enabled = true;
                        rfd_ddlITI_Trade.Enabled = true;
                        //rfd_txtITI_Marks.Enabled = true;
                        rfd_ddlITI_Mode.Enabled = true;
                        rfd_ddlITI_graduationGrade.Enabled = true;
                        rfd_ddlITI_PassedAttempt.Enabled = true;
                    }
                    if (is_Graduation == "Y" || isDiploma == "Y")
                    {
                        tr_graduation.Visible = true;
                        tr_SSC.Visible = true;
                        //td_obtainedmarks.Visible = false;
                        //td_totalmarks.Visible = false;
                        td_sscObtainedmarks.Visible = false;
                        td_sscTotalmarks.Visible = false;
                        txtSSC_Marks.Visible = false;
                        lbl_txtSSC_Marks_check_eligibility_Per.Visible = false;
                        txt_graduationSSC_Marks.Visible = true;
                        rfd_txtgaduation_Institute.Enabled = true;
                        rfd_txtgraduation_Admission.Enabled = true;
                        rfd_txtgraduation_Passing.Enabled = true;
                        rfd_ddlGraduation_Trade.Enabled = true;
                        rfd_txtgraduation_Marks.Enabled = true;
                        rfd_ddlgraduation_Mode.Enabled = true;
                        rfd_ddlgraduation_Grade.Enabled = true;
                        //rfd_ddlGraduation_PassedAttempt.Enabled = true;
                        ddlSSC_Mode.Items.Clear();                       

                        DataSet ds_SSCMode = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode");
                        if (ds_SSCMode.Tables[0].Rows.Count > 0)
                        {
                            ddlSSC_Mode.Items.Add(new ListItem("Select", "0"));
                            foreach (DataRow dr_SSC in ds_SSCMode.Tables[0].Rows)
                            {
                                ddlSSC_Mode.Items.Add(new ListItem(dr_SSC["Education_Mode"].ToString().Trim(), dr_SSC["EducationMode_ID"].ToString()));
                            }
                        }
                        td_attempt.Visible = false;
                        td_GradAttempt.Visible = false;
                        tdSSC_attempt.Visible = false;
                        tdITI_Attempt.Visible = false;
                        lbl_trade.Text = "Branch of Engineering or Diploma";
                    }
                    if (is_Instructor == "Y")
                    {
                        tr_InstructorPostApplied.Visible = true;
                        rfdddl_PostApplied.Enabled = true;

                        tr_SSC.Visible = true;
                        //td_obtainedmarks.Visible = false;
                        //td_totalmarks.Visible = false;
                        td_sscObtainedmarks.Visible = false;
                        td_sscTotalmarks.Visible = false;

                        tr_HSC.Visible = true;
                        lbl_attempt.Text = "Experience";
                        td_admission.Visible = false;
                        td_subject.Visible = true;
                        lbl_trade.Text = "Experience in years";

                        //SSC required fileds
                        rfd_txtSSC_Institute.Enabled = true;                        
                        rfd_txtSSC_Passing.Enabled = true;
                        rfd_txtsscSubject.Enabled = true;
                        rfd_txtgraduationSSC_Marks.Enabled = true;
                        rfd_ddlSSC_Mode.Enabled = true;
                        rfd_ddlSSC_graduationGrade.Enabled = true;
                        
                        txtSSC_Marks.Visible = false;
                        lbl_txtSSC_Marks_check_eligibility_Per.Visible = false;
                        txt_graduationSSC_Marks.Visible = true;

                        //HSC required fileds
                        //rfd_txtHSC_Institute.Enabled = true;
                        //rfd_txtHSC_Passing.Enabled = true;
                        //rfd_txtHSC_Subject.Enabled = true;
                        //rfd_txtHSC_Marks.Enabled = true;
                        //rfd_ddlHSC_Mode.Enabled = true;
                        //rfd_ddlHSC_graduationGrade.Enabled = true;
                        
                        lbl_txtHSC_Marks_check_eligibility_Per.Visible = false;
                        td_HSCAdmission.Visible = false;
                        td_HSCSubject.Visible = true;

                        if (ddl_PostApplied.SelectedValue == "0")
                        {
                            tr_Diploma.Visible = false;
                            tr_graduation.Visible = false;
                            tr_ITI.Visible = false;
                        }
                        else
                        {
                            tbl_education.Visible = true;
                        }
                        //BindInstructorPostApplied();
                        

                        td_sscadmission.Visible = false;
                        td_sscsubject.Visible = true;                        
                        ddlSSC_PassedAttempt.Visible = false;
                        ddlSSC_Trade.Visible = false;
                        
                        //td_ITIAdmission.Visible = false;
                        //td_ITISubject.Visible = true;
                        //tdITI_Experience.Visible = true;
                        //tdITI_ExpYears.Visible = true;
                        //tdITI_Attempt.Visible = false;
                        //td_ITI_trade.Visible = false;
                        //txtITI_Marks.Visible = true;
                        
                        //lbl_txtITI_Marks_check_eligibility_Per.Visible = false;
                        //lbl_txtgraduation_Marks_check_eligibility_Per.Visible = false;
                        //tr_Diploma.Visible = true;
                        
                        //lbl_Diploma.Text = "Diploma";
                        //td_DiplomaAdmission.Visible = false;
                        //td_diplomaSubject.Visible = true;
                        //td_DiplomaExperience.Visible = true;
                        //td_DiplomaExpYears.Visible = true;
                        //td_DiplomaPassedAttempt.Visible = false;
                        //tdDiploma_Trade.Visible = false;
                        //// txtITI_otherMarks.Visible = true;
                        //td_GradAdmission.Visible = false;
                        //td_GradSubject.Visible = true;
                        //td_GradExperience.Visible = true;
                        //td_GradAttempt.Visible = false;
                        //tdGraduaction_trade.Visible = false;
                        //td_GradExpYears.Visible = true;
                        
                        
                        //tr_ITI.Visible = true;
                        //tr_Diploma.Visible = true;
                        //tr_graduation.Visible = true;

                        ddlSSC_Mode.Items.Clear();
                        DataSet ds_SSCMode = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode");
                        if (ds_SSCMode.Tables[0].Rows.Count > 0)
                        {
                            ddlSSC_Mode.Items.Add(new ListItem("Select", "0"));
                            foreach (DataRow dr_SSC in ds_SSCMode.Tables[0].Rows)
                            {
                                ddlSSC_Mode.Items.Add(new ListItem(dr_SSC["Education_Mode"].ToString().Trim(), dr_SSC["EducationMode_ID"].ToString()));
                            }
                        }
                    }
                    if (is_Excellence == "Y")
                    {
                        tr_VIII.Visible = true;
                        tr_SSC.Visible = true;

                        td_obtainedmarks.Visible = false;
                        td_totalmarks.Visible = false;
                        td_sscObtainedmarks.Visible = false;
                        td_sscTotalmarks.Visible = false;
                        tr_Diploma.Visible = false;
                        tr_graduation.Visible = false;
                        tr_InstructorPostApplied.Visible = false;
                        rfd_txtSSC_Institute.Enabled = true;                        
                        rfd_txtSSC_Passing.Enabled = true;                        
                        rfd_ddlSSC_Mode.Enabled = true;
                        rfd_ddlSSC_graduationGrade.Enabled = true;
                        txtVIII_Institute.Enabled = true;
                        rfd_txtVIII_Passing.Enabled = true;
                        rfd_ddlVIII_Mode.Enabled = true;
                        ddlVIII_graduationGrade.Enabled = true;
                        txtSSC_Marks.Visible = false;
                        lbl_txtVIII_Marks_check_eligibility_Per.Visible = false;
                        percentageRangeValidator.Enabled = false;
                        lbl_txtSSC_Marks_check_eligibility_Per.Visible = false;
                        txt_graduationSSC_Marks.Visible = true;
                        td_attempt.Visible = false;
                        tdSSC_attempt.Visible = false;
                        tdVIII_attempt.Visible = false;
                        //tdITI_Attempt.Visible = false;
                        //td_GradAttempt.Visible = false;
                        td_trade.Visible = false;
                        tdSSC_trade.Visible = false;
                        tdVIII_trade.Visible = false;

                        DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode");
                        if (dsEducationType.Tables[0].Rows.Count > 0)
                        {
                            ddlSSC_Mode.Items.Add(new ListItem("Select", "0"));
                            ddlVIII_Mode.Items.Add(new ListItem("Select", "0"));
                            foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                            {
                                ddlVIII_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                                ddlSSC_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                            }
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

    private void BindCourseType()
    {
        try
        {
            int Job_Id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
            //For SSC
            DataSet dsSSC = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_courseModeAgainstEducationId where JobId='" + Job_Id.ToString() + "' and Education_Id=1 ");
            if (dsSSC.Tables[0].Rows.Count > 0)
            {
                ddlSSC_Mode.Items.Clear();
                DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsSSC.Tables[0].Rows[0]["Mode"].ToString() + ")");
                if (dsEducationType.Tables[0].Rows.Count > 0)
                {
                    ddlSSC_Mode.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                    {
                        ddlSSC_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                    }
                }
            }
            //For ITI
            DataSet dsITI = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_courseModeAgainstEducationId where JobId='" + Job_Id.ToString() + "' and Education_Id=2 ");
            if (dsITI.Tables[0].Rows.Count > 0)
            {
                ddlITI_Mode.Items.Clear();
                DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsITI.Tables[0].Rows[0]["Mode"].ToString() + ")");
                if (dsEducationType.Tables[0].Rows.Count > 0)
                {
                    ddlITI_Mode.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                    {
                        ddlITI_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                    }
                }
            }
            //For VIII
            DataSet dsVIII = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_courseModeAgainstEducationId where JobId='" + Job_Id.ToString() + "' and Education_Id=3 ");
            if (dsVIII.Tables[0].Rows.Count > 0)
            {
                ddlVIII_Mode.Items.Clear();
                DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsVIII.Tables[0].Rows[0]["Mode"].ToString() + ")");
                if (dsEducationType.Tables[0].Rows.Count > 0)
                {
                    ddlVIII_Mode.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                    {
                        ddlVIII_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                    }
                }
            }

            //New Code
            //forGraduation
            if (ddl_graduation.SelectedValue.ToString() != "0")
            {
                BindDataForGraduation(ddl_graduation.SelectedValue.ToString());
            }
            else
            {
                //For ITI
                DataSet dsInstructor = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_courseModeAgainstEducationId where JobId='" + Job_Id.ToString() + "' and Education_Id=6 ");
                if (dsInstructor.Tables[0].Rows.Count > 0)
                {
                    ddlITI_Mode.Items.Clear();
                    DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsInstructor.Tables[0].Rows[0]["Mode"].ToString() + ")");
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddlITI_Mode.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddlITI_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                        }
                    }
                }
                if (dsInstructor.Tables[0].Rows.Count > 0)
                {
                    ddlHSC_Mode.Items.Clear();
                    DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsInstructor.Tables[0].Rows[0]["Mode"].ToString() + ")");
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddlHSC_Mode.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddlHSC_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                        }
                    }
                }
                //for Diploma                
                if (dsInstructor.Tables[0].Rows.Count > 0)
                {
                    ddlDiploma_Mode.Items.Clear();
                    DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsInstructor.Tables[0].Rows[0]["Mode"].ToString() + ")");
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddlDiploma_Mode.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddlDiploma_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                        }
                    }
                }

                //For graduation                
                if (dsInstructor.Tables[0].Rows.Count > 0)
                {
                    ddlgraduation_Mode.Items.Clear();
                    DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsInstructor.Tables[0].Rows[0]["Mode"].ToString() + ")");
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddlgraduation_Mode.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddlgraduation_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                        }
                    }
                }
               //For VIII
                if (dsInstructor.Tables[0].Rows.Count > 0)
                {
                    ddlVIII_Mode.Items.Clear();
                    DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsVIII.Tables[0].Rows[0]["Mode"].ToString() + ")");
                    if (dsEducationType.Tables[0].Rows.Count > 0)
                    {
                        ddlVIII_Mode.Items.Add(new ListItem("Select", "0"));
                        foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                        {
                            ddlVIII_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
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

    private void BindEducationMode()
    {
        try
        {
            DataSet dsEducationMode = objMst.App_GetEducationMode();
            if (dsEducationMode.Tables[0].Rows.Count > 0)
            {
                ddl_Mode.Items.Add(new ListItem("Select", "0"));
                ddl_Mode2.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsEducationMode.Tables[0].Rows)
                {
                    ddl_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                    ddl_Mode2.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDataForGraduation(string value)
    {
        //bind trade against graduation
        int Job_Id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
        if (value != "0")
        {
            ddlGraduation_Trade.Items.Clear();
            string strTrade_Ids = objdal.ExecScal("SELECT Trade_Ids FROM  [dbo_mdl].[tbl_App_post_job] where Id=" + objdal.Decode(Request.QueryString["id"]));
            int Education_id = Convert.ToInt32(value);
            if (!string.IsNullOrEmpty(strTrade_Ids))
            {
                DataSet dsTrade = objdal.ExecDataSet("SELECT Trade_Id,Education_Id, Trade_Name FROM [mdldb1].[dbo_mdl].[tbl_App_MstTrade] WHERE Trade_Id IN (" + strTrade_Ids + ") and Education_Id = " + Education_id);
                if (dsTrade.Tables[0].Rows.Count > 0)
                {
                    ddlGraduation_Trade.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsTrade.Tables[0].Rows)
                    {
                        ddlGraduation_Trade.Items.Add(new ListItem(dr["Trade_Name"].ToString().Trim(), dr["Trade_Id"].ToString()));
                    }
                }
            }
        }
        else
        {
            ddlGraduation_Trade.Items.Clear();
            ddlGraduation_Trade.Items.Add(new ListItem("Select", "0"));
        }

        //bind mode against graduation
        int education_id = Convert.ToInt32(value);
        DataSet dsGraduation = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_courseModeAgainstEducationId where JobId='" + Job_Id.ToString() + "' and Education_Id = " + education_id);
        if (dsGraduation.Tables[0].Rows.Count > 0)
        {
            DataSet dsEducationType = objdal.ExecDataSet("select * from dbo_mdl.tbl_App_EducationMode where EducationMode_ID IN (" + dsGraduation.Tables[0].Rows[0]["Mode"].ToString() + ")");
            if (dsEducationType.Tables[0].Rows.Count > 0)
            {
                ddlgraduation_Mode.Items.Clear();
                ddlgraduation_Mode.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsEducationType.Tables[0].Rows)
                {
                    ddlgraduation_Mode.Items.Add(new ListItem(dr["Education_Mode"].ToString().Trim(), dr["EducationMode_ID"].ToString()));
                }
            }
        }
        //else
        //{
        //    ddlgraduation_Mode.Items.Clear();
        //    ddlgraduation_Mode.Items.Add(new ListItem("Select", "0"));
        //}
    }

    private void LoadData()
    {
        try
        {
            DataSet dsEdu_WorkExp = objApp.App_GET_EduacationalData(objdal.Decode(Request.QueryString["reg_id"].ToString()));

            string Group_id = objdal.ExecScal("SELECT GroupId FROM[dbo_mdl].[tbl_App_post_job] where Id = " + objdal.Decode(Request.QueryString["id"]));
            if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString()))
            {
                BindDataForGraduation(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString());
            }
            #region Bind Educational Details

            if (dsEdu_WorkExp.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString()))
                {
                    txtVIII_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Institute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString().Contains("1900"))
                {
                    //txtVIII_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()).ToString("yyyy/MM/dd");
                    txtVIII_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString().Contains("1900"))
                {
                    //txtVIII_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()).ToString("yyyy/MM/dd");
                    txtVIII_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Passing"].ToString()).ToString("dd/MM/yyyy");
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Trade"].ToString()))
                {
                    if (ddlVIII_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Trade"].ToString()) != null)
                    {
                        ddlVIII_Trade.ClearSelection();
                        ddlVIII_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Trade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString()))
                {
                    txtVIII_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString()))
                {
                    if (ddlVIII_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString()) != null)
                    {
                        ddlVIII_Mode.ClearSelection();
                        ddlVIII_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString()).Selected = true;
                    }
                    else
                    {
                        lbl_VIIMode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["VIII_TypeCourse"].ToString();
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_graduationGrade"].ToString()))
                {
                    if (ddlVIII_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_graduationGrade"].ToString()) != null)
                    {
                        ddlVIII_graduationGrade.ClearSelection();
                        ddlVIII_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_graduationGrade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString()))
                {
                    if (ddlVIII_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString()) != null)
                    {
                        ddlVIII_PassedAttempt.ClearSelection();
                        ddlVIII_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["VIII_PassedAttempt"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString()))
                {
                    txtSSC_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Institute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString().Contains("1900"))
                {
                   // txtSSC_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()).ToString("yyyy/MM/dd");
                    txtSSC_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString().Contains("1900"))
                {
                    //txtSSC_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()).ToString("yyyy/MM/dd");
                    txtSSC_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Passing"].ToString()).ToString("dd/MM/yyyy");
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Trade"].ToString()) || dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Trade"].ToString()!="0")
                {
                    if (ddlSSC_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Trade"].ToString()) != null)
                    {
                        ddlSSC_Trade.ClearSelection();
                        ddlSSC_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Trade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                {
                    txtSSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString()) || dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString() != "0")
                {
                    if (ddlSSC_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString()) != null)
                    {
                        ddlSSC_Mode.ClearSelection();
                        ddlSSC_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_TypeCourse"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_graduationGrade"].ToString()))
                {
                    if (ddlSSC_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_graduationGrade"].ToString()) != null)
                    {
                        ddlSSC_graduationGrade.ClearSelection();
                        ddlSSC_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_graduationGrade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString()))
                {
                    if (ddlSSC_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString()) != null)
                    {
                        ddlSSC_PassedAttempt.ClearSelection();
                        ddlSSC_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_PassedAttempt"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Subject"].ToString()))
                {
                    txtSSC_Subject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Subject"].ToString();
                }
                //new code for percentage
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksObtained"].ToString()))
                {
                    txtSSC_obtainedMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksObtained"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksTotal"].ToString()))
                {
                    txtSSC_TotalMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_MarksTotal"].ToString();
                }
                //New code for HSC 
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Institute"].ToString()))
                {
                    txtHSC_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Institute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString().Contains("1900"))
                {
                    //txtHSC_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString()).ToString("yyyy/MM/dd");
                    txtHSC_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString().Contains("1900"))
                {
                   // txtHSC_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString()).ToString("yyyy/MM/dd");
                    txtHSC_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Passing"].ToString()).ToString("dd/MM/yyyy");

                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Trade"].ToString()))
                {
                    if (ddlHSC_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Trade"].ToString()) != null)
                    {
                        ddlHSC_Trade.ClearSelection();
                        ddlHSC_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Trade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Marks"].ToString()))
                {
                    txtHSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_TypeCourse"].ToString()))
                {
                    if (ddlHSC_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_TypeCourse"].ToString()) != null)
                    {
                        ddlHSC_Mode.ClearSelection();
                        ddlHSC_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_TypeCourse"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Grade"].ToString()))
                {
                    if (ddlHSC_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Grade"].ToString()) != null)
                    {
                        ddlHSC_graduationGrade.ClearSelection();
                        ddlHSC_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Grade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_PassedAttempt"].ToString()))
                {
                    if (ddlHSC_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_PassedAttempt"].ToString()) != null)
                    {
                        ddlHSC_PassedAttempt.ClearSelection();
                        ddlHSC_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_PassedAttempt"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Subject"].ToString()))
                {
                    txtHSC_Subject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["HSC_Subject"].ToString();
                }

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString()))
                {
                    txtITI_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Institute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString().Contains("1900"))
                {
                   // txtITI_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()).ToString("dd/MM/yyyy");
                    txtITI_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Admission"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString().Contains("1900"))
                {
                   // txtITI_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()).ToString("dd/MM/yyyy");
                    txtITI_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Passing"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Trade"].ToString()) || dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Trade"].ToString() !="0")
                {
                    if (ddlITI_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Trade"].ToString()) != null)
                    {
                        ddlITI_Trade.ClearSelection();
                        ddlITI_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Trade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString()))
                {
                    txtITI_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Marks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString()))
                {
                    if (ddlITI_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString()) != null)
                    {
                        ddlITI_Mode.ClearSelection();
                        ddlITI_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString()).Selected = true;
                    }
                    else
                    {
                        lblITI_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_TypeCourse"].ToString();
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_graduationGrade"].ToString()))
                {
                    if (ddlITI_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_graduationGrade"].ToString()) != null)
                    {
                        ddlITI_graduationGrade.ClearSelection();
                        ddlITI_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_graduationGrade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString()))
                {
                    if (ddlITI_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString()) != null)
                    {
                        ddlITI_PassedAttempt.ClearSelection();
                        ddlITI_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_PassedAttempt"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Subject"].ToString()))
                {
                    txt_ITISubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_Subject"].ToString();
                }
                //new code for percentage
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksObtained"].ToString()))
                {
                    txtITI_obtainedMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksObtained"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksTotal"].ToString()))
                {
                    txtITI_TotalMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_MarksTotal"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString()))
                {
                    if (ddlITI_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString()) != null)
                    {
                        ddlITI_Experience.ClearSelection();
                        ddlITI_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_IsExperience"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["ITI_ExperienceYrs"].ToString()))
                {
                    txtITI_ExperienceYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["ITI_ExperienceYrs"].ToString();
                }
                if (Group_id.ToString() == "4")
                {
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                    {
                        txt_graduationSSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString()))
                    {
                        if (ddl_graduation.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString()) != null)
                        {
                            ddl_graduation.ClearSelection();
                            ddl_graduation.SelectedValue = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString();
                            txt_graduationSSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString();
                        }
                    }
                    if (dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString() == "4")
                    {
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString()))
                        {
                            txtgraduation_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString().Contains("1900"))
                        {
                           // txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()).ToString("yyyy/MM/dd");
                            txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()).ToString("dd/MM/yyyy");
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString().Contains("1900"))
                        {
                            //txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()).ToString("yyyy/MM/dd");
                            txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()).ToString("dd/MM/yyyy");
                        }

                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString()))
                        {
                            if (ddlGraduation_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString()) != null)
                            {
                                ddlGraduation_Trade.ClearSelection();
                                ddlGraduation_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString()))
                        {
                            txtgraduation_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()))
                        {
                            if (ddlgraduation_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()) != null)
                            {
                                ddlgraduation_Mode.ClearSelection();
                                ddlgraduation_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Grade"].ToString()))
                        {
                            if (ddlgraduation_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Grade"].ToString()) != null)
                            {
                                ddlgraduation_Grade.ClearSelection();
                                ddlgraduation_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Grade"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Subject"].ToString()))
                        {
                            txt_gradSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Subject"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()))
                        {
                            if (ddlGraduation_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()) != null)
                            {
                                ddlGraduation_Experience.ClearSelection();
                                ddlGraduation_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_ExperienceYrs"].ToString()))
                        {
                            txtGraduation_ExpYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_ExperienceYrs"].ToString();
                        }
                    }
                    else if (dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString() == "5")
                    {
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString()))
                        {
                            txtgraduation_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString().Contains("1900"))
                        {
                           // txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()).ToString("yyyy/MM/dd");
                            txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()).ToString("dd/MM/yyyy");
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString().Contains("1900"))
                        {
                           // txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()).ToString("yyyy/MM/dd");
                            txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()).ToString("dd/MM/yyyy");
                        }

                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString()))
                        {
                            if (ddlGraduation_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString()) != null)
                            {
                                ddlGraduation_Trade.ClearSelection();
                                ddlGraduation_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString()))
                        {
                            txtgraduation_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()))
                        {
                            if (ddlgraduation_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()) != null)
                            {
                                ddlgraduation_Mode.ClearSelection();
                                ddlgraduation_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Grade"].ToString()))
                        {
                            if (ddlgraduation_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Grade"].ToString()) != null)
                            {
                                ddlgraduation_Grade.ClearSelection();
                                ddlgraduation_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Grade"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Subject"].ToString()))
                        {
                            txt_gradSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Subject"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()))
                        {
                            if (ddlGraduation_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()) != null)
                            {
                                ddlGraduation_Experience.ClearSelection();
                                ddlGraduation_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()).Selected = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_ExperienceYrs"].ToString()))
                        {
                            txtGraduation_ExpYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_ExperienceYrs"].ToString();
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString()))
                    {
                        txt_graduationSSC_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["SSC_Marks"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString()))
                    {
                        lbl_GraduationEducationId.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_EducationId"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString()))
                    {                        
                        txtgraduation_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Institute"].ToString();                        
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString().Contains("1900"))
                    {
                        //txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()).ToString("yyyy/MM/dd");
                        txtgraduation_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Admission"].ToString()).ToString("dd/MM/yyyy");
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString().Contains("1900"))
                    {
                        //txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()).ToString("yyyy/MM/dd");
                        txtgraduation_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Passing"].ToString()).ToString("dd/MM/yyyy");
                    }

                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString()))
                    {
                        if (ddlGraduation_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString()) != null)
                        {
                            ddlGraduation_Trade.ClearSelection();
                            ddlGraduation_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString()).Selected = true;
                        }
                        else
                        {
                            lblGraduation_trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Trade"].ToString();
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString()))
                    {
                        txtgraduation_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Marks"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()))
                    {
                        if (ddlgraduation_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()) != null)
                        {
                            ddlgraduation_Mode.ClearSelection();
                            ddlgraduation_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString()).Selected = true;
                        }
                        else
                        {
                            lblGraduation_mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_TypeCourse"].ToString();
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Grade"].ToString()))
                    {
                        if (ddlgraduation_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Grade"].ToString()) != null)
                        {
                            ddlgraduation_Grade.ClearSelection();
                            ddlgraduation_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Grade"].ToString()).Selected = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Subject"].ToString()))
                    {
                        txt_gradSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_Subject"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()))
                    {
                        if (ddlGraduation_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()) != null)
                        {
                            ddlGraduation_Experience.ClearSelection();
                            ddlGraduation_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_IsExperience"].ToString()).Selected = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_ExperienceYrs"].ToString()))
                    {
                        txtGraduation_ExpYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_ExperienceYrs"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString()))
                    {                        
                        txtDiploma_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Institute"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString().Contains("1900"))
                    {
                       // txtDiploma_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()).ToString("yyyy/MM/dd");
                        txtDiploma_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Admission"].ToString()).ToString("dd/MM/yyyy");
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString().Contains("1900"))
                    {
                        //txtDiploma_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()).ToString("yyyy/MM/dd");
                        txtDiploma_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Passing"].ToString()).ToString("dd/MM/yyyy");
                    }

                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString()))
                    {
                        if (ddlDiploma_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString()) != null)
                        {
                            ddlDiploma_Trade.ClearSelection();
                            ddlDiploma_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString()).Selected = true;
                        }
                        else
                        {
                            lblDiploma_Trade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Trade"].ToString();
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString()))
                    {
                        txtDiploma_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Marks"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()))
                    {
                        if (ddlDiploma_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()) != null)
                        {
                            ddlDiploma_Mode.ClearSelection();
                            ddlDiploma_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString()).Selected = true;
                        }
                        else
                        {
                            lblDiploma_Mode.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_TypeCourse"].ToString();
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Grade"].ToString()))
                    {
                        if (ddlDiploma_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Grade"].ToString()) != null)
                        {
                            ddlDiploma_Grade.ClearSelection();
                            ddlDiploma_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Grade"].ToString()).Selected = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Subject"].ToString()))
                    {
                        txt_DiplomaSubject.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_Subject"].ToString();
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()))
                    {
                        if (ddlDiploma_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()) != null)
                        {
                            ddlDiploma_Experience.ClearSelection();
                            ddlDiploma_Experience.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_IsExperience"].ToString()).Selected = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_ExperienceYrs"].ToString()))
                    {
                        txtDiploma_ExpYears.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Diploma_ExperienceYrs"].ToString();
                    }
                    
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()))
                {
                    if (ddl_PostApplied.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()) != null)
                    {
                        ddl_PostApplied.ClearSelection();
                        ddl_PostApplied.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()).Selected = true;
                        if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1027")
                        {
                            tbl_education.Visible = true;
                            lbl_ITI.Text = "Apprenticeship (NAC)";
                            tr_ITI.Visible = true;
                            tr_Diploma.Visible = false;
                            tr_graduation.Visible = false;
                            rfd_txtITI_Institute.Enabled = true;
                            rfd_txtITI_Passing.Enabled = true;
                            rfd_txtITISubject.Enabled = true;
                            rfd_ddlITI_Mode.Enabled = true;
                            rfd_ddlITI_graduationGrade.Enabled = true;
                            //rfd_txtITI_Marks.Enabled = true;
                            rfd_ddlITI_Experience.Enabled = true;

                            //HSC required fileds
                            rfd_txtHSC_Institute.Enabled = false;
                            rfd_txtHSC_Passing.Enabled = false;
                            rfd_txtHSC_Subject.Enabled = false;
                            rfd_txtHSC_Marks.Enabled = false;
                            rfd_ddlHSC_Mode.Enabled = false;
                            rfd_ddlHSC_graduationGrade.Enabled = false;

                            td_ITIAdmission.Visible = false;
                            td_ITISubject.Visible = true;
                            tdITI_Attempt.Visible = false;
                            td_ITI_trade.Visible = false;
                            tdITI_Experience.Visible = true;
                            tdITI_ExpYears.Visible = true;
                        }
                        else if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1028")
                        {
                            tbl_education.Visible = true;
                            lbl_Diploma.Text = "Diploma (ISL)";
                            tr_Diploma.Visible = true;
                            tr_ITI.Visible = false;
                            tr_graduation.Visible = false;
                            rfd_txtDiploma_Institute.Enabled = true;
                            rfd_txtDiploma_Passing.Enabled = true;
                            rfd_txt_DiplomaSubject.Enabled = true;
                            rfd_ddlDiploma_Mode.Enabled = true;
                            rfd_ddlDiploma_Grade.Enabled = true;
                            rfd_txtDiploma_Marks.Enabled = true;

                            //HSC required fileds
                            rfd_txtHSC_Institute.Enabled = true;
                            rfd_txtHSC_Passing.Enabled = true;
                            rfd_txtHSC_Subject.Enabled = true;
                            rfd_txtHSC_Marks.Enabled = true;
                            rfd_ddlHSC_Mode.Enabled = true;
                            rfd_ddlHSC_graduationGrade.Enabled = true;

                            td_DiplomaAdmission.Visible = false;
                            td_diplomaSubject.Visible = true;
                            td_DiplomaPassedAttempt.Visible = false;
                            tdDiploma_Trade.Visible = false;
                            td_DiplomaExperience.Visible = true;
                            td_DiplomaExpYears.Visible = true;
                        }
                        else if (dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString() == "1029")
                        {
                            tbl_education.Visible = true;
                            tr_graduation.Visible = true;
                            tr_ITI.Visible = false;
                            tr_Diploma.Visible = false;
                            rfd_txtgaduation_Institute.Enabled = true;
                            rfd_txtgraduation_Passing.Enabled = true;
                            rfd_txt_gradSubject.Enabled = true;
                            rfd_txtgraduation_Marks.Enabled = true;
                            rfd_ddlgraduation_Mode.Enabled = true;
                            rfd_ddlgraduation_Grade.Enabled = true;
                            //rfd_ddlGraduation_Trade.Enabled = true;
                            rfd_ddlGraduation_Experience.Enabled = true;

                            //HSC required fileds
                            rfd_txtHSC_Institute.Enabled = false;
                            rfd_txtHSC_Passing.Enabled = false;
                            rfd_txtHSC_Subject.Enabled = false;
                            rfd_txtHSC_Marks.Enabled = false;
                            rfd_ddlHSC_Mode.Enabled = false;
                            rfd_ddlHSC_graduationGrade.Enabled = false;

                            ddl_graduation.Visible = false;
                            lblGraduation.Visible = true;
                            lblGraduation.Text = "Graduation";
                            td_GradAdmission.Visible = false;
                            td_GradAttempt.Visible = false;
                            tdGraduaction_trade.Visible = false;
                            td_GradSubject.Visible = true;
                            td_GradExperience.Visible = true;
                            td_GradExpYears.Visible = true;
                        }
                        else
                        {
                            tr_Diploma.Visible = false;
                            tr_graduation.Visible = false;
                            tr_ITI.Visible = false;
                        }
                    
                    }
                    else
                    {
                        lbl_postapplied.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString();
                    }
                }
                #region Instructor and Excellence
                /**Removed education Instructor and Excellence
                 
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_PassedAttempt"].ToString()))
                //{
                //    if (ddlGraduation_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_PassedAttempt"].ToString()) != null)
                //    {
                //        ddlGraduation_PassedAttempt.ClearSelection();
                //        ddlGraduation_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Graduation_PassedAttempt"].ToString()).Selected = true;
                //    }
                //}                    
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Institute"].ToString()))
                //{
                //    txtInstructor_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Institute"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Admission"].ToString().Contains("1900"))
                //{
                //    txtInstructor_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Admission"].ToString()).ToString("yyyy/MM/dd");
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Passing"].ToString().Contains("1900"))
                //{
                //    txtInstructor_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Passing"].ToString()).ToString("yyyy/MM/dd");
                //}

                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()))
                //{
                //    if (ddlInstructor_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()) != null)
                //    {
                //        ddlInstructor_Trade.ClearSelection();
                //        ddlInstructor_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Trade"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Marks"].ToString()))
                //{
                //    txtInstructor_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Marks"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TypeCourse"].ToString()))
                //{
                //    if (ddlInstructor_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TypeCourse"].ToString()) != null)
                //    {
                //        ddlInstructor_Mode.ClearSelection();
                //        ddlInstructor_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_TypeCourse"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Grade"].ToString()))
                //{
                //    if (ddlInstructor_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Grade"].ToString()) != null)
                //    {
                //        ddlInstructor_Grade.ClearSelection();
                //        ddlInstructor_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_Grade"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_PassedAttempt"].ToString()))
                //{
                //    if (ddlInstructor_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_PassedAttempt"].ToString()) != null)
                //    {
                //        ddlInstructor_PassedAttempt.ClearSelection();
                //        ddlInstructor_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Instructor_PassedAttempt"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence__Institute"].ToString()))
                //{
                //    txtExcellence_Institute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellence__Institute"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Admission"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Admission"].ToString().Contains("1900"))
                //{
                //    txtExcellence_Admission.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Admission"].ToString()).ToString("yyyy/MM/dd");
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Passing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Passing"].ToString().Contains("1900"))
                //{
                //    txtExcellence_Passing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Passing"].ToString()).ToString("yyyy/MM/dd");
                //}

                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Trade"].ToString()))
                //{
                //    if (ddlExcellence_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Trade"].ToString()) != null)
                //    {
                //        ddlExcellence_Trade.ClearSelection();
                //        ddlExcellence_Trade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Trade"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellecnce_Marks"].ToString()))
                //{
                //    txtExcellence_Marks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Excellecnce_Marks"].ToString();
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TypeCourse"].ToString()))
                //{
                //    if (ddlExcellence_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TypeCourse"].ToString()) != null)
                //    {
                //        ddlExcellence_Mode.ClearSelection();
                //        ddlExcellence_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_TypeCourse"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Grade"].ToString()))
                //{
                //    if (ddlExcellence_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Grade"].ToString()) != null)
                //    {
                //        ddlExcellence_Grade.ClearSelection();
                //        ddlExcellence_Grade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_Grade"].ToString()).Selected = true;
                //    }
                //}
                //if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_PassedAttempt"].ToString()))
                //{
                //    if (ddlExcellence_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_PassedAttempt"].ToString()) != null)
                //    {
                //        ddlExcellence_PassedAttempt.ClearSelection();
                //        ddlExcellence_PassedAttempt.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["Excellence_PassedAttempt"].ToString()).Selected = true;
                //    }
                //}
               **/
                #endregion

                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString()))
                {
                    txt_AddExam.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddExam"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute"].ToString()))
                {
                    txt_AddInstitute.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing"].ToString().Contains("1900"))
                {
                   // txt_AddPassing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing"].ToString()).ToString("yyyy/MM/dd");
                    txt_AddPassing.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing"].ToString()).ToString("dd/MM/yyyy");

                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade"].ToString()))
                {
                    txt_AddTrade.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks"].ToString()))
                {
                    txt_AddMarks.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString()))
                {
                    if (ddl_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString()) != null)
                    {
                        ddl_Mode.ClearSelection();
                        ddl_Mode.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_graduationGrade"].ToString()))
                {
                    if (ddlAddExam1_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_graduationGrade"].ToString()) != null)
                    {
                        ddlAddExam1_graduationGrade.ClearSelection();
                        ddlAddExam1_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam1_graduationGrade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString()))
                {
                    txt_AddExam2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute2"].ToString()))
                {
                    txt_AddInstitute2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddInstitute2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing2"].ToString()) && !dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing2"].ToString().Contains("1900"))
                {
                   // txt_AddPassing2.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing2"].ToString()).ToString("yyyy/MM/dd");
                    txt_AddPassing2.Text = Convert.ToDateTime(dsEdu_WorkExp.Tables[0].Rows[0]["AddPassing2"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade2"].ToString()))
                {
                    txt_AddTrade2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddTrade2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks2"].ToString()))
                {
                    txt_AddMarks2.Text = dsEdu_WorkExp.Tables[0].Rows[0]["AddMarks2"].ToString();
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString()))
                {
                    if (ddl_Mode2.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString()) != null)
                    {
                        ddl_Mode2.ClearSelection();
                        ddl_Mode2.Items.FindByText(dsEdu_WorkExp.Tables[0].Rows[0]["Add_TypeCourse2"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_graduationGrade"].ToString()))
                {
                    if (ddlAddExam2_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_graduationGrade"].ToString()) != null)
                    {
                        ddlAddExam2_graduationGrade.ClearSelection();
                        ddlAddExam2_graduationGrade.Items.FindByValue(dsEdu_WorkExp.Tables[0].Rows[0]["AddExam2_graduationGrade"].ToString()).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(dsEdu_WorkExp.Tables[0].Rows[0]["Other_Information"].ToString()))
                {
                    txt_edu_otherinfo.Text = dsEdu_WorkExp.Tables[0].Rows[0]["Other_Information"].ToString();
                }
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    #endregion

    #region Button Click Events

    protected void btn_PreviousJob_Click(object sender, EventArgs e)
    {
        Response.Redirect("job_application.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
    }

    protected void btnSaveEducation_Click(object sender, EventArgs e)
    {
        //if(txtgraduation_Passing.Text = "31/03/2020"){

        //}
        //else
        //{

        //}
        try
        {
           // if (Page.IsValid)
           // {
                CheckEducationPercentageEligibility();

                // if (string.IsNullOrEmpty(txtSSC_Marks.Text.ToString()) && string.IsNullOrEmpty(txtITI_Marks.Text.ToString()) && string.IsNullOrEmpty(txtVIII_Marks.Text.ToString()) &&
                    // string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString()) && string.IsNullOrEmpty(txt_graduationSSC_Marks.Text.ToString()) && string.IsNullOrEmpty(txt_excGraduationMarks.Text.ToString())
                    // && string.IsNullOrEmpty(txtITI_otherMarks.Text.ToString()) && string.IsNullOrEmpty(txtDiploma_Marks.Text.ToString()))
                // {
                    // return;
                // }

                Session["reg_id"] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                if (Session["reg_id"] != null)
						//Response.Write(Session["reg_id"].ToString());
                {
                    object[] insertdata = InsertData();
                    string succcess = objApp.App_Insert_Eduacational_And_ExperienceData(insertdata);
					Response.Write(succcess);
                    if (succcess != "0")
                    {
                        string job_id = objdal.Decode(Request.QueryString["id"].ToString());
                        string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());

                        string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                        int Stage = Convert.ToInt32(strStage);

                        if (Stage > 2)
                        {
                        }
                        else
                        {
                            int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET Stage=2 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
                        }
                        Response.Redirect("Parent_JobInfo.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                        liEQ.Attributes["class"] = "completed";
                    }
                }
          //  }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private object[] InsertData()
    {
        object[] insertdata = new object[82];

        insertdata[0] = Session["reg_id"].ToString();

        if (!string.IsNullOrEmpty(txtVIII_Institute.Text.ToString()))
        {
            insertdata[1] = txtVIII_Institute.Text.ToString().Trim();
        }
        else
        {
            insertdata[1] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtVIII_Admission.Text.ToString()))
        {
            insertdata[2] = objdal.DateConvert(txtVIII_Admission.Text.ToString().Trim());
        }
        else
        {
            insertdata[2] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtVIII_Passing.Text.ToString()))
        {
            insertdata[3] = objdal.DateConvert(txtVIII_Passing.Text.ToString().Trim());
        }
        else
        {
            insertdata[3] = DBNull.Value;
        }


        if (!string.IsNullOrEmpty(ddlVIII_Trade.SelectedValue.ToString()) && ddlVIII_Trade.SelectedValue.ToString() != "0")
        {
            insertdata[4] = ddlVIII_Trade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[4] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtVIII_Marks.Text.ToString()))
        {
            insertdata[5] = txtVIII_Marks.Text.ToString().Trim();
        }
        else
        {
            insertdata[5] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(ddlVIII_graduationGrade.SelectedValue.ToString()) && ddlVIII_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[6] = ddlVIII_graduationGrade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[6] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlVIII_PassedAttempt.SelectedValue.ToString()) && ddlVIII_PassedAttempt.SelectedValue.ToString() != "0")
        {
            insertdata[7] = ddlVIII_PassedAttempt.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[7] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSC_Institute.Text.ToString()))
        {
            insertdata[8] = txtSSC_Institute.Text.ToString().Trim();
        }
        else
        {
            insertdata[8] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSC_Admission.Text.ToString()))
        {
            //insertdata[9] = objdal.DateConvert(txtSSC_Admission.Text.ToString().Trim());
            insertdata[9] = objdal.DateConvert(txtSSC_Admission.Text.ToString().Trim());
            //insertdata[9] = Convert.ToDateTime(txtSSC_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[9] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtSSC_Passing.Text.ToString()))
        {
            insertdata[10] = objdal.DateConvert(txtSSC_Passing.Text.ToString().Trim());
            //insertdata[10] = Convert.ToDateTime(txtSSC_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[10] = DBNull.Value;
        }


        if (!string.IsNullOrEmpty(ddlSSC_Trade.SelectedValue.ToString()) && ddlSSC_Trade.SelectedValue.ToString() != "0")
        {
            insertdata[11] = ddlSSC_Trade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[11] = DBNull.Value;
        }

        if ((!string.IsNullOrEmpty(txtSSC_Marks.Text.ToString())) || (!string.IsNullOrEmpty(txt_graduationSSC_Marks.Text.ToString())) || (!string.IsNullOrEmpty(ViewState["txtSSC_Marks"].ToString())))
        {
            //if (!string.IsNullOrEmpty(txtSSC_Marks.Text.ToString()))
            //{
            //    insertdata[12] = txtSSC_Marks.Text.ToString().Trim();
            //}
            if (!string.IsNullOrEmpty(ViewState["txtSSC_Marks"].ToString()))
            {
                insertdata[12] = ViewState["txtSSC_Marks"].ToString();
            }
            else if (!string.IsNullOrEmpty(txtSSC_Marks.Text.ToString()))
            {
                insertdata[12] = txtSSC_Marks.Text.ToString();
            }
            else if ((!string.IsNullOrEmpty(txt_graduationSSC_Marks.Text.ToString())))
            {
                insertdata[12] = txt_graduationSSC_Marks.Text.ToString().Trim();
            }
            else
            {
                insertdata[12] = DBNull.Value;
            }
        }
        else
        {
            insertdata[12] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(ddlSSC_graduationGrade.SelectedValue.ToString()) && ddlSSC_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[13] = ddlSSC_graduationGrade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[13] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlSSC_PassedAttempt.SelectedValue.ToString()) && ddlSSC_PassedAttempt.SelectedValue.ToString() != "0")
        {
            insertdata[14] = ddlSSC_PassedAttempt.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[14] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITI_Institute.Text.ToString()))
        {
            insertdata[15] = txtITI_Institute.Text.ToString().Trim();
        }
        else
        {
            insertdata[15] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITI_Admission.Text.ToString()))
        {

            insertdata[16] = objdal.DateConvert(txtITI_Admission.Text.ToString().Trim());
            //insertdata[16] = objdal.DateConvert(txtITI_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
            //insertdata[16] = Convert.ToDateTime(txtITI_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[16] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtITI_Passing.Text.ToString()))
        {
            insertdata[17] = objdal.DateConvert(txtITI_Passing.Text.ToString().Trim());
            //insertdata[17] = objdal.DateConvert(txtITI_Passing.Text.ToString().Trim());
           //insertdata[17] = Convert.ToDateTime(txtITI_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[17] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(ddlITI_Trade.SelectedValue.ToString()) && ddlITI_Trade.SelectedValue.ToString() != "0")
        {
            insertdata[18] = ddlITI_Trade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[18] = DBNull.Value;
        }
        if ((!string.IsNullOrEmpty(txtITI_Marks.Text.ToString())) || (!string.IsNullOrEmpty(txtITI_otherMarks.Text.ToString())) || (!string.IsNullOrEmpty(ViewState["txtITI_Marks"].ToString())))
        {
            //if (!string.IsNullOrEmpty(txtITI_Marks.Text.ToString()))
            //{
            //    insertdata[19] = txtITI_Marks.Text.ToString().Trim();
            //}
            //else 
            if (!string.IsNullOrEmpty(ViewState["txtITI_Marks"].ToString()))
            {
                insertdata[19] = ViewState["txtITI_Marks"].ToString();
            }
            else if (!string.IsNullOrEmpty(txtITI_Marks.Text.ToString()))
            {
                insertdata[19] = txtITI_Marks.Text.ToString();
            }
            else if (!string.IsNullOrEmpty(txtITI_otherMarks.Text.ToString()))
            {
                insertdata[19] = txtITI_otherMarks.Text.ToString().Trim();
            }
            else
            {
                insertdata[19] = DBNull.Value;
            }
        }
        else
        {
            insertdata[19] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlITI_graduationGrade.SelectedValue.ToString()) && ddlITI_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[20] = ddlITI_graduationGrade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[20] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlITI_PassedAttempt.SelectedValue.ToString()) && ddlITI_PassedAttempt.SelectedValue.ToString() != "0")
        {
            insertdata[21] = ddlITI_PassedAttempt.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[21] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_AddExam.Text.ToString()))
        {
            insertdata[22] = txt_AddExam.Text.ToString().Trim();
        }
        else
        {
            insertdata[22] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddInstitute.Text.ToString()))
        {
            insertdata[23] = txt_AddInstitute.Text.ToString().Trim();
        }
        else
        {
            insertdata[23] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddPassing.Text.ToString()))
        {
            insertdata[24] = objdal.DateConvert(txt_AddPassing.Text.ToString().Trim());
            //insertdata[24] = objdal.DateConvert(txt_AddPassing.Text.ToString().Trim());
           // insertdata[24] = Convert.ToDateTime(txt_AddPassing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[24] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddTrade.Text.ToString()))
        {
            insertdata[25] = txt_AddTrade.Text.ToString().Trim();
        }
        else
        {
            insertdata[25] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddMarks.Text.ToString()))
        {
            insertdata[26] = txt_AddMarks.Text.ToString().Trim();
        }
        else
        {
            insertdata[26] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlAddExam1_graduationGrade.SelectedValue.ToString()) && ddlAddExam1_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[27] = ddlAddExam1_graduationGrade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[27] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txt_AddExam2.Text.ToString()))
        {
            insertdata[28] = txt_AddExam2.Text.ToString().Trim();
        }
        else
        {
            insertdata[28] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddInstitute2.Text.ToString()))
        {
            insertdata[29] = txt_AddInstitute2.Text.ToString().Trim();
        }
        else
        {
            insertdata[29] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddPassing2.Text.ToString()))
        {
            insertdata[30] = objdal.DateConvert(txt_AddPassing2.Text.ToString().Trim());
            //insertdata[30] = Convert.ToDateTime(txt_AddPassing2.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[30] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddTrade2.Text.ToString()))
        {
            insertdata[31] = txt_AddTrade2.Text.ToString().Trim();
        }
        else
        {
            insertdata[31] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_AddMarks2.Text.ToString()))
        {
            insertdata[32] = txt_AddMarks2.Text.ToString().Trim();
        }
        else
        {
            insertdata[32] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlAddExam2_graduationGrade.SelectedValue.ToString()) && ddlAddExam2_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[33] = ddlAddExam2_graduationGrade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[33] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_edu_otherinfo.Text.ToString()))
        {
            insertdata[34] = txt_edu_otherinfo.Text.ToString().Trim();
        }
        else
        {
            insertdata[34] = DBNull.Value;
        }

        insertdata[35] = IpAddress();

        if (!string.IsNullOrEmpty(ddlVIII_Mode.SelectedValue.ToString()) && ddlVIII_Mode.SelectedValue.ToString() != "0")
        {
            insertdata[36] = ddlVIII_Mode.SelectedItem.Text.ToString().Trim();
        }
        else if (!string.IsNullOrEmpty(lbl_VIIMode.Text.ToString()))
        {
            insertdata[36] = lbl_VIIMode.Text;
        }
        else
        {
            insertdata[36] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlSSC_Mode.SelectedValue.ToString()) && ddlSSC_Mode.SelectedValue.ToString() != "0")
        {
            insertdata[37] = ddlSSC_Mode.SelectedItem.Text.ToString().Trim();
        }
        else
        {
            insertdata[37] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlITI_Mode.SelectedValue.ToString()) && ddlITI_Mode.SelectedValue.ToString() != "0")
        {
            insertdata[38] = ddlITI_Mode.SelectedItem.Text.ToString().Trim();
        }
        else if (!string.IsNullOrEmpty(lblITI_Mode.Text))
        {
            insertdata[38] = lblITI_Mode.Text;
        }
        else
        {
            insertdata[38] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddl_Mode.SelectedValue.ToString()) && ddl_Mode.SelectedValue.ToString() != "0")
        {
            insertdata[39] = ddl_Mode.SelectedItem.Text.ToString().Trim();
        }
        else
        {
            insertdata[39] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddl_Mode2.SelectedValue.ToString()) && ddl_Mode2.SelectedValue.ToString() != "0")
        {
            insertdata[40] = ddl_Mode2.SelectedItem.Text.ToString().Trim();
        }
        else
        {
            insertdata[40] = DBNull.Value;
        }
        if (ddl_graduation.SelectedValue.ToString() != "0")
        {
            if (ddl_graduation.SelectedValue.ToString() == "4")
            {
                if (!string.IsNullOrEmpty(ddl_graduation.SelectedValue.ToString()))
                {
                    insertdata[41] = ddl_graduation.SelectedValue.ToString();
                }
                else
                {
                    insertdata[41] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtgraduation_Institute.Text.ToString()))
                {
                    insertdata[42] = txtgraduation_Institute.Text.ToString().Trim();
                }
                else
                {
                    insertdata[42] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtgraduation_Admission.Text.ToString()))
                {
                    insertdata[43] = objdal.DateConvert(txtgraduation_Admission.Text.ToString().Trim());
                    //insertdata[43] = Convert.ToDateTime(txtgraduation_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
                }
                else
                {
                    insertdata[43] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtgraduation_Passing.Text.ToString()))
                {
                    insertdata[44] = objdal.DateConvert(txtgraduation_Passing.Text.ToString().Trim());
                    //insertdata[44] = Convert.ToDateTime(txtgraduation_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
                }
                else
                {
                    insertdata[44] = DBNull.Value;
                }


                if (!string.IsNullOrEmpty(ddlGraduation_Trade.SelectedValue.ToString()) && ddlGraduation_Trade.SelectedValue.ToString() != "0")
                {
                    insertdata[45] = ddlGraduation_Trade.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[45] = DBNull.Value;
                }
                if ((!string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString())) || (!string.IsNullOrEmpty(txt_excGraduationMarks.Text.ToString())))
                {
                    if (!string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString()))
                    {
                        insertdata[46] = txtgraduation_Marks.Text.ToString().Trim();
                    }
                    else if ((!string.IsNullOrEmpty(txt_excGraduationMarks.Text.ToString())))
                    {
                        insertdata[46] = txt_excGraduationMarks.Text.ToString().Trim();
                    }
                }
                else
                {
                    insertdata[46] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlgraduation_Grade.SelectedValue.ToString()) && ddlgraduation_Grade.SelectedValue.ToString() != "0")
                {
                    insertdata[47] = ddlgraduation_Grade.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[47] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlGraduation_PassedAttempt.SelectedValue.ToString()) && ddlGraduation_PassedAttempt.SelectedValue.ToString() != "0")
                {
                    insertdata[48] = ddlGraduation_PassedAttempt.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[48] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlgraduation_Mode.SelectedValue.ToString()) && ddlgraduation_Mode.SelectedValue.ToString() != "0")
                {
                    insertdata[49] = ddlgraduation_Mode.SelectedItem.Text.ToString().Trim();
                }
                else
                {
                    insertdata[49] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_gradSubject.Text.ToString()))
                {
                    insertdata[54] = txt_gradSubject.Text.ToString().Trim();
                }
                else
                {
                    insertdata[54] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlGraduation_Experience.SelectedValue.ToString()) && ddlGraduation_Experience.SelectedValue.ToString() != "0")
                {
                    insertdata[55] = ddlGraduation_Experience.SelectedItem.Text.ToString().Trim();
                }
                else
                {
                    insertdata[55] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtGraduation_ExpYears.Text.ToString()))
                {
                    insertdata[56] = txtGraduation_ExpYears.Text.ToString().Trim();
                }
                else
                {
                    insertdata[56] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtDiploma_Institute.Text.ToString()))
                {
                    insertdata[58] = txtDiploma_Institute.Text.ToString().Trim();
                }
                else
                {
                    insertdata[58] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtDiploma_Admission.Text.ToString()))
                {
                    insertdata[59] = objdal.DateConvert(txtDiploma_Admission.Text.ToString().Trim());
                    //insertdata[59] = Convert.ToDateTime(txtDiploma_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
                }
                else
                {
                    insertdata[59] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtDiploma_Passing.Text.ToString()))
                {
                    insertdata[60] = objdal.DateConvert(txtDiploma_Passing.Text.ToString().Trim());
                   // insertdata[60] = Convert.ToDateTime(txtDiploma_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
                }
                else
                {
                    insertdata[60] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlDiploma_Trade.SelectedValue.ToString()) && ddlDiploma_Trade.SelectedValue.ToString() != "0")
                {
                    insertdata[61] = ddlDiploma_Trade.SelectedValue.ToString().Trim();
                }
                else if (!string.IsNullOrEmpty(lblDiploma_Trade.Text))
                {
                    insertdata[61] = lblDiploma_Trade.Text;
                }
                else
                {
                    insertdata[61] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtDiploma_Marks.Text.ToString()))
                {
                    insertdata[62] = txtDiploma_Marks.Text.ToString().Trim();
                }
                else
                {
                    insertdata[62] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlDiploma_Grade.SelectedValue.ToString()) && ddlDiploma_Grade.SelectedValue.ToString() != "0")
                {
                    insertdata[63] = ddlDiploma_Grade.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[63] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlDiploma_PassedAttempt.SelectedValue.ToString()) && ddlDiploma_PassedAttempt.SelectedValue.ToString() != "0")
                {
                    insertdata[64] = ddlDiploma_PassedAttempt.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[64] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlDiploma_Mode.SelectedValue.ToString()) && ddlDiploma_Mode.SelectedValue.ToString() != "0")
                {
                    insertdata[65] = ddlDiploma_Mode.SelectedItem.Text.ToString().Trim();
                }
                else if (!string.IsNullOrEmpty(lblDiploma_Mode.Text))
                {
                    insertdata[65] = lblDiploma_Mode.Text;
                }
                else
                {
                    insertdata[65] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_DiplomaSubject.Text.ToString()))
                {
                    insertdata[66] = txt_DiplomaSubject.Text.ToString().Trim();
                }
                else
                {
                    insertdata[66] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlDiploma_Experience.SelectedValue.ToString()) && ddlDiploma_Experience.SelectedValue.ToString() != "0")
                {
                    insertdata[67] = ddlDiploma_Experience.SelectedItem.Text.ToString().Trim();
                }
                else
                {
                    insertdata[67] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtDiploma_ExpYears.Text.ToString()))
                {
                    insertdata[68] = txtDiploma_ExpYears.Text.ToString().Trim();
                }
                else
                {
                    insertdata[68] = DBNull.Value;
                }
            }
            else if (ddl_graduation.SelectedValue.ToString() == "5")
            {
                if (!string.IsNullOrEmpty(ddl_graduation.Text.ToString()))
                {
                    insertdata[41] = ddl_graduation.SelectedValue.ToString();
                }
                else
                {
                    insertdata[41] = DBNull.Value;
                }
                insertdata[42] = DBNull.Value;
                insertdata[43] = DBNull.Value;
                insertdata[44] = DBNull.Value;
                insertdata[45] = DBNull.Value;
                insertdata[46] = DBNull.Value;
                insertdata[47] = DBNull.Value;
                insertdata[48] = DBNull.Value;
                insertdata[49] = DBNull.Value;
                insertdata[54] = DBNull.Value;
                insertdata[55] = DBNull.Value;
                insertdata[56] = DBNull.Value;

                if (!string.IsNullOrEmpty(txtgraduation_Institute.Text.ToString()))
                {
                    insertdata[58] = txtgraduation_Institute.Text.ToString().Trim();
                }
                else
                {
                    insertdata[58] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtgraduation_Admission.Text.ToString()))
                {
                    insertdata[59] = objdal.DateConvert(txtgraduation_Admission.Text.ToString().Trim());
                    //insertdata[59] = Convert.ToDateTime(txtgraduation_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
                }
                else
                {
                    insertdata[59] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtgraduation_Passing.Text.ToString()))
                {
                    insertdata[60] = objdal.DateConvert(txtgraduation_Passing.Text.ToString().Trim());
                    //insertdata[60] = Convert.ToDateTime(txtgraduation_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
                }
                else
                {
                    insertdata[60] = DBNull.Value;
                }


                if (!string.IsNullOrEmpty(ddlGraduation_Trade.SelectedValue.ToString()) && ddlGraduation_Trade.SelectedValue.ToString() != "0")
                {
                    insertdata[61] = ddlGraduation_Trade.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[61] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString()))
                {
                    insertdata[62] = txtgraduation_Marks.Text.ToString().Trim();
                }
                else
                {
                    insertdata[62] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlgraduation_Grade.SelectedValue.ToString()) && ddlgraduation_Grade.SelectedValue.ToString() != "0")
                {
                    insertdata[63] = ddlgraduation_Grade.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[63] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlGraduation_PassedAttempt.SelectedValue.ToString()) && ddlGraduation_PassedAttempt.SelectedValue.ToString() != "0")
                {
                    insertdata[64] = ddlGraduation_PassedAttempt.SelectedValue.ToString().Trim();
                }
                else
                {
                    insertdata[64] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlgraduation_Mode.SelectedValue.ToString()) && ddlgraduation_Mode.SelectedValue.ToString() != "0")
                {
                    insertdata[65] = ddlgraduation_Mode.SelectedItem.Text.ToString().Trim();
                }
                else
                {
                    insertdata[65] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_gradSubject.Text.ToString()))
                {
                    insertdata[66] = txt_gradSubject.Text.ToString().Trim();
                }
                else
                {
                    insertdata[66] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(ddlGraduation_Experience.SelectedValue.ToString()) && ddlGraduation_Experience.SelectedValue.ToString() != "0")
                {
                    insertdata[67] = ddlGraduation_Experience.SelectedItem.Text.ToString().Trim();
                }
                else
                {
                    insertdata[67] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txtGraduation_ExpYears.Text.ToString()))
                {
                    insertdata[68] = txtGraduation_ExpYears.Text.ToString().Trim();
                }
                else
                {
                    insertdata[68] = DBNull.Value;
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(lbl_GraduationEducationId.Text.ToString()))
            {
                insertdata[41] = lbl_GraduationEducationId.Text.ToString();
            }
            else
            {
                insertdata[41] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtgraduation_Institute.Text.ToString()))
            {
                insertdata[42] = txtgraduation_Institute.Text.ToString().Trim();
            }
            else
            {
                insertdata[42] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtgraduation_Admission.Text.ToString()))
            {
                insertdata[43] = objdal.DateConvert(txtgraduation_Admission.Text.ToString().Trim());
                //insertdata[43] = Convert.ToDateTime(txtgraduation_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
            }
            else
            {
                insertdata[43] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txtgraduation_Passing.Text.ToString()))
            {
                insertdata[44] = objdal.DateConvert(txtgraduation_Passing.Text.ToString().Trim());
                //insertdata[44] = Convert.ToDateTime(txtgraduation_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
            }
            else
            {
                insertdata[44] = DBNull.Value;
            }


            if (!string.IsNullOrEmpty(ddlGraduation_Trade.SelectedValue.ToString()) && ddlGraduation_Trade.SelectedValue.ToString() != "0")
            {
                insertdata[45] = ddlGraduation_Trade.SelectedValue.ToString().Trim();
            }
            else if (!string.IsNullOrEmpty(lblGraduation_trade.Text))
            {
                insertdata[45] = lblGraduation_trade.Text;
            }
            else
            {
                insertdata[45] = DBNull.Value;
            }
            if ((!string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString())) || (!string.IsNullOrEmpty(txt_excGraduationMarks.Text.ToString())))
            {
                if (!string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString()))
                {
                    insertdata[46] = txtgraduation_Marks.Text.ToString().Trim();
                }
                else if ((!string.IsNullOrEmpty(txt_excGraduationMarks.Text.ToString())))
                {
                    insertdata[46] = txt_excGraduationMarks.Text.ToString().Trim();
                }
            }
            else
            {
                insertdata[46] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlgraduation_Grade.SelectedValue.ToString()) && ddlgraduation_Grade.SelectedValue.ToString() != "0")
            {
                insertdata[47] = ddlgraduation_Grade.SelectedValue.ToString().Trim();
            }
            else
            {
                insertdata[47] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlGraduation_PassedAttempt.SelectedValue.ToString()) && ddlGraduation_PassedAttempt.SelectedValue.ToString() != "0")
            {
                insertdata[48] = ddlGraduation_PassedAttempt.SelectedValue.ToString().Trim();
            }
            else
            {
                insertdata[48] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlgraduation_Mode.SelectedValue.ToString()) && ddlgraduation_Mode.SelectedValue.ToString() != "0")
            {
                insertdata[49] = ddlgraduation_Mode.SelectedItem.Text.ToString().Trim();
            }
            else if(!string.IsNullOrEmpty(lblGraduation_mode.Text))
            {
                insertdata[49] = lblGraduation_mode.Text;
            }
            else
            {
                insertdata[49] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_gradSubject.Text.ToString()))
            {
                insertdata[54] = txt_gradSubject.Text.ToString().Trim();
            }
            else
            {
                insertdata[54] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlGraduation_Experience.SelectedValue.ToString()) && ddlGraduation_Experience.SelectedValue.ToString() != "0")
            {
                insertdata[55] = ddlGraduation_Experience.SelectedItem.Text.ToString().Trim();
            }
            else
            {
                insertdata[55] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtGraduation_ExpYears.Text.ToString()))
            {
                insertdata[56] = txtGraduation_ExpYears.Text.ToString().Trim();
            }
            else
            {
                insertdata[56] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtDiploma_Institute.Text.ToString()))
            {
                insertdata[58] = txtDiploma_Institute.Text.ToString().Trim();
            }
            else
            {
                insertdata[58] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtDiploma_Admission.Text.ToString()))
            {
                insertdata[59] = objdal.DateConvert(txtDiploma_Admission.Text.ToString().Trim());
                //insertdata[59] = Convert.ToDateTime(txtDiploma_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
            }
            else
            {
                insertdata[59] = DBNull.Value;
            }

            if (!string.IsNullOrEmpty(txtDiploma_Passing.Text.ToString()))
            {
                insertdata[60] = objdal.DateConvert(txtDiploma_Passing.Text.ToString().Trim());
                //insertdata[60] = Convert.ToDateTime(txtDiploma_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
            }
            else
            {
                insertdata[60] = DBNull.Value;
            }


            if (!string.IsNullOrEmpty(ddlDiploma_Trade.SelectedValue.ToString()) && ddlDiploma_Trade.SelectedValue.ToString() != "0")
            {
                insertdata[61] = ddlDiploma_Trade.SelectedValue.ToString().Trim();
            }
            else if (!string.IsNullOrEmpty(lblDiploma_Trade.Text))
            {
                insertdata[61] = lblDiploma_Trade.Text;
            }
            else
            {
                insertdata[61] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtDiploma_Marks.Text.ToString()))
            {
                insertdata[62] = txtDiploma_Marks.Text.ToString().Trim();
            }
            else
            {
                insertdata[62] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlDiploma_Grade.SelectedValue.ToString()) && ddlDiploma_Grade.SelectedValue.ToString() != "0")
            {
                insertdata[63] = ddlDiploma_Grade.SelectedValue.ToString().Trim();
            }
            else
            {
                insertdata[63] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlDiploma_PassedAttempt.SelectedValue.ToString()) && ddlDiploma_PassedAttempt.SelectedValue.ToString() != "0")
            {
                insertdata[64] = ddlDiploma_PassedAttempt.SelectedValue.ToString().Trim();
            }
            else
            {
                insertdata[64] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlDiploma_Mode.SelectedValue.ToString()) && ddlDiploma_Mode.SelectedValue.ToString() != "0")
            {
                insertdata[65] = ddlDiploma_Mode.SelectedItem.Text.ToString().Trim();
            }
            else if (!string.IsNullOrEmpty(lblDiploma_Mode.Text))
            {
                insertdata[65] = lblDiploma_Mode.Text;
            }
            else
            {
                insertdata[65] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_DiplomaSubject.Text.ToString()))
            {
                insertdata[66] = txt_DiplomaSubject.Text.ToString().Trim();
            }
            else
            {
                insertdata[66] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(ddlDiploma_Experience.SelectedValue.ToString()) && ddlDiploma_Experience.SelectedValue.ToString() != "0")
            {
                insertdata[67] = ddlDiploma_Experience.SelectedItem.Text.ToString().Trim();
            }
            else
            {
                insertdata[67] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtDiploma_ExpYears.Text.ToString()))
            {
                insertdata[68] = txtDiploma_ExpYears.Text.ToString().Trim();
            }
            else
            {
                insertdata[68] = DBNull.Value;
            }
        }        

        if (!string.IsNullOrEmpty(txtSSC_Subject.Text.ToString()))
        {
            insertdata[50] = txtSSC_Subject.Text.ToString().Trim();
        }
        else
        {
            insertdata[50] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_ITISubject.Text.ToString()))
        {
            insertdata[51] = txt_ITISubject.Text.ToString().Trim();
        }
        else
        {
            insertdata[51] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlITI_Experience.SelectedValue.ToString()) && ddlITI_Experience.SelectedValue.ToString() != "0")
        {
            insertdata[52] = ddlITI_Experience.SelectedItem.Text.ToString().Trim();
        }
        else
        {
            insertdata[52] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtITI_ExperienceYears.Text.ToString()))
        {
            insertdata[53] = txtITI_ExperienceYears.Text.ToString().Trim();
        }
        else
        {
            insertdata[53] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddl_PostApplied.SelectedValue.ToString()) && ddl_PostApplied.SelectedValue.ToString() != "0")
        {
            insertdata[57] = ddl_PostApplied.SelectedValue.ToString().Trim();
        }
        else if (!string.IsNullOrEmpty(lbl_postapplied.Text))
        {
            insertdata[57] = lbl_postapplied.Text;
        }
        else
        {
            insertdata[57] = DBNull.Value;
        }

        //New code for HSC
        if (!string.IsNullOrEmpty(txtHSC_Institute.Text.ToString()))
        {
            insertdata[69] = txtHSC_Institute.Text.ToString().Trim();
        }
        else
        {
            insertdata[69] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtHSC_Admission.Text.ToString()))
        {
			 insertdata[70] = objdal.DateConvert(txtHSC_Admission.Text.ToString().Trim());
            //insertdata[70] = objdal.DateConvert(txtHSC_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
           // insertdata[70] = Convert.ToDateTime(txtHSC_Admission.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[70] = DBNull.Value;
        }

        if (!string.IsNullOrEmpty(txtHSC_Passing.Text.ToString()))
        {
            insertdata[71] = objdal.DateConvert(txtHSC_Passing.Text.ToString().Trim());
            //insertdata[71] = Convert.ToDateTime(txtHSC_Passing.Text.ToString().Trim()).ToString("yyyy/MM/dd");
        }
        else
        {
            insertdata[71] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlHSC_Trade.SelectedValue.ToString()) && ddlHSC_Trade.SelectedValue.ToString() != "0")
        {
            insertdata[72] = ddlHSC_Trade.SelectedValue.ToString().Trim();
        }
        else if (!string.IsNullOrEmpty(ddlHSC_Trade.Text))
        {
            insertdata[72] = ddlHSC_Trade.Text;
        }
        else
        {
            insertdata[72] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtHSC_Marks.Text.ToString()))
        {
            insertdata[73] = txtHSC_Marks.Text.ToString().Trim();
        }
        else
        {
            insertdata[73] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlHSC_graduationGrade.SelectedValue.ToString()) && ddlHSC_graduationGrade.SelectedValue.ToString() != "0")
        {
            insertdata[74] = ddlHSC_graduationGrade.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[74] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlHSC_PassedAttempt.SelectedValue.ToString()) && ddlHSC_PassedAttempt.SelectedValue.ToString() != "0")
        {
            insertdata[75] = ddlHSC_PassedAttempt.SelectedValue.ToString().Trim();
        }
        else
        {
            insertdata[75] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(ddlHSC_Mode.SelectedValue.ToString()) && ddlHSC_Mode.SelectedValue.ToString() != "0")
        {
            insertdata[76] = ddlHSC_Mode.SelectedItem.Text.ToString().Trim();
        }
        else if (!string.IsNullOrEmpty(ddlHSC_Mode.Text))
        {
            insertdata[76] = ddlHSC_Mode.Text;
        }
        else
        {
            insertdata[76] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtHSC_Subject.Text.ToString()))
        {
            insertdata[77] = txtHSC_Subject.Text.ToString().Trim();
        }
        else
        {
            insertdata[77] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtSSC_obtainedMarks.Text.ToString()))
        {
            insertdata[78] = txtSSC_obtainedMarks.Text.ToString().Trim();
        }
        else
        {
            insertdata[78] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtSSC_TotalMarks.Text.ToString()))
        {
            insertdata[79] = txtSSC_TotalMarks.Text.ToString().Trim();
        }
        else
        {
            insertdata[79] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtITI_obtainedMarks.Text.ToString()))
        {
            insertdata[80] = txtITI_obtainedMarks.Text.ToString().Trim();
        }
        else
        {
            insertdata[80] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtITI_TotalMarks.Text.ToString()))
        {
            insertdata[81] = txtITI_TotalMarks.Text.ToString().Trim();
        }
        else
        {
            insertdata[81] = DBNull.Value;
        }
        return insertdata;
    }

    #endregion

    private void CheckEducationPercentageEligibility()
    {
        string Reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
        string Job_Id = objdal.Decode(Request.QueryString["id"]);
        DataSet ds = objApp.App_GetjobpostdatabyId(Job_Id);
        if (ds.Tables[0].Rows.Count > 0)
        {
            double SSCMarks = 0;
            double ITIMarks = 0;
            double VIIIMarks = 0;
            //double GraduationMarks = 0;
            //double DiplomaMarks = 0;
            //double ExcellenceMarks = 0;
            if (!string.IsNullOrEmpty(txtSSC_Marks.Text.ToString()))
            {
                SSCMarks = Convert.ToDouble(txtSSC_Marks.Text.ToString());
            }
            if (!string.IsNullOrEmpty(txtITI_Marks.Text.ToString()))
            {
                ITIMarks = Convert.ToDouble(txtITI_Marks.Text.ToString());
            }
            if (!string.IsNullOrEmpty(txtVIII_Marks.Text.ToString()))
            {
                VIIIMarks = Convert.ToDouble(txtVIII_Marks.Text.ToString());
            }
            //if (!string.IsNullOrEmpty(txtgraduation_Marks.Text.ToString()))
            //{
            //    GraduationMarks = Convert.ToDouble(txtgraduation_Marks.Text.ToString());
            //}
            //if (!string.IsNullOrEmpty(txtDiploma_Marks.Text.ToString()))
            //{
            //    DiplomaMarks = Convert.ToDouble(txtDiploma_Marks.Text.ToString());
            //}
            //if (!string.IsNullOrEmpty(txtExcellence_Marks.Text.ToString()))
            //{
            //    ExcellenceMarks = Convert.ToDouble(txtExcellence_Marks.Text.ToString());
            //}
            double General_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["General_Mark"].ToString());
            double Obc_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Obc_Mark"].ToString());
            double Obc_ncl_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString());
            double Sc_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Sc_Mark"].ToString());
            double St_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["St_Mark"].ToString());
            //
            double EWS_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["EWS_Mark"].ToString());
            double SEBC_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["SEBC_Mark"].ToString());

            double Physical_disability_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Physical_disability_Mark"].ToString());

            DataSet dsPWD = objdal.ExecDataSet(" SELECT * FROM [dbo_mdl].[tbl_App_user_registration] WHERE reg_Id=" + Reg_id + " ");
            if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("pd"))
            {
                if (dsPWD.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                {
                    if ((Physical_disability_Mark <= SSCMarks) || (Physical_disability_Mark <= ITIMarks) || (Physical_disability_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                else
                {
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "General")
                    {
                        if ((General_Mark <= SSCMarks) || (General_Mark <= ITIMarks) || (General_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(CL)")
                    {
                        if ((Obc_Mark <= SSCMarks) || (Obc_Mark <= ITIMarks) || (Obc_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(NCL)")
                    {
                        if ((Obc_ncl_Mark <= SSCMarks) || (Obc_ncl_Mark <= ITIMarks) || (Obc_ncl_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SC")
                    {
                        if ((Sc_Mark <= SSCMarks) || (Sc_Mark <= ITIMarks) || (Sc_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "ST")
                    {
                        if ((St_Mark <= SSCMarks) || (St_Mark <= ITIMarks) || (St_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    //New Code
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "EWS")
                    {
                        if ((EWS_Mark <= SSCMarks) || (EWS_Mark <= ITIMarks) || (EWS_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SEBC")
                    {
                        if ((SEBC_Mark <= SSCMarks) || (SEBC_Mark <= ITIMarks) || (SEBC_Mark <= VIIIMarks))
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    //

                }
            }
            else
            {
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "General")
                {
                    if ((General_Mark <= SSCMarks) || (General_Mark <= ITIMarks) || (General_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(CL)")
                {
                    if ((Obc_Mark <= SSCMarks) || (Obc_Mark <= ITIMarks) || (Obc_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(NCL)")
                {
                    if ((Obc_ncl_Mark <= SSCMarks) || (Obc_ncl_Mark <= ITIMarks) || (Obc_ncl_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SC")
                {
                    if ((Sc_Mark <= SSCMarks) || (Sc_Mark <= ITIMarks) || (Sc_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {
                    if ((St_Mark <= SSCMarks) || (St_Mark <= ITIMarks) || (St_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }

                //New Code
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "EWS")
                {
                    if ((EWS_Mark <= SSCMarks) || (EWS_Mark <= ITIMarks) || (EWS_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SEBC")
                {
                    if ((SEBC_Mark <= SSCMarks) || (SEBC_Mark <= ITIMarks) || (SEBC_Mark <= VIIIMarks))
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                //
            }
        }
    }

    private void CheckEducationPercentageEligibility(Double Marks)
    {
        string Reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
        string Job_Id = objdal.Decode(Request.QueryString["id"]);
        DataSet ds = objApp.App_GetjobpostdatabyId(Job_Id);
        if (ds.Tables[0].Rows.Count > 0)
        {
            double General_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["General_Mark"].ToString());
            double Obc_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Obc_Mark"].ToString());
            double Obc_ncl_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Obc_ncl_Mark"].ToString());
            double Sc_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Sc_Mark"].ToString());
            double St_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["St_Mark"].ToString());
            //
            double EWS_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["EWS_Mark"].ToString());
            double SEBC_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["SEBC_Mark"].ToString());

            double Physical_disability_Mark = Convert.ToDouble(ds.Tables[0].Rows[0]["Physical_disability_Mark"].ToString());

            DataSet dsPWD = objdal.ExecDataSet(" SELECT * FROM [dbo_mdl].[tbl_App_user_registration] WHERE reg_Id=" + Reg_id + " ");
            if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("pd"))
            {
                if (dsPWD.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                {
                    if (Physical_disability_Mark <= Marks)
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                else
                {
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "General")
                    {
                        if (General_Mark <= Marks)
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(CL)")
                    {
                        if (Obc_Mark <= Marks) 
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(NCL)")
                    {
                        if (Obc_ncl_Mark <= Marks) 
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SC")
                    {
                        if (Sc_Mark <= Marks) 
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "ST")
                    {
                        if (St_Mark <= Marks) 
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    //New Code
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "EWS")
                    {
                        if (EWS_Mark <= Marks)
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SEBC")
                    {
                        if (SEBC_Mark <= Marks) 
                        {
                            MarksEligible();
                        }
                        else
                        {
                            MarksNotEligible();
                        }
                    }
                    //

                }
            }
            else
            {
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "General")
                {
                    if (General_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(CL)")
                {
                    if (Obc_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "OBC(NCL)")
                {
                    if (Obc_ncl_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SC")
                {
                    if (Sc_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {
                    if (St_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }

                //New Code
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "EWS")
                {
                    if (EWS_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                if (dsPWD.Tables[0].Rows[0]["Category"].ToString() == "SEBC")
                {
                    if (SEBC_Mark <= Marks) 
                    {
                        MarksEligible();
                    }
                    else
                    {
                        MarksNotEligible();
                    }
                }
                //
            }
        }
    }

    private void MarksEligible()
    {
        lbl_txtSSC_Marks_check_eligibility_Per.Text = "Eligible";
        lbl_txtITI_Marks_check_eligibility_Per.Text = "Eligible";
        lbl_txtVIII_Marks_check_eligibility_Per.Text = "Eligible";
        lbl_txtgraduation_Marks_check_eligibility_Per.Text = "Eligible";
        lbl_txtDiploma_Marks_check_eligibility_Per.Text= "Eligible";
        //lbl_txtInstructor_Marks_check_eligibility_Per.Text = "Eligible";
        //lbl_txtExcellence_Marks_check_eligibility_Per.Text = "Eligible";
    }

    private void MarksNotEligible()
    {
        lbl_txtSSC_Marks_check_eligibility_Per.Text = "Not Eligible";
        lbl_txtITI_Marks_check_eligibility_Per.Text = "Not Eligible";
        lbl_txtVIII_Marks_check_eligibility_Per.Text = "Not Eligible";
        lbl_txtgraduation_Marks_check_eligibility_Per.Text = "Not Eligible";
        lbl_txtDiploma_Marks_check_eligibility_Per.Text = "Not Eligible";

        //lbl_txtInstructor_Marks_check_eligibility_Per.Text = "Not Eligible";
        //lbl_txtExcellence_Marks_check_eligibility_Per.Text = "Not Eligible";
        txtSSC_Marks.Text = "";
        txtSSC_obtainedMarks.Text = "";
        txtSSC_TotalMarks.Text = "";
        txtITI_Marks.Text = "";
        txtITI_obtainedMarks.Text = "";
        txtITI_TotalMarks.Text = "";
        txtVIII_Marks.Text = "";
        txtgraduation_Marks.Text = "";
        txtITI_Marks.Text = "";
        //txtInstructor_Marks.Text = "";
        //txtExcellence_Marks.Text = "";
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
                DataSet ds_jobApply = objApp.App_GetUserData_by_Regid_AND_JobId(insertdata);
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

    protected void txtSSC_Marks_textChange(object sender, EventArgs e)
    {
        try
        {
            CheckEducationPercentageEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtITI_Marks_textChange(object sender, EventArgs e)
    {
        try
        {
            double Marks = Convert.ToDouble(txtITI_Marks.Text.ToString());
            CheckEducationPercentageEligibility(Marks);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtVIII_Marks_textChange(object sender, EventArgs e)
    {
        try
        {
            CheckEducationPercentageEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtgraduation_Marks_TextChanged(object sender, EventArgs e)
    {
        try
        {
            double Marks = Convert.ToDouble(txtgraduation_Marks.Text.ToString());
            CheckEducationPercentageEligibility(Marks); ;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }    

    protected void ddl_graduation_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlGraduation_Trade.Items.Clear();
        txtgraduation_Admission.Text = string.Empty;
        txtgraduation_Institute.Text = string.Empty;
        txtgraduation_Marks.Text = string.Empty;
        txtgraduation_Passing.Text = string.Empty;
        ddlgraduation_Grade.ClearSelection();
        ddlGraduation_Trade.ClearSelection();
        BindDataForGraduation(ddl_graduation.SelectedValue.ToString());
    }

    protected void txtDiploma_Marks_TextChanged(object sender, EventArgs e)
    {
        try
        {
            double Marks = Convert.ToDouble(txtDiploma_Marks.Text.ToString());
            CheckEducationPercentageEligibility(Marks);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtgraduation_Institute_TextChanged(object sender, EventArgs e)
    {
        //if (!string.IsNullOrEmpty(txtgraduation_Institute.Text.ToString()))
        //{
        //    rfd_txtgaduation_Institute.Enabled = true;
        //    rfd_txtgraduation_Passing.Enabled = true;
        //    rfd_txtgraduation_Marks.Enabled = true;
        //    rfd_ddlgraduation_Mode.Enabled = true;
        //    rfd_ddlgraduation_Grade.Enabled = true;
        //    rfd_txtGraduation_ExpYears.Enabled = true;
        //    rfd_ddlGraduation_Experience.Enabled = true;
        //    rfd_txt_gradSubject.Enabled = true;
        //}
        //else
        //{
        //    rfd_txtgaduation_Institute.Enabled = false;
        //    rfd_txtgraduation_Passing.Enabled = false;
        //    rfd_txtgraduation_Marks.Enabled = false;
        //    rfd_ddlgraduation_Mode.Enabled = false;
        //    rfd_ddlgraduation_Grade.Enabled = false;
        //    rfd_txtGraduation_ExpYears.Enabled = false;
        //    rfd_ddlGraduation_Experience.Enabled = false;
        //    rfd_txt_gradSubject.Enabled = false;
        //}       
    }

    protected void ddl_PostApplied_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_PostApplied.SelectedValue == "1027")
        {
            tbl_education.Visible = true;
            lbl_ITI.Text = "Apprenticeship (NAC)";
            tr_ITI.Visible = true;
            tr_Diploma.Visible = false;
            tr_graduation.Visible = false;
            rfd_txtITI_Institute.Enabled = true;
            rfd_txtITI_Passing.Enabled = true;
            rfd_txtITISubject.Enabled = true;
            rfd_ddlITI_Mode.Enabled = true;
            rfd_ddlITI_graduationGrade.Enabled = true;
            //rfd_txtITI_Marks.Enabled = true;
            rfd_ddlITI_Experience.Enabled = true;

            //HSC required fileds
            rfd_txtHSC_Institute.Enabled = false;
            rfd_txtHSC_Passing.Enabled = false;
            rfd_txtHSC_Subject.Enabled = false;
            rfd_txtHSC_Marks.Enabled = false;
            rfd_ddlHSC_Mode.Enabled = false;
            rfd_ddlHSC_graduationGrade.Enabled = false;

            td_ITIAdmission.Visible = false;
            td_ITISubject.Visible = true;
            tdITI_Attempt.Visible = false;
            td_ITI_trade.Visible = false;
            tdITI_Experience.Visible = true;
            tdITI_ExpYears.Visible = true;
        }
        else if (ddl_PostApplied.SelectedValue == "1028")
        {
            tbl_education.Visible = true;
            lbl_Diploma.Text = "Diploma (ISL)";
            tr_Diploma.Visible = true;
            tr_ITI.Visible = false;
            tr_graduation.Visible = false;

            //HSC required fileds
            rfd_txtHSC_Institute.Enabled = true;
            rfd_txtHSC_Passing.Enabled = true;
            rfd_txtHSC_Subject.Enabled = true;
            rfd_txtHSC_Marks.Enabled = true;
            rfd_ddlHSC_Mode.Enabled = true;
            rfd_ddlHSC_graduationGrade.Enabled = true;

            rfd_txtDiploma_Institute.Enabled = true;
            rfd_txtDiploma_Passing.Enabled = true;
            rfd_txt_DiplomaSubject.Enabled = true;
            rfd_ddlDiploma_Mode.Enabled = true;
            rfd_ddlDiploma_Grade.Enabled = true;
            rfd_txtDiploma_Marks.Enabled = true;
            rfd_ddlDiploma_Experience.Enabled = true;

            td_DiplomaAdmission.Visible = false;
            td_diplomaSubject.Visible = true;
            td_DiplomaPassedAttempt.Visible = false;
            tdDiploma_Trade.Visible = false;
            td_DiplomaExperience.Visible = true;
            td_DiplomaExpYears.Visible = true;
        }
        else if (ddl_PostApplied.SelectedValue == "1029")
        {
            tbl_education.Visible = true;
            tr_graduation.Visible = true;
            tr_ITI.Visible = false;
            tr_Diploma.Visible = false;
            rfd_txtgaduation_Institute.Enabled = true;
            rfd_txtgraduation_Passing.Enabled = true;
            rfd_txt_gradSubject.Enabled = true;
            rfd_txtgraduation_Marks.Enabled = true;
            rfd_ddlgraduation_Mode.Enabled = true;
            rfd_ddlgraduation_Grade.Enabled = true;
            //rfd_ddlGraduation_Trade.Enabled = true;
            rfd_ddlGraduation_Experience.Enabled = true;

            //HSC required fileds
            rfd_txtHSC_Institute.Enabled = false;
            rfd_txtHSC_Passing.Enabled = false;
            rfd_txtHSC_Subject.Enabled = false;
            rfd_txtHSC_Marks.Enabled = false;
            rfd_ddlHSC_Mode.Enabled = false;
            rfd_ddlHSC_graduationGrade.Enabled = false;

            ddl_graduation.Visible = false;

            lblGraduation.Visible = true;
            lblGraduation.Text = "Graduation";
            td_GradAdmission.Visible = false;
            td_GradAttempt.Visible = false;
            tdGraduaction_trade.Visible = false;
            td_GradSubject.Visible = true;
            td_GradExperience.Visible = true;
            td_GradExpYears.Visible = true;
        }
        else
        {
            tr_Diploma.Visible = false;
            tr_graduation.Visible = false;
            tr_ITI.Visible = false;
        }
    }

    protected void ddlGraduation_Experience_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlGraduation_Experience.SelectedValue == "Yes")
        {
            rfd_txtGraduation_ExpYears.Enabled = true;
        }
        else
        {
            rfd_txtGraduation_ExpYears.Enabled = false;
        }
    }

    protected void ddlDiploma_Experience_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlDiploma_Experience.SelectedValue == "Yes")
        {
            rfd_txtDiploma_ExpYears.Enabled = true;
        }
        else
        {
            rfd_txtDiploma_ExpYears.Enabled = false;
        }
    }

    protected void ddlITI_Experience_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlITI_Experience.SelectedValue == "Yes")
        {
            rfd_ITI_ExperienceYears.Enabled = true;
        }
        else
        {
            rfd_ITI_ExperienceYears.Enabled = false;
        }
    }

    protected void txtSSC_TotalMarks_TextChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtSSC_obtainedMarks.Text) || txtSSC_obtainedMarks.Text != "")
        {
            if (!string.IsNullOrEmpty(txtSSC_TotalMarks.Text) || txtSSC_TotalMarks.Text != "")
            {
                if (Convert.ToInt32(txtSSC_TotalMarks.Text.ToString()) >= Convert.ToInt32(txtSSC_obtainedMarks.Text.ToString()))
                {
                    lblSSC_marks.Visible = false;
                    double total_marks = 0, obtained_marks = 0, percentage = 0;
                    total_marks = Convert.ToDouble(txtSSC_TotalMarks.Text);
                    obtained_marks = Convert.ToDouble(txtSSC_obtainedMarks.Text);
                    percentage = (obtained_marks / total_marks) * 100;
                    txtSSC_Marks.Text = Math.Round(percentage, 2).ToString();
                    CheckEducationPercentageEligibility(percentage);
                    ViewState["txtSSC_Marks"] = txtSSC_Marks.Text;
                }
                else
                {
                    lblSSC_marks.Visible = true;
                    lblSSC_marks.Text = "Total marks should be always greater than marks obtained.";
                }
            }
            else
            {
                if (Convert.ToInt32(txtSSC_TotalMarks.Text.ToString()) >= Convert.ToInt32(txtSSC_obtainedMarks.Text.ToString()))
                {
                    txtSSC_Marks.Text = string.Empty;
                    lbl_txtSSC_Marks_check_eligibility_Per.Visible = false;
                }
            }
        }
        else
        {
            lbl_sscobtainedmarks.Visible = true;
            lbl_sscobtainedmarks.Text = "Please first enter the Marks obtained.";
            txtSSC_TotalMarks.Text = string.Empty;
        }
    }

    protected void txtITI_TotalMarks_TextChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtITI_obtainedMarks.Text) || txtITI_obtainedMarks.Text != "")
        {
            if (!string.IsNullOrEmpty(txtITI_TotalMarks.Text) || txtITI_TotalMarks.Text != "")
            {
                if (Convert.ToInt32(txtITI_TotalMarks.Text.ToString()) >= Convert.ToInt32(txtITI_obtainedMarks.Text.ToString()))
                {
                    lblITI_marks.Visible = false;
                    lbl_ITIobtainedmarks.Visible = false;
                    double total_marks = 0, obtained_marks = 0, percentage = 0;
                    total_marks = Convert.ToDouble(txtITI_TotalMarks.Text);
                    obtained_marks = Convert.ToDouble(txtITI_obtainedMarks.Text);
                    percentage = (obtained_marks / total_marks) * 100;
                    txtITI_Marks.Text = Math.Round(percentage, 2).ToString();
                    CheckEducationPercentageEligibility(percentage);
                    lbl_txtITI_Marks_check_eligibility_Per.Visible = true;
                    ViewState["txtITI_Marks"] = txtITI_Marks.Text;
                }
                else
                {
                    lblITI_marks.Visible = true;
                    lblITI_marks.Text = "Total marks should be always greater than marks obtained.";
                }
            }
            else
            {
                if (Convert.ToInt32(txtITI_TotalMarks.Text.ToString()) >= Convert.ToInt32(txtITI_obtainedMarks.Text.ToString()))
                {
                    txtITI_Marks.Text = string.Empty;
                    lbl_txtITI_Marks_check_eligibility_Per.Visible = false;
                }
            }
        }
        else
        {
            lbl_ITIobtainedmarks.Visible = true;
            lbl_ITIobtainedmarks.Text = "Please first enter the Marks obtained.";
            txtITI_TotalMarks.Text = string.Empty;
            
        }
    }

    protected void txtSSC_obtainedMarks_TextChanged(object sender, EventArgs e)
    {
        txtSSC_TotalMarks.Text = "";
        txtSSC_Marks.Text = "";
    }

    protected void txtITI_obtainedMarks_TextChanged(object sender, EventArgs e)
    {
        txtITI_TotalMarks.Text = "";
        txtITI_Marks.Text = "";
    }


    protected void txtgraduation_Passing_TextChanged(object sender, EventArgs e)
    {
        string Passing = txtgraduation_Passing.Text;
        DateTime dt = DateTime.ParseExact(Passing, "dd/MM/yyyy", CultureInfo.InvariantCulture);

       // DateTime minDate = DateTime.ParseExact("31/03/2020", "dd/MM/yyyy", CultureInfo.InvariantCulture);
        DateTime minDate = DateTime.ParseExact("01/01/2010", "dd/MM/yyyy", CultureInfo.InvariantCulture);

        if (dt < minDate)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "MessageBox", "alert('Year of Passing Before 01 January 2010 are not allowed.');", true);
            txtgraduation_Passing.Text = "";
        }
      
        

    }
}