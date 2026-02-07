using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// Summary description for Online_AdminLogin
/// </summary>
public class Online_AdminLogin : IOnline_AdminLogin
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string Online_Admin_checklogin_JobPortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Admin_checklogin_JobPortal");
        return str;
    }

    public DataSet Online_Get_Admin_Login_Info(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Job_Get_Admin_Login_Info");
        return ds;
    }

    // New by Ankit 17.05.2023
    public DataSet Online_Get_Admin_Login_InfoNew(string username, string tpwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@Tpwd", tpwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Job_Get_Admin_Login_Info");
        return ds;
    }

    public string Online_Admin_GetloginStatus_JobPortal(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Username", Username.ToString());
        mylist.Add("@Password_login", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Admin_GetloginStatus_JobPortal");
        return str;
    }

    public DataSet Online_Get_Admin_Login_Detail(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Job_Get_Admin_Login_Detail");
        return ds;
    }

    public string Online_Lock_Admin(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Lock_Admin");
        return str;
    }

    public string Online_SetCountOf_Admin_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_SetCountOf_Admin_Attempt");
        return str;
    }

    public string Online_Initialise_Admin_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Initialise_Admin_Count");
        return str;
    }


    public string Online_UpdateLogin_ChagePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_UpdateLogin_ChagePassword");
        return str;
    }

    public string Online_Updatetbl_login(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Login_count", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Updatetbl_login");
        return str;
    }

    public string Online_User_checklogin_OnlinePortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_User_checklogin_OnlinePortal");
        return str;
    }


    public string App_User_checklogin_OnlinePortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_User_checklogin_OnlinePortal");
        return str;
    }

    public DataSet Online_GetUpdateContactRequestUserList(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUpdateContactRequestUserList");
        return ds;
    }

    public string Online_updatePostJob_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_update_AppBlkDelSts_ids");
        return str;
    }

    public DataSet Online_Get_EmployeeData()
    {
        ds = DAL.ExecDataSet("[dbo_mdl].[usp_Online_Get_EmployeeData]");
        return ds;
    }

    //Notice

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
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_InsertUploadNotice");
        return str;
    }
    public DataSet GetUploadNotice()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_Online_UploadNotice");
        return ds;
    }

    public DataSet GetUploadNoticeById(string Notice_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Notice_Id", Notice_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUploadNoticeById");
        return ds;
    }
 

    public DataSet GetUploadNoticeDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUploadNoticeDetails");
        return ds;
    }

    public string Online_UploadNotice_Status(string Notice_Ids, string Status)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Notice_Ids.ToString());
        mylist.Add("@Status", Status);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_UploadNotice_Status");
        return str;
    }


    public string Online_InsertLCDetails(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", insertdata[0].ToString());
        mylist.Add("@ticket_no", insertdata[1].ToString());
        mylist.Add("@Added_Ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_InsertLCDetails");
        return str;
    }

    public DataSet Online_GetEmployeeDetailsByWhereClause(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetEmployeeDetailsByWhereClause");
        return ds;
    }

    public DataSet Online_GetEmployeeOPDDetailsByWhereClause(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetEmployeeOPDDetailsByWhereClause");
        return ds;
    }

    public string Online_update_AppRejLifeCertificate(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_update_AppRejLifeCertificate");
        return str;
    }

    public string Online_Approve_OPDClaim(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@OPD_Id", Data[0].ToString());
        mylist.Add("@Paid_By", Data[1].ToString());
        mylist.Add("@Paid_On", Data[2].ToString());
        mylist.Add("@IsApproved", Data[3].ToString());
       // mylist.Add("@reason", Data[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Approve_OPDClaim");
        return str;
    }

    ////////////
    ///

    //
    public DataSet Online_Email_Template_WhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Email_Template_WhereClause");
        return ds;
    }

    public string Online_UpdateEmailTemplate(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Template_Id", Update[0].ToString());
        mylist.Add("@TemplateBody", Update[1].ToString());
        mylist.Add("@Added_Ip", Update[2].ToString());
        mylist.Add("@Template_Subject", Update[3].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_UpdateEmailTemplate");
        return str;
    }

    //
    public string Online_InsertUpdate_Event(object[] Insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Employee_Id", Insertdata[0].ToString());
        mylist.Add("@Event_Name", Insertdata[1].ToString());
        mylist.Add("@Event_Date", Insertdata[2].ToString());
        mylist.Add("@Event_Time", Insertdata[3].ToString());
        mylist.Add("@Added_Ip", Insertdata[4].ToString());
        mylist.Add("@Event_Id", Insertdata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_InsertUpdate_Event");
        return str;
    }

    public DataSet Online_Get_Event(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_Get_Event");
        return ds;
    }

    public string Online_UpdateEventStatus(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Event_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_UpdateEventStatus");
        return str;
    }
    public DataSet Online_GetOnline_mst_login(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetOnline_mst_login");
        return ds;
    }

    // Form 16
    public string Online_Insert_Online_Form16(string Financial_Year_Folder_Name)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Financial_Year_Folder_Name", Financial_Year_Folder_Name);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Online_Form16");
        return str;
    }

    public DataSet Get_Online_Form16_Folder_Name()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_Get_Online_Form16");
        return ds;
    }
    //
    public DataSet Get_Online_Form16_List(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Online_Form16_List");
        return ds;
    }

    public string Online_Delete_Form16_Files(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Delete_Form16_Files");
        return str;
    }
    //
    public DataSet Online_GetEmployee_User_Status_ByWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetEmployee_User_Status_ByWhereClause");
        return ds;
    }
    //
    public DataSet Get_Online_Last_Month_Salary_File_Details_List(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Online_Last_Month_Salary_File_Details_List");
        return ds;
    }

    //
    public string Online_update_AppRejLifeCertificate_YearWise(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Life_certificate_ID", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        mylist.Add("@Remark", Data[2].ToString());
        mylist.Add("@Mod_ip", Data[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_update_AppRejLifeCertificate_YearWise");
        return str;
    }
    //
    public DataSet Get_Online_PRP_File_Details_List(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Online_PRP_File_Details_List");
        return ds;
    }
    //New code Grievance added by Suvarna
    public DataSet GetAllGrievanceRepliesDays()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_online_GetAllGrievanceReplies");
        return ds;
    }

    public string Insert_online_grievance_admin_reply(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Grievance_Id", insertdata[0].ToString());
        mylist.Add("@Grievance_reply", insertdata[1].ToString());
        mylist.Add("@Grievance_reply_filename", insertdata[2].ToString());
        mylist.Add("@Grievance_mod_ip", insertdata[3].ToString());
        mylist.Add("@Grievance_additional_filename", insertdata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_online_grievance_admin_reply");
        return str;

    }
    public DataSet Online_GetDaysofReply(object[] getdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Grievance_Id", getdata[0].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_online_GetDaysofReply");
        return ds;
    }

    //New Code added for Employee Designation Dropdown Binding
    public DataSet Online_GetEmployeeDesignation()
    {
        ds = DAL.ExecDataSet("[dbo_mdl].[usp_Online_GetEmployeeDesignation]");
        return ds;
    }
}