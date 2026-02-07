using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;
using MdlVendor;
/// <summary>
/// Summary description for Job_Admin
/// </summary>
public class LoginStatus : ILoginStatus
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string Admin_checklogin_JobPortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Admin_checklogin_JobPortal");
        return str;
    }

    public string Admin_GetloginStatus_JobPortal(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Username", Username.ToString());
        mylist.Add("@Password_login", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Admin_GetloginStatus_JobPortal");
        return str;
    }

    //new code

    public string User_checklogin_JobPortal(string loginId, string loginstatus, string keys, string browser,string portal)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        mylist.Add("@keys", keys.ToString());
        mylist.Add("@browser", browser);
        mylist.Add("@portal", portal);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_User_checklogin_JobPortal");
        return str;
    }
    // new code
    public string DeleteKeyOnClose(string key , string portal)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@login_id", "0");
        mylist.Add("@loginstatus", "Logout");
        mylist.Add("@keys", key);
        mylist.Add("@portal", portal);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_User_checklogin_JobPortal");
        return str;
    }
    //new code


    public string User_GetloginStatus_JobPortal(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Unique_Reg_Id", Username.ToString());
        mylist.Add("@pwd", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_User_GetloginStatus_JobPortal");
        return str;
    }

    public string User_checklogin_VendorPortal(string login_vendor_id, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", login_vendor_id.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_User_checklogin_VendorPortal");
        return str;
    }

    public string User_GetloginStatus_VendorPortal(string login_vendor_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", login_vendor_id.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_User_GetloginStatus_VendorPortal");
        return str;
    }


    //new code
    public DataSet checkcookie(string browser, string key,string portal)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@browser", browser);
        mylist.Add("@key", key);
        mylist.Add("@portal", portal);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Usp_Cookie");
        return ds;
    }
    
}