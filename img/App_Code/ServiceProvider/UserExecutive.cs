using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;


/// <summary>
/// Summary description for UserExecutive
/// </summary>
public class UserExecutive:IUserExecutive
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion
    public UserExecutive()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public DataSet Searchtbl_post_job_user(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_job_Searchtbl_post_job_user");
        return ds;
    }
    public string Insert_tbl_Candidate_Audit_Trail(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@can_id", InsertData[0].ToString());
        mylist.Add("@user_id", InsertData[1].ToString());
        mylist.Add("@action", InsertData[2].ToString());
        mylist.Add("@JobId", InsertData[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Job_Insert_tbl_Candidate_Audit_Trail");
        return str;
    }

}