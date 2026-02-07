using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;
/// <summary>
/// Summary description for OnlinePortal_User
/// </summary>
public class OnlinePortal_User : IOnlinePortal_User
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    Validate objvalid = new Validate();
    #endregion

    public DataSet GetLogin_Info(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Job_GetLogin_Info");
        return ds;
    }

    public int CheckAttempt(string user, string module, string calltype)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@user_id", user);
        mylist.Add("@Modulename", module);
        mylist.Add("@calltype", calltype);

        DataSet ds = objDal.ExcuteDataSetProcwithParam2(mylist, "usp_ResetPassword");
        var str = Convert.ToInt32(ds.Tables[0].Rows[0]["AttemptCount"].ToString());
        return str;
    }
    public string UpdAttempt(string user, string module, string calltype)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@user_id", user);
        mylist.Add("@Modulename", module);
        mylist.Add("@calltype", calltype);

        string str = objDal.ExcuteNonQueryProcwithParam2(mylist, "usp_ResetPassword");
        return str;
    }

    public string LockUser(string attempts, string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_LockUser");
        return str;
    }

    public string SetCountOfAttempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_SetCountOfAttempt");
        return str;
    }

    public string InitialiseLogin_UserCount(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_InitialiseTheCount");
        return str;
    }

    public DataSet GetUserData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Get_UserData");
        return ds;

    }

    public string Insert_user_registration(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@salutation", objvalid.OnlyValid(insertdata[0]?.ToString()));
        mylist.Add("@first_name", objvalid.OnlyValid(insertdata[1]?.ToString()));
        mylist.Add("@middle_name", objvalid.OnlyValid(insertdata[2]?.ToString()));
        mylist.Add("@last_name", objvalid.OnlyValid(insertdata[3]?.ToString()));
        mylist.Add("@date_of_birth", objvalid.OnlyValid(insertdata[4]?.ToString()));
        mylist.Add("@gender", objvalid.OnlyValid(insertdata[5]?.ToString()));

        mylist.Add("@primary_email", insertdata[6]?.ToString());
        mylist.Add("@alternate_email", insertdata[7]?.ToString());
        mylist.Add("@mobile_no", objvalid.OnlyValid(insertdata[8]?.ToString()));
        mylist.Add("@alternate_mobile_no", objvalid.OnlyValid(insertdata[9]?.ToString()));
        mylist.Add("@Added_Ip", objvalid.OnlyValid(insertdata[10]?.ToString()));
        mylist.Add("@pwd", objvalid.OnlyValid(insertdata[11]?.ToString()));
        mylist.Add("@UpdateRequest", objvalid.OnlyValid(insertdata[12]?.ToString()));

        mylist.Add("@PermanentAddress", objvalid.OnlyValid(insertdata[13]?.ToString()));
        mylist.Add("@CorrespondenceAddress", objvalid.OnlyValid(insertdata[14]?.ToString()));
        mylist.Add("@LandlineNo", objvalid.OnlyValid(insertdata[15]?.ToString()));
        mylist.Add("@DateOfRetirement", objvalid.OnlyValid(insertdata[16]?.ToString()));
        mylist.Add("@FamillyMembers", objvalid.OnlyValid(insertdata[17]?.ToString()));
        mylist.Add("@PensionID", objvalid.OnlyValid(insertdata[18]?.ToString()));
        mylist.Add("@CorpusAmount", objvalid.OnlyValid(insertdata[19]?.ToString()));
        mylist.Add("@AnnuityAmount", objvalid.OnlyValid(insertdata[20]?.ToString()));
        mylist.Add("@CurrentRateOfInterest", objvalid.OnlyValid(insertdata[21]?.ToString()));

        mylist.Add("@Employee_Password", objvalid.OnlyValid(insertdata[11]?.ToString()));
        mylist.Add("@Employee_Id", objvalid.OnlyValid(insertdata[23]?.ToString()));
        mylist.Add("@PDF_xml", objvalid.OnlyValid(insertdata[24]?.ToString()));
        mylist.Add("@registration_id", objvalid.OnlyValid(insertdata[25]?.ToString()));
        mylist.Add("@Designation", objvalid.OnlyValid(insertdata[26]?.ToString()));
        mylist.Add("@Category", objvalid.OnlyValid(insertdata[27]?.ToString()));

        mylist.Add("@Self_Expire_sts", objvalid.OnlyValid(insertdata[28]?.ToString()));
        mylist.Add("@Spouse_Expire_sts", objvalid.OnlyValid(insertdata[29]?.ToString()));

        mylist.Add("@PhysicallyMentallychallengedChildName", objvalid.OnlyValid(insertdata[30]?.ToString()));
        mylist.Add("@DateOfSurrenderSelf", objvalid.OnlyValid(insertdata[31]?.ToString()));
        mylist.Add("@DateOfSurrenderSpouse", objvalid.OnlyValid(insertdata[32]?.ToString()));

        // Bank Details
        mylist.Add("@EmpBankName", objvalid.OnlyValid(insertdata[33]?.ToString()));
        mylist.Add("@EmpBankAddress", objvalid.OnlyValid(insertdata[34]?.ToString()));
        mylist.Add("@EmpIFSCCode", objvalid.OnlyValid(insertdata[35]?.ToString()));
        mylist.Add("@EmpMICRCode", objvalid.OnlyValid(insertdata[36]?.ToString()));
        mylist.Add("@EmpAccountNo", objvalid.OnlyValid(insertdata[37]?.ToString()));

        mylist.Add("@SpouseBankName", objvalid.OnlyValid(insertdata[38]?.ToString()));
        mylist.Add("@SpouseBankAddress", objvalid.OnlyValid(insertdata[39]?.ToString()));
        mylist.Add("@SpouseIFSCCode", objvalid.OnlyValid(insertdata[40]?.ToString()));
        mylist.Add("@SpouseMICRCode", objvalid.OnlyValid(insertdata[41]?.ToString()));
        mylist.Add("@SpouseAccountNo", objvalid.OnlyValid(insertdata[42]?.ToString()));
        mylist.Add("@SpouseMobile", objvalid.OnlyValid(insertdata[43]?.ToString()));
        mylist.Add("@SpouseEmail", objvalid.OnlyValid(insertdata[44]?.ToString()));

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Inserttbl_user_registration");
        return str;
    }

    public string Insert_user_registration_temp_pwd(string reg_id, string pwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_Id", reg_id);
        mylist.Add("@pwd", pwd);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_tbl_user_registration_temp_pwd");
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

        mylist.Add("@PermanentAddress", Updatedata[13].ToString());
        mylist.Add("@CorrespondenceAddress", Updatedata[14].ToString());
        mylist.Add("@LandlineNo", Updatedata[15].ToString());
        mylist.Add("@DateOfRetirement", Updatedata[16].ToString());
        mylist.Add("@FamillyMembers", Updatedata[17].ToString());
        mylist.Add("@PensionID", Updatedata[18].ToString());
        mylist.Add("@CorpusAmount", Updatedata[19].ToString());
        mylist.Add("@AnnuityAmount", Updatedata[20].ToString());
        mylist.Add("@CurrentRateOfInterest", Updatedata[21].ToString());
        mylist.Add("@Category", Updatedata[22].ToString());
        mylist.Add("@UpdateRequest", Updatedata[23].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Updatetbl_Online_user_registration");
        return str;
    }

    public DataSet GetUserPassword_by_Reg_Id(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUserPassword_by_Reg_Id");
        return ds;
    }

    public string UpdateUserPassword_by_Reg_Id(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_UpdateUserPassword_by_Reg_Id");
        return str;
    }

    public DataSet GetLoginDetails(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_JobGetLoginDetails");
        return ds;
    }

    public string ValidateUser(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", reg_id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_ValidateUser");
        return str;
    }

    public DataSet GetUploadNoticeApp(string NoticeFor)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NoticeFor", NoticeFor.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUploadNoticeApp");
        return ds;
    }

    public string Online_delete_Online_PRMS_Documents(string PRMS_Doc_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@PRMS_Doc_Id", PRMS_Doc_Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_delete_Online_PRMS_Documents");
        return str;
    }


    public string Online_Insert_OPD_Claims(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Employee_Name", insertdata[0].ToString());
        mylist.Add("@Employee_Id", insertdata[1].ToString());
        mylist.Add("@Date_Of_Retirement", insertdata[2].ToString());
        mylist.Add("@Employee_Designation", insertdata[3].ToString());
        mylist.Add("@Employee_Spouse_name", insertdata[4].ToString());
        mylist.Add("@Employee_Name_of_child", insertdata[5].ToString());
        mylist.Add("@Employee_Claim_period", insertdata[6].ToString());
        mylist.Add("@Employee_Mobile_Number", insertdata[7].ToString());
        mylist.Add("@Employee_Alternate_Mobile_Number", insertdata[8].ToString());
        mylist.Add("@Employee_Email_ID", insertdata[9].ToString());
        mylist.Add("@Employee_Alternate_Email_ID", insertdata[10].ToString());
        mylist.Add("@Employee_bankname_n_address", insertdata[11].ToString());
        mylist.Add("@Employee_account_no", insertdata[12].ToString());
        mylist.Add("@Employee_ifsc_code", insertdata[13].ToString());
        mylist.Add("@Employee_micr_code", insertdata[14].ToString());
        mylist.Add("@Employee_bankname_n_address1", insertdata[15].ToString());
        mylist.Add("@Employee_account_no1", insertdata[16].ToString());
        mylist.Add("@Employee_ifsc_code1", insertdata[17].ToString());
        mylist.Add("@Employee_micr_code1", insertdata[18].ToString());
        mylist.Add("@Employee_Name1", insertdata[19].ToString());
        mylist.Add("@Employee_Id1", insertdata[20].ToString());
        mylist.Add("@Date_Of_Retirement1", insertdata[21].ToString());
        mylist.Add("@Employee_Designation1", insertdata[22].ToString());
        mylist.Add("@Rs_English", insertdata[23].ToString());
        mylist.Add("@Rs_Words", insertdata[24].ToString());
        mylist.Add("@FromPeriod", insertdata[25].ToString());
        mylist.Add("@ToPeriod", insertdata[26].ToString());
        mylist.Add("@Employee_Name2", insertdata[27].ToString());
        mylist.Add("@Employee_Id2", insertdata[28].ToString());
        mylist.Add("@Date_Of_Retirement2", insertdata[29].ToString());
        mylist.Add("@Employee_Designation2", insertdata[30].ToString());
        mylist.Add("@Rs_English1", insertdata[31].ToString());
        mylist.Add("@Rs_Words1", insertdata[32].ToString());
        mylist.Add("@FromPeriod1", insertdata[33].ToString());
        mylist.Add("@ToPeriod1", insertdata[34].ToString());
        mylist.Add("@Employee_Signature", insertdata[35].ToString());
        mylist.Add("@Added_IP", insertdata[36].ToString());
        mylist.Add("@reg_id", insertdata[37].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Insert_OPD_Claims");
        return str;
    }


    public string Update_Life_Certificate_Details(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Life_Cert_FileName", Updatedata[0].ToString());
        mylist.Add("@Life_Cert_IpAddress", Updatedata[1].ToString());
        mylist.Add("@reg_id", Updatedata[2].ToString());
        
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Life_Certificate_Details");
        return str;
    }

    public DataSet GetUser_WhereClause(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUser_WhereClause");
        return ds;
    } 
    
    // New By Ankit
    public DataSet GetUser_WhereClauseNew(string Where, string TPwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where);
        mylist.Add("@TPwd", TPwd);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUser_WhereClause");
        return ds;
    }

    public string Online_Inserttbl_user_registration_bulk_upload_excel(object[] insertdata)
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
        mylist.Add("@UpdateRequest", insertdata[11].ToString());
        mylist.Add("@PermanentAddress", insertdata[12].ToString());
        mylist.Add("@CorrespondenceAddress", insertdata[13].ToString());
        mylist.Add("@LandlineNo", insertdata[14].ToString());
        mylist.Add("@DateOfRetirement", insertdata[15].ToString());
        mylist.Add("@FamillyMembers", insertdata[16].ToString());
        mylist.Add("@PensionID", insertdata[17].ToString());
        mylist.Add("@CorpusAmount", insertdata[18].ToString());
        mylist.Add("@AnnuityAmount", insertdata[19].ToString());
        mylist.Add("@CurrentRateOfInterest", insertdata[20].ToString());
        mylist.Add("@Employee_Password", insertdata[21].ToString());
        mylist.Add("@Employee_Id", insertdata[22].ToString());
        mylist.Add("@Designation", insertdata[23].ToString());
        mylist.Add("@Category", insertdata[24].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Inserttbl_user_registration_bulk_upload_excel");
        return str;
    }

    //
    public DataSet Get_Online_Feedback_Form_WhereClause(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Feedback_Form_WhereClause");
        return ds;
    }
    public DataSet Get_Online_Feedback_AvgRating_Responses(string Where)
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_Online_Feedback_AvgRating_Responses");
        return ds;
    }
    public string Online_InsertFeedback(object[] Inserdata)
    {
        //Dictionary<string, string> mylist = new Dictionary<string, string>();
        //mylist.Add("@Reg_Id", Inserdata[0].ToString());
        //mylist.Add("@Feedback_rating", Inserdata[1].ToString());
        //mylist.Add("@Satisfied_Desc", Inserdata[2].ToString());
        //mylist.Add("@Dissatisfied_Desc", Inserdata[3].ToString());
        //mylist.Add("@Comments", Inserdata[4].ToString());
        //mylist.Add("@Added_Ip", Inserdata[5].ToString());
        //string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_InsertFeedback");
        //return str;
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Reg_Id", Inserdata[0].ToString());
        mylist.Add("@Feedback_rating", Inserdata[1].ToString());
        mylist.Add("@Satisfied_Desc", Inserdata[2].ToString());
        mylist.Add("@Dissatisfied_Desc", Inserdata[3].ToString());
        mylist.Add("@Comments", Inserdata[4].ToString());
        mylist.Add("@Added_Ip", Inserdata[5].ToString());
        mylist.Add("@Grievance_Id", Inserdata[6].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_InsertFeedback");
        return str;
    }

    //
    public string Online_Insert_Life_Certificate_Year_Wise(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@reg_id", data[0].ToString());
        mylist.Add("@Life_Certificate_File_name", data[1].ToString());
        mylist.Add("@Life_Certificate_upload_year", data[2].ToString());
        mylist.Add("@Approval_sts", data[3].ToString());
        mylist.Add("@Added_ip", data[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Insert_Life_Certificate_Year_Wise");
        return str;
    }

    public DataSet Online_Get_Life_Certificate_where(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", Where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Get_Life_Certificate_where");
        return ds;
    }

    //
    public string Inserttbl_user_registration_User_End(object[] insertdata)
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
        mylist.Add("@UpdateRequest", insertdata[12].ToString());

        mylist.Add("@PermanentAddress", insertdata[13].ToString());
        mylist.Add("@CorrespondenceAddress", insertdata[14].ToString());
        mylist.Add("@LandlineNo", insertdata[15].ToString());
        mylist.Add("@DateOfRetirement", insertdata[16].ToString());
        mylist.Add("@FamillyMembers", insertdata[17].ToString());
        mylist.Add("@PensionID", insertdata[18].ToString());
        mylist.Add("@CorpusAmount", insertdata[19].ToString());
        mylist.Add("@AnnuityAmount", insertdata[20].ToString());
        mylist.Add("@CurrentRateOfInterest", insertdata[21].ToString());
        mylist.Add("@Employee_Password", insertdata[22].ToString());
        mylist.Add("@Employee_Id", insertdata[23].ToString());
        mylist.Add("@PDF_xml", insertdata[24].ToString());
        mylist.Add("@registration_id", insertdata[25].ToString());
        mylist.Add("@Designation", insertdata[26].ToString());
        mylist.Add("@Category", insertdata[27].ToString());
        mylist.Add("@PhysicallyMentallyChallengedChildName", insertdata[28].ToString());
        //New code for Adding Employee and Spouse Bank Details added by suvarna 20\01\2021
        mylist.Add("@EmpBankName", insertdata[29].ToString());
        mylist.Add("@EmpBankAddress", insertdata[30].ToString());
        mylist.Add("@EmpIFSCCode", insertdata[31].ToString());
        mylist.Add("@EmpMICRCode", insertdata[32].ToString());
        mylist.Add("@EmpAccountNo", insertdata[33].ToString());
        mylist.Add("@SpouseBankName", insertdata[34].ToString());
        mylist.Add("@SpouseBankAddress", insertdata[35].ToString());
        mylist.Add("@SpouseIFSCCode", insertdata[36].ToString());
        mylist.Add("@SpouseMICRCode", insertdata[37].ToString());
        mylist.Add("@SpouseAccountNo", insertdata[38].ToString());
        mylist.Add("@SpouseMobile", insertdata[39].ToString());
        mylist.Add("@SpouseEmail", insertdata[40].ToString());
        mylist.Add("@Self_Expire_sts", insertdata[41].ToString());
        mylist.Add("@Spouse_Expire_sts", insertdata[42].ToString());
        mylist.Add("@DateOfSurrenderSelf", insertdata[43].ToString());
        mylist.Add("@DateOfSurrenderSpouse", insertdata[44].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Inserttbl_user_registration_User_End");
        return str;
    }
    //Grievance new code
    public DataSet GetSubjects()
    {
        ds = objDal.getDataSet("usp_get_GrievanceSubject");
        return ds;
    }

    public string Insert_online_Grievance(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Reg_id", insertdata[0].ToString());
        mylist.Add("@Subject_Id", insertdata[1].ToString());
        mylist.Add("@user_mob_no", insertdata[2].ToString());
        mylist.Add("@user_email_id", insertdata[3].ToString());
        mylist.Add("@Grievance_Details", insertdata[4].ToString());
        mylist.Add("@Grievance_filename", insertdata[5].ToString());
        mylist.Add("@Grievance_added_ip", insertdata[6].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Insert_user_Grievance");
        return str;

    }
	
	public DataSet GetGrievancebyWhere(object[] getData)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("@where", getData[0].ToString());
        data.Add("@orderby", getData[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(data, "usp_Online_Get_Grievance_byWhere");
        return ds;
    }
	
    public string Insert_online_Grievance_closed_sts(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Grievance_Id", insertdata[0].ToString());
        mylist.Add("@Grievance_Closed_by", insertdata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_online_grievance_closed_sts");
        return str;

    }

    

    public DataSet GetUserDatawithGrievanceformail(object[] getData)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("@where", getData[0].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(data, "usp_Online_Get_UserData_withGrievance");
        return ds;
    }

    //New Code for OPD Claim 16/01/2021
    public string InsertOPDClaimAmountPeriod(object[] getData)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("@Claiming_person", getData[0].ToString());
        data.Add("@Claim_period", getData[1].ToString());
        data.Add("@Claim_year", getData[2].ToString());
        data.Add("@FromPeriod", getData[3].ToString());
        data.Add("@ToPeriod", getData[4].ToString());
        data.Add("@Rs_English", getData[5].ToString());
        data.Add("@Rs_Words", getData[6].ToString());
        data.Add("@Added_IP", getData[7].ToString());        
        data.Add("@reg_id", getData[8].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(data, "usp_Online_InsertOPDClaimAmountPeriod");
        return str;
    }
    //public string InsertOPDClaimAmountPeriod(object[] getData)
    //{
    //    Dictionary<string, string> data = new Dictionary<string, string>();
    //    data.Add("@FromPeriod", getData[0].ToString());
    //    data.Add("@ToPeriod", getData[1].ToString());
    //    data.Add("@Rs_English", getData[2].ToString());
    //    data.Add("@Rs_Words", getData[3].ToString());
    //    data.Add("@OTP", getData[4].ToString());
    //    data.Add("@Added_IP", getData[5].ToString());
    //    data.Add("@Claiming_person", getData[6].ToString());
    //    data.Add("@reg_id", getData[7].ToString());
    //    string str = objDal.ExcuteNonQueryProcwithParam(data, "usp_Online_Insert_OPD_Claims_Amount");
    //    return str;
    //}

    public DataSet GetUserDatawithOPDDetailsformail(object[] getData)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("@reg_Id", getData[0].ToString());
        data.Add("@OPD_Id", getData[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(data, "usp_Online_Get_UserData_withOTP_ForOPDClaim");
        return ds;
    }

    public string UpdateResendOTP(object[] insertdata)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("@OPD_Id", insertdata[0].ToString());
        data.Add("@OTP", insertdata[1].ToString());        
        string str = objDal.ExcuteNonQueryProcwithParam(data, "usp_UpdateResendOTP");
        return str;
    }

    public string Online_Confirm_OPD_Claims(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Employee_Name", insertdata[0].ToString());
        mylist.Add("@Employee_Id", insertdata[1].ToString());
        mylist.Add("@Date_Of_Retirement", insertdata[2].ToString());
        mylist.Add("@Employee_Designation", insertdata[3].ToString());
        mylist.Add("@Employee_Spouse_name", insertdata[4].ToString());
        mylist.Add("@Employee_Name_of_child", insertdata[5].ToString());        
        mylist.Add("@Employee_Name1", insertdata[6].ToString());
        mylist.Add("@Employee_Id1", insertdata[7].ToString());
        mylist.Add("@Date_Of_Retirement1", insertdata[8].ToString());
        mylist.Add("@Employee_Designation1", insertdata[9].ToString());
        mylist.Add("@Rs_English", insertdata[10].ToString());
        mylist.Add("@Rs_Words", insertdata[11].ToString());
        mylist.Add("@FromPeriod", insertdata[12].ToString());
        mylist.Add("@ToPeriod", insertdata[13].ToString());
        mylist.Add("@Employee_Name2", insertdata[14].ToString());
        mylist.Add("@Employee_Id2", insertdata[15].ToString());
        mylist.Add("@Date_Of_Retirement2", insertdata[16].ToString());
        mylist.Add("@Employee_Designation2", insertdata[17].ToString());
        mylist.Add("@Rs_English1", insertdata[18].ToString());
        mylist.Add("@Rs_Words1", insertdata[19].ToString());
        mylist.Add("@FromPeriod1", insertdata[20].ToString());
        mylist.Add("@ToPeriod1", insertdata[21].ToString());        
        mylist.Add("@Added_IP", insertdata[22].ToString());
        mylist.Add("@OPD_id", insertdata[23].ToString());
        mylist.Add("@Mobile", insertdata[24].ToString());
        mylist.Add("@reg_id", insertdata[25].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Confirm_OPD_Claims");
        return str;
    }

    public DataSet GetOPDData(string reg_id)
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("@reg_Id", reg_id.ToString());       
        ds = objDal.ExcuteDataSetProcwithParam(data, "usp_Online_GetOPDData");
        return ds;
    }
}