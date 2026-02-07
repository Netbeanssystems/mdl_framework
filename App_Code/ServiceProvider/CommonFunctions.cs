using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for CommonFunctions
/// </summary>
public class CommonFunctions : ICommonFunctions
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public string insertUpdates(object[] inserdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@information", inserdata[0].ToString());
        mylist.Add("@Added_Ip", inserdata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_InsertInforamation");
        return str;
    }
}