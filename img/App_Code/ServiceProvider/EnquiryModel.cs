using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for EnquiryModel
/// </summary>
public class EnquiryModel : IEnquiry
{
    private static DataSet ds;
	public EnquiryModel()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string  Insert_Enquiry(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Enquiry_vendor_id", InsertData[0].ToString());
        mylist.Add("@Enquiry_question", InsertData[1].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_Enquiry");
        return str;
    }


    public DataView Get_Enquiry_List(object[] SearchParas)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", SearchParas[0].ToString());
        mylist.Add("@PageSize", SearchParas[1].ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "Get_Enquiry_List");
        DataView dv = ds.Tables[0].DefaultView;
        return dv;
    }

    public string Update_Enquiry_Del_sts(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Enquiry_id", InsertData[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Enquiry_Del_Status");
        return str;
    }

    public string Update_Enquiry_Ans_sts(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Enquiry_id", InsertData[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Enquiry_Ans_Status");
        return str;
    }

    public DataSet Get_Enquiry_Search(object[] SearchParas)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@min", SearchParas[0].ToString());
        myList.Add("@max", SearchParas[1].ToString());
        myList.Add("@where", SearchParas[2].ToString());

        DataSet ds1 = vendor.ExcuteDataSetProcwithParam(myList, "usp_get_Enquiry_Search");

        return ds1;

    }
}
