using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;

/// <summary>
/// Summary description for VenderGST
/// </summary>
public class VenderGST : IVenderGST
{
    public DataSet GetVenderGSTInfo(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        DataSet ds = DAL.ExcuteDataSetProcwithParam(mylist, "usp_GetVenderGSTInfo");
        return ds;
    }

    public string UpdateVenderStatus(string Status, string VenderGST_ID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Status", Status.ToString());
        mylist.Add("@VenderGST_ID", VenderGST_ID.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateVenderStatus");
        return str;
    }

    public string UpdateVenderInfo(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", insertdata[0].ToString());
        mylist.Add("@GST_Number", insertdata[1].ToString());
        mylist.Add("@GST_FileName", insertdata[2].ToString());
        mylist.Add("@GST_Number_AddedIP", insertdata[3].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateVenderInfo");
        return str;
    }

}