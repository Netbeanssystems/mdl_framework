using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for Masters_Model
/// </summary>
/// 

public class Masters_Model : IMasters
{
    DataSet ds = new DataSet();
    Validate objvalid = new Validate();

    public Masters_Model()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region IMasters Master County

    public string Insert_master_county(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@country_name", Insert[0].ToString());
        mylist.Add("@country_added_by", Insert[1].ToString());
        mylist.Add("@country_add_ip", Insert[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_county");
        return str;
    }

    public string Update_master_country(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@country_name", Update[1].ToString());
        mylist.Add("@country_added_by", Update[2].ToString());
        mylist.Add("@country_mod_ip", Update[3].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspUpdate_master_county");
        return str;
    }

    public DataSet Get_master_country(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get__master_county");
        return ds;
    }

    public DataSet Get_master_country_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@country_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Country_List_byid");
        return ds;
    }

    public string Delete_master_country(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@country_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_Country_List_byid");
        return str;
    }




    #endregion

    #region IMasters Master State

    public string Insert_master_State(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@state_name", Insert[0].ToString());
        mylist.Add("@state_added_by", Insert[1].ToString());
        mylist.Add("@state_country_id", Insert[2].ToString());
        mylist.Add("@state_add_ip", Insert[3].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_State");
        return str;
    }

    public string Update_master_State(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@state_name", Update[1].ToString());
        mylist.Add("@state_mod_by", Update[2].ToString());
        mylist.Add("@state_country_id", Update[3].ToString());
        mylist.Add("@state_mod_ip", Update[4].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspUpdate_master_State");
        return str;
    }

    public string Delete_master_State(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@state_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_State_List_byid");
        return str;
    }

    public DataSet Get_master_State(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllStates");
        return ds;
    }

    public DataSet Get_master_State_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@state_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_State_List_byid");
        return ds;
    }

    #endregion

    #region IMasters City

    public string Insert_master_City(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@city_name", Insert[0].ToString());
        mylist.Add("@city_added_by", Insert[1].ToString());
        mylist.Add("@city_state_id", Insert[2].ToString());
        mylist.Add("@city_country_id", Insert[3].ToString());
        mylist.Add("@city_add_ip", Insert[4].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_City");
        return str;
    }

    public string Update_master_City(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@city_name", Update[1].ToString());
        mylist.Add("@city_state_id", Update[2].ToString());
        mylist.Add("@city_mod_by", Update[3].ToString());
        mylist.Add("@city_country_id", Update[4].ToString());
        mylist.Add("@city_mod_ip", Update[5].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_City");
        return str;
    }

    public string Delete_master_City(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@city_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_City_List_byid");
        return str;
    }

    public DataSet Get_master_City(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllCity");
        return ds;
    }

    public DataSet Get_master_City_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@city_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_City_List_byid");
        return ds;
    }

    public DataSet Get_master_State()
    {
        ds = vendor.ExecDataSet("uspSearchtbl_State_List_fillddl");
        return ds;
    }
    #endregion

    #region IMasters Contract_Type


    public string Insert_master_Contract_Type(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@contract_type_name", Insert[0].ToString());
        mylist.Add("@contract_type_org_added_by", Insert[1].ToString());
        mylist.Add("@contract_type_add_ip", Insert[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_Contract_type");
        return str;
    }

    public string Update_master_Contract_Type(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@contract_type_name", Update[1].ToString());
        mylist.Add("@contract_type_org_mod_by", Update[2].ToString());
        mylist.Add("@contract_type_mod_ip", Update[3].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_contract_type");
        return str;
    }

    public string Delete_master_Contract_Type(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@contract_type_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_contract_type_List_byid");
        return str;
    }

    public DataSet Get_master_Contract_Type(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllContract_Type");
        return ds;
    }

    public DataSet Get_master_Contract_Type_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@contract_type_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_contract_type_List_byid");
        return ds;
    }

    #endregion

    #region IMasters Product


    public string Insert_master_Product(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@product_name", Insert[0].ToString());
        mylist.Add("@product_added_by", Insert[1].ToString());
        mylist.Add("@product_add_ip", Insert[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_product");
        return str;
    }

    public string Update_master_Product(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@product_name", Update[1].ToString());
        mylist.Add("@product_mod_by", Update[2].ToString());
        mylist.Add("@product_mod_ip", Update[3].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_Product");
        return str;
    }

    public string Delete_master_Product(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@product_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_Product_List_byid");
        return str;
    }

    public DataSet Get_master_Product(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllProduct");
        return ds;
    }

    public DataSet Get_master_Product_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@product_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Product_List_byid");
        return ds;
    }

    #endregion

    #region IMasters Vendor Size


    public string Insert_master_Vendor_Size(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_size_name", objvalid.OnlyValid(Insert[0].ToString()));
        mylist.Add("@vendor_size_added_by", objvalid.OnlyValid(Insert[1].ToString()));
        mylist.Add("@vendor_size_add_ip", objvalid.OnlyValid(Insert[2].ToString()));
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_Vendor_Size");
        return str;
    }

    public string Update_master_Vendor_Size(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@vendor_size_name", objvalid.OnlyValid(Update[1].ToString()));
        mylist.Add("@vendor_size_mod_by", objvalid.OnlyValid(Update[2].ToString()));
        mylist.Add("@vendor_size_mod_ip", objvalid.OnlyValid(Update[3].ToString()));
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_Vendor_Size");
        return str;
    }

    public string Delete_master_Vendor_Size(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_size_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_vendor_size_List_byid");
        return str;
    }

    public DataSet Get_master_Vendor_Size(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllVendor_size");
        return ds;
    }

    public DataSet Get_master_Vendor_Size_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_size_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Vendor_Size_List_byid");
        return ds;
    }

    #endregion

    #region IMasters Vendor Status


    public string Insert_master_Vendor_Status(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_status_name", Insert[0].ToString());
        mylist.Add("@vendor_status_added_by", Insert[1].ToString());
        mylist.Add("@vendor_status_add_ip", Insert[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_Vendor_Status");
        return str;
    }

    public string Update_master_Vendor_Status(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@vendor_status_name", Update[1].ToString());
        mylist.Add("@vendor_status_mod_by", Update[2].ToString());
        mylist.Add("@vendor_status_mod_ip", Update[3].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_Vendor_Status");
        return str;
    }

    public string Delete_master_Vendor_Status(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_status_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_vendor_status_List_byid");
        return str;
    }

    public DataSet Get_master_Vendor_Status(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllVendor_Status");
        return ds;
    }

    public DataSet Get_master_Vendor_Status_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_status_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Vendor_Status_List_byid");
        return ds;
    }

    #endregion

    #region IMasters Bank Type


    public string Insert_master_Bank_Type(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@bank_ac_type_name", Insert[0].ToString());
        mylist.Add("@bank_ac_type_org_added_by", Insert[1].ToString());
        mylist.Add("@bank_ac_type_add_ip", Insert[1].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_bank_type");
        return str;
    }

    public string Update_master_Bank_Type(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@bank_ac_type_name", Update[1].ToString());
        mylist.Add("@bank_ac_type_org_mod_by", Update[2].ToString());
        mylist.Add("@bank_ac_type_mod_ip", Update[3].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_Bank_Type");
        return str;
    }

    public string Delete_master_Bank_Type(object[] Delete)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@bank_ac_type_id", Delete[0].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspdelete_Bank_Type_List_byid");
        return str;
    }

    public DataSet Get_master_Bank_Type(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_Allbank_type");
        return ds;
    }

    public DataSet Get_master_Bank_Type_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@bank_ac_type_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Banl_Type_List_byid");
        return ds;
    }

    #endregion

    #region IMasters Nature Of Business Members


    public string Insert_master_Nature_Of_Business(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendors_FOR", Insert[0].ToString());
        mylist.Add("@Vendors_IND", Insert[1].ToString());
        mylist.Add("@NB_name", Insert[2].ToString());
        mylist.Add("@NB_mod_by", Insert[3].ToString());
        mylist.Add("@NB_added_ip", Insert[4].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_nateure_of_business");
        return str;
    }

    public string Update_master_Nature_Of_Business(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@Vendors_FOR", Update[1].ToString());
        mylist.Add("@Vendors_IND", Update[2].ToString());
        mylist.Add("@NB_name", Update[3].ToString());
        mylist.Add("@NB_mod_by", Update[4].ToString());
        mylist.Add("@NB_mod_ip", Update[5].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_Nateure_of_business");
        return str;
    }

    public DataSet Get_master_Nature_Of_Business(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllNature_Of_Business");
        return ds;
    }

    public DataSet Get_master_Nature_Of_Business_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NB_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Nature_Of_Business_List_byid");
        return ds;
    }

    #endregion

    #region IMasters Industry Members

    public string Insert_master_Industry(object[] Insert)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Vendors_FOR", Insert[0].ToString());
        mylist.Add("@Vendors_IND", Insert[1].ToString());
        mylist.Add("@industry_type_name", Insert[2].ToString());
        mylist.Add("@industry_type_mod_by", Insert[3].ToString());
        mylist.Add("@industry_type_mod_ip", Insert[4].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_master_Industry_type");
        return str;
    }

    public string Update_master_Industry(object[] Update)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@id", Update[0].ToString());
        mylist.Add("@Vendors_FOR", Update[1].ToString());
        mylist.Add("@Vendors_IND", Update[2].ToString());
        mylist.Add("@industry_type_name", Update[3].ToString());
        mylist.Add("@industry_type_mod_by", Update[4].ToString());
        mylist.Add("@industry_type_mod_ip", Update[5].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_master_Industry_type");
        return str;
    }

    public DataSet Get_master_Industry(int row_start, int rows)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@PageIndex", row_start.ToString());
        mylist.Add("@PageSize", rows.ToString());
        ds = vendor.ExcuteDataSetProcwithParam_paging(mylist, "usp_get_master_AllIndustry_type");
        return ds;
    }

    public DataSet Get_master_Industry_byid(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@industry_type_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_Industry_List_byid");
        return ds;
    }

    #endregion
}
