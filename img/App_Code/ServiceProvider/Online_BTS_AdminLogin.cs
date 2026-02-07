using Com.MDL.Services;
using ServiceProvider;
using System.Collections.Generic;
using System.Data;
/// <summary>
/// Summary description for Online_BTS_AdminLogin
/// </summary>
public class Online_BTS_AdminLogin : IOnline_BTS_AdminLogin
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string Online_BTS_Admin_checklogin_JobPortal(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Admin_checklogin_JobPortal");
        return str;
    }

    public DataSet Online_BTS_Get_Admin_Login_Info(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BTS_Job_Get_Admin_Login_Info");
        return ds;
    }

    public string Online_BTS_Admin_GetloginStatus_JobPortal(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Username", Username.ToString());
        mylist.Add("@Password_login", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Admin_GetloginStatus_JobPortal");
        return str;
    }

    public DataSet Online_BTS_Get_Admin_Login_Detail(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_BTS_Online_Job_Get_Admin_Login_Detail");
        return ds;
    }

    public string Online_BTS_Lock_Admin(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Lock_Admin");
        return str;
    }

    public string Online_BTS_SetCountOf_Admin_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_SetCountOf_Admin_Attempt");
        return str;
    }

    public string Online_BTS_Initialise_Admin_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Initialise_Admin_Count");
        return str;
    }


    public string Online_BTS_UpdateLogin_ChagePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_UpdateLogin_ChagePassword");
        return str;
    }

    public string Online_BTS_Updatetbl_login(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Login_count", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Updatetbl_login");
        return str;
    }



    public string Online_BTS_InsertVendorDetails(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Code", Data[0].ToString());
        mylist.Add("@Vendor_Name", Data[1].ToString());
        mylist.Add("@PAN_No", Data[2].ToString());
        mylist.Add("@EmailID", Data[3].ToString());
        mylist.Add("@Vendor_Password", Data[4].ToString());
        mylist.Add("@Added_Ip", Data[5].ToString());
        mylist.Add("@Mdl_VendorEmailID", Data[6].ToString());
        mylist.Add("@Mobile_no", Data[7].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_InsertVendorDetails");
        return str;
    }

    public string Online_BTS_UpdateVendorDetails(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Code", Data[0].ToString());
        mylist.Add("@Vendor_Name", Data[1].ToString());
        mylist.Add("@PAN_No", Data[2].ToString());
        mylist.Add("@EmailID", Data[3].ToString());
        mylist.Add("@Added_Ip", Data[4].ToString());
        mylist.Add("@Vendor_Id", Data[5].ToString());
        mylist.Add("@Mdl_VendorEmailID", Data[6].ToString());
        mylist.Add("@Mobile_no", Data[7].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_UpdateVendorDetails");
        return str;
    }

    public DataSet Online_BTS_GetVendorData()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_Online_BTS_GetVendorData");
        return ds;
    }

    public string Online_BTS_updateVendor_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_updateVendor_AppBlkDelSts_ids");
        return str;
    }


    public string Online_BTS_InsertVendorBills(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Code", Data[0].ToString());
        mylist.Add("@Discipline", Data[1].ToString());
        mylist.Add("@Invoice_Number", Data[2].ToString());
        mylist.Add("@Invoice_Date", Data[3].ToString());
        mylist.Add("@PurchaseOrderNumber", Data[4].ToString());
        mylist.Add("@SAP_InvoiceNumber", Data[5].ToString());
        mylist.Add("@Receipt_Date", Data[6].ToString());
        mylist.Add("@payment_Document_Number", Data[7].ToString());
        mylist.Add("@Payment_Date", Data[8].ToString());
        mylist.Add("@Paid_Amount", Data[9].ToString());
        mylist.Add("@Paid_Status", Data[10].ToString());
        mylist.Add("@Added_Ip", Data[11].ToString());
        mylist.Add("@Bill_Id", Data[12].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_InsertVendorBills");
        return str;
    }

    public DataSet Online_BTS_GetVendorBillData()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_Online_BTS_GetVendorBillData");
        return ds;
    }

    public string Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Bill_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids");
        return str;
    }
    public string Online_BTS_ChangePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_ChangePassword");
        return str;
    }
    public DataSet Online_BTS_GetVendorBillData_WhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BTS_GetVendorBillData_WhereClause");
        return ds;
    }

    //public string Online_BTS_User_checklogin_OnlinePortal(string loginId, string loginstatus)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@Id", loginId.ToString());
    //    mylist.Add("@loginstatus", loginstatus.ToString());
    //    string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_User_checklogin_OnlinePortal");
    //    return str;
    //}


    //public DataSet Online_BTS_GetUpdateContactRequestUserList(string username)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@Where", username.ToString());
    //    ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_GetUpdateContactRequestUserList");
    //    return ds;
    //}

    //public string Online_BTS_updatePostJob_AppBlkDelSts_ids(object[] Data)
    //{
    //    Dictionary<string, string> mylist = new Dictionary<string, string>();
    //    mylist.Add("@reg_Id", Data[0].ToString());
    //    mylist.Add("@Status", Data[1].ToString());
    //    string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_update_AppBlkDelSts_ids");
    //    return str;
    //}
}