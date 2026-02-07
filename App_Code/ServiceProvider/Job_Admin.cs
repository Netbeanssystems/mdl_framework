using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for Job_Admin
/// </summary>
public class Job_Admin : IJob_Admin
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string Insert_Division_master(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@division_name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInserttbl_division");
        return str;
    }

    public DataSet SearchDivisionsById(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_DivisionByID");
        return ds;
    }

    public string Update_Division_master(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@division_name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_division");
        return str;
    }

    public DataSet GetDivisions()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetDivisions");
        return ds;
    }

    public string delete_divisions(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDeletetbl_divisons_ids");
        return str;
    }

    public string BLK_divisions(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlocktbl_divisons_ids");
        return str;
    }

    public string App_divisions(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApptbl_divisons_ids");
        return str;
    }

    public string AddDegree(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_name", insertdata[0].ToString());
        mylist.Add("@Degree_type", insertdata[1].ToString());
        mylist.Add("@Degree_Duration", insertdata[2].ToString());
        mylist.Add("@Added_by", insertdata[3].ToString());
        mylist.Add("@Add_ip", insertdata[4].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInserttbl_degree");
        return str;
    }

    public string UpdateDegree(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Degree_name", updatedata[0].ToString());
        mylist.Add("@Degree_type", updatedata[1].ToString());
        mylist.Add("@Degree_Duration", updatedata[2].ToString());
        mylist.Add("@Mod_by", updatedata[3].ToString());
        mylist.Add("@Mod_ip", updatedata[4].ToString());
        mylist.Add("@Id", updatedata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_degree");
        return str;
    }

    public DataSet GetEducationMode()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetEducationMode");
        return ds;
    }

    public string Insert_Document_master(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@document_name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInserttbl_documents");
        return str;
    }

    public string Update_Document_master(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@document_name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_documents");
        return str;
    }

    public string App_Documents(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApptbl_documents_ids");
        return str;
    }

    public string BLK_Documents(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlocktbl_documents_ids");
        return str;
    }

    public string delete_Documents(string Documents_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", Documents_id);

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDeletetbl_documents_ids");
        return str;
    }

    public DataSet GetDocuments()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetDocuments");
        return ds;
    }

    public DataSet GetApprovedDocuments()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetApprovedDocuments");
        return ds;
    }


    public DataSet SearchDocumentById(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_DocumentByID");
        return ds;
    }

    public string InsertJobPost(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Document_Ids", insertdata[0].ToString());
        mylist.Add("@Job_post_date", insertdata[1].ToString());
        mylist.Add("@Last_date_apply", insertdata[2].ToString());
        mylist.Add("@Date_of_interview", insertdata[3].ToString());
        mylist.Add("@Advertisement_no", insertdata[4].ToString());
        mylist.Add("@Job_title", insertdata[5].ToString());
        mylist.Add("@Job_overview", insertdata[6].ToString());
        mylist.Add("@Age_limit_on", insertdata[7].ToString());
        mylist.Add("@Post_age_min", insertdata[8].ToString());
        mylist.Add("@Post_age_max", insertdata[9].ToString());
        mylist.Add("@Total_post", insertdata[10].ToString());
        mylist.Add("@General_post", insertdata[11].ToString());
        mylist.Add("@General_age_relaxation", insertdata[12].ToString());
        mylist.Add("@General_fees", insertdata[13].ToString());
        mylist.Add("@Sc_post", insertdata[14].ToString());
        mylist.Add("@Sc_age_relaxation", insertdata[15].ToString());
        mylist.Add("@Sc_fees", insertdata[16].ToString());
        mylist.Add("@Obc_post", insertdata[17].ToString());
        mylist.Add("@Obc_age_relaxation", insertdata[18].ToString());
        mylist.Add("@Obc_fees", insertdata[19].ToString());
        mylist.Add("@Mdl_post", insertdata[20].ToString());
        mylist.Add("@Mdl_age_relaxation", insertdata[21].ToString());
        mylist.Add("@Mdl_fees", insertdata[22].ToString());
        mylist.Add("@St_post", insertdata[23].ToString());
        mylist.Add("@St_age_relaxation", insertdata[24].ToString());
        mylist.Add("@St_fees", insertdata[25].ToString());
        mylist.Add("@Ex_serviceman_post", insertdata[26].ToString());
        mylist.Add("@Ex_serviceman_age_relaxation", insertdata[27].ToString());
        mylist.Add("@Ex_serviceman_fees", insertdata[28].ToString());
        mylist.Add("@Physical_disability_post", insertdata[29].ToString());
        mylist.Add("@Physical_disability_age_relaxation", insertdata[30].ToString());
        mylist.Add("@Physical_disability_fees", insertdata[31].ToString());
        mylist.Add("@Vh_post", insertdata[32].ToString());
        mylist.Add("@Hh_post", insertdata[33].ToString());
        mylist.Add("@Oh_post", insertdata[34].ToString());
        mylist.Add("@Post_other_information", insertdata[35].ToString());
        mylist.Add("@Degree_ids", insertdata[36].ToString());
        mylist.Add("@Specialization_ids", insertdata[37].ToString());
        mylist.Add("@Experience_min", insertdata[38].ToString());
        mylist.Add("@Experience_max", insertdata[39].ToString());
        mylist.Add("@Percentage_min", insertdata[40].ToString());
        mylist.Add("@post_only_for", insertdata[41].ToString());
        mylist.Add("@Educational_other_information", insertdata[42].ToString());
        mylist.Add("@Grade_id", insertdata[43].ToString());
        mylist.Add("@Job_description", insertdata[44].ToString());
        mylist.Add("@Pay_scale_id", insertdata[45].ToString());
        mylist.Add("@Contract_job", insertdata[46].ToString());
        mylist.Add("@Contract_duration", insertdata[47].ToString());
        mylist.Add("@Job_requirement", insertdata[48].ToString());
        mylist.Add("@Job_other_information", insertdata[49].ToString());

        mylist.Add("@isSSC", insertdata[50].ToString());
        mylist.Add("@isHSC", insertdata[51].ToString());
        mylist.Add("@isGraduation", insertdata[52].ToString());
        mylist.Add("@Test_center_ids", insertdata[53].ToString());
        mylist.Add("@Gate_reg", insertdata[54].ToString());

        mylist.Add("@division_ids", insertdata[55].ToString());
        mylist.Add("@division_NoOfposts", insertdata[56].ToString());
        mylist.Add("@UpperAgeAfterRelaxation", insertdata[57].ToString());
        mylist.Add("@Course_Mode", insertdata[58].ToString());
        mylist.Add("@ExpReckonedFrom", insertdata[59].ToString());

        mylist.Add("@Upload_file_name", insertdata[60].ToString());
        mylist.Add("@Added_by", insertdata[61].ToString());
        mylist.Add("@Add_ip", insertdata[62].ToString());

        mylist.Add("@Experience_to_be_reckoned_as_on", insertdata[63].ToString());
        mylist.Add("@JobInstructions", insertdata[64].ToString());

        mylist.Add("@IsExecutive", insertdata[65].ToString());

        mylist.Add("@PDF_xml", insertdata[66].ToString());
        mylist.Add("@isPostGraduation", insertdata[67].ToString());
        mylist.Add("@isDiploma", insertdata[68].ToString());

        //added by sagar for dynamic field 17 08 2016
        mylist.Add("@PDF_XMLDynamic", insertdata[69].ToString());
        // end by sagar

        mylist.Add("@Ex_MDL_Employee_Post", insertdata[70].ToString());
        mylist.Add("@Ex_MDL_Employee_Age_Relax", insertdata[71].ToString());
        mylist.Add("@Ex_MDL_Employee_Fees", insertdata[72].ToString());
        mylist.Add("@Ex_MDL_Apprentice_Post", insertdata[73].ToString());
        mylist.Add("@Ex_MDL_Apprentice_Age_Relax", insertdata[74].ToString());
        mylist.Add("@Ex_MDL_Apprentice_Fees", insertdata[75].ToString());
        //New fields by vikas

        //New fields by sagar             
        mylist.Add("@Vh_age_relaxation", insertdata[76].ToString());
        mylist.Add("@Hh_age_relaxation", insertdata[77].ToString());
        mylist.Add("@Oh_age_relaxation", insertdata[78].ToString());
        //
        mylist.Add("@ModeXML", insertdata[79].ToString());
        mylist.Add("@AdditionalDocDegree", insertdata[80].ToString());

        //
        mylist.Add("@ExclusivePwd", insertdata[81].ToString());
        mylist.Add("@ExclusivePwdCategary", insertdata[82].ToString());
        mylist.Add("@CourseDurationXML", insertdata[83].ToString());
        mylist.Add("@Job_title_Hindi", insertdata[84].ToString());
        mylist.Add("@isApprentice", insertdata[85].ToString());
        mylist.Add("@is_ITI", insertdata[86].ToString());
        mylist.Add("@DrivingLicenceType", insertdata[87].ToString());

        //
        mylist.Add("@SSC_minper", insertdata[88].ToString());
        mylist.Add("@HSC_minper", insertdata[89].ToString());
        mylist.Add("@Graduation_minper", insertdata[90].ToString());
        mylist.Add("@Diploma_minper", insertdata[91].ToString());
        mylist.Add("@Apprentice_minper", insertdata[92].ToString());
        mylist.Add("@ITI_minper", insertdata[93].ToString());
        //
        mylist.Add("@EWS_Category_post", insertdata[94].ToString());
        mylist.Add("@EWS_Category_age_relaxation", insertdata[95].ToString());
        mylist.Add("@EWS_Category_fees", insertdata[96].ToString());

        mylist.Add("@Is_MDL_Exp_required", insertdata[97].ToString());

        mylist.Add("@ApprenticeSpecialisedTradeIds", insertdata[98].ToString());
        //
        //mylist.Add("@is_NAC", insertdata[99].ToString());
        //mylist.Add("@NAC_minper", insertdata[100].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInserttbl_post_job");
        return str;
    }



    public string UpdateJobPost(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Document_Ids", Updatedata[0].ToString());
        mylist.Add("@Job_post_date", Updatedata[1].ToString());
        mylist.Add("@Last_date_apply", Updatedata[2].ToString());
        mylist.Add("@Date_of_interview", Updatedata[3].ToString());
        mylist.Add("@Advertisement_no", Updatedata[4].ToString());
        mylist.Add("@Job_title", Updatedata[5].ToString());
        mylist.Add("@Job_overview", Updatedata[6].ToString());
        mylist.Add("@Age_limit_on", Updatedata[7].ToString());
        mylist.Add("@Post_age_min", Updatedata[8].ToString());
        mylist.Add("@Post_age_max", Updatedata[9].ToString());
        mylist.Add("@Total_post", Updatedata[10].ToString());
        mylist.Add("@General_post", Updatedata[11].ToString());
        mylist.Add("@General_age_relaxation", Updatedata[12].ToString());
        mylist.Add("@General_fees", Updatedata[13].ToString());
        mylist.Add("@Sc_post", Updatedata[14].ToString());
        mylist.Add("@Sc_age_relaxation", Updatedata[15].ToString());
        mylist.Add("@Sc_fees", Updatedata[16].ToString());
        mylist.Add("@Obc_post", Updatedata[17].ToString());
        mylist.Add("@Obc_age_relaxation", Updatedata[18].ToString());
        mylist.Add("@Obc_fees", Updatedata[19].ToString());
        mylist.Add("@Mdl_post", Updatedata[20].ToString());
        mylist.Add("@Mdl_age_relaxation", Updatedata[21].ToString());
        mylist.Add("@Mdl_fees", Updatedata[22].ToString());
        mylist.Add("@St_post", Updatedata[23].ToString());
        mylist.Add("@St_age_relaxation", Updatedata[24].ToString());
        mylist.Add("@St_fees", Updatedata[25].ToString());
        mylist.Add("@Ex_serviceman_post", Updatedata[26].ToString());
        mylist.Add("@Ex_serviceman_age_relaxation", Updatedata[27].ToString());
        mylist.Add("@Ex_serviceman_fees", Updatedata[28].ToString());
        mylist.Add("@Physical_disability_post", Updatedata[29].ToString());
        mylist.Add("@Physical_disability_age_relaxation", Updatedata[30].ToString());
        mylist.Add("@Physical_disability_fees", Updatedata[31].ToString());
        mylist.Add("@Vh_post", Updatedata[32].ToString());
        mylist.Add("@Hh_post", Updatedata[33].ToString());
        mylist.Add("@Oh_post", Updatedata[34].ToString());
        mylist.Add("@Post_other_information", Updatedata[35].ToString());
        mylist.Add("@Degree_ids", Updatedata[36].ToString());
        mylist.Add("@Specialization_ids", Updatedata[37].ToString());
        mylist.Add("@Experience_min", Updatedata[38].ToString());
        mylist.Add("@Experience_max", Updatedata[39].ToString());
        mylist.Add("@Percentage_min", Updatedata[40].ToString());
        mylist.Add("@post_only_for", Updatedata[41].ToString());
        mylist.Add("@Educational_other_information", Updatedata[42].ToString());
        mylist.Add("@Grade_id", Updatedata[43].ToString());
        mylist.Add("@Job_description", Updatedata[44].ToString());
        mylist.Add("@Pay_scale_id", Updatedata[45].ToString());
        mylist.Add("@Contract_job", Updatedata[46].ToString());
        mylist.Add("@Contract_duration", Updatedata[47].ToString());
        mylist.Add("@Job_requirement", Updatedata[48].ToString());
        mylist.Add("@Job_other_information", Updatedata[49].ToString());

        mylist.Add("@isSSC", Updatedata[50].ToString());
        mylist.Add("@isHSC", Updatedata[51].ToString());
        mylist.Add("@isGraduation", Updatedata[52].ToString());
        mylist.Add("@Test_center_ids", Updatedata[53].ToString());
        mylist.Add("@Gate_reg", Updatedata[54].ToString());

        mylist.Add("@division_ids", Updatedata[55].ToString());
        mylist.Add("@division_NoOfposts", Updatedata[56].ToString());
        mylist.Add("@UpperAgeAfterRelaxation", Updatedata[57].ToString());
        mylist.Add("@Course_Mode", Updatedata[58].ToString());
        mylist.Add("@ExpReckonedFrom", Updatedata[59].ToString());

        mylist.Add("@Upload_file_name", Updatedata[60].ToString());
        mylist.Add("@Added_by", Updatedata[61].ToString());
        mylist.Add("@Add_ip", Updatedata[62].ToString());

        mylist.Add("@Experience_to_be_reckoned_as_on", Updatedata[63].ToString());

        mylist.Add("@Id", Updatedata[64].ToString());
        mylist.Add("@JobInstructions", Updatedata[65].ToString());

        mylist.Add("@IsExecutive", Updatedata[66].ToString());


        //added by sagar 16 08 2016 
        mylist.Add("@PDF_xml", Updatedata[67].ToString());
        mylist.Add("@isPostGraduation", Updatedata[68].ToString());
        mylist.Add("@isDiploma", Updatedata[69].ToString());

        //    end by sagar

        //added by sagar 18 08 2016 
        mylist.Add("@PDF_xmlDynamic", Updatedata[70].ToString());

        //    end by sagar 


        mylist.Add("@Ex_MDL_Employee_Post", Updatedata[71].ToString());
        mylist.Add("@Ex_MDL_Employee_Age_Relax", Updatedata[72].ToString());
        mylist.Add("@Ex_MDL_Employee_Fees", Updatedata[73].ToString());
        mylist.Add("@Ex_MDL_Apprentice_Post", Updatedata[74].ToString());
        mylist.Add("@Ex_MDL_Apprentice_Age_Relax", Updatedata[75].ToString());
        mylist.Add("@Ex_MDL_Apprentice_Fees", Updatedata[76].ToString());

        //New fields by vikas
        //new field vh hh oh added by sagar
        mylist.Add("@Vh_age_relaxation", Updatedata[77].ToString());
        mylist.Add("@Hh_age_relaxation", Updatedata[78].ToString());
        mylist.Add("@Oh_age_relaxation", Updatedata[79].ToString());

        mylist.Add("@ModeXML", Updatedata[80].ToString());
        mylist.Add("@AdditionalDocDegree", Updatedata[81].ToString());

        //
        mylist.Add("@ExclusivePwd", Updatedata[82].ToString());
        mylist.Add("@ExclusivePwdCategary", Updatedata[83].ToString());
        mylist.Add("@CourseDurationXML", Updatedata[84].ToString());
        mylist.Add("@Job_title_Hindi", Updatedata[85].ToString());
        mylist.Add("@isApprentice", Updatedata[86].ToString());
        mylist.Add("@is_ITI", Updatedata[87].ToString());
        mylist.Add("@DrivingLicenceType", Updatedata[88].ToString());

        //
        mylist.Add("@SSC_minper", Updatedata[89].ToString());
        mylist.Add("@HSC_minper", Updatedata[90].ToString());
        mylist.Add("@Graduation_minper", Updatedata[91].ToString());
        mylist.Add("@Diploma_minper", Updatedata[92].ToString());
        mylist.Add("@Apprentice_minper", Updatedata[93].ToString());
        mylist.Add("@ITI_minper", Updatedata[94].ToString());


        //
        
        mylist.Add("@EWS_Category_post", Updatedata[95].ToString());
        mylist.Add("@EWS_Category_age_relaxation", Updatedata[96].ToString());
        mylist.Add("@EWS_Category_fees", Updatedata[97].ToString());
        //
        mylist.Add("@Is_MDL_Exp_required", Updatedata[98].ToString());
        //
        mylist.Add("@ApprenticeSpecialisedTradeIds", Updatedata[99].ToString());

        //mylist.Add("@is_NAC", Updatedata[100].ToString());
        //mylist.Add("@NAC_minper", Updatedata[101].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_post_job");
        return str;
    }

    //added by sagar
    public DataSet GetNotificationData(int Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetNotificationDataforInternalDoc");
        return ds;
    }

    public string Delete_DocumentInternal(int Internal_Documents_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Internal_Documents_id", Internal_Documents_id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDeleteNotificationDocumentInternal");
        return str;
    }

    //end by sagar

    //added by sagar 17 08 2016 
    public DataSet GetNotificationDataDynamic(int Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetNotificationDataforDynamicField");
        return ds;
    }


    public string Delete_DynamicField(int Dynamic_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Dynamic_id", Dynamic_id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDeleteNotificationDynamicField");
        return str;
    }

    //end by sagar 17 08 2016

    public string Insert_State_master(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@state_name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspInserttbl_mst_state");
        return str;
    }

    public DataSet GetStates()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetStates");
        return ds;
    }

    public DataSet Get_Approved_States()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGet_Approved_States");
        return ds;
    }

    public string App_state(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApptbl_mst_states_ids");
        return str;
    }
    public string BLK_state(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlocktbl_mst_states_ids");
        return str;
    }
    public string delete_state(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ids", id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDeletetbl_mst_states_ids");
        return str;
    }

    public string Update_State_master(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@state_name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_mst_states");
        return str;
    }

    public DataSet GetResponseDetailsByJobId(string job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@job_Id", job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetResponseDetailsByJobId");
        return ds;
    }

    public string Approve_User_Response(string reg_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", reg_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Updatetbl_user_registration_Approve_Response_reg_Ids");
        return str;
    }

    public string Block_User_Response(string reg_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", reg_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Updatetbl_user_registration_block_Response_reg_Ids");
        return str;
    }

    public string Delete_User_Response(string reg_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", reg_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Updatetbl_user_registration_Delete_Response_reg_Ids");
        return str;
    }

    public string Update_RejectedUserByAdmin(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Mod_Ip", insertdata[2].ToString());
        mylist.Add("@comment", insertdata[3].ToString());
        mylist.Add("@AddedComment_By", insertdata[4].ToString());
        //
        mylist.Add("@technical_comment", insertdata[5].ToString());
        mylist.Add("@sh_wt", insertdata[6].ToString());
        mylist.Add("@Standard_comment", insertdata[7].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdateRejectedUserByAdmin");
        return str;
    }

    public string Update_AcceptUserByAdmin(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Mod_Ip", insertdata[2].ToString());
        mylist.Add("@comment", insertdata[3].ToString());
        mylist.Add("@AddedComment_By", insertdata[4].ToString());
        //
        mylist.Add("@technical_comment", insertdata[5].ToString());
        mylist.Add("@sh_wt", insertdata[6].ToString());
        mylist.Add("@Standard_comment", insertdata[7].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdateAcceptUserByAdmin");
        return str;
    }

    public DataSet GetFilterJobDetail(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", insertdata[0].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetResponseDetails_Filter");
        return ds;
    }

    public DataSet GetSelectedRecordsBy_JobId_And_RegIs(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", insertdata[0].ToString());
        mylist.Add("@job_Id", insertdata[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "UspJob_SendEmail_TemplateBy_JobId_And_RegIs");
        return ds;

    }

    public DataSet GetemailFormatByID(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchEmailFormatsByID");
        return ds;
    }

    public string UpdateEmailFormats(object[] insertdata)
    {
        //
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", insertdata[0].ToString());
        mylist.Add("@Email_body", insertdata[1].ToString());
        mylist.Add("@Email_subject", insertdata[2].ToString());
        mylist.Add("@Email_title", insertdata[3].ToString());
        mylist.Add("@Attach_link", insertdata[4].ToString());
        mylist.Add("@Set_default", insertdata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdateEmailFormats");
        return str;
        //
    }
    //added
    public string UpdateShortlisted_WT_By_reg_Ids(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@wt_date", insertdata[2].ToString());
        mylist.Add("@wt_venue", insertdata[3].ToString());
        mylist.Add("@wt_time", insertdata[4].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Usp_UpdateShortlisted_WT_By_reg_Ids");
        return str;
    }

    public string UpdateShortlisted_PI_By_reg_Ids(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", insertdata[0].ToString());
        mylist.Add("@Id", insertdata[1].ToString());
        mylist.Add("@PI_date", insertdata[2].ToString());
        mylist.Add("@PI_venue", insertdata[3].ToString());
        mylist.Add("@PI_time", insertdata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Usp_UpdateShortlisted_PI_By_reg_Ids");
        return str;

    }

    //Added
    public string SaveAndLater_tbl_post_job_ById(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspSaveAndLater_tbl_post_job");
        return str;
    }

    public DataSet Search_UpcomingExecutiveJobs()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspSearchUpcomingJobstbl_post_job");
        return ds;
    }

    public DataSet Search_UpcomingNonExecutiveJobs()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspSearchUpcomingJobsNE_tbl_post_job");
        return ds;
    }

    public string PostJobBY_Ids(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "USP_PostJobBY_Ids");
        return str;
    }
    //added by sagar new
    public DataSet Bind_TestVenue()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspSearchtbl_test_center");
        return ds;
    }
    public DataSet GetJobListByIsExecutive(string IsExecutive)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@IsExecutive", IsExecutive.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetJobListByIsExecutive");
        return ds;
    }
    public string ShortlistCandidate(object[] insertdata)
    {

        //
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@IsExecutive", insertdata[0].ToString());
        mylist.Add("@TestType", insertdata[1].ToString());
        mylist.Add("@JobId", insertdata[2].ToString());
        mylist.Add("@Job_reg_Nos", insertdata[3].ToString());
        mylist.Add("@Test_date", insertdata[4].ToString());

        mylist.Add("@Testtime", insertdata[5].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Usp_ShortlistCandidateByUniqueIds");
        return str;
    }
    //added
    public DataSet GetShortlistedWtUser(string job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetShortlistedWtUser");
        return ds;
    }
    public DataSet GetShortlistedPIUser(string job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetShortlistedPIUser");
        return ds;
    }

    //added by sagar
    public DataSet GetJobScheduleByJobId(string job_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@job_Id", job_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetJobSchedule_ByJobId");
        return ds;
    }
    public DataSet Gettest_centerById(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "GetCityBy_Id");
        return ds;
    }

    public DataSet GetValidRecords(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", insertdata[2].ToString());
        mylist.Add("@Job_reg_Nos", insertdata[3].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_GetValidRecords");
        return ds;
    }

    public DataSet GetModeByDegreeAndJobId(string JobId, string DegreeId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", JobId.ToString());
        mylist.Add("@DegreeId", DegreeId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "UspGetModeByDegreeAndJobId");
        return ds;
    }

    //added by sagar 21 10 2016
    public DataSet Get_StandardComments()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGet_StandardComments");
        return ds;
    }

    public string Insert_stdComments_master(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@stdComment_name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_InsertStdComments");
        return str;
    }
    public string Update_stdComments_master(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@stdComment_name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@stdComment_Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdatestdComments");
        return str;
    }

    public string App_StdComments(string stdComment_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@stdComment_Ids", stdComment_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApp_tbl_mst_stdComments");
        return str;

    }

    public string BLK_StdComments(string stdComment_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@stdComment_Ids", stdComment_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlock_tbl_mst_stdComments");
        return str;
    }

    public string delete_StdComments(string stdComment_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@stdComment_Ids", stdComment_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDelete_tbl_mst_stdComments");
        return str;
    }

    public DataSet SearchStdComment_nameById(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearch_tbl_mst_stdComments");
        return ds;
    }

    //
    public DataSet Get_AppropvedStandardComments()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGet_AppropvedStandardComments");
        return ds;
    }

    public DataSet GetShortlistedCandidate(string TestType, string JobId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@TestType", TestType.ToString());
        mylist.Add("@JobId", JobId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_GetShorlisted_Applicants");
        return ds;
    }

    //added by sagar 26 10 2016
    public string InsetTechnicalPanalInfo(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Employee_name", insertdata[0].ToString());
        mylist.Add("@Employee_Id", insertdata[1].ToString());
        mylist.Add("@Email_Id", insertdata[2].ToString());
        mylist.Add("@User_name", insertdata[3].ToString());
        mylist.Add("@Password", insertdata[4].ToString());
        mylist.Add("@Add_ip", insertdata[5].ToString());
        mylist.Add("@Login_cat", insertdata[6].ToString());
        mylist.Add("@Id", insertdata[7].ToString());
        mylist.Add("@IsExecutive", insertdata[8].ToString());
        mylist.Add("@Employee_name_hindi", insertdata[9].ToString());
        mylist.Add("@Designation", insertdata[10].ToString());
        mylist.Add("@Designation_hindi", insertdata[11].ToString());
        mylist.Add("@Employee_Details", insertdata[12].ToString());
        mylist.Add("@Employee_Details_hindi", insertdata[13].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_InsetTechnicaLPanalInfo");
        return str;
    }

    public DataSet GetTechnical_panalInfo()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetTechnical_panalInfo");
        return ds;
    }

    public DataSet GetTechnical_Panal_Info_By_Id(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetTechnical_Panal_Info_By_Id");
        return ds;
    }


    public string App_technical_panal(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApp_tbl_mst_technical_panal");
        return str;

    }

    public string BLK_technical_panal(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlock_tbl_mst_technical_panal");
        return str;
    }

    public string delete_technical_panal(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDelete_tbl_mst_technical_panal");
        return str;
    }

    public DataSet GetDataJobList_TechnicalPanal(string Isexecutive)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Isexecutive", Isexecutive.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetDataJobList_TechnicalPanal");
        return ds;
    }

    public string InsertAssigned_Jobs(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_list", insertdata[0].ToString());
        mylist.Add("@tech_panal_Id", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        mylist.Add("@Id", insertdata[3].ToString());


        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_InsertAssigned_Jobs");
        return str;
    }

    public DataSet GetAssignJobList()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetAssignJobList");
        return ds;
    }

    public string App_Assign_Job(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJobApp_tbl_Assigned_Jobs");
        return str;

    }

    public string BLK_Assign_Job(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJobBlock_tbl_Assigned_Jobs");
        return str;
    }

    public string delete_Assign_Job(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJobDelete_tbl_Assigned_Jobs");
        return str;
    }
    public DataSet GetAssign_Job_By_Id(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJobGetAssign_Job_By_Id");
        return ds;
    }

    public DataSet Search_tbl_mst_technical_panal(string User_name, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@User_name", User_name.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearch_tbl_mst_technical_panal");
        return ds;
    }

    public string Update_tbl_mst_technical_panal(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", insertdata[0].ToString());
        mylist.Add("@Login_count", insertdata[1].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdate_tbl_mst_technical_panal");
        return str;
    }

    public DataSet GetJobPostData(string tech_panal_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", tech_panal_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "GetJobTitle_tbl_mst_technical_panal");
        return ds;
    }
    public DataSet GetLoginCategary()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetLoginCategary");
        return ds;
    }
    //18 11 2016

    public DataSet Get_LoginCategary()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGet_LoginCategary");
        return ds;
    }
    public string InsertLoginCategary_master(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Categary_name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_InsertLoginCategary");
        return str;
    }
    public string usp_UpdateLoginCategary_master(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Categary_name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@Categary_Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateLoginCategary");
        return str;
    }

    public string App_tbl_mst_LoginCategary(string Categary_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Categary_Ids", Categary_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApp_tbl_mst_LoginCategary");
        return str;

    }

    public string BLK_tbl_mst_LoginCategary(string Categary_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Categary_Ids", Categary_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlock_tbl_mst_LoginCategary");
        return str;
    }

    public string delete_tbl_mst_LoginCategary(string Categary_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Categary_Ids", Categary_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDelete_tbl_mst_LoginCategary");
        return str;
    }

    public DataSet GetTechnicalPanalDetailByEmpId(string EmpId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Employee_Id", EmpId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetTechnicalPanalDetailByEmpId");
        return ds;
    }

    //added

    public DataSet GetTechnicalPanalDetailByuserName(string userName)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@User_name", userName.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetTechnicalPanalDetailByUserName");
        return ds;
    }

    //added 21 11 2016

    //candidate list
    public DataSet GetCandidateList()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspJobGetCandidateList");
        return ds;
    }

    public string App_Candidate(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJobApp_Candidate");
        return str;

    }

    public string Block_Candidate(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJobBlock_Candidate");
        return str;
    }

    public string Delete_Candidate(string Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJobDelete_Candidate");
        return str;
    }

    //Upload Notice
    public string InsertUploadNotice(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NoticeContent", insertdata[0].ToString());
        mylist.Add("@FileName", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        mylist.Add("@Notice_Id", insertdata[3].ToString());
        mylist.Add("@FromDate", insertdata[4].ToString());
        mylist.Add("@ToDate", insertdata[5].ToString());
        mylist.Add("@IsNew", insertdata[6].ToString());
        mylist.Add("@NoticeFor", insertdata[7].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_InsertUploadNotice");
        return str;
    }
    public DataSet GetUploadNotice()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetUploadNotice");
        return ds;
    }
    public string App_tbl_UploadNotice(string Notice_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Notice_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspApp_tbl_UploadNotice");
        return str;

    }
    public string Block_tbl_UploadNotice(string Notice_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Notice_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspBlock_tbl_UploadNotice");
        return str;
    }
    public string Delete_tbl_UploadNotice(string Notice_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Notice_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspDelete_tbl_UploadNotice");
        return str;
    }
    public DataSet GetUploadNoticeById(string Notice_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Notice_Id", Notice_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetUploadNoticeById");
        return ds;
    }

    public DataSet GetUploadNoticeApp(string NoticeFor)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NoticeFor", NoticeFor.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetUploadNoticeApp");
        return ds;
    }
    public DataSet GetAssignJobByTechId(string TechID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@tech_panal_Id", TechID.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJobGetAssignJobBytech_panalId");
        return ds;
    }

    public DataSet GetTechnical_panalDetails(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_GetTechnical_panalDetails");
        return ds;
    }
    public DataSet GetCandidateListDetail(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJobGetCandidateListDetail");
        return ds;
    }

    public DataSet GetJobTitleByTech_panal_Id(string tech_panal_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@tech_panal_Id", tech_panal_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetJobTitleByTech_panal_Id");
        return ds;
    }

    public DataSet GetShortlistforPI(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@wt_paperI_marks", Data[1].ToString());
        mylist.Add("@wt_paperII_marks", Data[2].ToString());
        mylist.Add("@wt_grosstotal_marks", Data[3].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetShortlistforPI");
        return ds;
    }

    public DataSet GetShortlistApplicantForPI(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@sh_PI", Data[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetShortlistApplicantForPI");
        return ds;
    }

    public DataSet GetShortlistforPIDetail(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetShortlistforPIDetail");
        return ds;
    }
    //
    public DataSet Search_tbl_mst_loginByID(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearch_tbl_mst_loginByID");
        return ds;
    }
    //public string Updatetbl_login_chage_password(string id, string Password_login)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@id", id.ToString());
    //    mylist.Add("@Password_login", Password_login.ToString());
    //    string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_login_chage_password");
    //    return str;
    //}

    public string Updatetbl_login_chage_password(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdatetbl_login_chage_password");
        return str;


    }
    //

    public DataSet GetJobListForFinalMeritList(string IsExecutive)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@IsExecutive", IsExecutive.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetJobListForFinalMeritList");
        return ds;
    }

    public DataSet GetApplicantForFinalByManual(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@wt_paper1_marks", Data[1].ToString());
        mylist.Add("@wt_paper2_marks", Data[2].ToString());
        mylist.Add("@wt_gross_total", Data[3].ToString());
        mylist.Add("@pi_marks", Data[4].ToString());
        mylist.Add("@category", Data[5].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetApplicantForFinalByManual");
        return ds;
    }

    public DataSet GetApplicantForFinalOnlyPI(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@pi_marks", Data[1].ToString());
        mylist.Add("@category", Data[2].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetApplicantForFinalOnlyPI");
        return ds;
    }

    public DataSet GetShortlistedApplicantForFinal(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", Data[0].ToString());
        mylist.Add("@sh_final", Data[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetShortlistedApplicantForFinal");
        return ds;
    }

    //
    public DataSet GetApplicantFeesDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetApplicantFeesDetails");
        return ds;
    }
    //
    public string Job_UpdateISAcceptStatusByTechPanal(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Mod_Ip", insertdata[2].ToString());
        mylist.Add("@IsAccepted", insertdata[3].ToString());
        mylist.Add("@sh_wt", insertdata[4].ToString());
        mylist.Add("@techComment", insertdata[5].ToString());
        mylist.Add("@techStandard_comment", insertdata[6].ToString());
        mylist.Add("@AddedTechCommentBy", insertdata[7].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_UpdateISAcceptStatusByTechPanal");
        return str;
    }


    public DataSet GetStd_Comment_ById(string stdComment_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@stdComment_Id", stdComment_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetStd_Comment_ById");
        return ds;
    }
    //

    public DataSet Get_jobstatistics(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_jobstatistics");
        return ds;
    }

    public DataSet GetCandidateDetails(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetCandidateDetails");
        return ds;
    }

    public DataSet GetCourseDurationByDegreeAndJobId(string JobId, string DegreeId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@JobId", JobId.ToString());
        mylist.Add("@DegreeId", DegreeId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetCourseDurationByDegreeAndJobId");
        return ds;
    }
    public DataSet Get_mst_loginDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_mst_loginDetails");
        return ds;
    }

    public DataSet Searchtbl_Candidate_Audit_Trail_Detail(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Candidate_Audit_Trail_Detail");
        return ds;
    }
    public DataSet SendEmail_Template_Detail(string RegIDs, string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", RegIDs.ToString());
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "UspJob_SendEmail_Template_Detail");
        return ds;
    }

    public DataSet GetAssignJobListDetails(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspGetAssignJobListDetails");
        return ds;
    }
    public DataSet Searchtbl_Job_Audit_Trail_Detail(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Job_Audit_Trail_Detail");
        return ds;
    }
    public string Update_Joining_CandidateDetail(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_reg_No", insertdata[0].ToString());
        mylist.Add("@Actual_Joining_Date", insertdata[1].ToString());
        mylist.Add("@Categary_Against_Joining", insertdata[2].ToString());
        mylist.Add("@Personal_Number", insertdata[3].ToString());
        mylist.Add("@Joining_Division", insertdata[4].ToString());
        mylist.Add("@Joining_Discipline", insertdata[5].ToString());
        mylist.Add("@Added_Ip", insertdata[6].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspJob_Update_Joining_CandidateDetail");
        return str;
    }
    public DataSet GetApplicantJobReport(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetApplicantJobReport");
        return ds;
    }

    public DataSet Get_Previous_Job_Detail(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Previous_Job_Detail");
        return ds;
    }

    public DataSet GetUploadNoticeDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetUploadNoticeDetails");
        return ds;
    }


    //
    public DataSet Get_Admin_Login_Detail(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_Admin_Login_Detail");
        return ds;
    }

    public DataSet Get_Admin_Login_Info(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspJob_Get_Admin_Login_Info");
        return ds;
    }

    public string Lock_Admin(string attempts, string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Lock_Admin");
        return str;
    }

    public string SetCountOf_Admin_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_SetCountOf_Admin_Attempt");
        return str;
    }

    public string Initialise_Admin_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Initialise_Admin_Count");
        return str;
    }
    public string UpdateRejectStatus(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Mod_Ip", insertdata[2].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateRejectStatus");
        return str;
    }
    //
    //public string UpdateInstructionFileName(string JobId, string Filename)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@Id", JobId);
    //    mylist.Add("@Instruction_File_name", Filename);

    //    string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdateInstructionFileName");
    //    return str;
    //}

    public string UpdateInstructionFileName(object[] data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", data[0].ToString());
        mylist.Add("@Instruction_File_name", data[1].ToString());
        mylist.Add("@Instruction_Type", data[2].ToString());
        mylist.Add("@AddedIp", data[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "uspUpdateInstructionFileName");
        return str;
    }
    public DataSet GetJobPostDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetJobPostDetails");
        return ds;
    }
    //
    public string UpdateFinal_RejectStatus_BY_reg_Ids(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Ids", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Mod_Ip", insertdata[2].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateFinal_RejectStatus_BY_reg_Ids");
        return str;
    }
    //

    public string Add_Assessment_Panal(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Tech_Panal_Ids", insertdata[0].ToString());
        mylist.Add("@Job_Id", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Add_Assessment_Panal");
        return str;
    }
    public DataSet Get_Job_Detail_Where_Clause(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Job_Detail_Where_Clause");
        return ds;
    }

    //
    public DataSet GetMasterState()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspGetMasterState");
        return ds;
    }
    public DataSet Get_City_Master_WhereClause(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_City_Master_WhereClause");
        return ds;
    }

    public string Update_City_Master_App_Blk_Del_Sts(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@City_id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_City_Master_App_Blk_Del_Sts");
        return str;
    }
    public string Insert_tbl_mst_City(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@City_Name", Data[0].ToString());
        mylist.Add("@State_id", Data[1].ToString());
        mylist.Add("@Added_by", Data[2].ToString());
        mylist.Add("@Add_ip", Data[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_tbl_mst_City");
        return str;
    }

    public string Update_tbl_mst_City(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@City_Name", Data[0].ToString());
        mylist.Add("@State_id", Data[1].ToString());
        mylist.Add("@Mod_by", Data[2].ToString());
        mylist.Add("@Mod_ip", Data[3].ToString());
        mylist.Add("@Id", Data[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_tbl_mst_City");
        return str;
    }
    
    //
    public DataSet Get_Apprentice_Trade_WhereClause(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Apprentice_Trade_WhereClause");
        return ds;
    }

    //
    public string Insert_Specialized_Trade(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Apprentice_TradeName", insertdata[0].ToString());
        mylist.Add("@Added_Ip", insertdata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Specialized_Trade");
        return str;
    }
    public string Update_Specialized_Trade(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Apprentice_TradeName", updatedata[0].ToString());
        mylist.Add("@Mod_Ip", updatedata[1].ToString());
        mylist.Add("@Trade_Id", updatedata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Specialized_Trade");
        return str;
    }
    public string Update_Specialized_Trade_AppBlkDelSts_ids(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Trade_Ids", updatedata[0].ToString());
        mylist.Add("@Status", updatedata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Specialized_Trade_AppBlkDelSts_ids");
        return str;
    }
    //New Code for reports module added by suvarna
    public DataSet GetApplicantSelectionReports(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Applicants_SelectionReports_WhereClause");
        return ds;
    }
    public DataSet GetApplicantsCountsAdvertisement(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_ApplicantsCounts_advertisement_whereclause");
        return ds;
    }

}