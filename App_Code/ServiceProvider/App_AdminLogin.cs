using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for App_AdminLogin
/// </summary>
public class App_AdminLogin : IApp_AdminLogin
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string App_Admin_checklogin_JobPortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Admin_checklogin_JobPortal");
        return str;
    }

    public DataSet App_Get_Admin_Login_Info(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Job_Get_Admin_Login_Info");
        return ds;
    }

    public string App_Admin_GetloginStatus_JobPortal(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Username", Username.ToString());
        mylist.Add("@Password_login", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Admin_GetloginStatus_JobPortal");
        return str;
    }

    public DataSet App_Get_Admin_Login_Detail(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Job_Get_Admin_Login_Detail");
        return ds;
    }

    public string App_Lock_Admin(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Lock_Admin");
        return str;
    }

    public string App_SetCountOf_Admin_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_SetCountOf_Admin_Attempt");
        return str;
    }

    public string App_Initialise_Admin_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Initialise_Admin_Count");
        return str;
    }

    public string App_Admin_checklogin_ApprenticePortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Admin_checklogin_ApprenticePortal");
        return str;
    }

    public string App_UpdateLogin_ChagePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString()); 
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateLogin_ChagePassword");
        return str;
    }

    public string AppUpdatetbl_login(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Login_count", Data[1].ToString()); 
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_Updatetbl_login");
        return str;
    }

    public string App_User_checklogin_ApprenticePortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_User_checklogin_ApprenticePortal");
        return str;
    }

    public DataSet App_Get_Admin_Login_Info1(string username, string Tpwd)//akash
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@TPwd", Tpwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_Job_Get_Admin_Login_Info");
        return ds;
    }
}