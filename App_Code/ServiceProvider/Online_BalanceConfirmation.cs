using Com.MDL.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using ServiceProvider;

/// <summary>
/// Summary description for Online_BalanceConfirmation
/// </summary>
public class Online_BalanceConfirmation: IOnline_BalanceConfirmation
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion


    public DataSet Online_BCS_Job_Get_Admin_Login_Info(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_Job_Get_Admin_Login_Info");
        return ds;
    }
    public DataSet Online_BCS_GetAdminloginBalanceConfirmation(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_GetAdminloginBalanceConfirmation");
        return ds;
    }

    public string Online_BCS_Admin_GetloginStatus(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Username", Username.ToString());
        mylist.Add("@Password_login", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_Admin_GetloginStatus");
        return str;
    }


    public string Online_BCS_Admin_checklogin(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_Admin_checklogin");
        return str;
    }


    public string Online_BCS_Update_BCS_mst_login(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Login_count", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_Update_BCS_mst_login");
        return str;
    }

    public string Online_BCS_Initialise_Admin_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_Initialise_Admin_Count");
        return str;
    }

    public string Online_BCS_Lock_Admin(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_Lock_Admin");
        return str;
    }

    public string Online_BCS_SetCountOf_Admin_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_SetCountOf_Admin_Attempt");
        return str;
    }
    public string Online_BCS_InsertBalance_Confirmation(object[] Insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Vendor_Code", Insertdata[0].ToString());
        mylist.Add("@As_On_Date", Insertdata[1].ToString());
        mylist.Add("@Balance_Amount", Insertdata[2].ToString());
        mylist.Add("@Credit_Debit", Insertdata[3].ToString());
        mylist.Add("@Run_Date", Insertdata[4].ToString());
        mylist.Add("@Address01", Insertdata[5].ToString());
        mylist.Add("@Address02", Insertdata[6].ToString());
        mylist.Add("@Address03", Insertdata[7].ToString());
        mylist.Add("@Address04", Insertdata[8].ToString());
        mylist.Add("@Address05", Insertdata[9].ToString());
        mylist.Add("@Address06", Insertdata[10].ToString());
        mylist.Add("@Address07", Insertdata[11].ToString());
        mylist.Add("@Address08", Insertdata[12].ToString());
        mylist.Add("@Address09", Insertdata[13].ToString());
        mylist.Add("@Address10", Insertdata[14].ToString());
        mylist.Add("@Added_Ip", Insertdata[15].ToString());
        mylist.Add("@Added_By", Insertdata[16].ToString());
        mylist.Add("@Balance_Id", Insertdata[17].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_InsertBalance_Confirmation");
        return str;
    }

    public DataSet Online_BCS_Balance_ConfirmationList(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_Balance_ConfirmationList");
        return ds;
    }
    public DataSet Online_BCS_Get_comapny_info(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_Get_comapny_info");
        return ds;
    }
    //
    public string Online_BCS_UpdateCompanyInfo(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Comapny_name", Updatedata[0].ToString());
        mylist.Add("@Designation", Updatedata[1].ToString());
        mylist.Add("@Email_ID", Updatedata[2].ToString());
        mylist.Add("@AddressLine1", Updatedata[3].ToString());
        mylist.Add("@AddressLine2", Updatedata[4].ToString());
        mylist.Add("@AddressLine3", Updatedata[5].ToString());
        mylist.Add("@AddressLine4", Updatedata[6].ToString());
        mylist.Add("@AddressLine5", Updatedata[7].ToString());
        mylist.Add("@AddressLine6", Updatedata[8].ToString());
        mylist.Add("@AddressLine7", Updatedata[9].ToString());
        mylist.Add("@AddressLine8", Updatedata[10].ToString());
        mylist.Add("@AddressLine9", Updatedata[11].ToString());
        mylist.Add("@AddressLine10", Updatedata[12].ToString());
        mylist.Add("@Mod_Ip", Updatedata[13].ToString());
        mylist.Add("@Id", Updatedata[14].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_UpdateCompanyInfo");
        return str;
    }

    public string Online_BCS_ChangePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_ChangePassword");
        return str;
    }
    //
    public DataSet Online_GetVendorLogin(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Vendor_Code", username.ToString());
        mylist.Add("@Vendor_Password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetVendorLogin");
        return ds;
    }

    public string Online_Vendor_ChangePassword(object[] UpdatePassword)
    {

        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_Vendor_ChangePassword");
        return str;
    }
    //
    public DataSet Online_BCS_Get_VendorDetail(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_Get_VendorDetail");
        return ds;
    }

    //usp_Online_BCS_Balance_Confirmation_AppBlkDelSts_ids

    public string Online_BCS_Balance_Confirmation_AppBlkDelSts_ids(string Ids, string Status)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Balance_Id", Ids);
        mylist.Add("@Status", Status);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_Balance_Confirmation_AppBlkDelSts_ids");
        return str;
    }

    public string Online_BTS_updateVendor_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_updateVendor_AppBlkDelSts_ids");
        return str;
    }
    //
    public DataSet Online_BCS_mst_Template_WhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_mst_Template_WhereClause");
        return ds;
    }

    public string Online_BCS_UpdateTemplate(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@TemplateType", Update[0].ToString());
        mylist.Add("@TemplateBody", Update[1].ToString());
        mylist.Add("@Added_Ip", Update[2].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_UpdateTemplate");
        return str;
    }

    public string Online_BCS_UpdateEnableDisableStatus(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Balance_Id", Data[0].ToString());
        mylist.Add("@EnableDisableSts", Data[1].ToString());
        mylist.Add("@Added_Ip", Data[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BCS_UpdateEnableDisableStatus");
        return str;
    }

    public DataSet Online_BCS_Job_Get_Admin_Login_Info1(string username, string Tpwd)//akash
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@TPwd", Tpwd.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_Job_Get_Admin_Login_Info");
        return ds;
    }

    public DataSet Online_BCS_Get_VendorDetail1(string where, string tpwdhashed) //akash
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        mylist.Add("@TPwd", tpwdhashed);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BCS_Get_VendorDetail");
        return ds;
    }
}