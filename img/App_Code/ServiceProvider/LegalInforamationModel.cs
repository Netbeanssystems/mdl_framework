using System.Data;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for LegalInforamationModel
/// </summary>
public class LegalInforamationModel : ILegalInforamationModel
{
    private static DataSet ds;
	public LegalInforamationModel()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public void GetState(int id, DropDownList ddl)
    {
        vendor.fillDropdown(ddl, "SELECT state_id,state_name FROM dbo.tbl_state where  state_del_sts='N' and state_status='APP' and state_country_id= " + id + " order by state_name");
    }


    public void GetCity(int country_id,int state_id, DropDownList ddl)
    {
        vendor.fillDropdown(ddl, "SELECT city_id,city_name FROM dbo.tbl_city where  city_del_sts='N' and city_status='APP' and city_country_id= " + country_id + "and city_state_id=" + state_id + " order by city_name");
    }


    public void GetCompanyRegWith( DropDownList ddl)
    {
        vendor.fillDropdown(ddl, "select Company_reg_with_id,Company_reg_with_name from dbo.tbl_company_reg_with where Company_reg_with_del_sts='N' and Company_reg_with_status='APP' order by Company_reg_with_name");
    }

    public void GetBankAccountType( DropDownList ddl)
    {
        vendor.fillDropdown(ddl, "SELECT bank_ac_type_id,bank_ac_type_name FROM dbo.tbl_bank_ac_type   where bank_ac_type_del_sts='N' and bank_ac_type_status='APP'  order by bank_ac_type_name");
    }
    public string Update_Legal_Information(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", InsertData[0].ToString());
        mylist.Add("@vendor_auth_distributor_name", InsertData[1].ToString());
        mylist.Add("@vendor_auth_distributor_state", InsertData[2].ToString());
        mylist.Add("@vendor_auth_distributor_contact_person", InsertData[3].ToString());
        mylist.Add("@vendor_auth_distributor_email", InsertData[4].ToString());
        mylist.Add("@vendor_auth_distributor_ph_no", InsertData[5].ToString());
        mylist.Add("@vendor_auth_distributor_city", InsertData[6].ToString());
        mylist.Add("@vendor_auth_distributor_pin_code", InsertData[7].ToString());
        mylist.Add("@vendor_auth_distributor_Desg", InsertData[8].ToString());
        mylist.Add("@vendor_auth_distributor_fax_no", InsertData[9].ToString());
        mylist.Add("@vendor_associated_name", InsertData[10].ToString());
        mylist.Add("@vendor_associated_state", InsertData[11].ToString());
        mylist.Add("@vendor_associated_contact_person", InsertData[12].ToString());
        mylist.Add("@vendor_associated_email", InsertData[13].ToString());
        mylist.Add("@vendor_associated_ph_no", InsertData[14].ToString());
        mylist.Add("@vendor_associated_city", InsertData[15].ToString());
        mylist.Add("@vendor_associated_pin_code", InsertData[16].ToString());
        mylist.Add("@vendor_associated_Desg", InsertData[17].ToString());
        mylist.Add("@vendor_associated_fax_no", InsertData[18].ToString());
        mylist.Add("@vendor_company_Registered_with", InsertData[19].ToString());
        mylist.Add("@vendor_company_Factory_License", InsertData[20].ToString());
        mylist.Add("@vendor_company_shop_certificate", InsertData[21].ToString());
        mylist.Add("@vendor_company_labor_certificate", InsertData[22].ToString());
        mylist.Add("@vendor_company_Drug_License", InsertData[23].ToString());
        mylist.Add("@vendor_company_PWD_License", InsertData[24].ToString());
        mylist.Add("@vendor_company_Inspectorate_of_Boiler", InsertData[25].ToString());
        mylist.Add("@vendor_company_Inspectorate_of_explosive", InsertData[26].ToString());
        mylist.Add("@vendor_company_list_of_plant", InsertData[27].ToString());
        mylist.Add("@vendor_company_Transport_Facilities", InsertData[28].ToString());
        mylist.Add("@vendor_auth_distributor_address", InsertData[29].ToString());
        mylist.Add("@vendor_associated_address", InsertData[30].ToString());

        mylist.Add("@vendor_auth_distributor_mobile_no", InsertData[31].ToString());
        mylist.Add("@vendor_associated_mobile_no", InsertData[32].ToString());
        mylist.Add("@vendor_auth_distributor_OtherCity", InsertData[33].ToString());
        mylist.Add("@vendor_associated_OtherCity", InsertData[34].ToString());


        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "Update_Legal_information");
        return str;
    }



    public string Get_Nature_Of_Business_By_Vendor_Id(string vid)
    {
        string msg = string.Empty;
        Dictionary<string, string> myList = new Dictionary<string, string>();
        myList.Add("@login_vendor_id", vid.ToString());
        msg = vendor.ExcuteNonQueryProcwithParam(myList, "usp_Get_Nature_Of_Business_By_Vendor_Id");
        return msg;
    }


    public DataSet GetLegalInformation(int vid)
    {
        Dictionary<string, string> mylist1 = new Dictionary<string, string>();
        mylist1.Add("@vendor_id", vid.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist1, "Get_Legal_information");
        return ds;
    }

    public DataSet GetLegalInformation_View(int vid)
    {
        Dictionary<string, string> mylist1 = new Dictionary<string, string>();
        mylist1.Add("@vendor_id", vid.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist1, "Get_Legal_information_View");
        return ds;
    }

}
