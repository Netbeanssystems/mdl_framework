using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for EmployeePortal_User
/// </summary>
public class EmployeePortal_User :IEmployeePortal_User
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public DataSet GetUserData(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", reg_id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_Get_UserData");
        return ds;
    }

    public string ValidateUser(string reg_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Id", reg_id.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_ValidateUser");
        return str;
    }

    public DataSet GetEmployeeLogin_Info(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_Job_GetLogin_Info");
        return ds;
    }

    public string InsertOTP(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Id", insertdata[0].ToString());
        mylist.Add("@OTP", insertdata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_InsertOTP");
        return str;
    }

    public DataSet ValidateOTP(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Id", insertdata[0].ToString());
        mylist.Add("@OTP", insertdata[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_ValidateOTP");
        return ds;
    }

    public DataSet GetEmployeeLeaveBalanceByEmployeeId(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@EmployeeID", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeeLeaveBalanceByEmployeeId");
        return ds;
    }

    public DataSet Employee_Dashboard_GetThreeProcedure_Details()
    {
        ds = objDal.getDataSet("dbo_mdl.usp_Employee_Dashboard_GetThreeProcedure_Details");
        return ds;
    }

    public DataSet Employee_Dashboard_GetTwoCircular_Details()
    {
        ds = objDal.getDataSet("dbo_mdl.usp_Employee_Dashboard_GetTwoCircular_Details");
        return ds;
    }

    #region Change Password
    public string Employee_UpdateUserLogin_ChagePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Emp_PNO", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_UpdateUserLogin_ChagePassword");
        return str;
    }
    #endregion

#region Pension Details
    public DataSet Employee_Bind_UserPensionAgencyList(string Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Emp_PNO", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUserPensionAgencyList");
        return ds;
    }
#endregion

}