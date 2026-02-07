using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for IBaseInterface
/// </summary>
namespace ServiceProvider
{

    #region Notification

    public interface INotification
    {
        DataSet GetCategory();
        string InsertNotification(object[] InsertData);
        DataSet GetNotificationList(string where);
        DataSet GetNotificationData(string tender_id);
        string Delete_Document(int Document_id);
        string UpdateNotification(object[] UpdateData);

        DataSet GetDocumentsbyTenderId(string Tender_id);
        DataSet GetNotificationCategories();

        string UpdateNotificationStatusByTender_ID(string Status, string Tender_id);
        string DeleteNotificationByTender_ID(string Tender_id);
    }
    #endregion

    public interface IStacs
    {
        string InsertStacs(object[] InsertData);
        DataSet GetStacsList(string where);
        DataSet GetStacsDataforEdit(string Category_id);

        string UpdateStacs(object[] UpdateData);

        string Delete_STDocument(int Document_id);
        string Delete_ForamtDocument(int Document_id);
        string Delete_OthersDocument(int Document_id);

    }

    public interface IContracts
    {
        string InsertContracts(object[] insertdata);
        DataSet GetYear();
        DataSet GetContractCategories();
        DataSet GetContractList(string where);
        DataSet GetContractsDataforEdit(string Category_id);
        string UpdateContracts(object[] UpdateData);
        string Delete_ContractDocument(int Contract_Doc_Id);

        DataSet GetContractsDataDisplay(int Category_id);

        string GetContractLastUpdated(int Category_id);
    }

    public interface ILogin
    {
        DataSet GetLoginDetails(string Login_EmailID, string Login_Password);
        DataSet GetForgotPassword(string Login_EmailID);
        DataSet GetLoginDetailsByLogin_id(string Login_id);
        string UpdatePassword(object[] InsertData);
        DataSet GetForgotPasswordNew(string Login_EmailID,string tpwd);
    }

    public interface ICareer
    {
        DataSet GetCareerCategory();
        string InsertJobDetails(object[] InsertData);
        DataSet GetCareerJobDetailsByCareer_Cat_id(string where);
        string DeleteCareerJobRecords(string Career_Job_ID);
        DataSet GetCareerJobDetailsByCareer_Job_ID(string Career_Job_ID);
        string UpdateJobDetailsByCareer_Job_ID(object[] UpdateData);
        string UpdateJobDetailsStatusByCareer_Job_ID(string Status, string Career_Job_ID);
        DataSet GetCareerJobsByCareer_Cat_id(string where);
        string DeleteCareerFileByCareer_Job_ID(string Career_Job_ID);
        string Insert_UpdateJobDetails(object[] UpdateData);
        DataSet GetCareerJobDetailsWhere(string where);
        //
        string DeleteAdvt_Details(string Job_Detail_Id);
        //
        DataSet GetCareerJobDetailsWhereClause(string where);
    }

    public interface IExEmployeeCareer
    {
        DataSet GetExEmployeeCareerCategory();
        string InsertExEmployeeCareerDetails(object[] InsertData);
        DataSet GetExEmployeeCareersByEx_Employee_Career_CatID(string where);
        string DeleteExEmployeeCareerJobRecords(string Ex_Employee_Career_JobID);
        DataSet GetExEmployeeCareerByEx_Employee_Career_JobID(string Ex_Employee_Career_JobID);
        string UpdateExEmployeeJobByEx_Employee_Career_JobID(object[] UpdateData);
        string UpdateExEmployeeJobStatusByEx_Employee_Career_JobID(string Status, string Ex_Employee_Career_JobID);
        DataSet GetExEmployeeCareersByCatID(string where);
        string DeleteExEmployeeCareerFile(string Ex_Employee_Career_JobID);
    }

    public interface IUserModel
    {
        string InsertGuestBookDetails(object[] InsertData);
        string InsertEnquiryDetails(object[] InsertData);
        DataSet GetCountries();
        DataSet GetStatesByCountriesID(string Country_id);
        DataSet GetCitiesByStateID(string State_id);
        string InsertGrievanceDetails(object[] InsertData);


        #region Registation

        string Registration_insert(object[] Insertdata);


        DataSet Industry_Type();
        DataSet Send_activationcode(int id);
        #endregion

        #region Acivation Code

        DataSet Acivation_Check(string code);

        #endregion

        #region Login

        DataSet Getlogin(string Username, string Password);
        string Update_login(object[] Insertdata);

        //NEW MDL JOB PORTAL 2016

        DataSet GetloginForRenewal(string Vendor_Code, string login_user_name, string login_Password);

        //END MDL JOB PORTAL 2016

        #endregion

        #region organization_information

        DataSet Get_County();
        DataSet Get_State(int id);
        DataSet Get_City(int id);
        DataSet Get_Firm_Registered_Major();
        DataSet Get_Firm_Registered_Major_foregin();
        DataSet Items_of_manufacture_Sought();
        DataSet Service_registration_sought();
        DataSet Get_userdetails_after_login(int id);
        DataSet Get_India_country_id();
        string Update_organization_information(object[] Update_info);
        DataSet Get_organization_information(int id);
        DataSet Get_organization_information_by_vendor_id(int id);
        #endregion

        #region  Error Log
        string InsertErrorLog(string error);
        #endregion

        #region RegistrationStatus

        string Update_vendor_Reg_Status(object[] Update_info);
        #endregion

        string InsertVigilanceDetails(object[] InsertData);

        //NEW MDL JOB PORTAL 2016


        #region Verdor Verification Process
        DataSet GetVenderVerificationStatus(int id);
        DataSet GetVenderVerificationDiscrepancies(int id, int Disc_ID);
        string UpdateVendorAppoinmentDate(object[] Data);
        string UpdateVendorVerificationStatus(object[] UpdateData);
        string InsertVendorVerificationDiscrepancy(object[] InsertData);
        DataSet GetVendorCountByAppointmentDate(string Appointment_Date);
        DataSet CheckvendorCodeExists(string vendor_code);
        string UpdateVendorCode_ExpiryDate(object[] Data);
        #endregion

        string Update_Renewal_Status_Null(int Vendor_Id);
        string Update_Financial_status(string vendor_id);

        DataSet Nature_of_Business();

        //END MDL JOB PORTAL 2016
        //new
        DataSet Getlogin_Vendor_Info(string Username, string Password);
        string Lock_Vendor(string attempts, string username, string password);
        string SetCountOf_Vendor_Attempt(string attempts, string username);
        string Initialise_Vendor_Count(string username);
        //
        string UpdateVendor_Discrepancy_Status(string login_vendor_id, string Discrepancy_PhaseID);
    }


    public interface ILegalInforamationModel
    {
        void GetState(int id, DropDownList ddl);
        void GetCity(int country_id, int state_id, DropDownList ddl);
        void GetCompanyRegWith(DropDownList ddl);
        string Update_Legal_Information(object[] InsertData);
        string Get_Nature_Of_Business_By_Vendor_Id(string vid);
        DataSet GetLegalInformation(int vid);
        void GetBankAccountType(DropDownList ddl);
        DataSet GetLegalInformation_View(int vid);
    }


    public interface IEmailTemplates
    {
        void SendActivationMailWithAttachment(string strTo, string strFrom, string strBody, string strSub, string strCc, string attachment);
    }

    public interface IFieldLevelDifferenciation
    {

        DataSet Get_file_extenstion();
        string Get_Tr_Visible_Status(string tr_page, string tr_vendor_type, string tr_name, string tr_nature_of_business, string tr_industry_type);
        DataSet Get_Tr_Visible_Status_of_vendor(string tr_page, string tr_vendor_type);

        DataSet Get_Tr_Visible_True(string vendor_type, string vendor_NB, string vendor_industry, string tr_page_name);
        string File_update(object[] Update_files);
        string File_Valid_upto_date(object[] Update_files);
    }


    public interface IFinancialInformation
    {

        string Update_Financial_Information(object[] InsertData);
        DataSet GetFinancialInformation(int vid);

        //NEW MDL JOB PORTAL 2016
        string Update_Vendor_ProductDeleteStatus(string Product_Id);
        //END MDL JOB PORTAL 2016
    }

    public interface IOriginalDocument
    {

        DataSet GetOriginalDocumentInformation(int vid);
        string GetFileIcon(string extension);
        string File_Remove(object[] Update_files);
        string Update_Status(object[] Update_files);
    }

    public interface IAdmin
    {
        DataSet Get_vendor_details_grid_bind(int row_start, int rows);
        DataSet Get_Vendor_Status();
        DataSet Get_vendor_details_by_search(int row_start, int rows, string query);
        DataSet Get_vendor_size();
        DataSet Get_contract_type();
        string Update_information(object[] update_info);
        DataSet Get_organization_information(int id);
        string Update_rejection_sts(int id);

        //NEW MDL JOB PORTAL 2016

        DataSet Get_Renew_vendor_details_grid_bind(int row_start, int rows);
        DataSet Get_Registered_vendor_details_grid_bind(int row_start, int rows);
        DataSet GetVendorRegistration(int row_start, int rows);

        DataSet Get_Vendor_Material(int id);
        string Update_Vendor_Material_DeleteStatus(string Material_Id);
        DataSet Get_vendor_List_Detail(string Where);

        DataSet Get_Vendor_Discrepancy_Details(string Where);

        //END MDL JOB PORTAL 2016

    }

    public interface IMethods
    {
        string Change_Password(string Password, int id, string oldpassword);
        DataSet Forgot_Password(string email_id ,string tpwdhashed);
        DataSet Nature_of_Business(int id);
        DataSet Get_Nature_of_Business();
        DataSet Vendor_Type();
        DataSet Industry_Type(int id);
        DataSet Get_Tr_Visible_Status_of_vendor(string tr_page, string tr_vendor_type, string tr_nature_of_business, string tr_industry_type);
        string Update_Exp_Date(int id);
    }


    public interface IMasters
    {
        #region IAdmin Country Masters

        string Insert_master_county(object[] Insert);
        string Update_master_country(object[] Update);
        string Delete_master_country(object[] Delete);
        DataSet Get_master_country(int row_start, int rows);
        DataSet Get_master_country_byid(int id);
        #endregion

        #region IAdmin State Masters
        string Insert_master_State(object[] Insert);
        string Update_master_State(object[] Update);
        string Delete_master_State(object[] Delete);
        DataSet Get_master_State(int row_start, int rows);
        DataSet Get_master_State_byid(int id);
        #endregion

        #region IAdmin City Masters
        string Insert_master_City(object[] Insert);
        string Update_master_City(object[] Update);
        string Delete_master_City(object[] Delete);
        DataSet Get_master_City(int row_start, int rows);
        DataSet Get_master_City_byid(int id);
        DataSet Get_master_State();
        #endregion

        #region IAdmin City Masters
        string Insert_master_Contract_Type(object[] Insert);
        string Update_master_Contract_Type(object[] Update);
        string Delete_master_Contract_Type(object[] Delete);
        DataSet Get_master_Contract_Type(int row_start, int rows);
        DataSet Get_master_Contract_Type_byid(int id);
        #endregion

        #region IAdmin Product Masters
        string Insert_master_Product(object[] Insert);
        string Update_master_Product(object[] Update);
        string Delete_master_Product(object[] Delete);
        DataSet Get_master_Product(int row_start, int rows);
        DataSet Get_master_Product_byid(int id);
        #endregion

        #region IAdmin Vendor Size Masters
        string Insert_master_Vendor_Size(object[] Insert);
        string Update_master_Vendor_Size(object[] Update);
        string Delete_master_Vendor_Size(object[] Delete);
        DataSet Get_master_Vendor_Size(int row_start, int rows);
        DataSet Get_master_Vendor_Size_byid(int id);
        #endregion

        #region IAdmin Vendor Status Masters
        string Insert_master_Vendor_Status(object[] Insert);
        string Update_master_Vendor_Status(object[] Update);
        string Delete_master_Vendor_Status(object[] Delete);
        DataSet Get_master_Vendor_Status(int row_start, int rows);
        DataSet Get_master_Vendor_Status_byid(int id);
        #endregion

        #region IAdmin Bank Type Masters
        string Insert_master_Bank_Type(object[] Insert);
        string Update_master_Bank_Type(object[] Update);
        string Delete_master_Bank_Type(object[] Delete);
        DataSet Get_master_Bank_Type(int row_start, int rows);
        DataSet Get_master_Bank_Type_byid(int id);
        #endregion

        #region IAdmin Nature Of Business Masters
        string Insert_master_Nature_Of_Business(object[] Insert);
        string Update_master_Nature_Of_Business(object[] Update);
        DataSet Get_master_Nature_Of_Business(int row_start, int rows);
        DataSet Get_master_Nature_Of_Business_byid(int id);
        #endregion

        #region IAdmin Industry Masters
        string Insert_master_Industry(object[] Insert);
        string Update_master_Industry(object[] Update);
        DataSet Get_master_Industry(int row_start, int rows);
        DataSet Get_master_Industry_byid(int id);
        #endregion
    }

    public interface ITrackBill
    {
        DataView Get_Track_Bill(object[] SearchParas);
        DataSet Get_Track_Bill_Search(object[] SearchParas);
        DataSet Get_Track_Bill_Search_for_admin(object[] SearchParas);
        DataView Get_Track_Bill_for_admin(object[] SearchParas);
    }

    public interface IEnquiry
    {
        string Insert_Enquiry(object[] InsertData);
        DataView Get_Enquiry_List(object[] SearchParas);
        string Update_Enquiry_Del_sts(object[] InsertData);
        string Update_Enquiry_Ans_sts(object[] InsertData);
        DataSet Get_Enquiry_Search(object[] SearchParas);
    }

    public interface ITransactionLog
    {
        string Insert_transaction_log(object[] InsertData);
    }

    public interface IGuestBook
    {
        //string Insert_transaction_log(object[] InsertData);
        string InsertGuestBookDetails(object[] InsertData);
        DataSet GetGuestBook(string where);
        DataSet GetGuestBookDetails(string id);
		DataSet GetGuestBook();
    }


    public interface IVenderGST
    {
        DataSet GetVenderGSTInfo(string where);
        string UpdateVenderStatus(string Status, string VenderGST_ID);
        string UpdateVenderInfo(object[] insertdata);

    }


    /*-------------------------------------------------MDL Job Portal 2016 ------------------------------------------------------*/
    //NEW MDL JOB PORTAL 2016

    public interface IJob_Admin
    {
        string Insert_Division_master(object[] insertdata);
        string Update_Division_master(object[] insertdata);
        DataSet SearchDivisionsById(string id);
        DataSet GetDivisions();
        string delete_divisions(string id);
        string BLK_divisions(string id);
        string App_divisions(string id);
        string AddDegree(object[] insertdata);
        string UpdateDegree(object[] Updatedata);
        DataSet GetEducationMode();
        string Insert_Document_master(object[] insertdata);
        string Update_Document_master(object[] updatedata);
        string App_Documents(string id);
        string BLK_Documents(string id);
        string delete_Documents(string id);
        DataSet GetDocuments();
        DataSet SearchDocumentById(string id);
        DataSet GetApprovedDocuments();
        string InsertJobPost(object[] insertdata);
        string UpdateJobPost(object[] Updatedata);

        //added by sagar
        DataSet GetNotificationData(int Id);
        string Delete_DocumentInternal(int Internal_Documents_id);
        DataSet GetNotificationDataDynamic(int Id);
        string Delete_DynamicField(int DynamicField_id);


        string Insert_State_master(object[] insertdata);
        DataSet GetStates();
        DataSet Get_Approved_States();
        string App_state(string id);
        string BLK_state(string id);
        string delete_state(string id);
        string Update_State_master(object[] insertdata);
        DataSet GetResponseDetailsByJobId(string job_Id);

        string Approve_User_Response(string reg_Ids);
        string Block_User_Response(string reg_Ids);
        string Delete_User_Response(string reg_Ids);
        //added by sagar
        string Update_RejectedUserByAdmin(object[] insertdata);
        string Update_AcceptUserByAdmin(object[] insertdata);
        DataSet GetFilterJobDetail(object[] insertdata);
        DataSet GetSelectedRecordsBy_JobId_And_RegIs(object[] insertdata);
        DataSet GetemailFormatByID(int id);
        string UpdateEmailFormats(object[] insertdata);
        //added
        string UpdateShortlisted_WT_By_reg_Ids(object[] insertdata);
        string UpdateShortlisted_PI_By_reg_Ids(object[] insertdata);
        //added
        string SaveAndLater_tbl_post_job_ById(string Id);
        DataSet Search_UpcomingExecutiveJobs();
        DataSet Search_UpcomingNonExecutiveJobs();
        string PostJobBY_Ids(string Ids);
        //added by sagar new
        DataSet Bind_TestVenue();
        DataSet GetJobListByIsExecutive(string IsExecutive);
        string ShortlistCandidate(object[] insertdata);

        //added
        DataSet GetShortlistedWtUser(string job_Id);
        DataSet GetShortlistedPIUser(string job_Id);
        //added
        DataSet GetJobScheduleByJobId(string job_Id);
        DataSet Gettest_centerById(string Id);
        DataSet GetValidRecords(object[] insertdata);
        DataSet GetModeByDegreeAndJobId(string JobId, string DegreeId);

        //ADDED BY SAGAR 21 10 2016
        DataSet Get_StandardComments();
        string Insert_stdComments_master(object[] insertdata);

        string Update_stdComments_master(object[] updatedata);

        string App_StdComments(string stdComment_Ids);
        string BLK_StdComments(string stdComment_Ids);
        string delete_StdComments(string stdComment_Ids);
        DataSet SearchStdComment_nameById(string id);
        //
        DataSet Get_AppropvedStandardComments();

        DataSet GetShortlistedCandidate(string TestType, string JobId);
        //added by sagar
        string InsetTechnicalPanalInfo(object[] insertdata);
        DataSet GetTechnical_panalInfo();
        DataSet GetTechnical_Panal_Info_By_Id(string id);
        string App_technical_panal(string Ids);
        string BLK_technical_panal(string Ids);
        string delete_technical_panal(string Ids);
        DataSet GetDataJobList_TechnicalPanal(string Isexecutive);
        DataSet GetAssignJobList();
        string App_Assign_Job(string Ids);
        string BLK_Assign_Job(string Ids);
        string delete_Assign_Job(string Ids);
        DataSet GetAssign_Job_By_Id(string id);

        //
        DataSet Search_tbl_mst_technical_panal(string User_name, string password);
        string Update_tbl_mst_technical_panal(object[] insertdata);
        DataSet GetJobPostData(string tech_panal_Id);

        DataSet GetLoginCategary();

        //18 11 2016
        DataSet Get_LoginCategary();
        string InsertLoginCategary_master(object[] insertdata);
        string usp_UpdateLoginCategary_master(object[] updatedata);
        string App_tbl_mst_LoginCategary(string Categary_Ids);
        string BLK_tbl_mst_LoginCategary(string Categary_Ids);
        string delete_tbl_mst_LoginCategary(string Categary_Ids);

        DataSet GetTechnicalPanalDetailByEmpId(string EmpId);
        DataSet GetTechnicalPanalDetailByuserName(string userName);
        //21 11 2016
        DataSet GetCandidateList();
        string App_Candidate(string Ids);
        string Block_Candidate(string Ids);
        string Delete_Candidate(string Ids);
        string InsertUploadNotice(object[] insertdata);
        DataSet GetUploadNotice();
        string App_tbl_UploadNotice(string Notice_Ids);
        string Block_tbl_UploadNotice(string Notice_Ids);
        string Delete_tbl_UploadNotice(string Notice_Ids);
        DataSet GetUploadNoticeApp(string NoticeFor);
        DataSet GetAssignJobByTechId(string TechID);

        DataSet GetTechnical_panalDetails(string where);
        DataSet GetJobTitleByTech_panal_Id(string tech_panal_Id);

        DataSet GetShortlistforPI(object[] Data);
        DataSet GetShortlistApplicantForPI(object[] Data);
        DataSet GetShortlistforPIDetail(string where);

        DataSet Search_tbl_mst_loginByID(string id);
        //string Updatetbl_login_chage_password(string id, string Password_login);
        string Updatetbl_login_chage_password(object[] UpdatePassword);

        DataSet GetJobListForFinalMeritList(string IsExecutive);
        DataSet GetApplicantForFinalByManual(object[] Data);
        DataSet GetApplicantForFinalOnlyPI(object[] Data);
        DataSet GetShortlistedApplicantForFinal(object[] Data);
        DataSet GetApplicantFeesDetails(string Where);

        // 
        string Job_UpdateISAcceptStatusByTechPanal(object[] insertdata);
        DataSet GetStd_Comment_ById(string stdComment_Id);
        DataSet Get_jobstatistics(string where);
        DataSet GetCandidateDetails(string where);
        DataSet GetCourseDurationByDegreeAndJobId(string JobId, string DegreeId);
        DataSet Get_mst_loginDetails(string Where);
        DataSet Searchtbl_Candidate_Audit_Trail_Detail(string where);
        DataSet SendEmail_Template_Detail(string RegIDs, string Where);
        DataSet GetAssignJobListDetails(string where);
        DataSet Searchtbl_Job_Audit_Trail_Detail(string where);
        string Update_Joining_CandidateDetail(object[] insertdata);
        DataSet GetApplicantJobReport(string where);
        DataSet Get_Previous_Job_Detail(string Where);
        DataSet GetUploadNoticeDetails(string Where);

        //New Attempt
        DataSet Get_Admin_Login_Detail(string username, string password);
        DataSet Get_Admin_Login_Info(string username, string password);
        string Lock_Admin(string attempts, string username, string password);

        string SetCountOf_Admin_Attempt(string attempts, string username);
        string Initialise_Admin_Count(string username);

        string UpdateRejectStatus(object[] insertdata);
        //
        //string UpdateInstructionFileName(string JobId, string Filename);
        string UpdateInstructionFileName(object[] data);
        DataSet GetJobPostDetails(string Where);
        string UpdateFinal_RejectStatus_BY_reg_Ids(object[] insertdata);
        //
        string Add_Assessment_Panal(object[] insertdata);
        DataSet Get_Job_Detail_Where_Clause(string Where);

        //
        DataSet GetMasterState();
        DataSet Get_City_Master_WhereClause(string Where);
        string Update_City_Master_App_Blk_Del_Sts(object[] Data);
        string Insert_tbl_mst_City(object[] Data);
        string Update_tbl_mst_City(object[] Data);
        //
        DataSet Get_Apprentice_Trade_WhereClause(string Where);

        string Insert_Specialized_Trade(object[] insertdata);
        string Update_Specialized_Trade(object[] updatedata);
        string Update_Specialized_Trade_AppBlkDelSts_ids(object[] updatedata);
        //new code for Reports module added by suvarna
        DataSet GetApplicantSelectionReports(string Where);
        DataSet GetApplicantsCountsAdvertisement(string Where);
    }

    public interface INE_Job
    {
        DataSet GetNE_post_job_NonExecutive();
        DataSet Get_jobresponsecount_NonExecutive(string id);

        DataSet Get_NonExecutiveDataBy_JobTitle(string JobTitle);

        DataSet Searchtbl_post_job_user_NonExecutive(string where);
    }

    public interface IExecutiveJob
    {
        DataSet GetExecutiveJobsById(string id);
    }

    public interface ICommonFunctions
    {
        String insertUpdates(object[] inserdata);
    }

    public interface IJob_User
    {
        DataSet GetUserDataNew(string reg_id, string pwd);
        DataSet GetpasswordDetailsNew(string emailid, string Tpwd);
        DataSet GetJobPostDetails(string Degree_ids);
        DataSet Get_Degree_ids(string id);
        DataSet GetUserData(string Userid);
        string Insert_user_registration(object[] insertdata);
        string Update_user_registration(object[] Updatedata);
        DataSet GetUserPassword_by_Reg_Id(string reg_id);
        string UpdateUserPassword_by_Reg_Id(object[] UpdatePassword);
        DataSet GetjobpostdatabyId(string Job_id);

        //new code added by sagar
        DataSet Get_Degree_ids_UG(string Degree_ids);
        DataSet Get_Specialization_Name_by_Specialization_ids(string Specialization_ids, string DegreeId);
        DataSet Get_DegreeId_by_Degree_Name(string Degree_Name);
        DataSet Get_Degree_ids_PG(string Degree_ids);
        //End  code added by sagar

        //New code Added By VIkas 
        DataSet GetUserDetails();
        string ValidateUser(string reg_id);
        DataSet GetLoginDetails(string username, string password);
        string Update_Personal_Information(object[] insertdata);
        DataSet GetDynamicFieldsByJobId(string Job_Id);
        string Insert_ProcessingFees(object[] insertdata);
        // Code ends here

        //new code end by sagar 
        DataSet GetCompany_Type();
        string Insert_Eduacational_And_ExperienceData(object[] insertdata);
        DataSet GetGradeData();
        DataSet GetEducation_Type();
        DataSet Get_Eduacational_And_ExperienceData(string reg_id);
        string UpdateWork_ExperienceDeleteStatus(string WorkExperienceID);
        // Code ends here
        string Insert_Photo_and_signature(object[] insertdata);
        DataSet Get_Photo_and_signature(string reg_id);

        DataSet GetApprovedDocuments(string Document_Ids);
        DataSet Get_UserDocumentsData(string reg_id);
        DataSet GetDocumentsId(string Job_Id);
        DataSet Isuser_documentsAvailable(string reg_id);
        string Insert_UserDocuments(object[] insertdata);

        //Added by Ananta
        DataSet GetCaste();
        string Update_Personal_Information_Non_Executive(object[] insertdata);
        string Insert_Update_Education_ExperienceData_Non_Executive(object[] insertdata);
        DataSet Get_Eduacational_ExperienceData_Non_Executive(string reg_id);
        string UpdateWork_Experience_NonExecutive_DelSts(string WorkExperienceID);
        string Insert_Update_ParentJobInfo_Non_Executive(object[] insertdata);
        DataSet Get_ParentJobInfo_Non_Executive(string reg_id);

        //added by sagar
        DataSet Get_ExtraFieldApprovedDocuments(string UsermstDocumentsId);

        //ADDED BY SAGAR 17 09 2016
        DataSet GetJobDataByJobId(string Job_Id);
        DataSet GetUserData_by_Regid(string reg_id);
        DataSet GetUserData_by_Regid_AND_JobId(object[] insertdata);
        DataSet GetWorkExperinceDataByReg_id(string reg_id);
        DataSet GetUserDocumentsByReg_id(string reg_id);
        DataSet GetDegreeName(string degreeid);
        DataSet GetSpecilizationName(string Specilization_id);
        DataSet GetGradeName(string GradeId);
        DataSet GetCourceTypeName(string CourceType_Id);

        DataSet Gettbl_post_jobByID(string Job_Id);

        DataSet GetpasswordDetails(string emailid);

        //added by sagar
        DataSet GetAppliedJob_byRegId(string reg_id);
        DataSet GetUserInfo_byRegId(string reg_id);
        DataSet GetUserInfo_byRegId1(string reg_id);
        DataSet Get_ProcessingFeesDetails(string reg_id, string id);
        string FinalUserSubmit_by_Regid_AND_JobId(object[] insertdata);
        DataSet GetAppliedJobCompleted_byRegId(string reg_id);

        //ADDED BY SAGAR NEW
        DataSet GetNEUserData_by_Regid_AND_JobId(object[] insertdata);
        DataSet GetNE_User_Work_ExperienceData_by_Regid(string reg_id);
        DataSet GetNEAppliedJobCompleted_byRegId(string reg_id);
        DataSet GetCompany_TypeByID(string Id);

        //Added by sagar
        DataSet GetSelectedDegreeByIds(string Degree_Ids);
        DataSet GetUserAdditionalDoc(string Degree_Ids, string reg_id);
        DataSet GetDocumentUser(string Document_Ids, string reg_id);

        //Added by vikas

        string CheckIfAlreadyApplied(string reg_id, string id);

        DataSet GetRegistrationDetailsByEmailID(string email_id);
        DataSet JobGetAppliedJob_Notification(string Where);
        //Added by sagar
        DataSet GetJobList(string Where);
        DataSet GetJobNotApplied(string Jobids, string Where);
        string Insert_PEMEForm(object[] insertdata);

        string Insert_SignedAppointmentLetter(object[] insertdata);

        DataSet GetUser_Extra_DocumentDetails(string Where);
        string UpdateExtraDocDeleteStatus(string ExtraDocId);
        string Insert_User_Attestation_Form(object[] insertdata);

        DataSet Get_User_DegreeMarks_NE(string reg_id);
        DataSet Get_User_DiplomaMarks_NE(string reg_id);
        DataSet Get_Job_test_center(string TestcenterIds);
        DataSet Get_tbl_degreeNE(string Degree_ids);
        DataSet GetAppliedJobDetails(string Where);

        DataSet GetLogin_Info(string username, string password);
        string LockUser(string attempts, string username, string password);
        string SetCountOfAttempt(string attempts, string username);
        string InitialiseLogin_UserCount(string username);
        DataSet GetMDL_EmployeeData(string reg_id);
        string Update_MDLEmployeeDeleteStatus(string Emp_Id);
        string Insert_ProcessingFees_Online(object[] insertdata);
        DataSet GetPaymentDetails(string Where);

        //
        string Unlock_Login_User(object[] data);
        DataSet Get_Applicant_Job_Data(string Job_reg_No);
        string Insert_ProcessingFees_Online_AdminEnd(object[] data);

        //MDL New Module
        string InsertUpdatePEMEDetail(object[] data);
        DataSet GetPEMEDetailsWhere(string where);
        //
        string Insert_Update_AttestationDetails(object[] data);
        DataSet GetAttestationDetailWhereClause(string where);

        DataSet GetAttestationAddnAddressAttn(string where);
        DataSet GetEducationalQualificationAttn(string where);
        DataSet GetEmploymentDetailsAttn(string where);

        //
        string Update_AttestationAddnAddressAttnDeleteStatus(string Id);
        string Update_EducationalQualificationAttnDeleteStatus(string Id);
        string Update_EmploymentDetailsAttnDeleteStatus(string Id);

        //
        string Insert_Update_JoiningFormDetails(object[] data);
        string Insert_Update_JoiningFormDetailsStep2(object[] data);
        DataSet GetJoining_FormDetailWhereClause(string where);
        string Insert_Update_JoiningFormDetailsStep3(object[] data);
        string Update_LanguageDataDeleteStatus(string Id);

        string Insert_Update_JoiningFormDetailsStep4(object[] data);

        DataSet GetLanguageDataJn(string where);
        DataSet GetEducationalDataJn(string where);
        string Update_EducationalDataDeleteStatus(string Id);
        //
        string UpdatePreviousWorkExperienceDataDeleteStatus(string Id);
        DataSet GetPreviousWorkExperienceDataJn(string where);

        string Insert_Update_JoiningFormDetailsStep5(object[] data);
        string Insert_Update_JoiningFormDetailsStep6(object[] data);

        string Update_DebtsStatementDataDeleteStatus(string Id);
        DataSet GetDebtsStatementDataJn(string where);
        //added by suvarna
        DataSet GetScoreCardWrittenTest(object[] data);
        //
        string UpdateMembershipInfoDataDeleteStatus(string Id);
        DataSet GetMembershipInfoDataJn(string where);

        //
        string UpdateShortTermCourseDataDeleteStatus(string Id);
        DataSet GetShortTermCourseDataJn(string where);

        string UpdateSportsActivitiesDeleteStatus(string Id);
        DataSet GetSportsActivitiesJn(string where);
        DataSet CheckLoggedInCookie(string key);
        DataSet obj_JobUserforAds(string reg_id);
    }

    public interface IVendorDocuments
    {
        string InsertVendorAllDocuments(object[] insertdata);
        DataSet get_vendor_Documents(string Vendor_Type_Id, string Vendor_Id);

        string RemoveVendorAllDocuments(object[] Updatedata);

        DataSet GetUploadedDocumentsByVendorId(string Vendor_Id);

        DataSet Get_NotUploaded_vendor_Documents(string Vendor_document_Id);
        string update_DocumentUplaod(string Vendor_Id);

        DataSet GetVendorRegistrationStatus(string Vendor_Id);

        DataSet get_common_documentForForeign(string Vendor_Type_Id, string Vendor_Id);
        DataSet get_common_documentForDPSU(string Vendor_Type_Id, string Vendor_Id);
        DataSet get_vendor_DocumentsRenewalVendor(string Vendor_Type_Id, string Vendor_Id);
        DataSet Get_Vendor_Optional_Documents();
    }

    public interface IUserExecutive
    {
        DataSet Searchtbl_post_job_user(string Where);
        string Insert_tbl_Candidate_Audit_Trail(object[] InsertData);
    }

    public interface ILoginStatus
    {
        string Admin_checklogin_JobPortal(string loginId, string loginstatus);
        string Admin_GetloginStatus_JobPortal(string Username, string Password_login);
        // NEW CODE
        string User_checklogin_JobPortal(string loginId, string loginstatus, string keys, string browser, string portal);

        string DeleteKeyOnClose(string key, string portal);
        // new CODE
        string User_GetloginStatus_JobPortal(string Username, string Password_login);

        string User_checklogin_VendorPortal(string login_vendor_id, string loginstatus);
        string User_GetloginStatus_VendorPortal(string login_vendor_id);
        DataSet checkcookie(string browser, string key, string portal);
    }

    //END MDL JOB PORTAL 2016

    #region Apprentice

    public interface IApp_AdminLogin
    {
        string App_Admin_checklogin_JobPortal(string loginId, string loginstatus);

        DataSet App_Get_Admin_Login_Info(string username);

        string App_Admin_GetloginStatus_JobPortal(string Username, string Password_login);

        DataSet App_Get_Admin_Login_Detail(string username, string password);

        string App_Lock_Admin(string attempts, string username);

        string App_SetCountOf_Admin_Attempt(string attempts, string username);

        string App_Initialise_Admin_Count(string username);

        string App_Admin_checklogin_ApprenticePortal(string loginId, string loginstatus);

        string App_UpdateLogin_ChagePassword(object[] UpdatePassword);

        string AppUpdatetbl_login(object[] Data);

        string App_User_checklogin_ApprenticePortal(string loginId, string loginstatus);

        DataSet App_Get_Admin_Login_Info1(string v, string tpwdhashed);//akash
    }

    public interface IApp_AdminMasters
    {
        DataSet App_GetGroupNames();

        string App_AddEducation(object[] insertdata);

        string App_UpdateEducation(object[] updatedata);

        DataSet App_GetEducations(string GroupId);

        DataSet App_SearchEducation();

        string App_updateEducations_AppBlkDelSts_ids(object[] Data);

        string App_AddTrades(object[] insertdata);

        string App_UpdateTrades(object[] updatedata);

        DataSet App_GetTrades();

        string App_updateTrades_AppBlkDelSts_ids(object[] Data);

        string App_AddState(object[] insertdata);

        string App_UpdateState(object[] updatedata);

        DataSet App_GetStates();

        string App_updateStates_AppBlkDelSts_ids(object[] Data);

        string App_AddComment(object[] insertdata);

        string App_UpdateComment(object[] updatedata);

        DataSet App_GetComments();

        string App_updateComments_AppBlkDelSts_ids(object[] Data);

        string App_AddCategory(object[] insertdata);

        string App_UpdateCategory(object[] updatedata);

        DataSet App_GetCategories();

        string App_updateCategories_AppBlkDelSts_ids(object[] Data);

        DataSet App_GetEducationMode();

        DataSet App_GetTestCenter();

        DataSet App_GetPayScaleByGradeId(string Grade_Id);

        DataSet App_GetTradesByEducationId(string Education_Id);

        DataSet App_GetDocuments();
        //
        DataSet App_GetTradesByGroupId(string Group_Id);

        //new code added by suvarna on 6 may 2021
        DataSet App_GetDocuments_byGroupname(string GroupId);
    }

    public interface IApprentice_Admin
    {
        DataSet App_GetDynamicDataByJobId(int Id);

        DataSet App_GetInternalDocDataByJobId(int Id);

        string App_InsertJobPost(object[] insertdata);

        DataSet App_GetJobPostDetails(int Job_Id);

        DataSet App_GetModeByEducationIdAndJobId(string JobId, string Education_Id);

        string App_UpdateJobPost(object[] insertdata);

        string App_DeleteDynamicField(int id);

        string App_DeleteInternalDoc(int id);

        DataSet App_GetJobPostList(string Where);

        string App_updatePostJob_AppBlkDelSts_ids(object[] Data);

        string App_InsertNotice(object[] insertdata);

        string App_UpdateApplicantISAcceptStatus(object[] Data);

        string App_DeleteUserResponse(string JobId, string reg_Ids);
        //
        DataSet App_GetShortlistedCandidate(string TestType, string JobId);
        DataSet App_GetValidRecords(object[] insertdata);
        string App_ShortlistCandidate(object[] insertdata);
        string App_Inserttbl_Candidate_Audit_Trail(object[] insertdata);
        //
        DataSet App_Get_user_registration(string Where);

        DataSet App_GetShortlistforPI(string Where);
        DataSet App_GetApplicantForFinalByManual(object[] Data);
        DataSet App_GetApplicantForFinalOnlyPI(object[] Data);


    }

    public interface IApp_User
    {
        string App_User_InsertRegistration(object[] insertdata);
        DataSet App_User_GetUserData(string Userid);
        DataSet App_User_GetUserDataNew(string reg_id, string pwd);
        string App_User_ValidateUser(string reg_id);
        DataSet App_GetUploadNoticeApp(string NoticeFor);
        string App_User_checklogin_JobPortal(string loginId, string loginstatus);
        string App_InitialiseLogin_UserCount(string username);
        DataSet App_GetLogin_Info(string username, string password);
        DataSet App_GetLoginDetails(string username, string password);
        string App_SetCountOfAttempt(string attempts, string username);
        string App_LockUser(string attempts, string username, string password);
        DataSet App_GetJobList(string Where);
        DataSet App_GetAppliedJob_byRegId(string reg_id);
        DataSet App_GetUserInfo_byRegId1(string reg_id);
        DataSet App_GetJobNotApplied(string Jobids, string Where);
        DataSet App_GetJobPostDetails(string id);
        string App_CheckIfAlreadyApplied(string reg_id, string id);
        DataSet App_GetUserData_by_Regid_AND_JobId(object[] insertdata);
        DataSet App_GetjobpostdatabyId(string Job_id);
        DataSet App_Get_Job_test_center(string TestcenterIds);
        DataSet App_Get_Trades_ids(string Trade_Ids);
        string App_Update_Personal_Information(object[] Updatedata);
        DataSet App_Get_Education_ids(string Education_Ids);
        string App_Insert_Eduacational_And_ExperienceData(object[] insertdata);
        DataSet App_GET_EduacationalData(string reg_id);
        DataSet App_Get_ParentJobInfo(string reg_id);
        string App_Insert_Update_ParentJobInfo(object[] insertdata);
        DataSet App_Get_Photo_and_signature(string reg_id);
        string App_Insert_Photo_and_signature(object[] insertdata);
        DataSet App_GetDocumentUser(string Document_Ids, string reg_id);
        DataSet App_GetApprovedDocuments(string Document_Ids);
        DataSet App_Get_UserDocumentsData(string reg_id);
        DataSet App_GetUserAdditionalDoc(string Degree_Ids, string reg_id);
        string App_Insert_UserDocuments(object[] insertdata);
        DataSet App_GetApplicantFeesDetails(string Where);
        string App_Update_UserRegistration(object[] Updatedata);
        string App_UpdateUserPassword_by_Reg_Id(object[] UpdatePassword);
        DataSet App_GetAppliedJobCompleted_byRegId(string reg_id);
        string App_Update_UploadChallanFees(object[] Updatedata);
        DataSet App_GetShipmentDetails(string job_id, string reg_id);
        string App_Update_ShipmentData(object[] Updatedata);
        DataSet App_JobGetAppliedJob_Notification(string Where);
        //
        string App_Update_user_registration(object[] Updatedata);
        DataSet App_GetpasswordDetails(string emailid);
        DataSet App_GetpasswordDetails1(string v, string tpwdhashed);//akash
        DataSet App_GetpasswordDetailsnew(string emailid, string tpwd); //added by rohit
    }

    #endregion

    // End of Apprentise

    #region IOnline_BalanceConfirmation
    public interface IOnline_BalanceConfirmation
    {
        DataSet Online_BCS_Job_Get_Admin_Login_Info(string username);
        DataSet Online_BCS_GetAdminloginBalanceConfirmation(string username, string password);
        string Online_BCS_Admin_GetloginStatus(string Username, string Password_login);
        string Online_BCS_Admin_checklogin(string loginId, string loginstatus);
        string Online_BCS_Update_BCS_mst_login(object[] Data);
        string Online_BCS_Initialise_Admin_Count(string username);
        string Online_BCS_Lock_Admin(string attempts, string username);
        string Online_BCS_SetCountOf_Admin_Attempt(string attempts, string username);
        string Online_BCS_InsertBalance_Confirmation(object[] Insertdata);
        DataSet Online_BCS_Balance_ConfirmationList(string where);
        DataSet Online_BCS_Get_comapny_info(string where);
        string Online_BCS_UpdateCompanyInfo(object[] Updatedata);
        string Online_BCS_ChangePassword(object[] UpdatePassword);
        DataSet Online_GetVendorLogin(string username, string password);
        string Online_Vendor_ChangePassword(object[] UpdatePassword);
        DataSet Online_BCS_Get_VendorDetail(string where);
        //
        string Online_BCS_Balance_Confirmation_AppBlkDelSts_ids(string Ids, string Status);
        string Online_BTS_updateVendor_AppBlkDelSts_ids(object[] Data);
        //
        DataSet Online_BCS_mst_Template_WhereClause(string where);
        string Online_BCS_UpdateTemplate(object[] Update);
        string Online_BCS_UpdateEnableDisableStatus(object[] Data);
        DataSet Online_BCS_Get_VendorDetail1(string where, string tpwdhashed);//akash
        DataSet Online_BCS_Job_Get_Admin_Login_Info1(string v, string tpwdhashed);//akash
    }
    #endregion

    #region Bill Tracking System
    public interface IOnline_BTS_AdminLogin
    {
        string Online_BTS_Admin_checklogin_JobPortal(string loginId, string loginstatus);

        DataSet Online_BTS_Get_Admin_Login_Info(string username);

        string Online_BTS_Admin_GetloginStatus_JobPortal(string Username, string Password_login);

        DataSet Online_BTS_Get_Admin_Login_Detail(string username, string password);

        string Online_BTS_Lock_Admin(string attempts, string username);

        string Online_BTS_SetCountOf_Admin_Attempt(string attempts, string username);

        string Online_BTS_Initialise_Admin_Count(string username);

        string Online_BTS_UpdateLogin_ChagePassword(object[] UpdatePassword);

        string Online_BTS_Updatetbl_login(object[] Data);

        string Online_BTS_InsertVendorDetails(object[] Data);

        DataSet Online_BTS_GetVendorData();

        string Online_BTS_UpdateVendorDetails(object[] Data);

        string Online_BTS_updateVendor_AppBlkDelSts_ids(object[] Data);
        string Online_BTS_InsertVendorBills(object[] Data);
        DataSet Online_BTS_GetVendorBillData();

        string Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(object[] Data);
        string Online_BTS_ChangePassword(object[] UpdatePassword);
        DataSet Online_BTS_GetVendorBillData_WhereClause(string where);
        DataSet Online_BTS_Get_Admin_Login_Info1(string v, string tpwdhashed);//akash
        //string Online_BTS_User_checklogin_OnlinePortal(string loginId, string loginstatus);
        //DataSet Online_BTS_GetUpdateContactRequestUserList(string username);
        //string Online_BTS_updatePostJob_AppBlkDelSts_ids(object[] Data);
    }
    public interface IOnline_BTS_User
    {
        string Online_BTS_Get_Vendor_Login_Info(string username, string password);
    }
    #endregion

    #region Online Portal
    public interface IOnlinePortal_User
    {
        string Insert_user_registration_temp_pwd(string reg_id, string pwd);
        DataSet GetUser_WhereClauseNew(string Where, string TPwd);
        DataSet GetLogin_Info(string username, string password);
        int CheckAttempt(string user, string module, string calltype);
        string UpdAttempt(string user, string module, string calltype);

        string LockUser(string attempts, string username, string password);
        string SetCountOfAttempt(string attempts, string username);
        string InitialiseLogin_UserCount(string username);
        DataSet GetUserData(string reg_id);
        string Insert_user_registration(object[] insertdata);
        string Update_user_registration(object[] Updatedata);
        DataSet GetUserPassword_by_Reg_Id(string reg_id);
        string UpdateUserPassword_by_Reg_Id(object[] UpdatePassword);
        DataSet GetLoginDetails(string username, string password);
        string ValidateUser(string reg_id);
        DataSet GetUploadNoticeApp(string NoticeFor);
        string Online_delete_Online_PRMS_Documents(string PRMS_Doc_Id);
        string Online_Insert_OPD_Claims(object[] insertdata);
        string Update_Life_Certificate_Details(object[] Updatedata);
        DataSet GetUser_WhereClause(string Where);
        //
        string Online_Inserttbl_user_registration_bulk_upload_excel(object[] insertdata);
        //
        DataSet Get_Online_Feedback_Form_WhereClause(string Where);
        DataSet Get_Online_Feedback_AvgRating_Responses(string Where);
        string Online_InsertFeedback(object[] Inserdata);
        //
        string Online_Insert_Life_Certificate_Year_Wise(object[] data);
        DataSet Online_Get_Life_Certificate_where(string Where);
        //
        string Inserttbl_user_registration_User_End(object[] insertdata);
        // new code for Grievance added by suvarna
        DataSet GetSubjects();
        string Insert_online_Grievance(object[] insertdata);
        string Insert_online_Grievance_closed_sts(object[] insertdata);
        DataSet GetGrievancebyWhere(object[] getData);
        DataSet GetUserDatawithGrievanceformail(object[] getData);

        //New code for OPDClaims added by suvarna
        string InsertOPDClaimAmountPeriod(object[] getData);
        DataSet GetUserDatawithOPDDetailsformail(object[] getData);
        string UpdateResendOTP(object[] insertdata);
        string Online_Confirm_OPD_Claims(object[] insertdata);
        DataSet GetOPDData(string reg_id);
    }
    #endregion

    public interface IOnline_AdminLogin
    {
        DataSet Online_Get_Admin_Login_InfoNew(string username, string tpwd);
        string Online_Admin_checklogin_JobPortal(string loginId, string loginstatus);

        DataSet Online_Get_Admin_Login_Info(string username);

        string Online_Admin_GetloginStatus_JobPortal(string Username, string Password_login);

        DataSet Online_Get_Admin_Login_Detail(string username, string password);

        string Online_Lock_Admin(string attempts, string username);

        string Online_SetCountOf_Admin_Attempt(string attempts, string username);

        string Online_Initialise_Admin_Count(string username);

        string Online_UpdateLogin_ChagePassword(object[] UpdatePassword);

        string Online_Updatetbl_login(object[] Data);
        string App_User_checklogin_OnlinePortal(string loginId, string loginstatus);
        DataSet Online_GetUpdateContactRequestUserList(string username);
        string Online_updatePostJob_AppBlkDelSts_ids(object[] Data);
        DataSet Online_Get_EmployeeData();

        string InsertUploadNotice(object[] insertdata);
        DataSet GetUploadNotice();
        DataSet GetUploadNoticeById(string Notice_Id);
        DataSet GetUploadNoticeDetails(string Where);
        string Online_UploadNotice_Status(string Notice_Ids, string Status);
        string Online_InsertLCDetails(object[] insertdata);
        DataSet Online_GetEmployeeDetailsByWhereClause(string username);
        DataSet Online_GetEmployeeOPDDetailsByWhereClause(string username);
        string Online_update_AppRejLifeCertificate(object[] Data);
        string Online_Approve_OPDClaim(object[] Data);
        DataSet Online_Email_Template_WhereClause(string where);
        string Online_UpdateEmailTemplate(object[] Update);
        string Online_InsertUpdate_Event(object[] Insertdata);
        DataSet Online_Get_Event(string where);
        string Online_UpdateEventStatus(object[] Data);
        DataSet Online_GetOnline_mst_login(string where);

        string Online_Insert_Online_Form16(string Financial_Year_Folder_Name);
        DataSet Get_Online_Form16_Folder_Name();
        DataSet Get_Online_Form16_List(string username);
        string Online_Delete_Form16_Files(object[] Data);
        DataSet Online_GetEmployee_User_Status_ByWhereClause(string where);
        //
        DataSet Get_Online_Last_Month_Salary_File_Details_List(string username);
        //
        string Online_update_AppRejLifeCertificate_YearWise(object[] Data);

        DataSet Get_Online_PRP_File_Details_List(string username);
        //New Code for Grievance added by Suvarna
        string Insert_online_grievance_admin_reply(object[] insertdata);
        DataSet GetAllGrievanceRepliesDays();
        DataSet Online_GetDaysofReply(object[] getdata);

        //New Code for Designation added by Suvarna
        DataSet Online_GetEmployeeDesignation();
    }

    #region Employee_Portal

    public interface IEmployee_AdminLogin
    {
        //Login-Logout
        DataSet Employee_Get_Admin_Login_Info(string username);
        DataSet Employee_Get_Admin_Login_Detail(string username, string password);
        string Employee_Updatetbl_login(object[] Data);
        string Employee_Initialise_Admin_Count(string username);
        string Employee_Lock_Admin(string attempts, string username);
        string Employee_SetCountOf_Admin_Attempt(string attempts, string username);
        string Employee_Admin_checklogin(string loginId, string loginstatus);
        string Employee_Admin_GetloginStatus(string Username, string Password_login);

        //Employee List
        DataSet GetEmployeeDetailsByWhereClause(string username);
        string Employee_updatePostJob_AppBlkDelSts_ids(object[] Data);

        //Create Employee
        string InsertEmployeeDetails(object[] insertdata);
        string Insert_Employee_Details_bulk_upload_excel(object[] insertdata);

        //Change Password
        string Employee_UpdateLogin_ChagePassword(object[] UpdatePassword);

        //Form 16
        string Employee_Insert_Online_Form16(string Financial_Year_Folder_Name);
        DataSet Get_Employee_Form16_Folder_Name();
        string Employee_Delete_Form16_Files(object[] Data);
        DataSet Get_Employee_Form16_List(string username);

        // Employee Payslip Data Insert
        string EmployeePayslipInsertUpdate(DataTable dt);
        DataSet GetEmployeePayslipDetailsByWhereClause(object[] Data);
        DataSet GetEmployeePayslipDetailsListByWhereClause(string where);
        string EmployeePayslipDelete(string Salary_File_Ids);

        // Employee PF Data Insert
        string EmployeePFInsertUpdate(DataTable dt);
        DataSet GetEmployeePFDetailsByWhereClause(object[] Data);
        DataSet GetEmployeePFDetailsListByWhereClause(string where);
        string EmployeePFDelete(string PF_File_Ids);

        //Pension Details
        DataSet Employee_Bind_PensionAgencyList();
        DataSet GetPensionAgencybyID(int Id);
        string UpdatePensionAgency(object[] insertdata);
        string Employee_UpdateAgency_AppBlkDel_Data(object[] insertdata);
        string InsertEmployeePensionDetails(object[] insertdata);
        string UpdateEmployeePensionDetails(object[] insertdata);
        DataSet GetEmployeePensionDetailsByWhereClause(string where);
        string Insert_Employee_PensionDetails_bulk_upload_excel(object[] insertdata);
        string Employee_Delete_PensionDetails(object[] Data);

        //Leave Balance
        DataSet Employee_Bind_LeavetypeList();
        string UpdateLeavetype(object[] insertdata);
        DataSet GetLeavetypebyID(int Id);
        string Employee_UpdateLeavetype_AppBlkDel_Data(object[] insertdata);
        string InsertEmployeeLeaveBalance(object[] insertdata);
        string UpdateEmployeeLeaveBalance(object[] insertdata);
        DataSet GetEmployeeLeaveBalanceByWhereClause(string where);
        string Insert_Employee_LeaveBalance_bulk_upload_excel(object[] insertdata);
        string Employee_Delete_LeaveBalance(object[] Data);

        #region Upload Employee Procedure

        // Employee Procedure
        string InsertProcedure(object[] insertdata);
        DataSet GetProcedureDetails(string Where);
        string Procedure_Status(string Procedure_Ids, string Status);

        DataSet GetUploadProcedureById(string Procedure_Id);
        #endregion Employee Circular

        #region Employee Circular
        // Employee Circular
        string InsertCircular(object[] insertdata);
        DataSet GetCircularDetails(string Where);
        string Circular_Status(string Circular_Ids, string Status);

        DataSet GetUploadCircularById(string Circular_Id);

        #endregion

        #region Employee Notice Board

        string InsertNoticeBoard(object[] insertdata);
        DataSet GetNoticeBoardDetails(string Where);
        string NoticeBoard_Status(string NoticeBoard_Ids, string Status);
        DataSet GetUploadNoticeBoardById(string NoticeBoard_Id);

        #endregion

        //Employee MyDocuments
        string EmployeemydocumentsInsertUpdate(DataTable dt);
        DataSet GetEmployeemydocumentsDetailsByWhereClause(object[] Data);
        DataSet GetEmployeemydocumentsDetailsListByWhereClause(string where);
        string EmployeemydocumentsDelete(string Mydocument_Ids);
        DataSet GetEmployeeDetailsByWhereClausesnew(string where1, string tpwdhashed, string where);//akash
    }

    #endregion

    #region EmployeeUser
    public interface IEmployeePortal_User
    {
        DataSet GetUserData(string reg_id);
        string ValidateUser(string reg_id);
        string InsertOTP(object[] insertdata);
        DataSet ValidateOTP(object[] insertdata);
        DataSet GetEmployeeLogin_Info(string username, string password);
        DataSet GetEmployeeLeaveBalanceByEmployeeId(string where);
        DataSet Employee_Dashboard_GetThreeProcedure_Details();
        DataSet Employee_Dashboard_GetTwoCircular_Details();
        string Employee_UpdateUserLogin_ChagePassword(object[] UpdatePassword);
        DataSet Employee_Bind_UserPensionAgencyList(string Id);
    }
    #endregion

    #region Validate
    public interface IValidate
    {
        string OnlyValid(string str);
    }
    #endregion

    #region SHA512Helper
    public interface ISHA512Helper
    {
        string GethashString(string str, byte[] salt);

        byte[] GenerateSalt();
        byte[] ComputeSha512Hash(byte[] inputBytes);
    }
    #endregion

    #region InvalidAttempt
    public interface IInvalidAttemptService
    {
        void InsUpdAttempt(string LoggedUser, string PageName);
        DataSet CheckAttempt(string LoggedUser, string PageName);
    }
    #endregion
}