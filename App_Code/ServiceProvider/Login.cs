using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;

/// <summary>
/// Summary description for Login
/// </summary>
public class Login : ILogin
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion

    public DataSet GetLoginDetails(string Login_EmailID, string Login_Password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Login_EmailID", Login_EmailID.ToString());
        mylist.Add("@Login_Password", Login_Password.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetLoginDetails");
        return ds;
    }

    public DataSet GetForgotPassword(string Login_EmailID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Login_EmailID", Login_EmailID.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_Forgot_pwd");
        return ds;
    }


    //New By Ankit 17.05.2023
    public DataSet GetForgotPasswordNew(string Login_EmailID, string tpwd)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Login_EmailID", Login_EmailID.ToString());
        mylist.Add("@TPwd", tpwd.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_Forgot_pwd");
        return ds;
    }

    public DataSet GetLoginDetailsByLogin_id(string Login_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Login_id", Login_id.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetLoginDetailsByLogin_id");
        return ds;
    }

    public string UpdatePassword(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Login_id", InsertData[0].ToString());
        mylist.Add("@New_Password", InsertData[1].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_UpdatePassword");
        return str;

    }

}