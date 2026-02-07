using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;
using System.Web.UI.WebControls;
using System.Windows.Forms;
/// <summary>
/// Summary description for Job_User
/// </summary>
public class Job_User : IJob_User
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion


    public Job_User()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataSet GetJobPostDetails(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetJobPostDetails");
        return ds;
    }
  
    public DataSet Get_Degree_ids(string Degree_ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_ids", Degree_ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_tbl_degree");
        return ds;
    }

    public DataSet GetUserData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_UserData");
        return ds;

    }

    public DataSet GetUserDataNew(string reg_id, string pwd) // Ankit
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        mylist.Add("@Tpwd", pwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_UserData");
        return ds;
    }

    public string Insert_user_registration(object[] insertdata)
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

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInserttbl_user_registration");
        return str;
    }
   
    public string Update_user_registration(object[] Updatedata)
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

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_user_registration");
        return str;
    }

    public DataSet GetUserPassword_by_Reg_Id(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetUserPassword_by_Reg_Id");
        return ds;
    }

    public string UpdateUserPassword_by_Reg_Id(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdateUserPassword_by_Reg_Id");
        return str;
    }

    public DataSet GetjobpostdatabyId(string Job_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_id", Job_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_getjobpostdatabyId");
        return ds;
    }



    //new code added by sagar

    public DataSet Get_Degree_ids_UG(string Degree_ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_ids", Degree_ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_tbl_degree_UG");
        return ds;
    }

    public DataSet Get_Specialization_Name_by_Specialization_ids(string Specialization_ids, string DegreeId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Specialization_ids", Specialization_ids.ToString());
        mylist.Add("@Degree_id", DegreeId.ToString());

        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_tbl_specializationName");
        return ds;
    }

    public DataSet Get_DegreeId_by_Degree_Name(string Degree_Name)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_name", Degree_Name.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_tbl_degree_GetDegreeID_by_Degree_name");
        return ds;
    }
    
    public DataSet Get_Degree_ids_PG(string Degree_ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_ids", Degree_ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_tbl_degree_PG");
        return ds;
    }


    //end new code by sagar 


    //New code by Vikas
    public DataSet GetUserDetails()
    {
        ds = objDal.ExecDataSet("uspGetUserDetails");
        return ds;
    }

    public string ValidateUser(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", reg_id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspValidateUser");
        return str;
    }


    public DataSet GetLoginDetails(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJobGetLoginDetails");
        return ds;
    }

    public string Update_Personal_Information(object[] Updatedata)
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
        mylist.Add("@Emp_Exchange_No", Updatedata[20].ToString());

        mylist.Add("@date_of_birth", Updatedata[21].ToString());
        mylist.Add("@Nationality", Updatedata[22].ToString());

        mylist.Add("@Religion", Updatedata[23].ToString());
        mylist.Add("@OtherReligion", Updatedata[24].ToString());

        mylist.Add("@Category", Updatedata[25].ToString());

        mylist.Add("@Person_With_Disability", Updatedata[26].ToString());
        mylist.Add("@Disability_Type", Updatedata[27].ToString());
        mylist.Add("@Disability_Percentage", Updatedata[28].ToString());

        mylist.Add("@GATE_Reg_No", Updatedata[29].ToString());

        mylist.Add("@ex_Servicemen", Updatedata[30].ToString());
        mylist.Add("@ex_Servicemen_Years", Updatedata[31].ToString());
        mylist.Add("@ex_Servicemen_Status", Updatedata[32].ToString());
        mylist.Add("@ex_Service_DateOfRetirement", Updatedata[33].ToString());

        mylist.Add("@Is_MDL_Employee", Updatedata[34].ToString());
        mylist.Add("@MDL_Employee_No", Updatedata[35].ToString());

        mylist.Add("@Line1", Updatedata[36].ToString());
        mylist.Add("@Line2", Updatedata[37].ToString());
        mylist.Add("@Line3", Updatedata[38].ToString());
        mylist.Add("@City", Updatedata[39].ToString());
        mylist.Add("@State", Updatedata[40].ToString());
        mylist.Add("@Pin_Code", Updatedata[41].ToString());

        mylist.Add("@IsValidate", Updatedata[42].ToString());
        mylist.Add("@Added_Ip", Updatedata[43].ToString());
        mylist.Add("@reg_Id", Updatedata[44].ToString());
        mylist.Add("@Id", Updatedata[45].ToString());

        mylist.Add("@ExtraField1", Updatedata[46].ToString());
        mylist.Add("@ExtraField2", Updatedata[47].ToString());
        mylist.Add("@ExtraField3", Updatedata[48].ToString());
        mylist.Add("@ExtraField4", Updatedata[49].ToString());
        mylist.Add("@ExtraField5", Updatedata[50].ToString());
        mylist.Add("@Age_relaxation_sought", Updatedata[51].ToString());
        mylist.Add("@Age_As_On", Updatedata[52].ToString());
        mylist.Add("@Test_centerId", Updatedata[53].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdatePersonalInfo");
        return str;
    }


    //Code ends

    //added by sagar
    public DataSet GetCompany_Type()
    {
        ds = objDal.ExecDataSet("dbo_mdl.UspJob_GetCompanyType");
        return ds;
    }

    public string Insert_Eduacational_And_ExperienceData(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@graduation_name", insertdata[1].ToString());
        mylist.Add("@post_graduation_name", insertdata[2].ToString());
        mylist.Add("@graduation_spe_name", insertdata[3].ToString());
        mylist.Add("@Diploma_name", insertdata[4].ToString());
        mylist.Add("@post_graduation_spe_name", insertdata[5].ToString());
        mylist.Add("@ssc_pass_date", insertdata[6].ToString());
        mylist.Add("@hsc_pass_date", insertdata[7].ToString());
        mylist.Add("@graduation_pass_date", insertdata[8].ToString());
        mylist.Add("@post_graduation_pass_date", insertdata[9].ToString());
        mylist.Add("@diploma_pass_date", insertdata[10].ToString());
        mylist.Add("@ssc_perc", insertdata[11].ToString());
        mylist.Add("@hsc_perc", insertdata[12].ToString());
        mylist.Add("@graduation_perc", insertdata[13].ToString());
        mylist.Add("@post_graduation_perc", insertdata[14].ToString());
        mylist.Add("@diploma_perc", insertdata[15].ToString());
        mylist.Add("@ssc_grade", insertdata[16].ToString());
        mylist.Add("@hsc_grade", insertdata[17].ToString());
        mylist.Add("@graduation_grade", insertdata[18].ToString());
        mylist.Add("@post_graduation_grade", insertdata[19].ToString());
        mylist.Add("@diploma_grade", insertdata[20].ToString());
        mylist.Add("@ssc_type_of_cource", insertdata[21].ToString());
        mylist.Add("@hsc_type_of_cource", insertdata[22].ToString());
        mylist.Add("@graduation_type_of_cource", insertdata[23].ToString());
        mylist.Add("@post_graduation_type_of_cource", insertdata[24].ToString());
        mylist.Add("@diploma_type_of_cource", insertdata[25].ToString());
        mylist.Add("@academic_info", insertdata[26].ToString());
        mylist.Add("@Added_Ip", insertdata[27].ToString());
        mylist.Add("@Work_Experience_XMLDynamic", insertdata[28].ToString());
        mylist.Add("@Mod_Ip", insertdata[29].ToString());
        //
        mylist.Add("@other_cource_name", insertdata[30].ToString());
        mylist.Add("@other_degree_name", insertdata[31].ToString());
        mylist.Add("@other_specialization_name", insertdata[32].ToString());
        mylist.Add("@other_cource_duration", insertdata[33].ToString());
        mylist.Add("@other_pass_date", insertdata[34].ToString());
        mylist.Add("@other_perc", insertdata[35].ToString());
        mylist.Add("@other_grade", insertdata[36].ToString());
        mylist.Add("@other_type_of_cource", insertdata[37].ToString());
        mylist.Add("@Id", insertdata[38].ToString());

        //Added by sagar
        mylist.Add("@SSC_InstituteName", insertdata[39].ToString());
        mylist.Add("@HSC_InstituteName", insertdata[40].ToString());
        mylist.Add("@UG_InstituteName", insertdata[41].ToString());
        mylist.Add("@PG_InstituteName", insertdata[42].ToString());
        mylist.Add("@Diploma_InstituteName", insertdata[43].ToString());
        mylist.Add("@Other_InstituteName", insertdata[44].ToString());
        mylist.Add("@Diploma_Duration", insertdata[45].ToString());
        mylist.Add("@IsFresher", insertdata[46].ToString());
        //
        mylist.Add("@graduation_Duration", insertdata[47].ToString());
        mylist.Add("@post_graduation_duration", insertdata[48].ToString());
        //

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_Eduacational_And_ExperienceData");
        return str;
    }

    public DataSet GetEducation_Type()
    {
        ds = objDal.ExecDataSet("dbo_mdl.UspJob_GetEducation_Type");
        return ds;
    }

    public DataSet GetGradeData()
    {
        ds = objDal.ExecDataSet("dbo_mdl.UspJob_GetGradeData");
        return ds;

    }

    public DataSet Get_Eduacational_And_ExperienceData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GET_Eduacational_And_ExperienceData");
        return ds;
    }

    public string UpdateWork_ExperienceDeleteStatus(string WorkExperienceID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@work_experienceID", WorkExperienceID.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdateWork_ExperienceDeleteStatus");
        return str;
    }

    public DataSet GetDynamicFieldsByJobId(string Job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Id", Job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetDynamicFieldsByJobId");
        return ds;
    }

    public string Insert_Photo_and_signature(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@photo_name", insertdata[1].ToString());
        mylist.Add("@signature_name", insertdata[2].ToString());
        mylist.Add("@Added_Ip", insertdata[3].ToString());
        mylist.Add("@Id", insertdata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_Photo_and_signature");
        return str;
    }

    public DataSet Get_Photo_and_signature(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GET_Photo_and_signature");
        return ds;
    }

    //ADDED
    public DataSet GetApprovedDocuments(string Document_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_Ids", Document_Ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetApprovedDocuments");
        return ds;
    }

    public DataSet Get_UserDocumentsData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "UspJob_Get_tbl_user_documents");
        return ds;
    }

    public DataSet GetDocumentsId(string Job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Id", Job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetDocumentIds");
        return ds;
    }

    public DataSet Isuser_documentsAvailable(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Isuser_documentsAvailable");
        return ds;
    }
    public string Insert_UserDocuments(object[] insertdata)
    {
        

        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@PDF_XML", insertdata[2].ToString());
        mylist.Add("@Added_Ip", insertdata[3].ToString());
        mylist.Add("@PDF_XML_UPDATE", insertdata[4].ToString());
        mylist.Add("@PDF_XMLAdditionalDoc", insertdata[5].ToString());
        mylist.Add("@PDF_XML_AddDocUPDATE", insertdata[6].ToString());

        mylist.Add("@PDF_XML_ExtraDoc", insertdata[7].ToString());
        mylist.Add("@PDF_XML_ExtraDocUPDATE", insertdata[8].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_UserDocuments");
        return str;


    }

    public string Insert_ProcessingFees(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@DateOfRemitance", insertdata[2].ToString());
        mylist.Add("@BankCode", insertdata[3].ToString());
        mylist.Add("@BankBranch", insertdata[4].ToString());
        mylist.Add("@Added_Ip", insertdata[5].ToString());
        mylist.Add("@Journal_number", insertdata[6].ToString());
        mylist.Add("@Transaction_Amount", insertdata[7].ToString());
        mylist.Add("@ChalanFileName", insertdata[8].ToString());


        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_ProcessingFees");
        return str;
    }

    // Added by Ananta
    public DataSet GetCaste()
    {
        ds = objDal.ExecDataSet("dbo_mdl.UspJob_GetCaste");
        return ds;
    }

    public string Update_Personal_Information_Non_Executive(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@IsApplied", insertdata[0].ToString());
        mylist.Add("@Adv_Ref_No", insertdata[1].ToString());
        mylist.Add("@Post_Applied_for", insertdata[2].ToString());
        mylist.Add("@salutation", insertdata[3].ToString());
        mylist.Add("@first_name", insertdata[4].ToString());
        mylist.Add("@middle_name", insertdata[5].ToString());
        mylist.Add("@last_name", insertdata[6].ToString());
        mylist.Add("@Father_salutation", insertdata[7].ToString());
        mylist.Add("@Father_First_Name", insertdata[8].ToString());
        mylist.Add("@Father_Middle_Name", insertdata[9].ToString());
        mylist.Add("@Father_Last_Name", insertdata[10].ToString());
        mylist.Add("@gender", insertdata[11].ToString());
        mylist.Add("@Marital_Status", insertdata[12].ToString());
        mylist.Add("@Husband_Salutation", insertdata[13].ToString());
        mylist.Add("@Husband_First_Name", insertdata[14].ToString());
        mylist.Add("@Husband_Middle_Name", insertdata[15].ToString());
        mylist.Add("@Husband_Last_Name", insertdata[16].ToString());
        mylist.Add("@primary_email", insertdata[17].ToString());
        mylist.Add("@alternate_email", insertdata[18].ToString());
        mylist.Add("@mobile_no", insertdata[19].ToString());
        mylist.Add("@alternate_mobile_no", insertdata[20].ToString());
        mylist.Add("@Nationality", insertdata[21].ToString());
        mylist.Add("@State_of_Domicile", insertdata[22].ToString());
        mylist.Add("@Emp_Exchange_No", insertdata[23].ToString());
        mylist.Add("@GATE_Reg_No", insertdata[24].ToString());
        mylist.Add("@ESIC_No_NE", insertdata[25].ToString());
        mylist.Add("@date_of_birth", insertdata[26].ToString());
        mylist.Add("@Religion", insertdata[27].ToString());
        mylist.Add("@OtherReligion", insertdata[28].ToString());
        mylist.Add("@Caste_NE", insertdata[29].ToString());
        mylist.Add("@Category", insertdata[30].ToString());
        mylist.Add("@Person_With_Disability", insertdata[31].ToString());
        mylist.Add("@Disability_Type", insertdata[32].ToString());
        mylist.Add("@Disability_Percentage", insertdata[33].ToString());
        mylist.Add("@ex_Servicemen", insertdata[34].ToString());
        mylist.Add("@ex_Servicemen_Years", insertdata[35].ToString());
        mylist.Add("@ex_Servicemen_Status", insertdata[36].ToString());
        mylist.Add("@ex_Service_DateOfRetirement", insertdata[37].ToString());
        mylist.Add("@Is_MDL_Employee", insertdata[38].ToString());
        mylist.Add("@MDL_Employee_No", insertdata[39].ToString());
        mylist.Add("@Driving_License", insertdata[40].ToString());
        mylist.Add("@Is_MDL_Apprentice", insertdata[41].ToString());
        mylist.Add("@Line1", insertdata[42].ToString());
        mylist.Add("@Line2", insertdata[43].ToString());
        mylist.Add("@Line3", insertdata[44].ToString());
        mylist.Add("@City", insertdata[45].ToString());
        mylist.Add("@State", insertdata[46].ToString());
        mylist.Add("@Pin_Code", insertdata[47].ToString());
        mylist.Add("@IsValidate", insertdata[48].ToString());
        mylist.Add("@Added_Ip", insertdata[49].ToString());
        mylist.Add("@reg_Id", insertdata[50].ToString());
        mylist.Add("@Id", insertdata[51].ToString());
        mylist.Add("@ExtraField1", insertdata[52].ToString());
        mylist.Add("@ExtraField2", insertdata[53].ToString());
        mylist.Add("@ExtraField3", insertdata[54].ToString());
        mylist.Add("@ExtraField4", insertdata[55].ToString());
        mylist.Add("@ExtraField5", insertdata[56].ToString());
        mylist.Add("@Age_relaxation_sought", insertdata[57].ToString());
        mylist.Add("@Age_As_On", insertdata[58].ToString());
        mylist.Add("@is_Driving_Lincense", insertdata[59].ToString());

        mylist.Add("@Driving_License_Number", insertdata[60].ToString());
        mylist.Add("@Test_centerId", insertdata[61].ToString());

        mylist.Add("@MDL_Employee_XMLDynamic", insertdata[62].ToString());
        mylist.Add("@Is_disciplinary", insertdata[63].ToString());
        mylist.Add("@Disciplinary_Detail", insertdata[64].ToString());

        mylist.Add("@Apprentice_Start_Date", insertdata[65].ToString());
        mylist.Add("@Apprentice_End_Date", insertdata[66].ToString());
        mylist.Add("@Apprentice_Duration", insertdata[67].ToString());
        //
        mylist.Add("@Is_work_in_shipbuilding_industry", insertdata[68].ToString());
        //
        mylist.Add("@Scribe_sts", insertdata[69].ToString());
        mylist.Add("@OnlineExamTraning", insertdata[70].ToString());

        //added by rohit 22-02-2023
        mylist.Add("@pLine1", insertdata[71].ToString());
        mylist.Add("@pLine2", insertdata[72].ToString());
        mylist.Add("@pLine3", insertdata[73].ToString());
        mylist.Add("@pCity", insertdata[74].ToString());
        mylist.Add("@pState", insertdata[75].ToString());
        mylist.Add("@pPin_Code", insertdata[76].ToString());
        //added by rohit 22-02-2023


        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdatePersonalInfo_Non_Executive");
        return str;
    }

    public string Insert_Update_Education_ExperienceData_Non_Executive(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@SSC_Course", insertdata[1].ToString());
        mylist.Add("@SSC_InstituteName", insertdata[2].ToString());
        mylist.Add("@SSC_YearPassing", insertdata[3].ToString());
        mylist.Add("@SSC_Subject", insertdata[4].ToString());
        mylist.Add("@SSC_Percentage", insertdata[5].ToString());
        mylist.Add("@SSC_Class", insertdata[6].ToString());
        mylist.Add("@HSC_Course", insertdata[7].ToString());
        mylist.Add("@HSC_InstituteName", insertdata[8].ToString());
        mylist.Add("@HSC_YearPassing", insertdata[9].ToString());
        mylist.Add("@HSC_Subject", insertdata[10].ToString());
        mylist.Add("@HSC_Percentage", insertdata[11].ToString());
        mylist.Add("@HSC_Class", insertdata[12].ToString());
        mylist.Add("@ITI_Course", insertdata[13].ToString());
        mylist.Add("@ITI_InstituteName", insertdata[14].ToString());
        mylist.Add("@ITI_YearPassing", insertdata[15].ToString());
        mylist.Add("@ITI_Subject", insertdata[16].ToString());
        mylist.Add("@ITI_Percentage", insertdata[17].ToString());
        mylist.Add("@ITI_Class", insertdata[18].ToString());
        mylist.Add("@Apprentice_Course", insertdata[19].ToString());
        mylist.Add("@Apprentice_InstituteName", insertdata[20].ToString());
        mylist.Add("@Apprentice_YearPassing", insertdata[21].ToString());
        mylist.Add("@Apprentice_Subject", insertdata[22].ToString());
        mylist.Add("@Apprentice_Percentage", insertdata[23].ToString());
        mylist.Add("@Apprentice_Class", insertdata[24].ToString());
        mylist.Add("@Diploma_Course", insertdata[25].ToString());
        mylist.Add("@Diploma_InstituteName", insertdata[26].ToString());
        mylist.Add("@Diploma_YearPassing", insertdata[27].ToString());
        mylist.Add("@Diploma_Subject", insertdata[28].ToString());
        mylist.Add("@Diploma_Percentage", insertdata[29].ToString());
        mylist.Add("@Diploma_Class", insertdata[30].ToString());
        mylist.Add("@Other_Course", insertdata[31].ToString());
        mylist.Add("@Other_InstituteName", insertdata[32].ToString());
        mylist.Add("@Other_YearPassing", insertdata[33].ToString());
        mylist.Add("@Other_Subject", insertdata[34].ToString());
        mylist.Add("@Other_Percentage", insertdata[35].ToString());
        mylist.Add("@Other_Class", insertdata[36].ToString());
        mylist.Add("@Other_academic_info", insertdata[37].ToString());
        mylist.Add("@Work_Experience_XMLDynamic", insertdata[38].ToString());
        //mylist.Add("@Work_Experience_XMLDynamic", "");
        mylist.Add("@Added_IP", insertdata[39].ToString());
        mylist.Add("@Id", insertdata[40].ToString());
        mylist.Add("@IsFresher", insertdata[41].ToString());
        //new
        mylist.Add("@Diploma_No_Of_Sem", insertdata[42].ToString());
        //mylist.Add("@Diploma_Marks_XMLDynamic", insertdata[43].ToString());
        mylist.Add("@Diploma_Marks_XMLDynamic", "");
        mylist.Add("@Degree_Course_Name", insertdata[44].ToString());
        mylist.Add("@Degree_InstituteName", insertdata[45].ToString());
        mylist.Add("@Degree_YearPassing", insertdata[46].ToString());
        mylist.Add("@Degree_No_Of_Sem", insertdata[47].ToString());
        //mylist.Add("@Degree_Marks_XMLDynamic", insertdata[48].ToString());
        mylist.Add("@Degree_Marks_XMLDynamic", "");
        mylist.Add("@Degree_Percentage", insertdata[49].ToString());
        mylist.Add("@Degree_Class", insertdata[50].ToString());
        mylist.Add("@Degree_SpecializationId", insertdata[51].ToString());
        //
        mylist.Add("@SSCMediumOfPassing", insertdata[52].ToString());
        mylist.Add("@HSC_MediumOfPassing", insertdata[53].ToString());
        mylist.Add("@ITI_MediumOfPassing", insertdata[54].ToString());
        mylist.Add("@ApprenticeMediumOfPassing", insertdata[55].ToString());
        mylist.Add("@Diploma_MediumOfPassing", insertdata[56].ToString());
        mylist.Add("@Degree_MediumOfPassing", insertdata[57].ToString());
        mylist.Add("@Other_MediumOfPassing", insertdata[58].ToString());
        //
        mylist.Add("@MDL_Employee_XMLDynamic", insertdata[59].ToString());
        //mylist.Add("@MDL_Employee_XMLDynamic", "");
        //
        mylist.Add("@Apprentice_Trade_Id", insertdata[60].ToString());
       // mylist.Add("@MDL_Employee_XMLDynamic", insertdata[].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_Update_Education_ExperienceData_Non_Executive");
        return str;
    }

    public DataSet Get_Eduacational_ExperienceData_Non_Executive(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_Eduacational_ExperienceData_Non_Executive");
        return ds;
    }

    public string UpdateWork_Experience_NonExecutive_DelSts(string WorkExperienceID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@work_experienceID", WorkExperienceID.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdateWork_Experience_NonExecutive_DelSts");
        return str;
    }

    public string Insert_Update_ParentJobInfo_Non_Executive(object[] insertdata)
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

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_Update_ParentJobInfo_Non_Executive");
        return str;

    }

    public DataSet Get_ParentJobInfo_Non_Executive(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_ParentJobInfo_Non_Executive");
        return ds;
    }
     

    //added by sagar
    public DataSet Get_ExtraFieldApprovedDocuments(string UsermstDocumentsId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@UsermstDocumentsId", UsermstDocumentsId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_Extra_ApprovedDocuments");
        return ds;
    }

    public DataSet GetJobDataByJobId(string Job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Id", Job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetJobDataByJobId");
        return ds;
    }

    public DataSet GetUserData_by_Regid(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUserData_by_Regid");
        return ds;
    } 

    public DataSet GetUserData_by_Regid_AND_JobId(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUserData_by_Regid_AND_JobId");
        return ds;
    }

    public DataSet GetWorkExperinceDataByReg_id(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUserWork_ExperienceData_by_Regid");
        return ds;
    }

    public DataSet GetUserDocumentsByReg_id(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUserDocumentby_Regid");
        return ds;
    }

    public DataSet GetDegreeName(string degreeid)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_Id", degreeid.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetDegreeNameById");
        return ds;
    }

    public DataSet GetSpecilizationName(string Specilization_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Specilization_Id", Specilization_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetSpecilizationNameById");
        return ds;
    }

    public DataSet GetGradeName(string GradeId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Grade_Id", GradeId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetGradeNamebyId");
        return ds;
    }

    public DataSet GetCourceTypeName(string CourceType_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@CourceType_Id", CourceType_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEducation_TypeById");
        return ds;
    }

    public DataSet Gettbl_post_jobByID(string Job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGettbl_post_jobByID");
        return ds;
    }
   
    public DataSet GetAppliedJob_byRegId(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetAppliedJob_byRegId");
        return ds;
    }

    public DataSet GetUserInfo_byRegId(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUserInfo_byRegId");
        return ds;
    }

    public DataSet GetUserInfo_byRegId1(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUserInfo_byRegId1");
        return ds;
    }
     
    public DataSet Get_ProcessingFeesDetails(string reg_id, string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        mylist.Add("@Id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_ProcessingFeesBy_Reg_ID");
        return ds;
    }

    public string FinalUserSubmit_by_Regid_AND_JobId(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Mod_Ip", insertdata[2].ToString());
        mylist.Add("@ProcessingFees", insertdata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_FinalUserSubmit_by_Regid_AND_JobId");
        return str;

    }

    public DataSet GetAppliedJobCompleted_byRegId(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetAppliedJobCompleted_byRegId");
        return ds;
    }

    //ADDED BY sagar 5 10 2016
    public DataSet GetNEUserData_by_Regid_AND_JobId(object[] insertdata)
    {
            Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetNE_UserData_by_Regid_AND_JobId");
        return ds;
    }

    public DataSet obj_JobUserforAds(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_obj_JobUserforAds");
        return ds;
    }


    public DataSet GetNE_User_Work_ExperienceData_by_Regid(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetNE_UserWork_ExperienceData_by_Regid");
        return ds;
    }
    
    public DataSet GetNEAppliedJobCompleted_byRegId(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetNEAppliedJobCompleted_byRegId");
        return ds;
    }

    public DataSet GetCompany_TypeByID(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJobGetCompany_TypeByID");
        return ds;
    }

    //added by sagar
    public DataSet GetSelectedDegreeByIds(string Degree_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_Ids", Degree_Ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetSelectedDegreeByIds");
        return ds;
    }
    public DataSet GetUserAdditionalDoc(string Degree_Ids, string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_Ids", Degree_Ids.ToString());
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetUserAdditionalDoc");
        return ds;
    }
    public DataSet GetDocumentUser(string Document_Ids, string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_Ids", Document_Ids.ToString());
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetDocumentUser");
        return ds;
    }

    public DataSet GetpasswordDetails(string emailid)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Email", emailid.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetPasswordByEmail");
        return ds;
    }

    //New By Ankit 17.05.2023
    public DataSet GetpasswordDetailsNew(string emailid,string Tpwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Email", emailid.ToString());
        mylist.Add("@TPwd", Tpwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetPasswordByEmail");
        return ds;
    }

    public string CheckIfAlreadyApplied(string reg_id, string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        mylist.Add("@Id", id.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspCheckIfAlreadyApplied");
        return str;
    }

    public DataSet GetRegistrationDetailsByEmailID(string email_id)
    {
        Dictionary<string, string> objMyList = new Dictionary<string, string>();
        objMyList.Add("@email_id", email_id.ToString());
        DataSet ds = objDal.ExcuteDataSetProcwithParam(objMyList, "uspGetRegistrationDetailsByEmailID");
        return ds;
    }
    public DataSet JobGetAppliedJob_Notification(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetAppliedJob_Notification");
        return ds;
    }
    //added by sagar
    public DataSet GetJobList(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetJobList");
        return ds;
    }
    public DataSet GetJobNotApplied(string Jobids, string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Jobids", Jobids.ToString());
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetJobNotApplied");
        return ds;
    }

    public string Insert_PEMEForm(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@PEME_File", insertdata[2].ToString());
        mylist.Add("@Police_VerificationFile", insertdata[3].ToString());
        mylist.Add("@Added_Ip", insertdata[4].ToString());
        mylist.Add("@PEME_Date", insertdata[5].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_InsertPEMEDetail");
        return str;
    }
    public string Insert_SignedAppointmentLetter(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@UserSignedAppointment_Letter", insertdata[2].ToString());
        mylist.Add("@Added_Ip", insertdata[3].ToString());
        mylist.Add("@Tentative_Joining_Date", insertdata[4].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_SignedAppointmentLetter");
        return str;
    }

    public DataSet GetUser_Extra_DocumentDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUser_Extra_DocumentDetails");
        return ds;
    }
    public string UpdateExtraDocDeleteStatus(string ExtraDocId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ExtraDocId", ExtraDocId.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdateExtra_DocumentDeleteStatus");
        return str;
    }
    public string Insert_User_Attestation_Form(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@userAttestation_File_Name", insertdata[2].ToString());
        mylist.Add("@Added_Ip", insertdata[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_User_Attestation_Form");
        return str;
    }

    public DataSet Get_User_DegreeMarks_NE(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_User_DegreeMarks_NE");
        return ds;
    }
    public DataSet Get_User_DiplomaMarks_NE(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_User_DiplomaMarks_NE");
        return ds;
    }

    public DataSet Get_Job_test_center(string TestcenterIds)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", TestcenterIds.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Job_test_center");
        return ds;
    }
    public DataSet Get_tbl_degreeNE(string Degree_ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_ids", Degree_ids.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGet_tbl_degreeNE");
        return ds;
    }

    public DataSet GetAppliedJobDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetAppliedJobDetails");
        return ds;
    }

    //
    public DataSet GetLogin_Info(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetLogin_Info");
        return ds;
    }

   

    public string LockUser(string attempts, string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_LockUser");
        return str;
    }

    public string SetCountOfAttempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_SetCountOfAttempt");
        return str;
    }

    public string InitialiseLogin_UserCount(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInitialiseTheCount");
        return str;
    }
    //

    public DataSet GetMDL_EmployeeData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetMDL_EmployeeData");
        return ds;
        //  uspGet_UserData
    }
    //

    public string Update_MDLEmployeeDeleteStatus(string Emp_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Emp_Id", Emp_Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_MDLEmployeeDeleteStatus");
        return str;
    }

    public string Insert_ProcessingFees_Online(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@Job_reg_No", insertdata[2].ToString());
        mylist.Add("@Transaction_Amount", insertdata[3].ToString());
        mylist.Add("@Payment_Mode", insertdata[4].ToString());
        mylist.Add("@payment_reference", insertdata[5].ToString());
        mylist.Add("@payment_type", insertdata[6].ToString());
        mylist.Add("@payment_detail", insertdata[7].ToString());
        mylist.Add("@card_bank_name", insertdata[8].ToString());
        mylist.Add("@card_type", insertdata[9].ToString());
        mylist.Add("@Added_Ip", insertdata[10].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_ProcessingFees_Online");
        return str;

    }

    public DataSet GetPaymentDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetPaymentDetails");
        return ds;
    }


    #region Document


    //public string Insert_Photo_and_signature_Non_Executive(object[] insertdata)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();

    //    mylist.Add("@reg_id", insertdata[0].ToString());
    //    mylist.Add("@photo_name", insertdata[1].ToString());
    //    mylist.Add("@signature_name", insertdata[2].ToString());
    //    mylist.Add("@Added_Ip", insertdata[3].ToString());
    //    mylist.Add("@Id", insertdata[4].ToString());
    //    string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_Photo_and_signature_Non_Executive");
    //    return str;
    //}

    //public DataSet Get_Photo_and_signature_Non_Executive(string reg_id)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@reg_id", reg_id.ToString());
    //    ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GET_Photo_and_signature_Non_Executive");
    //    return ds;
    //}

    #endregion Document Non Executive

    //
    public string Unlock_Login_User(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Unique_Reg_Id", data[0].ToString());
        mylist.Add("@Mod_Ip", data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Unlock_Login_User");
        return str;
    }
    public DataSet Get_Applicant_Job_Data(string Job_reg_No)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_reg_No", Job_reg_No);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Applicant_Job_Data");
        return ds;
    }
    public string Insert_ProcessingFees_Online_AdminEnd(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", data[0].ToString());
        mylist.Add("@Id", data[1].ToString());
        mylist.Add("@Job_reg_No", data[2].ToString());
        mylist.Add("@Transaction_Amount", data[3].ToString());
        mylist.Add("@Payment_Mode", data[4].ToString());
        mylist.Add("@payment_reference", data[5].ToString());
        mylist.Add("@payment_type", data[6].ToString());
        mylist.Add("@payment_detail", data[7].ToString());
        mylist.Add("@card_bank_name", data[8].ToString());
        mylist.Add("@card_type", data[9].ToString());
        mylist.Add("@Added_Ip", data[10].ToString());
        mylist.Add("@Added_by", data[11].ToString());
        mylist.Add("@DateOfRemitance", data[12].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Insert_ProcessingFees_Online_AdminEnd");
        return str;

    }



    //New Module
    public string InsertUpdatePEMEDetail(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_Id", data[0].ToString());
        mylist.Add("@Job_Id", data[1].ToString());
        mylist.Add("@PEME_Date", data[2].ToString());
        mylist.Add("@PhotoIdentityVerifiedSts", data[3].ToString());
        mylist.Add("@FrequentHeadachesSts", data[4].ToString());
        mylist.Add("@AnydefectsInVisionSts", data[5].ToString());
        mylist.Add("@HighBloodPressureSts", data[6].ToString());
        mylist.Add("@HeartDiseasesSts", data[7].ToString());
        mylist.Add("@ChestPainSts", data[8].ToString());
        mylist.Add("@AsthmaSts", data[9].ToString());
        mylist.Add("@JointPainsSts", data[10].ToString());
        mylist.Add("@HerniaSts", data[11].ToString());
        mylist.Add("@EarInfectionsSts", data[12].ToString());
        mylist.Add("@TyphoidSts", data[13].ToString());
        mylist.Add("@DiabetesSts", data[14].ToString());
        mylist.Add("@UrinarySts", data[15].ToString());
        mylist.Add("@FitsSts", data[16].ToString());
        mylist.Add("@ChronicNeckPainSts", data[17].ToString());
        mylist.Add("@PepticUlcerSts", data[18].ToString());
        mylist.Add("@VenerealDiseaseSts", data[19].ToString());
        mylist.Add("@PastAccidentsSts", data[20].ToString());
        mylist.Add("@PastOperationsSts", data[21].ToString());
        mylist.Add("@PsychologicalSts", data[22].ToString());
        mylist.Add("@SkinDiseaseSts", data[23].ToString());
        mylist.Add("@KidneyStonesSts", data[24].ToString());
        mylist.Add("@LiverDiseaseSts", data[25].ToString());
        mylist.Add("@RemarksAddnInformation", data[26].ToString());
        mylist.Add("@FamilyHistory", data[27].ToString());
        mylist.Add("@Added_Ip", data[28].ToString());
        mylist.Add("@Applicant_Id", data[29].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_InsertUpdatePEMEDetail");
        return str;

    }


    public DataSet GetPEMEDetailsWhere(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetPEMEDetailsWhere");
        return ds;
    }

    //Attestation Form
    public string Insert_Update_AttestationDetails(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Name", data[0].ToString());
        mylist.Add("@PresentResidentialAddress", data[1].ToString());
        mylist.Add("@PoliceStationNearestAddress", data[2].ToString());
        mylist.Add("@AuthorityCompleteAddress", data[3].ToString());
        mylist.Add("@HomeAddress", data[4].ToString());
        mylist.Add("@ROPakAddress", data[5].ToString());
        mylist.Add("@AttestationAddnAddresss_XMLDynamic", data[6].ToString());
        mylist.Add("@FName", data[7].ToString());
        mylist.Add("@FBirthPlace", data[8].ToString());
        mylist.Add("@FOccupation", data[9].ToString());
        mylist.Add("@FPostalAddress", data[10].ToString());
        mylist.Add("@FHomeAddress", data[11].ToString());
        mylist.Add("@MName", data[12].ToString());
        mylist.Add("@MBirthPlace", data[13].ToString());
        mylist.Add("@MOccupation", data[14].ToString());
        mylist.Add("@MPostalAddress", data[15].ToString());
        mylist.Add("@MHomeAddress", data[16].ToString());
        mylist.Add("@WHName", data[17].ToString());
        mylist.Add("@WHSBirthPlace", data[18].ToString());
        mylist.Add("@WHSOccupation", data[19].ToString());
        mylist.Add("@WHSPostalAddress", data[20].ToString());
        mylist.Add("@WHSHomeAddress", data[21].ToString());
        mylist.Add("@BName", data[22].ToString());
        mylist.Add("@BBirthPlace", data[23].ToString());
        mylist.Add("@BOccupation", data[24].ToString());
        mylist.Add("@BPostalAddress", data[25].ToString());
        mylist.Add("@BHomeAddress", data[26].ToString());
        mylist.Add("@SName", data[27].ToString());
        mylist.Add("@SBirthPlace", data[28].ToString());
        mylist.Add("@SOccupation", data[29].ToString());
        mylist.Add("@SPostalAddress", data[30].ToString());
        mylist.Add("@SHomeAddress", data[31].ToString());
        mylist.Add("@ForeignChildName1", data[32].ToString());
        mylist.Add("@ForeignChildNationality1", data[33].ToString());
        mylist.Add("@ForeignChildBirthPlace1", data[34].ToString());
        mylist.Add("@ForeignChildCountryStuding1", data[35].ToString());
        mylist.Add("@ForeignChildStudingCountryDate1", data[36].ToString());
        mylist.Add("@ForeignChildName2", data[37].ToString());
        mylist.Add("@ForeignChildNationality2", data[38].ToString());
        mylist.Add("@ForeignChildBirthPlace2", data[39].ToString());
        mylist.Add("@ForeignChildCountryStuding2", data[40].ToString());
        mylist.Add("@ForeignChildStudingCountryDate2", data[41].ToString());
        mylist.Add("@Nationality", data[42].ToString());
        mylist.Add("@DOB", data[43].ToString());
        mylist.Add("@PresentAge", data[44].ToString());
        mylist.Add("@AgeAtMatriculation", data[45].ToString());
        mylist.Add("@PlaceofBirth", data[46].ToString());
        mylist.Add("@DistrictStateToBelong", data[47].ToString());
        mylist.Add("@DistrictStateToOriginallyBelong", data[48].ToString());
        mylist.Add("@Religion", data[49].ToString());
        mylist.Add("@IsMemberOfScheduleCaste", data[50].ToString());
        mylist.Add("@EducationalQualification_XMLDynamic", data[51].ToString());
        mylist.Add("@EmploymentDetails_XMLDynamic", data[52].ToString());
        mylist.Add("@ArrestedSts", data[53].ToString());
        mylist.Add("@ProsecutedSts", data[54].ToString());
        mylist.Add("@DetentionSts", data[55].ToString());
        mylist.Add("@BoundDownSts", data[56].ToString());
        mylist.Add("@FinedByCourtSts", data[57].ToString());
        mylist.Add("@ConvictedCourtOfLawSts", data[58].ToString());
        mylist.Add("@DebarredRusticatedSts", data[59].ToString());
        mylist.Add("@DebarredPublicServiceSts", data[60].ToString());
        mylist.Add("@CasePendingCourtSts", data[61].ToString());
        mylist.Add("@CasePendingAgainstUniversitySts", data[62].ToString());
        mylist.Add("@DischargeTrainingInstitutionSts", data[63].ToString());
        mylist.Add("@ResponsiblePerson1", data[64].ToString());
        mylist.Add("@ResponsiblePerson2", data[65].ToString());
        mylist.Add("@Attn_Id", data[66].ToString());
        mylist.Add("@reg_Id", data[67].ToString());
        mylist.Add("@Job_Id", data[68].ToString());
        mylist.Add("@Applicant_Id", data[69].ToString());
        mylist.Add("@AddedIp", data[70].ToString());
        mylist.Add("@Filename_castecert", data[71].ToString());
        mylist.Add("@Case_details", data[72].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_AttestationDetails");
        return str;

    }
    public DataSet GetAttestationDetailWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetAttestationDetailWhereClause");
        return ds;
    }

    public DataSet GetAttestationAddnAddressAttn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetAttestationAddnAddressAttn");
        return ds;
    }
    public DataSet GetEducationalQualificationAttn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEducationalQualificationAttn");
        return ds;
    }

    public DataSet GetEmploymentDetailsAttn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmploymentDetailsAttn");
        return ds;
    }
    //
    public string Update_AttestationAddnAddressAttnDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_AttestationAddnAddressAttnDeleteStatus");
        return str;
    }
    public string Update_EducationalQualificationAttnDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_EducationalQualificationAttnDeleteStatus");
        return str;
    }
    public string Update_EmploymentDetailsAttnDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_EmploymentDetailsAttnDeleteStatus");
        return str;
    }


    //Joining Form
    public string Insert_Update_JoiningFormDetails(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Appointment_letter_number", data[0].ToString());
        mylist.Add("@Appointment_letter_date", data[1].ToString());
        mylist.Add("@Reported_Joining_date", data[2].ToString());
        mylist.Add("@DOB_Certificate_doc", data[3].ToString());
        mylist.Add("@Graduation_Certificate_doc", data[4].ToString());
        mylist.Add("@Post_Graduation_Certificate_doc", data[5].ToString());
        mylist.Add("@Experience_certificate_doc", data[6].ToString());
        mylist.Add("@Turnover_doc", data[7].ToString());
        mylist.Add("@Category_certificate_doc", data[8].ToString());
        mylist.Add("@Five_HundredBond_doc", data[9].ToString());
        mylist.Add("@PVR_doc", data[10].ToString());
        mylist.Add("@Medical_doc", data[11].ToString());
        mylist.Add("@Pan_doc", data[12].ToString());
        mylist.Add("@Aadhar_doc", data[13].ToString());
        mylist.Add("@reg_Id", data[14].ToString());
        mylist.Add("@Job_Id", data[15].ToString());
        mylist.Add("@Applicant_Id", data[16].ToString());
        mylist.Add("@Joining_Id", data[17].ToString());
        mylist.Add("@AddedIp", data[18].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_JoiningFormDetails");
        return str;

    }

    public string Insert_Update_JoiningFormDetailsStep2(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Full_Name", data[0].ToString());
        mylist.Add("@Present_scale", data[1].ToString());
        mylist.Add("@Basic_pay", data[2].ToString());
        mylist.Add("@date_of_Joining", data[3].ToString());
        mylist.Add("@Birthdate", data[4].ToString());
        mylist.Add("@Nationality", data[5].ToString());
        mylist.Add("@Domicile_State", data[6].ToString());
        mylist.Add("@Religion", data[7].ToString());
        mylist.Add("@Category", data[8].ToString());
        mylist.Add("@PWD", data[9].ToString());
        mylist.Add("@ExServiceman", data[10].ToString());
        mylist.Add("@IsMinority", data[11].ToString());
        mylist.Add("@Identification_Mark", data[12].ToString());
        mylist.Add("@BloodGroup", data[13].ToString());
        mylist.Add("@MaritalStatus", data[14].ToString());
        mylist.Add("@PAddressLine1", data[15].ToString());
        mylist.Add("@PAddressLine2", data[16].ToString());
        mylist.Add("@PCity", data[17].ToString());
        mylist.Add("@PPinCode", data[18].ToString());
        mylist.Add("@PState", data[19].ToString());
        mylist.Add("@PLandline", data[20].ToString());
        mylist.Add("@PMobile", data[21].ToString());
        mylist.Add("@PResidingSince", data[22].ToString());
        mylist.Add("@LAddressLine1", data[23].ToString());
        mylist.Add("@LAddressLine2", data[24].ToString());
        mylist.Add("@LCity", data[25].ToString());
        mylist.Add("@LPinCode", data[26].ToString());
        mylist.Add("@LState", data[27].ToString());
        mylist.Add("@LLandline", data[28].ToString());
        mylist.Add("@LMobile", data[29].ToString());
        mylist.Add("@LResidingSince", data[30].ToString());
        mylist.Add("@Personal_Email_ID", data[31].ToString());
        mylist.Add("@Personal_Email_ID_BL", data[32].ToString());
        mylist.Add("@AddedIp", data[33].ToString());
        mylist.Add("@Joining_Id", data[34].ToString());
        mylist.Add("@Salutation", data[35].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_JoiningFormDetailsStep2");
        return str;

    }
    public DataSet GetJoining_FormDetailWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetJoining_FormDetailWhereClause");
        return ds;
    }
    public string Insert_Update_JoiningFormDetailsStep3(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@EPersonName", data[0].ToString());
        mylist.Add("@ERelationship", data[1].ToString());
        mylist.Add("@EAddressLine1", data[2].ToString());
        mylist.Add("@EAddressLine2", data[3].ToString());
        mylist.Add("@ECity", data[4].ToString());
        mylist.Add("@EPinCode", data[5].ToString());
        mylist.Add("@ELandline", data[6].ToString());
        mylist.Add("@EMobile", data[7].ToString());
        mylist.Add("@FName", data[8].ToString());
        mylist.Add("@FOccupation", data[9].ToString());
        mylist.Add("@FNetIncome", data[10].ToString());
        mylist.Add("@FStaying", data[11].ToString());
        mylist.Add("@FBirthDate", data[12].ToString());
        mylist.Add("@MName", data[13].ToString());
        mylist.Add("@MOccupation", data[14].ToString());
        mylist.Add("@MNetIncome", data[15].ToString());
        mylist.Add("@MStaying", data[16].ToString());
        mylist.Add("@MBirthDate", data[17].ToString());
        mylist.Add("@SPName", data[18].ToString());
        mylist.Add("@SPOccupation", data[19].ToString());
        mylist.Add("@SPNetIncome", data[20].ToString());
        mylist.Add("@SPStaying", data[21].ToString());
        mylist.Add("@SPBirthDate", data[22].ToString());
        mylist.Add("@SIName1", data[23].ToString());
        mylist.Add("@SPOccupation1", data[24].ToString());
        mylist.Add("@SPNetIncome1", data[25].ToString());
        mylist.Add("@SPStaying1", data[26].ToString());
        mylist.Add("@SPBirthDate1", data[27].ToString());
        mylist.Add("@SIName2", data[28].ToString());
        mylist.Add("@SIOccupation2", data[29].ToString());
        mylist.Add("@SINetIncome2", data[30].ToString());
        mylist.Add("@SIStaying2", data[31].ToString());
        mylist.Add("@SIBirthDate2", data[32].ToString());
        mylist.Add("@SIName3", data[33].ToString());
        mylist.Add("@SIOccupation3", data[34].ToString());
        mylist.Add("@SINetIncome3", data[35].ToString());
        mylist.Add("@SIStaying3", data[36].ToString());
        mylist.Add("@SIBirthDate3", data[37].ToString());
        mylist.Add("@CName1", data[38].ToString());
        mylist.Add("@COccupation1", data[39].ToString());
        mylist.Add("@CNetIncome1", data[40].ToString());
        mylist.Add("@CStaying1", data[41].ToString());
        mylist.Add("@CBirthDate1", data[42].ToString());
        mylist.Add("@CGender1", data[43].ToString());
        mylist.Add("@CName2", data[44].ToString());
        mylist.Add("@COccupation2", data[45].ToString());
        mylist.Add("@CNetIncome2", data[46].ToString());
        mylist.Add("@CStaying2", data[47].ToString());
        mylist.Add("@CBirthDate2", data[48].ToString());
        mylist.Add("@CGender2", data[49].ToString());
        mylist.Add("@AddedIp", data[50].ToString());
        mylist.Add("@Joining_Id", data[51].ToString());
        mylist.Add("@Personal_Number", data[52].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_JoiningFormDetailsStep3");
        return str;
    }

    //
    public string Update_LanguageDataDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_LanguageDataDeleteStatus");
        return str;
    }
    //

    public string Insert_Update_JoiningFormDetailsStep4(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@LanguageData_XMLDynamic", data[0].ToString());
        mylist.Add("@EducationalQualificationJN_XMLDynamic", data[1].ToString());
        //mylist.Add("@MInstitution", data[2].ToString());
        //mylist.Add("@MClass", data[3].ToString());
        //mylist.Add("@MPassedYear", data[4].ToString());
        //mylist.Add("@MTitle", data[5].ToString());
        //mylist.Add("@MPeriodicalName", data[6].ToString());
        //mylist.Add("@SCouseName", data[7].ToString());
        //mylist.Add("@SFromDate", data[8].ToString());
        //mylist.Add("@STodate", data[9].ToString());
        //mylist.Add("@SpSportName", data[10].ToString());
        //mylist.Add("@SpRepresentedLevel", data[11].ToString());
        //mylist.Add("@SpRepresntedDate", data[12].ToString());
        mylist.Add("@Added_Ip", data[2].ToString());
        mylist.Add("@Joining_Id", data[3].ToString());
        mylist.Add("@ApplicantId", data[4].ToString());
        mylist.Add("@PreviousWorkExperienceJN_XMLDynamic", data[5].ToString());
        //
        mylist.Add("@MembershipInfoJN_XMLDynamic", data[6].ToString());
        mylist.Add("@ShortTermCourseJN_XMLDynamic", data[7].ToString());
        mylist.Add("@SportsActivitiesJN_XMLDynamic", data[8].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_JoiningFormDetailsStep4");
        return str;
    }

    public DataSet GetLanguageDataJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetLanguageDataJn");
        return ds;
    }
    //
    public string Update_EducationalDataDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_EducationalDataDeleteStatus");
        return str;
    }
    public DataSet GetEducationalDataJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEducationalDataJn");
        return ds;
    }
    //
    public string UpdatePreviousWorkExperienceDataDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdatePreviousWorkExperienceDataDeleteStatus");
        return str;
    }
    public DataSet GetPreviousWorkExperienceDataJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetPreviousWorkExperienceDataJn");
        return ds;
    }

    //
    public string Insert_Update_JoiningFormDetailsStep5(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@PublicServantFullName", data[0].ToString());
        mylist.Add("@PublicServantDesignationAddress", data[1].ToString());
        mylist.Add("@PublicServantServiceBelong", data[2].ToString());
        mylist.Add("@PSSelfName", data[3].ToString());
        mylist.Add("@PSSelfPositionHeld", data[4].ToString());
        mylist.Add("@PSSelfIsReturnFiledSeparately", data[5].ToString());
        mylist.Add("@PSSpouseName", data[6].ToString());
        mylist.Add("@PSSpousePositionHeld", data[7].ToString());
        mylist.Add("@PSSpouseIsReturnFiledSeparately", data[8].ToString());
        mylist.Add("@PSDependentName1", data[9].ToString());
        mylist.Add("@PSDependentPositionHeld1", data[10].ToString());
        mylist.Add("@PSDependentIsReturnFiledSeparately1", data[11].ToString());
        mylist.Add("@PSDependentName2", data[12].ToString());
        mylist.Add("@PSDependentPositionHeld2", data[13].ToString());
        mylist.Add("@PSDependentIsReturnFiledSeparately2", data[14].ToString());
        mylist.Add("@PSDependentName3", data[15].ToString());
        mylist.Add("@PSDependentPositionHeld3", data[16].ToString());
        mylist.Add("@PSDependentIsReturnFiledSeparately3", data[17].ToString());
        mylist.Add("@CashRemark", data[18].ToString());
        mylist.Add("@InsuranceRemark", data[19].ToString());
        mylist.Add("@FixedRemark", data[20].ToString());
        mylist.Add("@ShareRemark", data[21].ToString());
        mylist.Add("@MutualRemark", data[22].ToString());
        mylist.Add("@PensionSchemeRemark", data[23].ToString());
        mylist.Add("@OtherInvestmentsRemark", data[24].ToString());
        mylist.Add("@PersonalLoansRemark", data[25].ToString());
        mylist.Add("@MotorVehiclesRemark", data[26].ToString());
        mylist.Add("@JewelleryRemark", data[27].ToString());
        mylist.Add("@GoldRemark", data[28].ToString());
        mylist.Add("@SilverRemark", data[29].ToString());
        mylist.Add("@PreciousMetalsRemark", data[30].ToString());
        mylist.Add("@CompositeItemsRemark", data[31].ToString());
        mylist.Add("@AnyOtherAssetsRemark", data[32].ToString());
        mylist.Add("@Joining_Id", data[33].ToString());
        mylist.Add("@AddedIp", data[34].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_JoiningFormDetailsStep5");
        return str;
    }

    public string Insert_Update_JoiningFormDetailsStep6(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@PropertyDescription1", data[0].ToString());
        mylist.Add("@PropertyDescription2", data[1].ToString());
        mylist.Add("@PreciseLocation1", data[2].ToString());
        mylist.Add("@PreciseLocation2", data[3].ToString());
        mylist.Add("@LandArea1", data[4].ToString());
        mylist.Add("@LandArea2", data[5].ToString());
        mylist.Add("@NatureOfLand1", data[6].ToString());
        mylist.Add("@NatureOfLand2", data[7].ToString());
        mylist.Add("@ExtentofInterest1", data[8].ToString());
        mylist.Add("@ExtentofInterest2", data[9].ToString());
        mylist.Add("@PublicServantDesc1", data[10].ToString());
        mylist.Add("@PublicServantDesc2", data[11].ToString());
        mylist.Add("@DateofAcquisition1", data[12].ToString());
        mylist.Add("@DateofAcquisition2", data[13].ToString());
        mylist.Add("@HowAcquired1", data[14].ToString());
        mylist.Add("@HowAcquired2", data[15].ToString());
        mylist.Add("@PropertyValue1", data[16].ToString());
        mylist.Add("@PropertyValue2", data[17].ToString());
        mylist.Add("@TotalAnnualIncome1", data[18].ToString());
        mylist.Add("@TotalAnnualIncome2", data[19].ToString());
        mylist.Add("@IPRemarks1", data[20].ToString());
        mylist.Add("@IPRemarks2", data[21].ToString());
        mylist.Add("@Joining_Id", data[22].ToString());
        mylist.Add("@AddedIp", data[23].ToString());
        mylist.Add("@DebtsStatementData_XMLDynamic", data[24].ToString());
        mylist.Add("@ApplicantId", data[25].ToString());

        mylist.Add("@ExecutiveName", data[26].ToString());
        mylist.Add("@PNo", data[27].ToString());
        mylist.Add("@Designation", data[28].ToString());
        mylist.Add("@IsEmployeePFSts", data[29].ToString());
        mylist.Add("@PFAccNo", data[30].ToString());
        mylist.Add("@PFAccMaintainedName", data[31].ToString());
        mylist.Add("@RPFCAddress", data[32].ToString());
        mylist.Add("@UANNo", data[33].ToString());
        mylist.Add("@IsMEPSSts", data[34].ToString());
        mylist.Add("@PensionAccNo", data[35].ToString());
        mylist.Add("@TransferPFToMdlSts", data[36].ToString());



        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Update_JoiningFormDetailsStep6");
        return str;
    }
    //
    public string Update_DebtsStatementDataDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_DebtsStatementDataDeleteStatus");
        return str;
    }
    public DataSet GetDebtsStatementDataJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetDebtsStatementDataJn");
        return ds;
    }
    //added by suvarna
    public DataSet GetScoreCardWrittenTest(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", data[0].ToString());
        mylist.Add("@id", data[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_JobGetScoreCardWrittenTest_byregId");
        return ds;
    }

    //
    public string UpdateMembershipInfoDataDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateMembershipInfoDataDeleteStatus");
        return str;
    }
    public DataSet GetMembershipInfoDataJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetMembershipInfoDataJn");
        return ds;
    }
    //
    public string UpdateShortTermCourseDataDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateShortTermCourseDataDeleteStatus");
        return str;
    }
    public DataSet GetShortTermCourseDataJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetShortTermCourseDataJn");
        return ds;
    }
    //
    public string UpdateSportsActivitiesDeleteStatus(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateSportsActivitiesDeleteStatus");
        return str;
    }
    public DataSet GetSportsActivitiesJn(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetSportsActivitiesJn");
        return ds;
    }

    public DataSet CheckLoggedInCookie(string key)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@key", key);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_Cookie");
        return ds;
    }

    //added by rohit
    //public DataSet GetpasswordDetailsNew(string emailid, string Tpwd)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@Email", emailid.ToString());
    //    mylist.Add("@TPwd", Tpwd.ToString());
    //    ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetPasswordByEmail");
    //    return ds;
    //}

}