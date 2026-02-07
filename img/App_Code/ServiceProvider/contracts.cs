using System.Collections.Generic;
using System.Data;
using DataProvider;
using ServiceProvider;


/// <summary>
/// Summary description for contracts
/// </summary>
public class contracts : IContracts
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion
    public string InsertContracts(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", insertdata[0].ToString());
        mylist.Add("@Notes", insertdata[1].ToString());
        mylist.Add("@PDF_xml", insertdata[2].ToString());
        mylist.Add("@Contract_year", insertdata[3].ToString());
        mylist.Add("@Added_IP", insertdata[4].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_InsertContracts");
        return str;
    }

    public DataSet GetYear()
    {
        ds = DAL.ExecDataSet("USP_GetYear");
        return ds;
    }

    public DataSet GetContractCategories()
    {
        ds = DAL.ExecDataSet("USP_GetContractCategories");
        return ds;
    }

    public DataSet GetContractList(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetContractList");
        return ds;
    }

    public DataSet GetContractsDataforEdit(string Category_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", Category_id.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetContractsDataforEdit");
        return ds;
    }

    public string UpdateContracts(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", UpdateData[0].ToString());
        mylist.Add("@Notes", UpdateData[1].ToString());
        mylist.Add("@PDF_xml", UpdateData[2].ToString());
        mylist.Add("@Contract_year", UpdateData[3].ToString());
        mylist.Add("@Added_IP", UpdateData[4].ToString());
        mylist.Add("@Contract_id", UpdateData[5].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_UpdateContracts");
        return str;
    }

    public string Delete_ContractDocument(int Contract_Doc_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Contract_Doc_Id", Contract_Doc_Id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "uspDelete_ContractDocument");
        return str;
    }

    public DataSet GetContractsDataDisplay(int Category_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", Category_id.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetContractsDataDisplay");
        return ds;
    }

    public string GetContractLastUpdated(int Category_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", Category_id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_GetContractLastUpdated");
        return str;
    }
}