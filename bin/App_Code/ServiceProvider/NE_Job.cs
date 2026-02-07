using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for NE_Job
/// </summary>
public class NE_Job: INE_Job
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public DataSet GetNE_post_job_NonExecutive()
    {
        ds = objDal.ExecDataSet("dbo_mdl.uspSearchtbl_post_job_NonExecutive");
        return ds;
    }

    public DataSet Get_jobresponsecount_NonExecutive(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "Get_jobresponsecount_NonExecutive");
        return ds;
    }

    public DataSet Get_NonExecutiveDataBy_JobTitle(string JobTitle)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_title", JobTitle.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_post_job_NonExecutiveBy_Job_Title");

        return ds;
    }

    public DataSet Searchtbl_post_job_user_NonExecutive(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_post_job_user_NonExecutive");
        return ds; 
    }

}