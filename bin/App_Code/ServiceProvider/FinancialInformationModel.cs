using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for FinancialInformationModel
/// </summary>
public class FinancialInformationModel : IFinancialInformation
{
    private static DataSet ds;
    public FinancialInformationModel()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string Update_Financial_Information(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", InsertData[0].ToString());
        mylist.Add("@vendor_foreign_Reg_PaidUP", InsertData[1].ToString());
        mylist.Add("@vendor_Reg_pan_no", InsertData[2].ToString());
        mylist.Add("@vendor_Reg_VAT", InsertData[3].ToString());
        mylist.Add("@vendor_Reg_CST", InsertData[4].ToString());
        mylist.Add("@vendor_Reg_Excise", InsertData[5].ToString());
        mylist.Add("@vendor_Reg_Service_Tax", InsertData[6].ToString());
        mylist.Add("@vendor_bank_name", InsertData[7].ToString());
        mylist.Add("@vendor_bank_branch", InsertData[8].ToString());
        mylist.Add("@vendor_bank_address", InsertData[9].ToString());
        mylist.Add("@vendor_bank_ph_no", InsertData[10].ToString());
        mylist.Add("@vendor_bank_Type_of_Account", InsertData[11].ToString());
        mylist.Add("@vendor_bank_AC_no", InsertData[12].ToString());
        mylist.Add("@vendor_bank_MICR_code", InsertData[13].ToString());
        mylist.Add("@vendor_bank_RTGS_no", InsertData[14].ToString());
        mylist.Add("@vendor_bank_NEFT_no", InsertData[15].ToString());
        mylist.Add("@vendor_bank_IFS_no", InsertData[16].ToString());
        mylist.Add("@vendor_annual_first_year", InsertData[17].ToString());
        mylist.Add("@vendor_annual_first_year_inr", InsertData[18].ToString());
        mylist.Add("@vendor_annual_second_year", InsertData[19].ToString());
        mylist.Add("@vendor_annual_second_year_inr", InsertData[20].ToString());
        mylist.Add("@vendor_annual_third_year", InsertData[21].ToString());
        mylist.Add("@vendor_annual_third_year_inr", InsertData[22].ToString());
        mylist.Add("@vendor_foreign_annual_first_year", InsertData[23].ToString());
        mylist.Add("@vendor_foreign_annual_first_year_US", InsertData[24].ToString());
        mylist.Add("@vendor_foreign_annual_second_year", InsertData[25].ToString());
        mylist.Add("@vendor_foreign_annual_second_year_US", InsertData[26].ToString());
        mylist.Add("@vendor_digital_sign_pkd_login", InsertData[27].ToString());
        mylist.Add("@vendor_digital_sign_serial_no", InsertData[28].ToString());
        mylist.Add("@vendor_digital_sign_pki_sign", InsertData[29].ToString());

        mylist.Add("@Vendor_Product_XMLDynamic", InsertData[30].ToString());
        mylist.Add("@Added_Ip", InsertData[31].ToString());

        mylist.Add("@Vendor_Loss_Incurred_Last_Three_Year_Status", InsertData[32].ToString());
        mylist.Add("@Vendor_Loss_Clarification", InsertData[33].ToString());
        mylist.Add("@Gross_Fixed_Asset", InsertData[34].ToString());
        mylist.Add("@GST_Number", InsertData[35].ToString());
        mylist.Add("@vendor_foreign_annual_third_year", InsertData[36].ToString());
        mylist.Add("@vendor_foreign_annual_third_year_US", InsertData[37].ToString());

        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "Update_Financial_information");
        return str;
    }


    public  DataSet GetFinancialInformation(int vid)
    {
        Dictionary<string, string> mylist1 = new Dictionary<string, string>();
        mylist1.Add("@vendor_id", vid.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist1, "Get_Financial_information");
        return ds;
    }

    // NEW MDL JOB PORTAL 2016


    public string Update_Vendor_ProductDeleteStatus(string Product_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Product_Id", Product_Id.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Update_Vendor_ProductDeleteStatus");
        return str;
    }
}
