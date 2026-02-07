using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for TrackBills
/// </summary>
public class TrackBills : ITrackBill
{
    private static DataSet ds;
    
	public TrackBills()
	{
		//
		// TODO: Add constructor logic here
		//
	}

   public DataView Get_Track_Bill(object[] SearchParas)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@vendor_id", SearchParas[0].ToString());
        myList.Add("@PageIndex", SearchParas[1].ToString());
        myList.Add("@PageSize", SearchParas[2].ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(myList, "Get_Track_bills");
        DataView dv = ds.Tables[0].DefaultView;
        return dv;
    }



    public DataSet Get_Track_Bill_Search(object[] SearchParas)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@min", SearchParas[0].ToString());
        myList.Add("@max", SearchParas[1].ToString());
        myList.Add("@where", SearchParas[2].ToString());
        myList.Add("@vendor_id", SearchParas[3].ToString());

        ds = vendor.ExcuteDataSetProcwithParam(myList, "usp_get_Excel_Search");
        return ds;
    }

    public DataSet Get_Track_Bill_Search_for_admin(object[] SearchParas)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@min", SearchParas[0].ToString());
        myList.Add("@max", SearchParas[1].ToString());
        myList.Add("@where", SearchParas[2].ToString());

        DataSet ds1 = vendor.ExcuteDataSetProcwithParam(myList, "usp_get_Excel_Search_for_admin");
        //DataView dv = ds1.Tables[0].DefaultView;

        return ds1;

    }

    public DataView Get_Track_Bill_for_admin(object[] SearchParas)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", SearchParas[0].ToString());
        mylist.Add("@PageSize", SearchParas[1].ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "Get_Track_bills_for_admin");
        DataView dv = ds.Tables[0].DefaultView;
        return dv;
    }
}
