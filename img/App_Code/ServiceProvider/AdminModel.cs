using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;

/// <summary>
/// Summary description for AdminModel
/// </summary>
public class AdminModel : IAdmin
{
    DataSet ds = new DataSet();
    public AdminModel()
    {
        // TODO: Add constructor logic here            
    }


    #region IAdmin Members Vendor Page

    public DataSet Get_vendor_details_grid_bind(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_vendor_List");
        return ds;
    }
    public DataSet Get_Renew_vendor_details_grid_bind(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_Renew_vendor_List");
        return ds;
    }

    public DataSet Get_Registered_vendor_details_grid_bind(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_Registered_vendor_List");
        return ds;
    }

    public DataSet GetVendorRegistration(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_VendorRegistration");
        return ds;
    }

    public DataSet Get_Vendor_Status()
    {
        ds = vendor.ExecDataSet("Get_Vendor_Status_vendor_list");
        return ds;
    }

    public DataSet Get_vendor_details_by_search(int row_start, int rows, string query)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@min", row_start.ToString());
        mylist.Add("@max", rows.ToString());
        mylist.Add("@where", query.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_List_search_byadmin_chages");
        return ds;
    }

    #endregion

    #region add_official_information Page

    public DataSet Get_vendor_size()
    {
        ds = vendor.ExecDataSet("uspGet_Vendor_Size");
        return ds;
    }

    public DataSet Get_contract_type()
    {
        ds = vendor.ExecDataSet("uspGet_contract_type_update_admin");
        return ds;
    }

    public string Update_information(object[] update_info)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", update_info[0].ToString());
        mylist.Add("@vendor_code", update_info[1].ToString());
        mylist.Add("@login_vendor_nature_of_business", update_info[2].ToString());
        mylist.Add("@login_after_reg_date", update_info[3].ToString());
        mylist.Add("@vendor_exp_date", update_info[4].ToString());
        mylist.Add("@vendor_reg_status", update_info[5].ToString());
        mylist.Add("@vendor_size", update_info[6].ToString());
        mylist.Add("@vendor_app_for_contract", update_info[7].ToString());
        mylist.Add("@vendor_DGSD_rate_contract", update_info[8].ToString());
        mylist.Add("@vendor_QUA_Accredance", update_info[9].ToString());
        mylist.Add("@Vendor_off_rejection_remark", update_info[10].ToString());
        mylist.Add("@Certificate_Ref_No", update_info[11].ToString());
        mylist.Add("@Renew_Vendor_sts", update_info[12].ToString());

        mylist.Add("@Vendor_Material_XMLDynamic", update_info[13].ToString());
        mylist.Add("@Added_Ip", update_info[14].ToString());

        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspUpdate_vendor_details_byadmin");
        return str;
    }

    #endregion

    #region View Profile

    public DataSet Get_organization_information(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_type_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGet_userdetails_organization_info_viewprofile");
        return ds;
    }

    public string Update_rejection_sts(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", id.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspUpdate_vendor_rejection_status");
        return str;
    }

    #endregion

    public DataSet Get_Vendor_Material(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "Usp_Get_Vendor_Material");
        return ds;
    }


    public string Update_Vendor_Material_DeleteStatus(string Material_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Material_Id", Material_Id.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Vendor_Material_DeleteStatus");
        return str;
    }
    public DataSet Get_vendor_List_Detail(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_vendor_List_Detail");
        return ds;
    }

    //Added by sagar Discripancy
    public DataSet Get_Vendor_Discrepancy_Details(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_get_Vendor_Discrepancy_Details");
        return ds;
    }
    //
}

