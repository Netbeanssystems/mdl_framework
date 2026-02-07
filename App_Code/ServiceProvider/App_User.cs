using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for App_User
/// </summary>
public class App_User : IApp_User
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public App_User()
    {
    }

    public string App_User_InsertRegistration(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@salutation", insertdata[0].ToString());
        mylist.Add("@first_name", insertdata[1].ToString());
        mylist.Add("@middle_name", insertdata[2].ToString());
        mylist.Add("@last_name", insertdata[3].ToString());
        mylist.Add("@date_of_birth", insertdata[4].ToString());
        mylist.Add("@gender", insertdata[5].ToString());

        mylist.Add("@primary_email", insertdata[6].ToString());
        mylist.Add("@alternate_email", insertdata[7].ToString());
        mylist.Add("@mobile_no", insertdata[8].ToString());
        mylist.Add("@alternate_mobile_no", insertdata[9].ToString());
        mylist.Add("@Added_Ip", insertdata[10].ToString());
        mylist.Add("@pwd", insertdata[11].ToString());
        mylist.Add("@Person_With_Disability", insertdata[12].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_User_InsertRegistration");
        return str;
    }
    public DataSet App_User_GetUserData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_UserData");
        return ds;
    }

    public DataSet App_User_GetUserDataNew(string reg_id, string pwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        mylist.Add("@Tpwd", pwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_UserData");
        return ds;
    }

    public string App_User_ValidateUser(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", reg_id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_ValidateUser");
        return str;
    }

    public DataSet App_GetUploadNoticeApp(string NoticeFor)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NoticeFor", NoticeFor.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetUploadNoticeApp");
        return ds;
    }
    public string App_User_checklogin_JobPortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_User_checklogin_JobPortal");
        return str;
    }
    public string App_InitialiseLogin_UserCount(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InitialiseTheCount");
        return str;
    }
    public DataSet App_GetLogin_Info(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Job_GetLogin_Info");
        return ds;
    }
    public DataSet App_GetLoginDetails(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_JobGetLoginDetails");
        return ds;
    }

    public string App_SetCountOfAttempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_SetCountOfAttempt");
        return str;
    }

    public string App_LockUser(string attempts, string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_LockUser");
        return str;
    }
    public DataSet App_GetJobList(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetJobList");
        return ds;
    }
    public DataSet App_GetAppliedJob_byRegId(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_JobGetAppliedJob_byRegId");
        return ds;
    }

    public DataSet App_GetUserInfo_byRegId1(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetUserInfo_byRegId1");
        return ds;
    }

    public DataSet App_GetJobNotApplied(string Jobids, string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Jobids", Jobids.ToString());
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetJobNotApplied");
        return ds;
    }

    public DataSet App_GetJobPostDetails(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetJobPostDetails");
        return ds;
    }

    public string App_CheckIfAlreadyApplied(string reg_id, string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        mylist.Add("@Id", id.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_CheckIfAlreadyApplied");
        return str;
    }

    public DataSet App_GetUserData_by_Regid_AND_JobId(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetUserData_by_Regid_AND_JobId");
        return ds;
    }

    public DataSet App_GetjobpostdatabyId(string Job_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_id", Job_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_getjobpostdatabyId");
        return ds;
    }

    public DataSet App_Get_Job_test_center(string TestcenterIds)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", TestcenterIds.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_Job_test_center");
        return ds;
    }

    public DataSet App_Get_Trades_ids(string Trade_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Trade_Ids", Trade_Ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_tbl_trades");
        return ds;
    }

    public string App_Update_Personal_Information(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@IsApplied", Updatedata[0].ToString());
        mylist.Add("@salutation", Updatedata[1].ToString());

        mylist.Add("@first_name", Updatedata[2].ToString());
        mylist.Add("@middle_name", Updatedata[3].ToString());
        mylist.Add("@last_name", Updatedata[4].ToString());

        mylist.Add("@Father_salutation", Updatedata[5].ToString());
        mylist.Add("@Father_First_Name", Updatedata[6].ToString());
        mylist.Add("@Father_Middle_Name", Updatedata[7].ToString());
        mylist.Add("@Father_Last_Name", Updatedata[8].ToString());

        mylist.Add("@gender", Updatedata[9].ToString());
        mylist.Add("@Marital_Status", Updatedata[10].ToString());

        mylist.Add("@primary_email", Updatedata[11].ToString());
        mylist.Add("@alternate_email", Updatedata[12].ToString());
        mylist.Add("@mobile_no", Updatedata[13].ToString());
        mylist.Add("@alternate_mobile_no", Updatedata[14].ToString());
        mylist.Add("@Husband_Salutation", Updatedata[15].ToString());
        mylist.Add("@Husband_First_Name", Updatedata[16].ToString());
        mylist.Add("@Husband_Middle_Name", Updatedata[17].ToString());
        mylist.Add("@Husband_Last_Name", Updatedata[18].ToString());
        mylist.Add("@State_of_Domicile", Updatedata[19].ToString());
        mylist.Add("@Adv_Ref_No", Updatedata[20].ToString());

        mylist.Add("@Test_centerId", Updatedata[21].ToString());
        mylist.Add("@ExtraField1", Updatedata[22].ToString());
        mylist.Add("@ExtraField2", Updatedata[23].ToString());
        mylist.Add("@ExtraField3", Updatedata[24].ToString());
        mylist.Add("@ExtraField4", Updatedata[25].ToString());
        mylist.Add("@ExtraField5", Updatedata[26].ToString());
        mylist.Add("@Age_relaxation_sought", Updatedata[27].ToString());
        mylist.Add("@Age_As_On", Updatedata[28].ToString());
        mylist.Add("@date_of_birth", Updatedata[29].ToString());
        mylist.Add("@Nationality", Updatedata[30].ToString());
        mylist.Add("@Religion", Updatedata[31].ToString());
        mylist.Add("@OtherReligion", Updatedata[32].ToString());
        mylist.Add("@Category", Updatedata[33].ToString());
        mylist.Add("@Person_With_Disability", Updatedata[34].ToString());
        mylist.Add("@Disability_Type", Updatedata[35].ToString());
        mylist.Add("@Disability_Percentage", Updatedata[36].ToString());

        mylist.Add("@IsAFC", Updatedata[37].ToString());

        mylist.Add("@Line1", Updatedata[38].ToString());
        mylist.Add("@Line2", Updatedata[39].ToString());
        mylist.Add("@Line3", Updatedata[40].ToString());
        mylist.Add("@City", Updatedata[41].ToString());
        mylist.Add("@State", Updatedata[42].ToString());
        mylist.Add("@Pin_Code", Updatedata[43].ToString());

        mylist.Add("@Post_Applied_for", Updatedata[44].ToString());
        mylist.Add("@Added_Ip", Updatedata[45].ToString());
        mylist.Add("@reg_Id", Updatedata[46].ToString());
        mylist.Add("@Id", Updatedata[47].ToString());
        mylist.Add("@Exam_Fee", Updatedata[48].ToString());
        mylist.Add("@NATS_Portal_Enrollment_id", Updatedata[49].ToString());
        mylist.Add("@Exservice", Updatedata[50].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Job_UpdatePersonalInfo");
        return str;
    }

    public DataSet App_Get_Education_ids(string Education_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Education_Ids", Education_Ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_Educations");
        return ds;
    }

    public string App_Insert_Eduacational_And_ExperienceData(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@VIII_Institute", insertdata[1].ToString());
        mylist.Add("@VIII_Admission", insertdata[2].ToString());
        mylist.Add("@VIII_Passing", insertdata[3].ToString());
        mylist.Add("@VIII_Trade", insertdata[4].ToString());
        mylist.Add("@VIII_Marks", insertdata[5].ToString());
        mylist.Add("@VIII_graduationGrade", insertdata[6].ToString());
        mylist.Add("@VIII_PassedAttempt", insertdata[7].ToString());
        mylist.Add("@SSC_Institute", insertdata[8].ToString());
        mylist.Add("@SSC_Admission", insertdata[9].ToString());
        mylist.Add("@SSC_Passing", insertdata[10].ToString());
        mylist.Add("@SSC_Trade", insertdata[11].ToString());
        mylist.Add("@SSC_Marks", insertdata[12].ToString());
        mylist.Add("@SSC_graduationGrade", insertdata[13].ToString());
        mylist.Add("@SSC_PassedAttempt", insertdata[14].ToString());
        mylist.Add("@ITI_Institute", insertdata[15].ToString());
        mylist.Add("@ITI_Admission", insertdata[16].ToString());
        mylist.Add("@ITI_Passing", insertdata[17].ToString());
        mylist.Add("@ITI_Trade", insertdata[18].ToString());
        mylist.Add("@ITI_Marks", insertdata[19].ToString());
        mylist.Add("@ITI_graduationGrade", insertdata[20].ToString());
        mylist.Add("@ITI_PassedAttempt", insertdata[21].ToString());
        mylist.Add("@AddExam", insertdata[22].ToString());
        mylist.Add("@AddInstitute", insertdata[23].ToString());
        mylist.Add("@AddPassing", insertdata[24].ToString());
        mylist.Add("@AddTrade", insertdata[25].ToString());
        mylist.Add("@AddMarks", insertdata[26].ToString());
        mylist.Add("@AddExam1_graduationGrade", insertdata[27].ToString());
        mylist.Add("@AddExam2", insertdata[28].ToString());
        mylist.Add("@AddInstitute2", insertdata[29].ToString());
        mylist.Add("@AddPassing2", insertdata[30].ToString());
        mylist.Add("@AddTrade2", insertdata[31].ToString());
        mylist.Add("@AddMarks2", insertdata[32].ToString());
        mylist.Add("@AddExam2_graduationGrade", insertdata[33].ToString());
        mylist.Add("@Other_Information", insertdata[34].ToString());
        mylist.Add("@Mod_Ip", insertdata[35].ToString());
        mylist.Add("@VIII_TypeCourse", insertdata[36].ToString());
        mylist.Add("@SSC_TypeCourse", insertdata[37].ToString());
        mylist.Add("@ITI_TypeCourse", insertdata[38].ToString());
        mylist.Add("@Add_TypeCourse", insertdata[39].ToString());
        mylist.Add("@Add_TypeCourse2", insertdata[40].ToString());
        //
        mylist.Add("@Graduation_EducationId", insertdata[41].ToString());
        mylist.Add("@Graduation_Institute", insertdata[42].ToString());
        mylist.Add("@Graduation_Admission", insertdata[43].ToString());
        mylist.Add("@Graduation_Passing", insertdata[44].ToString());
        mylist.Add("@Graduation_Trade", insertdata[45].ToString());
        mylist.Add("@Graduation_Marks", insertdata[46].ToString());
        mylist.Add("@Graduation_Grade", insertdata[47].ToString());
        mylist.Add("@Graduation_PassedAttempt", insertdata[48].ToString());
        mylist.Add("@Graduation_TypeCourse", insertdata[49].ToString());
        mylist.Add("@SSC_Subject", insertdata[50].ToString());
        mylist.Add("@ITI_Subject", insertdata[51].ToString());
        mylist.Add("@ITI_IsExperience", insertdata[52].ToString());
        mylist.Add("@ITI_ExperienceYrs", insertdata[53].ToString());
        mylist.Add("@Graduation_Subject", insertdata[54].ToString());
        mylist.Add("@Graduation_IsExperience", insertdata[55].ToString());
        mylist.Add("@Graduation_ExperienceYrs", insertdata[56].ToString());
        mylist.Add("@Instructor_Trade", insertdata[57].ToString());
        mylist.Add("@Diploma_Institute", insertdata[58].ToString());
        mylist.Add("@Diploma_Admission", insertdata[59].ToString());
        mylist.Add("@Diploma_Passing", insertdata[60].ToString());
        mylist.Add("@Diploma_Trade", insertdata[61].ToString());
        mylist.Add("@Diploma_Marks", insertdata[62].ToString());
        mylist.Add("@Diploma_Grade", insertdata[63].ToString());
        mylist.Add("@Diploma_PassedAttempt", insertdata[64].ToString());
        mylist.Add("@Diploma_TypeCourse", insertdata[65].ToString());
        mylist.Add("@Diploma_Subject", insertdata[66].ToString());
        mylist.Add("@Diploma_IsExperience", insertdata[67].ToString());
        mylist.Add("@Diploma_ExperienceYrs", insertdata[68].ToString());

        //new education HSC added
        mylist.Add("@HSC_Institute", insertdata[69].ToString());
        mylist.Add("@HSC_Admission", insertdata[70].ToString());
        mylist.Add("@HSC_Passing", insertdata[71].ToString());
        mylist.Add("@HSC_Trade", insertdata[72].ToString());
        mylist.Add("@HSC_Marks", insertdata[73].ToString());
        mylist.Add("@HSC_Grade", insertdata[74].ToString());
        mylist.Add("@HSC_PassedAttempt", insertdata[75].ToString());
        mylist.Add("@HSC_TypeCourse", insertdata[76].ToString());
        mylist.Add("@HSC_Subject", insertdata[77].ToString());

	//new code for total marks
	mylist.Add("@SSC_MarksObtained", insertdata[78].ToString());
        mylist.Add("@SSC_MarksTotal", insertdata[79].ToString());
        mylist.Add("@ITI_MarksObtained", insertdata[80].ToString());
        mylist.Add("@ITI_MarksTotal", insertdata[81].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Insert_EduacationalData");
        return str;
    }

    public DataSet App_GET_EduacationalData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GET_EduacationalData");
        return ds;
    }

    public DataSet App_Get_ParentJobInfo(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_ParentJobInfo");
        return ds;
    }

    public string App_Insert_Update_ParentJobInfo(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@IsEmployee", insertdata[0].ToString());
        mylist.Add("@FatherSalutation", insertdata[1].ToString());
        mylist.Add("@Father_FirstName", insertdata[2].ToString());
        mylist.Add("@Father_MiddleName", insertdata[3].ToString());
        mylist.Add("@Father_LastName", insertdata[4].ToString());
        mylist.Add("@Father_DepartmentName", insertdata[5].ToString());
        mylist.Add("@Father_EmployeeNo", insertdata[6].ToString());
        mylist.Add("@Father_Designation", insertdata[7].ToString());
        mylist.Add("@MotherSalutation", insertdata[8].ToString());
        mylist.Add("@Mother_FirstName", insertdata[9].ToString());
        mylist.Add("@Mother_MiddleName", insertdata[10].ToString());
        mylist.Add("@Mother_LastName", insertdata[11].ToString());
        mylist.Add("@Mother_DepartmentName", insertdata[12].ToString());
        mylist.Add("@Mother_EmployeeNo", insertdata[13].ToString());
        mylist.Add("@Mother_Designation", insertdata[14].ToString());
        mylist.Add("@Added_IP", insertdata[15].ToString());
        mylist.Add("@reg_id", insertdata[16].ToString());
        mylist.Add("@Id", insertdata[17].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Insert_Update_ParentJobInfo");
        return str;

    }

    public DataSet App_Get_Photo_and_signature(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GET_Photo_and_signature");
        return ds;
    }

    public string App_Insert_Photo_and_signature(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@photo_name", insertdata[1].ToString());
        mylist.Add("@signature_name", insertdata[2].ToString());
        mylist.Add("@Added_Ip", insertdata[3].ToString());
        mylist.Add("@Id", insertdata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Insert_Photo_and_signature");
        return str;
    }

    public DataSet App_GetDocumentUser(string Document_Ids, string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_Ids", Document_Ids.ToString());
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetDocumentUser");
        return ds;
    }

    public DataSet App_GetApprovedDocuments(string Document_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_Ids", Document_Ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetApprovedDocuments");
        return ds;
    }

    public DataSet App_Get_UserDocumentsData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_App_Get_tbl_user_documents");
        return ds;
    }

    public DataSet App_GetUserAdditionalDoc(string Degree_Ids, string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_Ids", Degree_Ids.ToString());
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Job_GetUserAdditionalDoc");
        return ds;
    }

    public string App_Insert_UserDocuments(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@PDF_XML_UPDATE", insertdata[2].ToString());
        mylist.Add("@NonCreamyLayerCert", insertdata[3].ToString());
        mylist.Add("@AFCCert", insertdata[4].ToString());
        mylist.Add("@AdditionalDocument1_File", insertdata[5].ToString());
        mylist.Add("@AdditionalDocument1_Name", insertdata[6].ToString());
        mylist.Add("@AdditionalDocument2_File", insertdata[7].ToString());
        mylist.Add("@AdditionalDocument2_Name", insertdata[8].ToString());
        mylist.Add("@PDF_XML", insertdata[9].ToString());
        mylist.Add("@Birth_Certificate", insertdata[10].ToString());
        mylist.Add("@Caste_Certificate", insertdata[11].ToString());
        mylist.Add("@Added_Ip", insertdata[12].ToString());
        //
        mylist.Add("@Relevant_Certificate", insertdata[13].ToString());
        mylist.Add("@Pwd_Certificate", insertdata[14].ToString());
        mylist.Add("@ex_Servicemen_Certificate", insertdata[15].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Insert_UserDocuments");
        return str;
    }

    public DataSet App_GetApplicantFeesDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetApplicantFeesDetails");
        return ds;
    }

    public string App_Update_UserRegistration(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@first_name", Updatedata[0].ToString());
        mylist.Add("@middle_name", Updatedata[1].ToString());
        mylist.Add("@last_name", Updatedata[2].ToString());
        mylist.Add("@alternate_email", Updatedata[3].ToString());
        mylist.Add("@mobile_no", Updatedata[4].ToString());
        mylist.Add("@alternate_mobile_no", Updatedata[5].ToString());
        mylist.Add("@Mod_Ip", Updatedata[6].ToString());
        mylist.Add("@reg_Id", Updatedata[7].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Update_UserRegistration");
        return str;
    }

    public string App_UpdateUserPassword_by_Reg_Id(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateUserPassword_by_Reg_Id");
        return str;
    }

    public DataSet App_GetAppliedJobCompleted_byRegId(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetAppliedJobCompleted_byRegId");
        return ds;
    }

    public string App_Update_UploadChallanFees(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_id", Updatedata[0].ToString());
        mylist.Add("@Reg_id", Updatedata[1].ToString());
        mylist.Add("@Remitance_Date", Updatedata[2].ToString());
        mylist.Add("@Bank_Code", Updatedata[3].ToString());
        mylist.Add("@Bank_Branch", Updatedata[4].ToString());
        mylist.Add("@Journal_Number", Updatedata[5].ToString());
        mylist.Add("@Amount", Updatedata[6].ToString());
        mylist.Add("@Upload_Challan", Updatedata[7].ToString());
        mylist.Add("@Mod_IP", Updatedata[8].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Update_UploadChallanFees");
        return str;
    }

    public DataSet App_GetShipmentDetails(string job_id, string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@job_id", job_id.ToString());
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetShipmentDetails");
        return ds;
    }

    public string App_Update_ShipmentData(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_id", Updatedata[0].ToString());
        mylist.Add("@Reg_id", Updatedata[1].ToString());
        mylist.Add("@Amount", Updatedata[2].ToString());
        mylist.Add("@Order_id", Updatedata[3].ToString());
        mylist.Add("@IsPaid", Updatedata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Update_ShipmentData");
        return str;
    }
    public DataSet App_JobGetAppliedJob_Notification(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_JobGetAppliedJob_Notification");
        return ds;
    }

    //
    public string App_Update_user_registration(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@salutation", Updatedata[0].ToString());
        mylist.Add("@first_name", Updatedata[1].ToString());
        mylist.Add("@middle_name", Updatedata[2].ToString());
        mylist.Add("@last_name", Updatedata[3].ToString());
        mylist.Add("@date_of_birth", Updatedata[4].ToString());
        mylist.Add("@gender", Updatedata[5].ToString());
        mylist.Add("@primary_email", Updatedata[6].ToString());
        mylist.Add("@alternate_email", Updatedata[7].ToString());
        mylist.Add("@mobile_no", Updatedata[8].ToString());
        mylist.Add("@alternate_mobile_no", Updatedata[9].ToString());
        mylist.Add("@Mod_Ip", Updatedata[10].ToString());
        mylist.Add("@reg_Id", Updatedata[11].ToString());
        mylist.Add("@Person_With_Disability", Updatedata[12].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Update_user_registration");
        return str;
    }
    //
    public DataSet App_GetpasswordDetails(string emailid)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Email", emailid.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetPasswordByEmail");
        return ds;
    }

    public DataSet App_GetpasswordDetails1(string emailid, string Tpwd)//akash
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Email", emailid.ToString());
        mylist.Add("@TPwd", Tpwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetPasswordByEmail");
        return ds;
    }

    //added by rohit
    public DataSet App_GetpasswordDetailsnew(string emailid, string tpwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Email", emailid.ToString());
        mylist.Add("@tpwd", tpwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetPasswordByEmail");
        return ds;
    }
}