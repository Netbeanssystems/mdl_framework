using DataProvider;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for InvalidAttemptService
/// </summary>
public class InvalidAttemptService : IInvalidAttemptService
{
    DataSet ds = new DataSet();
    public void InsUpdAttempt(string LoggedUser, string PageName)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@LoggedByUser", LoggedUser);
        mylist.Add("@PageName", PageName);     
        mylist.Add("@Calltype", "insupd");     
        DAL.ExcuteNonQueryProcwithParam(mylist, "sp_Tbl_InvalidAttempt");        
    }

    public DataSet CheckAttempt(string LoggedUser, string PageName)
    {
        //SqlCommand cmd = new SqlCommand(sp_Tbl_InvalidAttempt, con);
        //cmd.CommandTimeout = 200;
        //cmd.CommandType = CommandType.StoredProcedure;
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@LoggedByUser", LoggedUser);
        mylist.Add("@PageName", PageName);
        mylist.Add("@Calltype", "checkattempt");
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "sp_Tbl_InvalidAttempt");
        return ds;
    }
}