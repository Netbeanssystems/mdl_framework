using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DataProvider;
using ServiceProvider;

/// <summary>
/// Summary description for Stacs
/// </summary>
public class Stacs : IStacs
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion

    public string InsertStacs(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", InsertData[0].ToString());
        mylist.Add("@Notes", InsertData[1].ToString());
        mylist.Add("@PDF_xml", InsertData[2].ToString());
        mylist.Add("@PDF_Format", InsertData[3].ToString());
        mylist.Add("@PDF_Others", InsertData[4].ToString());
        mylist.Add("@Added_IP", InsertData[5].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_InsertStacs");
        return str;
    }


    public DataSet GetStacsList(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetStacsList");
        return ds;
    }

    public DataSet GetStacsDataforEdit(string Category_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", Category_id.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetStacsDataforEdit");
        return ds;
    }

   
    public string UpdateStacs(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@pk_cat_id", UpdateData[0].ToString());
        mylist.Add("@Notes", UpdateData[1].ToString());
        mylist.Add("@PDF_xml", UpdateData[2].ToString());
        mylist.Add("@PDF_Format", UpdateData[3].ToString());
        mylist.Add("@PDF_Others", UpdateData[4].ToString());
        mylist.Add("@Added_IP", UpdateData[5].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_UpdateStacs");
        return str;
    }


    public string Delete_STDocument(int Document_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_id", Document_id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "uspDelete_STDocumentDocument");
        return str;
    }

    public string Delete_ForamtDocument(int Document_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_id", Document_id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "uspDelete_ForamtDocument");
        return str;
    }

    public string Delete_OthersDocument(int Document_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_id", Document_id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "uspDelete_OthersDocument");
        return str;
    }

    
}