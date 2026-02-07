using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for MessageModel
/// </summary>
///


public class MessageModel
{
    #region Comman Message

    public static string No_record_found = "No records founds.";
    public static string information_updated = "Information updated successfully.";
    public static string information_updated_next = "Information updated successfully, Please proceed to the next step.";
    public static string Contact_us = "Your Query has been forwarded successfully. We will get back to you soon.";
    //public static string save_message = "Your activation for Registration has created,Your application will be reviewed by MDL authorities and you will be notified about the status of your application through Email. Thank You!";
    public static string save_message = "Your Registration has completed successfully,Your application will be reviewed by MDL authorities and you will be notified about the status of your application through Email. Thank You!";
    #endregion

    #region login Page Messages

    //Registration Message
    public static string Reg_Email_sts = "This Email ID is already registered.";
    public static string Reg_Error = "Error In Process.";
    public static string Invalid_user = "Either the Username or Password is incorrect.";

    //Login Message

    public static string Login_delsts = "Your Account has been Deleted.";
    public static string Login_sts = "Your Account has been Blocked.";

    #endregion

    #region Activation Page
    public static string Valid_code = "Your account has been activated successfully. Please login with your Username i.e. Email ID & Password.";
    public static string Invalid_code = "The account has been already activated.";
    #endregion

    #region Registration Confirmation
    //public static string message_conf = "Dear User,<br /><br />Your Registration has completed successfully.<br /><br />An 'Activation link' is sent to you by Email.<br /><br />Please check your mail to activate and login to the account.<br /><br />Thank You !<br />";
    public static string message_conf = "Dear User,<br /><br />Your activation for Registration has created.<br /><br />An 'Activation link' is sent to you by Email.<br /><br />Please check your mail to activate and login to the account.<br /><br />Thank You !<br />";
    #endregion

    #region Original_documantation

    public static string File_upload_suc = "File Uploaded Successfully.";
    public static string File_Size = "Uploaded file size exceeds the maximum upload size.";
    public static string Invalid_file = "Invalid File Format.";
    public static string File_remove = "File Removed Successfully.";
    public static string Mandatory = "Please Upload All Mandatory Files.";
    public static string Add = "Your Original Documents Added Successfully.";
    public static string File_attached = "File Not Attached.";
    #endregion

    #region Master Messages

    #region Master bank_ac_type
    public static string bank_ac_type_Insert = "Bank Type Inserted Successfully.";
    public static string bank_ac_type_Update = "Bank Type Updated Successfully.";
    public static string bank_ac_type_Delete = "Bank Type Deleted Successfully.";
    public static string bank_ac_type_Exits = "Bank Type Alerady Exits.";
    #endregion

    #region Master City
    public static string City_Insert = "City Inserted Successfully.";
    public static string City_Update = "City Updated Successfully.";
    public static string City_Delete = "City Deleted Successfully.";
    public static string City_Exits = "City Alerady Exits.";
    #endregion

    #region Master Country
    public static string Country_Insert = "Country Inserted Successfully.";
    public static string Country_Update = "Country Updated Successfully.";
    public static string Country_Delete = "Country Deleted Successfully.";
    public static string Country_Exits = "Country Alerady Exits.";
    #endregion

    #region Master State
    public static string State_Insert = "State Inserted Successfully.";
    public static string State_Update = "State Updated Successfully.";
    public static string State_Delete = "State Deleted Successfully.";
    public static string State_Exits = "State Alerady Exits.";
    #endregion

    #region Master Contract Type
    public static string Contract_Type_Insert = "Contract Type Inserted Successfully.";
    public static string Contract_Type_Update = "Contract Type Updated Successfully.";
    public static string Contract_Type_Delete = "Contract Type Deleted Successfully.";
    public static string Contract_Type_Exits = "Contract Type Alerady Exits.";
    #endregion

    #region Master Industry Type
    public static string Industry_Type_Insert = "Industry Type Inserted Successfully.";
    public static string Industry_Type_Update = "Industry Type Updated Successfully.";
    public static string Industry_Type_Delete = "Industry Type Deleted Successfully.";
    public static string Industry_Type_Exits = "Industry Type Alerady Exits.";
    #endregion

    #region Master Nature of Business
    public static string Nature_of_Business_Insert = "Nature of Business Inserted Successfully.";
    public static string Nature_of_Business_Update = "Nature of Business Updates Successfully.";
    public static string Nature_of_Business_Delete = "Nature of Business Deleted Successfully.";
    public static string Nature_of_Business_Exits = "Nature of Business Alerady Exits.";
    #endregion

    #region Master Product
    public static string Product_Insert = "Product Type Inserted Successfully.";
    public static string Product_Update = "Product Type Updated Successfully.";
    public static string Product_Delete = "Product Type Deleted Successfully.";
    public static string Product_Exits = "Product Type Alerady Exits.";
    #endregion

    #region Master Vendor Size
    public static string Vendor_Size_Insert = "Vendor Size Inserted Successfully.";
    public static string Vendor_Size_Update = "Vendor Size Updated Successfully.";
    public static string Vendor_Size_Delete = "Vendor Size Deleted Successfully.";
    public static string Vendor_Size_Exits = "Vendor Size Alerady Exits.";
    #endregion

    #region Master Vendor Status
    public static string Vendor_Status_Insert = "Vendor Status Inserted Successfully.";
    public static string Vendor_Status_Update = "Vendor Status Updated Successfully.";
    public static string Vendor_Status_Delete = "Vendor Status Deleted Successfully.";
    public static string Vendor_Status_Exits = "Vendor Status Alerady Exits.";
    #endregion
    #endregion

    #region Forgot_Password
    public static string Success_msg = "Your login details has been sent on your email id.";
    public static string Error_msg = "Invalid email id";
    public static string Su_Err_msg = "If email id is valid, credential will be sent to registered email id";
    #endregion

    #region Change_Password
    public static string Change_Password_Success = "Password Changed Successfully.";
    public static string Change_Password_error = "Invalid password details.";
    public static string Password_History_msg = "Password must be different than last five password.";
    #endregion

    #region Exp_Date_Intimation
    public static string Exp_date_Intimation = "Your Vendor Registration is going to expire in next three months dated EXPDATE. Please contact the manager of MAZAGON DOCK LIMITED for renewal of your registration. You can find the contact details in 'Contact Us' menu.";

    public static string Exp_date = "Your Vendor Registration expired on EXPDATE. Please contact the manager of MAZAGON DOCK LIMITED for renewal of your registration. You can find the contact details in 'Contact Us' menu.";
    #endregion

    #region Vendor_ship_approval
    public static string vendor_ship_approval = "Congratulations! your Application for vendor registration with MDL has been approved.";

    public static string vendor_ship_completed = "Your vendor registration has completed suceesfully.Your application is under review of MDL authorities for approval or rejection.";

    public static string vendor_ship_reject = "Your application for vendor registration with MDL has been rejected by MDL authorities. Please check your mail for more details.";


    #endregion
}
