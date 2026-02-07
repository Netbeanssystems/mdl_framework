using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DataProvider;
using ServiceProvider;
using System.Data;
using MdlVendor;

public class Vendor_Documents : IVendorDocuments
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion
     

    public string InsertVendorAllDocuments(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_document_Id", InsertData[0].ToString());
        mylist.Add("@Orginal_Document_Name", InsertData[1].ToString());
        mylist.Add("@Document_Expiry_Date", InsertData[2].ToString());
        mylist.Add("@Added_Ip", InsertData[3].ToString());
        mylist.Add("@Vendor_Id", InsertData[4].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_All_VendorDocuments");
        return str;
    }

    public DataSet get_vendor_Documents(string Vendor_Type_Id,string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Type_Id", Vendor_Type_Id.ToString());
        mylist.Add("@Vendor_Id", Vendor_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_Documents");
        return ds;
    }

    public string RemoveVendorAllDocuments(object[] Updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_document_Id", Updatedata[0].ToString());
        mylist.Add("@Vendor_Id", Updatedata[1].ToString());
        mylist.Add("@Mod_Ip", Updatedata[2].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_RemoveVendorAllDocuments");
        return str;
    }

    public DataSet GetUploadedDocumentsByVendorId(string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", Vendor_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_GetVendorOriginalDocuments");
        return ds;
    }

    public DataSet Get_NotUploaded_vendor_Documents(string Vendor_document_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_document_Id", Vendor_document_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_NotUploaded_vendor_Documents");
        return ds;
    }

    public string update_DocumentUplaod(string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Id", Vendor_Id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_update_DocumentUplaod");
        return str;
    }

    public DataSet GetVendorRegistrationStatus(string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Id", Vendor_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_registration_status");
        return ds;
    }


    public DataSet get_common_documentForForeign(string Vendor_Type_Id, string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Type_Id", Vendor_Type_Id.ToString());
        mylist.Add("@Vendor_Id", Vendor_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_Documents_ForeignVendor");
        return ds;
    }

    public DataSet get_common_documentForDPSU(string Vendor_Type_Id, string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Type_Id", Vendor_Type_Id.ToString());
        mylist.Add("@Vendor_Id", Vendor_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_Documents_DPSU");
        return ds;
    }

    public DataSet get_vendor_DocumentsRenewalVendor(string Vendor_Type_Id, string Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendor_Type_Id", Vendor_Type_Id.ToString());
        mylist.Add("@Vendor_Id", Vendor_Id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_Documents_RenewalVendor");
        return ds;
    }

    public DataSet Get_Vendor_Optional_Documents()
    {
        ds = vendor.ExecDataSet("Get_Vendor_Optional_Documents");
        return ds;
    }

}