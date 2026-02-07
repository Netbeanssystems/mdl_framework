using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;

/// <summary>
/// Summary description for ExEmployeeCareer
/// </summary>
public class ExEmployeeCareer : IExEmployeeCareer
{

    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion

    public DataSet GetExEmployeeCareerCategory()
    {
        ds = DAL.ExecDataSet("usp_GetExEmployeeCareerCategory");
        return ds;
    }

    public string InsertExEmployeeCareerDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ex_Employee_Career_CatID", InsertData[0].ToString());
        mylist.Add("@Ex_Employee_Date_of_Posting", InsertData[1].ToString());
        mylist.Add("@Ex_Employee_Notification", InsertData[2].ToString());
        mylist.Add("@Ex_Employee_FileName", InsertData[3].ToString());
        mylist.Add("@Added_IP", InsertData[4].ToString());
        mylist.Add("@Ex_Employee_LinkPath", InsertData[5].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertExEmployeeCareerDetails");
        return str;
    }

    public DataSet GetExEmployeeCareersByEx_Employee_Career_CatID(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetExEmployeeCareersByEx_Employee_Career_CatID");
        return ds;
    }

    public string DeleteExEmployeeCareerJobRecords(string Ex_Employee_Career_JobID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ex_Employee_Career_JobID", Ex_Employee_Career_JobID.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_DeleteExEmployeeCareerJobRecords");
        return str;
    }

    public DataSet GetExEmployeeCareerByEx_Employee_Career_JobID(string Ex_Employee_Career_JobID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ex_Employee_Career_JobID", Ex_Employee_Career_JobID.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetExEmployeeCareerByEx_Employee_Career_JobID");
        return ds;
    }

    public string UpdateExEmployeeJobByEx_Employee_Career_JobID(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ex_Employee_Career_JobID", UpdateData[0].ToString());
        mylist.Add("@Ex_Employee_Career_CatID", UpdateData[1].ToString());
        mylist.Add("@Ex_Employee_Date_of_Posting", UpdateData[2].ToString());
        mylist.Add("@Ex_Employee_Notification", UpdateData[3].ToString());
        mylist.Add("@Ex_Employee_FileName", UpdateData[4].ToString());
        mylist.Add("@Mod_IP", UpdateData[5].ToString());
        mylist.Add("@Ex_Employee_LinkPath", UpdateData[6].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateExEmployeeJobByEx_Employee_Career_JobID");
        return str;
    }

    public string UpdateExEmployeeJobStatusByEx_Employee_Career_JobID(string Status, string Ex_Employee_Career_JobID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Status", Status.ToString());
        mylist.Add("@Ex_Employee_Career_JobID", Ex_Employee_Career_JobID.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateExEmployeeJobStatusByEx_Employee_Career_JobID");
        return str;
    }

    public DataSet GetExEmployeeCareersByCatID(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetExEmployeeCareersByCatID");
        return ds;
    }

    public string DeleteExEmployeeCareerFile(string Ex_Employee_Career_JobID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ex_Employee_Career_JobID", Ex_Employee_Career_JobID.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_DeleteExEmployeeCareerFile");
        return str;
    }

}