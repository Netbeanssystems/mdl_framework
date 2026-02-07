using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for Methods_Model
/// </summary>
/// 

public class Methods_Model : IMethods
{
    DataSet ds = new DataSet();

    public Methods_Model()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public DataSet Nature_of_Business(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearch_Nature_of_Business_Methods");
        return ds;
    }
    public DataSet Get_Nature_of_Business()
    {
        ds = vendor.ExecDataSet("usp_Get_Nature_of_Business");
        return ds;
    }


    public DataSet Vendor_Type()
    {
        ds = vendor.ExecDataSet("usp_Registration_Vendor_Type");
        return ds;
    }

    public DataSet Industry_Type(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearch_Industry_Type_Methods");
        return ds;
    }


    #region IMethods Get_Tr_Visible_Status_of_vendor


    public DataSet Get_Tr_Visible_Status_of_vendor(string tr_page, string tr_vendor_type, string tr_nature_of_business, string tr_industry_type)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@tr_page", tr_page.ToString());
        myList.Add("@tr_vendor_type", tr_vendor_type.ToString());
        myList.Add("@tr_nature_of_business", tr_nature_of_business.ToString());
        myList.Add("@tr_industry_type", tr_industry_type.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(myList, "uspCheck_Field_differenciation_for_vendor");
        return ds;
    }

    #endregion


    #region IMethods Forgot_Password
   public DataSet Forgot_Password(string email_id , string tpwdhashed)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_user_name", email_id.ToString());
        mylist.Add("@tpwdhashed", tpwdhashed);
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspforgot_Password");
        return ds;
    }

    #endregion

    #region IMethods Change_Password

    public string Change_Password(string Password, int id, string oldpassword)
    {
        string msg = "";
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Password", Password.ToString());
        mylist.Add("@id", id.ToString());
        mylist.Add("@old_password", oldpassword.ToString());
        msg = vendor.ExcuteNonQueryProcwithParam(mylist, "uspChange_Password");
        return msg;
    }

    #endregion

    public string Update_Exp_Date(int id)
    {
        string msg = "";
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", id.ToString());

        msg = vendor.ExcuteNonQueryProcwithParam(mylist, "Update_reg_status_if_exp");
        return msg;
    }
}

