using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;

/// <summary>
/// Summary description for Career
/// </summary>
public class Career : ICareer
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion

    public DataSet GetCareerCategory()
    {
        ds = DAL.ExecDataSet("usp_GetCareerCategories");
        return ds;
    }

    public string InsertJobDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Career_Cat_ID", InsertData[0].ToString());
        mylist.Add("@Date_of_Posting", InsertData[1].ToString());
        mylist.Add("@AdvRefNumber", InsertData[2].ToString());
        mylist.Add("@Job_Post", InsertData[3].ToString());
        mylist.Add("@Job_Details", InsertData[4].ToString());
        mylist.Add("@FileName", InsertData[5].ToString());
        mylist.Add("@Added_IP", InsertData[6].ToString());
        mylist.Add("@LinkPath", InsertData[7].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertJobDetails");
        return str;
    }

    public DataSet GetCareerJobDetailsByCareer_Cat_id(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetCareerJobDetailsByCareer_Cat_id");
        return ds;
    }

    public string DeleteCareerJobRecords(string Career_Job_ID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Career_Job_ID", Career_Job_ID.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_DeleteCareerJobRecords");
        return str;
    }

    public DataSet GetCareerJobDetailsByCareer_Job_ID(string Career_Job_ID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Career_Job_ID", Career_Job_ID.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetCareerJobDetailsByCareer_Job_ID");
        return ds;
    }

    public string UpdateJobDetailsByCareer_Job_ID(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Career_Job_ID", UpdateData[0].ToString());
        mylist.Add("@Career_Cat_ID", UpdateData[1].ToString());
        mylist.Add("@Date_of_Posting", UpdateData[2].ToString());
        mylist.Add("@AdvRefNumber", UpdateData[3].ToString());
        mylist.Add("@Job_Post", UpdateData[4].ToString());
        mylist.Add("@Job_Details", UpdateData[5].ToString());
        mylist.Add("@FileName", UpdateData[6].ToString());
        mylist.Add("@Mod_IP", UpdateData[7].ToString());
        mylist.Add("@LinkPath", UpdateData[8].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateJobDetailsByCareer_Job_ID");
        return str;
    }

    public string UpdateJobDetailsStatusByCareer_Job_ID(string Status, string Career_Job_ID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Status", Status.ToString());
        mylist.Add("@Career_Job_ID", Career_Job_ID.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateJobDetailsStatusByCareer_Job_ID");
        return str;
    }

    public DataSet GetCareerJobsByCareer_Cat_id(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetCareerJobsByCareer_Cat_id");
        return ds;
    }

    public string DeleteCareerFileByCareer_Job_ID(string Career_Job_ID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Career_Job_ID", Career_Job_ID.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_DeleteCareerFileByCareer_Job_ID");
        return str;
    }

    //
    //
    public string Insert_UpdateJobDetails(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Career_Job_ID", UpdateData[0].ToString());
        mylist.Add("@Career_Cat_ID", UpdateData[1].ToString());
        mylist.Add("@AdvRefNumber", UpdateData[2].ToString());
        mylist.Add("@Job_Post", UpdateData[3].ToString());
        mylist.Add("@Mod_IP", UpdateData[4].ToString());
        mylist.Add("@DynamicFieldXML", UpdateData[5].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_UpdateJobDetails");
        return str;
    }
    public DataSet GetCareerJobDetailsWhere(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetCareerJobDetailsWhere");
        return ds;
    }

    public string DeleteAdvt_Details(string Job_Detail_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Job_Detail_Id", Job_Detail_Id);
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_DeleteAdvt_Details");
        return str;
    }

    //
    public DataSet GetCareerJobDetailsWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetCareerJobDetailsWhereClause");
        return ds;
    }
}