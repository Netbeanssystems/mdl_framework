using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for Apprentice_Admin
/// </summary>
public class Apprentice_Admin : IApprentice_Admin
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public DataSet App_GetDynamicDataByJobId(int Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetDynamicDataByJobId");
        return ds;
    }

    public DataSet App_GetInternalDocDataByJobId(int Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetInternalDocDataByJobId");
        return ds;
    }

    public string App_InsertJobPost(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_post_date", insertdata[0].ToString());
        mylist.Add("@Last_date_apply", insertdata[1].ToString());
        mylist.Add("@Advertisement_no", insertdata[2].ToString());
        mylist.Add("@Job_title", insertdata[3].ToString());
        mylist.Add("@Job_title_Hindi", insertdata[4].ToString());
        mylist.Add("@Job_requirement", insertdata[5].ToString());
        mylist.Add("@Total_post", insertdata[6].ToString());
        mylist.Add("@post_only_for", insertdata[7].ToString());
        mylist.Add("@General_post", insertdata[8].ToString());
        mylist.Add("@General_age_relaxation", insertdata[9].ToString());
        mylist.Add("@General_fees", insertdata[10].ToString());
        mylist.Add("@Obc_post", insertdata[11].ToString());
        mylist.Add("@Obc_age_relaxation", insertdata[12].ToString());
        mylist.Add("@Obc_fees", insertdata[13].ToString());
        mylist.Add("@Obc_ncl_post", insertdata[14].ToString());
        mylist.Add("@Obc_ncl_age_relaxation", insertdata[15].ToString());
        mylist.Add("@Obc_ncl_fees", insertdata[16].ToString());
        mylist.Add("@Sc_post", insertdata[17].ToString());
        mylist.Add("@Sc_age_relaxation", insertdata[18].ToString());
        mylist.Add("@Sc_fees", insertdata[19].ToString());
        mylist.Add("@St_post", insertdata[20].ToString());
        mylist.Add("@St_age_relaxation", insertdata[21].ToString());
        mylist.Add("@St_fees", insertdata[22].ToString());
        mylist.Add("@AFC_Post", insertdata[23].ToString());
        mylist.Add("@AFC_Age_Relaxation", insertdata[24].ToString());
        mylist.Add("@AFC_Fees", insertdata[25].ToString());
        mylist.Add("@Vh_post", insertdata[26].ToString());
        mylist.Add("@Vh_age_relaxation", insertdata[27].ToString());
        mylist.Add("@Hh_post", insertdata[28].ToString());
        mylist.Add("@Hh_age_relaxation", insertdata[29].ToString());
        mylist.Add("@Oh_post", insertdata[30].ToString());
        mylist.Add("@Oh_age_relaxation", insertdata[31].ToString());
        mylist.Add("@Physical_disability_post", insertdata[32].ToString());
        mylist.Add("@Physical_disability_age_relaxation", insertdata[33].ToString());
        mylist.Add("@Physical_disability_fees", insertdata[34].ToString());
        mylist.Add("@division_ids", insertdata[35].ToString());
        mylist.Add("@division_NoOfposts", insertdata[36].ToString());
        mylist.Add("@Age_limit_on", insertdata[37].ToString());
        mylist.Add("@Post_age_min", insertdata[38].ToString());
        mylist.Add("@Post_age_max", insertdata[39].ToString());
        mylist.Add("@UpperAgeAfterRelaxation", insertdata[40].ToString());
        mylist.Add("@Post_other_information", insertdata[41].ToString());
        mylist.Add("@isVIII", insertdata[42].ToString());
        mylist.Add("@isSSC", insertdata[43].ToString());
        mylist.Add("@is_ITI", insertdata[44].ToString());
        mylist.Add("@Education_Ids", insertdata[45].ToString());
        mylist.Add("@Trade_Ids", insertdata[46].ToString());
        mylist.Add("@Percentage_min", insertdata[47].ToString());
        mylist.Add("@ModeXML", insertdata[48].ToString());
        mylist.Add("@Educational_other_information", insertdata[49].ToString());
        mylist.Add("@test_center_ids", insertdata[50].ToString());
        mylist.Add("@Stipend", insertdata[51].ToString());
        mylist.Add("@Job_description", insertdata[52].ToString());
        mylist.Add("@JobInstructions", insertdata[53].ToString());
        mylist.Add("@Job_other_information", insertdata[54].ToString());
        mylist.Add("@Document_Ids", insertdata[55].ToString());
        mylist.Add("@DynamicFieldXML", insertdata[56].ToString());
        mylist.Add("@InetrnalDocXML", insertdata[57].ToString());
        mylist.Add("@Upload_file_name", insertdata[58].ToString());
        mylist.Add("@Added_by", insertdata[59].ToString());
        mylist.Add("@Add_ip", insertdata[60].ToString());
        mylist.Add("@GroupId", insertdata[61].ToString());
        mylist.Add("@General_Mark", insertdata[62].ToString());
        mylist.Add("@Obc_Mark", insertdata[63].ToString());
        mylist.Add("@Obc_ncl_Mark", insertdata[64].ToString());
        mylist.Add("@Sc_Mark", insertdata[65].ToString());
        mylist.Add("@St_Mark", insertdata[66].ToString());
        mylist.Add("@AFC_Mark", insertdata[67].ToString());
        mylist.Add("@Physical_disability_Mark", insertdata[68].ToString());

        //New Field Added
        mylist.Add("@EWS_post", insertdata[70].ToString());
        mylist.Add("@EWS_age_relaxation", insertdata[71].ToString());
        mylist.Add("@EWS_fees", insertdata[72].ToString());
        mylist.Add("@EWS_Mark", insertdata[73].ToString());
        mylist.Add("@SEBC_post", insertdata[74].ToString());
        mylist.Add("@SEBC_age_relaxation", insertdata[75].ToString());
        mylist.Add("@SEBC_fees", insertdata[76].ToString());
        mylist.Add("@SEBC_Mark", insertdata[77].ToString());
        mylist.Add("@isGraduation", insertdata[78].ToString());
        mylist.Add("@is_Instructor", insertdata[79].ToString());
        mylist.Add("@is_Excellence", insertdata[80].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Inserttbl_post_job");
        return str;
    }

    public DataSet App_GetJobPostDetails(int Job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Id", Job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetJobPostDetails");
        return ds;
    }

    public DataSet App_GetModeByEducationIdAndJobId(string JobId, string Education_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", JobId.ToString());
        mylist.Add("@Education_Id", Education_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetModeByEducationIdAndJobId");
        return ds;
    }

    public string App_UpdateJobPost(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_post_date", insertdata[0].ToString());
        mylist.Add("@Last_date_apply", insertdata[1].ToString());
        mylist.Add("@Advertisement_no", insertdata[2].ToString());
        mylist.Add("@Job_title", insertdata[3].ToString());
        mylist.Add("@Job_title_Hindi", insertdata[4].ToString());
        mylist.Add("@Job_requirement", insertdata[5].ToString());
        mylist.Add("@Total_post", insertdata[6].ToString());
        mylist.Add("@post_only_for", insertdata[7].ToString());
        mylist.Add("@General_post", insertdata[8].ToString());
        mylist.Add("@General_age_relaxation", insertdata[9].ToString());
        mylist.Add("@General_fees", insertdata[10].ToString());
        mylist.Add("@Obc_post", insertdata[11].ToString());
        mylist.Add("@Obc_age_relaxation", insertdata[12].ToString());
        mylist.Add("@Obc_fees", insertdata[13].ToString());
        mylist.Add("@Obc_ncl_post", insertdata[14].ToString());
        mylist.Add("@Obc_ncl_age_relaxation", insertdata[15].ToString());
        mylist.Add("@Obc_ncl_fees", insertdata[16].ToString());
        mylist.Add("@Sc_post", insertdata[17].ToString());
        mylist.Add("@Sc_age_relaxation", insertdata[18].ToString());
        mylist.Add("@Sc_fees", insertdata[19].ToString());
        mylist.Add("@St_post", insertdata[20].ToString());
        mylist.Add("@St_age_relaxation", insertdata[21].ToString());
        mylist.Add("@St_fees", insertdata[22].ToString());
        mylist.Add("@AFC_Post", insertdata[23].ToString());
        mylist.Add("@AFC_Age_Relaxation", insertdata[24].ToString());
        mylist.Add("@AFC_Fees", insertdata[25].ToString());
        mylist.Add("@Vh_post", insertdata[26].ToString());
        mylist.Add("@Vh_age_relaxation", insertdata[27].ToString());
        mylist.Add("@Hh_post", insertdata[28].ToString());
        mylist.Add("@Hh_age_relaxation", insertdata[29].ToString());
        mylist.Add("@Oh_post", insertdata[30].ToString());
        mylist.Add("@Oh_age_relaxation", insertdata[31].ToString());
        mylist.Add("@Physical_disability_post", insertdata[32].ToString());
        mylist.Add("@Physical_disability_age_relaxation", insertdata[33].ToString());
        mylist.Add("@Physical_disability_fees", insertdata[34].ToString());
        mylist.Add("@division_ids", insertdata[35].ToString());
        mylist.Add("@division_NoOfposts", insertdata[36].ToString());
        mylist.Add("@Age_limit_on", insertdata[37].ToString());
        mylist.Add("@Post_age_min", insertdata[38].ToString());
        mylist.Add("@Post_age_max", insertdata[39].ToString());
        mylist.Add("@UpperAgeAfterRelaxation", insertdata[40].ToString());
        mylist.Add("@Post_other_information", insertdata[41].ToString());
        mylist.Add("@isVIII", insertdata[42].ToString());
        mylist.Add("@isSSC", insertdata[43].ToString());
        mylist.Add("@is_ITI", insertdata[44].ToString());
        mylist.Add("@Education_Ids", insertdata[45].ToString());
        mylist.Add("@Trade_Ids", insertdata[46].ToString());
        mylist.Add("@Percentage_min", insertdata[47].ToString());
        mylist.Add("@ModeXML", insertdata[48].ToString());
        mylist.Add("@Educational_other_information", insertdata[49].ToString());
        mylist.Add("@test_center_ids", insertdata[50].ToString());
        mylist.Add("@Stipend", insertdata[51].ToString());
        mylist.Add("@Job_description", insertdata[52].ToString());
        mylist.Add("@JobInstructions", insertdata[53].ToString());
        mylist.Add("@Job_other_information", insertdata[54].ToString());
        mylist.Add("@Document_Ids", insertdata[55].ToString());
        mylist.Add("@DynamicFieldXML", insertdata[56].ToString());
        mylist.Add("@InetrnalDocXML", insertdata[57].ToString());
        mylist.Add("@Upload_file_name", insertdata[58].ToString());
        mylist.Add("@Added_by", insertdata[59].ToString());
        mylist.Add("@Add_ip", insertdata[60].ToString()); 
        mylist.Add("@GroupId", insertdata[61].ToString());
        mylist.Add("@General_Mark", insertdata[62].ToString());
        mylist.Add("@Obc_Mark", insertdata[63].ToString());
        mylist.Add("@Obc_ncl_Mark", insertdata[64].ToString());
        mylist.Add("@Sc_Mark", insertdata[65].ToString());
        mylist.Add("@St_Mark", insertdata[66].ToString());
        mylist.Add("@AFC_Mark", insertdata[67].ToString());
        mylist.Add("@Physical_disability_Mark", insertdata[68].ToString());
        mylist.Add("@Id", insertdata[69].ToString());

        //New Field Added
        mylist.Add("@EWS_post", insertdata[70].ToString());
        mylist.Add("@EWS_age_relaxation", insertdata[71].ToString());
        mylist.Add("@EWS_fees", insertdata[72].ToString());
        mylist.Add("@EWS_Mark", insertdata[73].ToString());
        mylist.Add("@SEBC_post", insertdata[74].ToString());
        mylist.Add("@SEBC_age_relaxation", insertdata[75].ToString());
        mylist.Add("@SEBC_fees", insertdata[76].ToString());
        mylist.Add("@SEBC_Mark", insertdata[77].ToString());
        mylist.Add("@isGraduation", insertdata[78].ToString());
        mylist.Add("@is_Instructor", insertdata[79].ToString());
        mylist.Add("@is_Excellence", insertdata[80].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Updatetbl_post_job");
        return str;
    }

    public string App_DeleteDynamicField(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Dynamic_id", id.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_DeleteDynamicField");
        return str;
    }

    public string App_DeleteInternalDoc(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Internal_Documents_id", id.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_DeleteInternalDoc");
        return str;
    }

    public DataSet App_GetJobPostList(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetJobPostList");
        return ds;
    }

    public string App_updatePostJob_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_updatePostJob_AppBlkDelSts_ids");
        return str;
    }

    public string App_InsertNotice(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("", "");
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InsertNotice");
        return str;
    }

    public string App_UpdateApplicantISAcceptStatus(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@reg_Id", Data[1].ToString());
        mylist.Add("@Added_by", Data[2].ToString());
        mylist.Add("@Login_cat", Data[3].ToString());
        mylist.Add("@IsAccepted", Data[4].ToString());
        mylist.Add("@hr_comment", Data[5].ToString());
        mylist.Add("@techComment", Data[6].ToString());
        mylist.Add("@Standard_comment", Data[7].ToString());
        mylist.Add("@sh_wt", Data[8].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateApplicantISAcceptStatus");
        return str;
    }

    public string App_DeleteUserResponse(string JobId, string reg_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", JobId.ToString());
        mylist.Add("@reg_Ids", reg_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_DeleteUserResponse");
        return str;
    }

    //
    public DataSet App_GetShortlistedCandidate(string TestType, string JobId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@TestType", TestType.ToString());
        mylist.Add("@JobId", JobId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_App_GetShorlisted_Applicants");
        return ds;
    }
    public DataSet App_GetValidRecords(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", insertdata[1].ToString());
        mylist.Add("@Job_reg_Nos", insertdata[2].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_App_GetValidRecords");
        return ds;
    }
    public string App_ShortlistCandidate(object[] insertdata)
    {

        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@TestType", insertdata[0].ToString());
        mylist.Add("@JobId", insertdata[1].ToString());
        mylist.Add("@Job_reg_Nos", insertdata[2].ToString());
        mylist.Add("@Test_date", insertdata[3].ToString());
        //mylist.Add("@Testtime", insertdata[4].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Usp_App_ShortlistCandidateByUniqueIds");
        return str;
    }
    public string App_Inserttbl_Candidate_Audit_Trail(object[] insertdata)
    {

        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@can_id", insertdata[0].ToString());
        mylist.Add("@user_id", insertdata[1].ToString());
        mylist.Add("@action", insertdata[2].ToString());
        mylist.Add("@JobId", insertdata[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Insert_tbl_App_Candidate_Audit_Trail");
        return str;
    }
    //
    public DataSet App_Get_user_registration(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Get_user_registration");
        return ds;
    }

    public DataSet App_GetShortlistforPI(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetShortlistforPI");
        return ds;
    }

    public DataSet App_GetApplicantForFinalByManual(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@wt_paper1_marks", Data[1].ToString());
        mylist.Add("@wt_paper2_marks", Data[2].ToString());
        mylist.Add("@wt_gross_total", Data[3].ToString());
        mylist.Add("@pi_marks", Data[4].ToString());
        mylist.Add("@category", Data[5].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetApplicantForFinalByManual");
        return ds;
    }

    public DataSet App_GetApplicantForFinalOnlyPI(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@pi_marks", Data[1].ToString());
        mylist.Add("@category", Data[2].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetApplicantForFinalOnlyPI");
        return ds;
    }

}