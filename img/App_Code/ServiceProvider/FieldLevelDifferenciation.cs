using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for FieldLevelDifferenciation
/// </summary>
public class FieldLevelDifferenciation : IFieldLevelDifferenciation
{
    private static DataSet ds;
	public FieldLevelDifferenciation()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string Get_Tr_Visible_Status(string tr_page, string tr_vendor_type, string tr_name, string tr_nature_of_business, string tr_industry_type)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@tr_page", tr_page.ToString());
        myList.Add("@tr_vendor_type", tr_vendor_type.ToString());
        myList.Add("@tr_name", tr_name.ToString());
        myList.Add("@tr_nature_of_business", tr_nature_of_business.ToString());
        myList.Add("@tr_industry_type", tr_industry_type.ToString());

        msg = vendor.ExcuteNonQueryProcwithParam(myList, "uspCheck_Field_differenciation");
        return msg;
    }


    public DataSet Get_Tr_Visible_Status_of_vendor(string tr_page, string tr_vendor_type)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@tr_page", tr_page.ToString());
        myList.Add("@tr_vendor_type", tr_vendor_type.ToString());
     

        ds = vendor.ExcuteDataSetProcwithParam(myList, "uspCheck_Field_differenciation_vendor");
        return ds;
    }

    public DataSet Get_file_extenstion()
    {
        ds = vendor.ExecDataSet("uspGet_file_extenstion");
        return ds;
    }


    public string File_update(object[] Update_files)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@File_Name_chk", Update_files[0].ToString());
        mylist.Add("@File_type", Update_files[1].ToString());
        mylist.Add("@vendor_id", Update_files[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspUpload_files_updates");
        return str;
    }

    public DataSet Get_Tr_Visible_True(string vendor_type, string vendor_NB, string vendor_industry, string tr_page_name)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@vendor_type_id", vendor_type.ToString());
        myList.Add("@NB_ids", vendor_NB.ToString());
        myList.Add("@ind_ids", vendor_industry.ToString());
        myList.Add("@page_name", tr_page_name.ToString());


        ds = vendor.ExcuteDataSetProcwithParam(myList, "uspGetValidation_tr_valid");
        return ds;
    }

     
    public string File_Valid_upto_date(object[] Update_files)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@File_valid_upto_date", Update_files[0].ToString());
        mylist.Add("@File_type", Update_files[1].ToString());
        mylist.Add("@vendor_id", Update_files[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspUpload_files_update_valid_upto_date");
        return str;
    }

}
