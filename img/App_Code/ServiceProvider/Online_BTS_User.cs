using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Com.MDL.Services;
using ServiceProvider;

/// <summary>
/// Summary description for Online_BTS_User
/// </summary>
public class Online_BTS_User : IOnline_BTS_User
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string Online_BTS_Get_Vendor_Login_Info(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Online_BTS_Get_Vendor_Login_Info");
        return str;
    }

    public DataSet Online_BTS_Get_VendorDetail(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where);
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Online_BTS_Get_Vendor_Login_Info");
        return ds;
    }
}