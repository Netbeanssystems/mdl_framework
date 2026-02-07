using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for ExecutiveJob
/// </summary>
public class ExecutiveJob : IExecutiveJob
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public DataSet GetExecutiveJobsById(string id)
    {
        ds = objDal.ExecDataSet("dbo_mdl.");
        return ds;
    }
}