using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for OriginalDocumentInfo
/// </summary>
public class OriginalDocumentInfo : IOriginalDocument
{

    private static DataSet ds;
    
	public OriginalDocumentInfo()
	{
		//
		// TODO: Add constructor logic here
		//
	}


   public DataSet GetOriginalDocumentInformation(int vid)
    {
        Dictionary<string, string> mylist1 = new Dictionary<string, string>();
        mylist1.Add("@vendor_id", vid.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist1, "Get_Original_Documents_information");
        return ds;
    }


    public string GetFileIcon(string extension)
    {
        Dictionary<string, string> mylist1 = new Dictionary<string, string>();
        mylist1.Add("@Fie_exet_type", extension);
        string msg = vendor.ExcuteNonQueryProcwithParam(mylist1, "uspGet_file_extenstion_icon");
        return msg;
    }


    public string File_Remove(object[] Update_files)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@File_Name_chk", Update_files[0].ToString());
        mylist.Add("@File_type", Update_files[1].ToString());
        mylist.Add("@vendor_id", Update_files[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspRemove_files");
        return str;
    }


    public string Update_Status(object[] Update_files)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", Update_files[0].ToString());

        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_update_Original_doc_sts");
        return str;
    }
}
