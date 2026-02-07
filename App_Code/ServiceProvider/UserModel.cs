using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DataProvider;
using ServiceProvider;
using System.Data;
using MdlVendor;
/// <summary>
/// Summary description for UserModel
/// </summary>
public class UserModel : IUserModel
{

    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion

    public string InsertGuestBookDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Guest_Name", InsertData[0].ToString());
        mylist.Add("@Guest_Designation", InsertData[1].ToString());
        mylist.Add("@Guest_Organization", InsertData[2].ToString());
        mylist.Add("@Guest_Address", InsertData[3].ToString());
        mylist.Add("@Guest_City", InsertData[4].ToString());
        mylist.Add("@Guest_EmailID", InsertData[5].ToString());
        mylist.Add("@Guest_Comments", InsertData[6].ToString());
        mylist.Add("@Added_IP", InsertData[7].ToString());

        mylist.Add("@Website", InsertData[8].ToString());
        mylist.Add("@OnlineRecruit", InsertData[9].ToString());
        mylist.Add("@VenderRegistration", InsertData[10].ToString());
        mylist.Add("@EProcurement", InsertData[11].ToString());
        mylist.Add("@OnlineBillStatus", InsertData[12].ToString());
        mylist.Add("@BalanceConfirmation", InsertData[13].ToString());
        mylist.Add("@SuggestionsForImprovement", InsertData[14].ToString());
        mylist.Add("@HighlySatisfied", InsertData[15].ToString());
        mylist.Add("@Dissatisfied", InsertData[16].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertGuestBookDetails");
        return str;
    }

    public string InsertEnquiryDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Name", InsertData[0].ToString());
        mylist.Add("@Designation", InsertData[1].ToString());
        mylist.Add("@Organization", InsertData[2].ToString());
        mylist.Add("@EmailID", InsertData[3].ToString());
        mylist.Add("@Postal_Address", InsertData[4].ToString());
        mylist.Add("@Contact_No", InsertData[5].ToString());
        mylist.Add("@Fax_No", InsertData[6].ToString());
        mylist.Add("@Queries_Regarding", InsertData[7].ToString());
        mylist.Add("@Queries", InsertData[8].ToString());
        mylist.Add("@Added_IP", InsertData[9].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertEnquiryDetails");
        return str;
    }

    public DataSet GetCountries()
    {
        ds = DAL.ExecDataSet("usp_GetCountries");
        return ds;
    }

    public DataSet GetStatesByCountriesID(string Country_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Country_id", Country_id.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetStatesByCountriesID");
        return ds;

    }

    public DataSet GetCitiesByStateID(string State_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@State_id", State_id.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetCitiesByStateID");
        return ds;

    }

    public string InsertGrievanceDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Grievance_Name", InsertData[0].ToString());
        mylist.Add("@Grievance_EmailID", InsertData[1].ToString());
        mylist.Add("@Grievance_Designation", InsertData[2].ToString());
        mylist.Add("@Grievance_Organization", InsertData[3].ToString());
        mylist.Add("@Grievance_Address", InsertData[4].ToString());
        mylist.Add("@Grievance_City", InsertData[5].ToString());
        mylist.Add("@Grievance_PIN_Code", InsertData[6].ToString());
        mylist.Add("@Grievance_Country", InsertData[7].ToString());
        mylist.Add("@Grievance_Telephone_No1", InsertData[8].ToString());
        mylist.Add("@Grievance_Telephone_No2", InsertData[9].ToString());
        mylist.Add("@Grievance_Fax_No", InsertData[10].ToString());
        mylist.Add("@Grievance", InsertData[11].ToString());
        mylist.Add("@Added_IP", InsertData[12].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertGrievanceDetails");
        return str;
    }


    #region IUser Members Registration

    public string Registration_insert(object[] Insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_company_name", Insertdata[0].ToString());
        mylist.Add("@login_vendor_nature_of_business", Insertdata[1].ToString());
        mylist.Add("@login_vendor_type", Insertdata[2].ToString());
        mylist.Add("@login_Industry_type", Insertdata[3].ToString());
        mylist.Add("@login_vendor_verification_code", Insertdata[4].ToString());
        mylist.Add("@login_user_name", Insertdata[5].ToString());
        mylist.Add("@login_password", Insertdata[6].ToString());
        mylist.Add("@login_user_cat", Insertdata[7].ToString());
        mylist.Add("@vendor_reg_date", Insertdata[8].ToString());
        mylist.Add("@vendor_exp_date", Insertdata[9].ToString());
        mylist.Add("@Vendor_DPSU_Status", Insertdata[10].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_User_Registration");
        return str;
    }

    public DataSet Nature_of_Business()
    {
        ds = vendor.ExecDataSet("usp_Registration_Nature_Business");
        return ds;

    }

    public DataSet Industry_Type()
    {
        ds = vendor.ExecDataSet("usp_Registration_Industry_Type");
        return ds;
    }

    public DataSet Send_activationcode(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSend_activationcode");
        return ds;
    }

    #endregion

    #region IUser Acivation Code


    public DataSet Acivation_Check(string code)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_verification_code", code.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspCheck_Acivation_Code");
        return ds;
    }

    #endregion

    #region IUser Members Login

    public DataSet Getlogin(string Username, string Password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_user_name", Username);
        mylist.Add("@login_password", Password);
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGetlogin_userdatails");
        return ds;
    }

    public string Update_login(object[] Insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", Insertdata[0].ToString());
        mylist.Add("@login_date", Insertdata[1].ToString());
        mylist.Add("@login_count", Insertdata[2].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "Update_login_details");
        return str;
    }

    public DataSet GetloginForRenewal(string Vendor_Code, string login_user_name, string login_Password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_code", Vendor_Code);
        mylist.Add("@login_user_name", login_user_name);
        mylist.Add("@login_Password", login_Password);
        //ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGetlogin_userdetailsForRenewal");
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "usp_GetloginForRenewal");

        return ds;
    }

    #endregion

    #region IUser ErrorLog


    public string InsertErrorLog(string error)
    {
        {
            Dictionary<string, string> mylist = new Dictionary<string, string>();
            mylist.Add("@Error_description", error);
            string ss = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_InsertErrorLog");
            return ss.ToString();
        }
    }

    #endregion

    #region IUser organization_information

    public string Update_organization_information(object[] Update_info)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_type_id", Update_info[0].ToString());
        mylist.Add("@vendor_name_of_directors", Update_info[1].ToString());
        mylist.Add("@vendor_date_of_commencement", Update_info[2].ToString());
        mylist.Add("@vendor_foreign_Names_of_Proprietors", Update_info[3].ToString());
        mylist.Add("@vendor_foreign_Names_of_Partners", Update_info[4].ToString());
        mylist.Add("@vendor_foreign_company_reg_with", Update_info[5].ToString());
        mylist.Add("@vendor_foreign_Indian_Representative", Update_info[6].ToString());
        mylist.Add("@vendor_Items_of_manufacture", Update_info[7].ToString());
        mylist.Add("@vendor_service", Update_info[8].ToString());
        mylist.Add("@vendor_Factory_address", Update_info[9].ToString());
        mylist.Add("@vendor_Factory_State", Update_info[10].ToString());
        mylist.Add("@vendor_Factory_Contact_person", Update_info[11].ToString());
        mylist.Add("@vendor_Factory_emailid", Update_info[12].ToString());
        mylist.Add("@vendor_Factory_ph_no", Update_info[13].ToString());
        mylist.Add("@vendor_Factory_City", Update_info[14].ToString());
        mylist.Add("@vendor_Factory_pin_code", Update_info[15].ToString());
        mylist.Add("@vendor_Factory_Desg", Update_info[16].ToString());
        mylist.Add("@vendor_Factory_fax_no", Update_info[17].ToString());
        mylist.Add("@vendor_Reg_Office_address", Update_info[18].ToString());
        mylist.Add("@vendor_Reg_Office_state", Update_info[19].ToString());
        mylist.Add("@vendor_Reg_Office_Contact_person", Update_info[20].ToString());
        mylist.Add("@vendor_Reg_Office_emailid", Update_info[21].ToString());
        mylist.Add("@vendor_Reg_Office_ph_no", Update_info[22].ToString());
        mylist.Add("@vendor_Reg_Office_city", Update_info[23].ToString());
        mylist.Add("@vendor_Reg_Office_pin_code", Update_info[24].ToString());
        mylist.Add("@vendor_Reg_Office_Desg", Update_info[25].ToString());
        mylist.Add("@vendor_Reg_Office_fax_no", Update_info[26].ToString());
        mylist.Add("@vendor_Sales_Office_address", Update_info[27].ToString());
        mylist.Add("@vendor_Sales_Office_state", Update_info[28].ToString());
        mylist.Add("@vendor_Sales_Office_Contact_person", Update_info[29].ToString());
        mylist.Add("@vendor_Sales_Office_emailid", Update_info[30].ToString());
        mylist.Add("@vendor_Sales_Office_ph_no", Update_info[31].ToString());
        mylist.Add("@vendor_Sales_Office_city", Update_info[32].ToString());
        mylist.Add("@vendor_Sales_Office_pin_code", Update_info[33].ToString());
        mylist.Add("@vendor_Sales_Office_Desg", Update_info[34].ToString());
        mylist.Add("@vendor_Sales_Office_fax_no", Update_info[35].ToString());
        mylist.Add("@vendor_GoDown_address", Update_info[36].ToString());
        mylist.Add("@vendor_GoDown_state", Update_info[37].ToString());
        mylist.Add("@vendor_GoDown_Contact_person", Update_info[38].ToString());
        mylist.Add("@vendor_GoDown_emailid", Update_info[39].ToString());
        mylist.Add("@vendor_GoDown_ph_no", Update_info[40].ToString());
        mylist.Add("@vendor_GoDown_city", Update_info[41].ToString());
        mylist.Add("@vendor_GoDown_pin_code", Update_info[42].ToString());
        mylist.Add("@vendor_GoDown_Desg", Update_info[43].ToString());
        mylist.Add("@vendor_GoDown_fax_no", Update_info[44].ToString());
        mylist.Add("@vendor_foregin_Agencies_name", Update_info[45].ToString());
        mylist.Add("@vendor_foregin_Agencies_state", Update_info[46].ToString());
        mylist.Add("@vendor_foregin_Agencies_contact_person", Update_info[47].ToString());
        mylist.Add("@vendor_foregin_Agencies_phone_no", Update_info[48].ToString());
        mylist.Add("@vendor_foregin_Agencies_city", Update_info[49].ToString());
        mylist.Add("@vencor_foregin_Agencies_pincode", Update_info[50].ToString());
        mylist.Add("@vendor_foregin_Agencies_designation", Update_info[51].ToString());
        mylist.Add("@vendor_foregin_Agencies_faxno", Update_info[52].ToString());
        mylist.Add("@vendor_foregin_Agencies_email_id", Update_info[53].ToString());
        mylist.Add("@vendor_foreign_Factory_country", Update_info[54].ToString());
        mylist.Add("@vendor_foreign_Reg_Office_country", Update_info[55].ToString());
        mylist.Add("@vendor_foreign_sales_Office_country", Update_info[56].ToString());
        mylist.Add("@vendor_foreign_GoDown_country", Update_info[57].ToString());
        mylist.Add("@vendor_foregin_Agencies_country", Update_info[58].ToString());
        mylist.Add("@vendor_mod_ip", Update_info[59].ToString());
        mylist.Add("@vendor_org_added_by", Update_info[60].ToString());

        //new
        mylist.Add("@MSME_Status", Update_info[61].ToString());
        mylist.Add("@MSME_category", Update_info[62].ToString());
        mylist.Add("@OwnerSCST_Status", Update_info[63].ToString());
        mylist.Add("@Vendor_DPSU_Status", Update_info[64].ToString());
        mylist.Add("@Renewal_Status", Update_info[65].ToString());
        mylist.Add("@login_Industry_type", Update_info[66].ToString());

        mylist.Add("@vendor_Factory_mobile_no", Update_info[67].ToString());
        mylist.Add("@vendor_Reg_Office_mobile_no", Update_info[68].ToString());
        mylist.Add("@vendor_Sales_Office_mobile_no", Update_info[69].ToString());
        mylist.Add("@vendor_GoDown_mobile_no", Update_info[70].ToString());
        mylist.Add("@vendor_foregin_Agencies_mobile_no", Update_info[71].ToString());
        mylist.Add("@IsAddressSame", Update_info[72].ToString());
        mylist.Add("@Vendor_office_OtherCity", Update_info[73].ToString());
        mylist.Add("@Vendor_Factory_OtherCity", Update_info[74].ToString());
        mylist.Add("@Vendor_Sales_Office_OtherCity", Update_info[75].ToString());
        mylist.Add("@Vendor_warehouse_OtherCity", Update_info[76].ToString());
        mylist.Add("@Vendor_Sales_Services_OtherCity", Update_info[77].ToString());

        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_organization_information");
        return str;

    }

    public DataSet Get_India_country_id()
    {
        ds = vendor.ExecDataSet("Get_India_counrty_id");
        return ds;
    }

    public DataSet Get_County()
    {
        ds = vendor.ExecDataSet("uspSearchtbl_Country_List");
        return ds;
    }

    public DataSet Get_State(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@state_country_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "Get_State_byCountryid");
        return ds;
    }

    public DataSet Get_City(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@city_state_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspSearchtbl_City_List");
        return ds;
    }

    public DataSet Get_Firm_Registered_Major()
    {
        ds = vendor.ExecDataSet("uspGet_Firm_Registered_Major");
        return ds;
    }

    public DataSet Items_of_manufacture_Sought()
    {
        ds = vendor.ExecDataSet("uspItems_of_manufacture_Sought");
        return ds;
    }

    public DataSet Service_registration_sought()
    {
        ds = vendor.ExecDataSet("uspService_registration_sought");
        return ds;
    }

    public DataSet Get_userdetails_after_login(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGet_userdetails_after_login");
        return ds;
    }

    public DataSet Get_organization_information(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_type_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGet_userdetails_organization_info");
        return ds;
    }

    public DataSet Get_organization_information_by_vendor_id(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "Get_Organization_information");
        return ds;
    }
    #endregion

    #region IUserRegistrationStatus

    public string Update_vendor_Reg_Status(object[] Update_info)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", Update_info[0].ToString());

        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_get_vendor_reg_status");
        return str;
    }

    #endregion

    #region IUser Members


    public DataSet Get_Firm_Registered_Major_foregin()
    {
        ds = vendor.ExecDataSet("uspGet_Firm_Registered_Major_foregin");
        return ds;
    }

    #endregion


    public string InsertVigilanceDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Name", InsertData[0].ToString());
        mylist.Add("@Designation", InsertData[1].ToString());
        mylist.Add("@Organization", InsertData[2].ToString());
        mylist.Add("@EmailID", InsertData[3].ToString());
        mylist.Add("@Postal_Address", InsertData[4].ToString());
        mylist.Add("@Contact_No", InsertData[5].ToString());
        mylist.Add("@Fax_No", InsertData[6].ToString());
        mylist.Add("@Complaint_Details", InsertData[7].ToString());
        mylist.Add("@Added_IP", InsertData[8].ToString());
        mylist.Add("@Complaint_File", InsertData[9].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertVigilanceDetails");
        return str;
    }

    #region Verdor Verification Process

    public DataSet GetVenderVerificationStatus(int id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", id.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGetVenderVerificationStatus");
        return ds;
    }

    public DataSet GetVenderVerificationDiscrepancies(int id, int Disc_ID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", id.ToString());
        mylist.Add("@Disc_ID", Disc_ID.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspVenderVerificationDiscrepancies");
        return ds;
    }

    public string UpdateVendorAppoinmentDate(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", Data[0].ToString());
        mylist.Add("@Appointment_Date", Data[1].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateVendorAppoinmentDate");
        return str;
    }

    public string UpdateVendorVerificationStatus(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", UpdateData[0].ToString());
        mylist.Add("@VerificationStage", UpdateData[1].ToString());
        mylist.Add("@Verification_By", UpdateData[2].ToString());
        mylist.Add("@Verification_IP", UpdateData[3].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateVendorVerificationStatus");
        return str;
    }

    public string InsertVendorVerificationDiscrepancy(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", InsertData[0].ToString());
        mylist.Add("@Disc_ID", InsertData[1].ToString());
        mylist.Add("@Discrepancy_Desc", InsertData[2].ToString());
        mylist.Add("@Added_IP", InsertData[3].ToString());
        mylist.Add("@Added_By", InsertData[4].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertVendorVerificationDiscrepancy");
        return str;
    }

    public DataSet GetVendorCountByAppointmentDate(string Appointment_Date)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Appointment_Date", Appointment_Date.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGetVendorCountByAppointmentDate");
        return ds;
    }

    public DataSet CheckvendorCodeExists(string vendor_code)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_code", vendor_code.ToString());
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspCheckvendorCodeExists");
        return ds;
    }

    public string UpdateVendorCode_ExpiryDate(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", Data[0].ToString());
        mylist.Add("@vendor_code", Data[1].ToString());
        mylist.Add("@vendor_exp_date", Data[2].ToString());
        mylist.Add("@Certificate_Ref_No", Data[3].ToString());
        mylist.Add("@Renew_Vendor_sts", Data[4].ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateVendorCode_ExpiryDate");
        return str;
    }

    #endregion

    public string Update_Renewal_Status_Null(int Vendor_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", Vendor_Id.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "Usp_Update_Renewal_Status_Null");
        return str;
    }
    public string Update_Financial_status(string vendor_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@vendor_id", vendor_id.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "Usp_Update_Financial_status");
        return str;
    }

    //new
    public DataSet Getlogin_Vendor_Info(string Username, string Password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_user_name", Username);
        mylist.Add("@login_password", Password);
        ds = vendor.ExcuteDataSetProcwithParam(mylist, "uspGetlogin_Vendor_Info");
        return ds;
    }

    public string Lock_Vendor(string attempts, string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Lock_Vendor");
        return str;
    }

    public string SetCountOf_Vendor_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_SetCountOf_Vendor_Attempt");
        return str;
    }

    public string Initialise_Vendor_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_Initialise_Vendor_Count");
        return str;
    }
    //Added by sagar discripancy
    public string UpdateVendor_Discrepancy_Status(string login_vendor_id, string Discrepancy_PhaseID)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@login_vendor_id", login_vendor_id.ToString());
        mylist.Add("@Discrepancy_PhaseID", Discrepancy_PhaseID.ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateVendor_Discrepancy_Status");
        return str;
    }
    //

}