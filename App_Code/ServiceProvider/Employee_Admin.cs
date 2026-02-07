using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for Employee_Admin
/// </summary>
public class Employee_Admin :IEmployee_AdminLogin
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public Employee_Admin()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region Admin Login
    public DataSet Employee_Get_Admin_Login_Info(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_employee_Get_Admin_Login_Info");
        return ds;
    }

    public DataSet Employee_Get_Admin_Login_Detail(string username, string password)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        mylist.Add("@password", password.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_Get_Admin_Login_Detail");
        return ds;
    }

    public string Employee_Updatetbl_login(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Login_count", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Updatetbl_login");
        return str;
    }

    public string Employee_Initialise_Admin_Count(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Initialise_Admin_Count");
        return str;
    }

    public string Employee_Lock_Admin(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Lock_Admin");
        return str;
    }

    public string Employee_SetCountOf_Admin_Attempt(string attempts, string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@attempts", attempts.ToString());
        mylist.Add("@username", username.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_SetCountOf_Admin_Attempt");
        return str;
    }

    public string Employee_Admin_checklogin(string loginId, string loginstatus)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", loginId.ToString());
        mylist.Add("@loginstatus", loginstatus.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Admin_checklogin");
        return str;
    }

    public string Employee_Admin_GetloginStatus(string Username, string Password_login)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Username", Username.ToString());
        mylist.Add("@Password_login", Password_login.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Admin_GetloginStatus");
        return str;
    }
    #endregion

    #region Employee_List
    public DataSet GetEmployeeDetailsByWhereClause(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeeDetailsByWhereClause");
        return ds;
    }


//added by rohit  GetEmployeeDetailsByWhereClausesnew
   public DataSet GetEmployeeDetailsByWhereClausesnew(string Where1, string tpwdhashed, string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where1", Where1.ToString());
        mylist.Add("@Where", Where.ToString());
        mylist.Add("@TPwd", tpwdhashed.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeeDetailsByWhereClause");
        return ds;
    }
    public string Employee_updatePostJob_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@reg_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_update_AppBlkDelSts_ids");
        return str;
    }
    #endregion

    #region CreateEmployee
    public string InsertEmployeeDetails(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@salutation", insertdata[0].ToString());
        mylist.Add("@first_name", insertdata[1].ToString());
        mylist.Add("@middle_name", insertdata[2].ToString());
        mylist.Add("@last_name", insertdata[3].ToString());
        mylist.Add("@mobile_no", insertdata[4].ToString());
        mylist.Add("@alternate_mobile_no", insertdata[5].ToString());
        mylist.Add("@primary_email", insertdata[6].ToString());
        mylist.Add("@alternate_email", insertdata[7].ToString());
        mylist.Add("@date_of_birth", insertdata[8].ToString());
        mylist.Add("@date_of_retirement", insertdata[9].ToString());
        mylist.Add("@Employee_Id", insertdata[10].ToString());
        mylist.Add("@Employee_Password", insertdata[11].ToString());
        mylist.Add("@Id", insertdata[12].ToString());
        mylist.Add("@Added_Ip", insertdata[13].ToString());  

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Insert_Details");
        return str;
    }

    public string Insert_Employee_Details_bulk_upload_excel(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@salutation", insertdata[0].ToString());
        mylist.Add("@first_name", insertdata[1].ToString());
        mylist.Add("@middle_name", insertdata[2].ToString());
        mylist.Add("@last_name", insertdata[3].ToString());
        mylist.Add("@mobile_no", insertdata[4].ToString());
        mylist.Add("@alternate_mobile_no", insertdata[5].ToString());
        mylist.Add("@primary_email", insertdata[6].ToString());
        mylist.Add("@alternate_email", insertdata[7].ToString());
        mylist.Add("@date_of_birth", insertdata[8].ToString());
        mylist.Add("@date_of_retirement", insertdata[9].ToString());
        mylist.Add("@Employee_Id", insertdata[10].ToString());
        mylist.Add("@Employee_Password", insertdata[11].ToString());        
        mylist.Add("@Added_Ip", insertdata[12].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Employee_Details_bulk_upload_excel");
        return str;
    }
    #endregion

    #region Change Password
    public string Employee_UpdateLogin_ChagePassword(object[] UpdatePassword)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", UpdatePassword[0].ToString());
        mylist.Add("@OldPassword", UpdatePassword[1].ToString());
        mylist.Add("@NewPassword", UpdatePassword[2].ToString());
        mylist.Add("@Added_ip", UpdatePassword[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_UpdateLogin_ChagePassword");
        return str;
    }
    #endregion

    #region Form16
    // Form 16
    public string Employee_Insert_Online_Form16(string Financial_Year_Folder_Name)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Financial_Year_Folder_Name", Financial_Year_Folder_Name);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Employee_Form16");
        return str;
    }

    public DataSet Get_Employee_Form16_Folder_Name()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_Get_Employee_Form16");
        return ds;
    }

    public string Employee_Delete_Form16_Files(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Delete_Form16_Files");
        return str;
    }

    public DataSet Get_Employee_Form16_List(string username)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", username.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Get_Employee_Form16_List");
        return ds;
    }

    #endregion

    #region Employee Payslip 
    public string EmployeePayslipInsertUpdate(DataTable dt)
    {
        Dictionary<string, object> mylist = new Dictionary<string, object>();
        mylist.Add("@Payslip_File_Details", dt);
        return objDal.ExcuteNonQueryProcwithParamForTable(mylist, "usp_Employee_Payslip_File_Details_InsertUpdate");
    }

    public DataSet GetEmployeePayslipDetailsByWhereClause(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Month", Data[0].ToString());
        mylist.Add("@Year", Data[1].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetPayslipDetailsByWhereClause");
        return ds;
    }

    public DataSet GetEmployeePayslipDetailsListByWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeePayslipDetailsListByWhereClause");
        return ds;
    }

    public string EmployeePayslipDelete(string Salary_File_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Salary_File_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Payslip_File_Details_Delete");
        return str;
    }
    #endregion

    #region Employee PF 
    public string EmployeePFInsertUpdate(DataTable dt)
    {
        Dictionary<string, object> mylist = new Dictionary<string, object>();
        mylist.Add("@PF_File_Details", dt);
        return objDal.ExcuteNonQueryProcwithParamForTable(mylist, "usp_Employee_PF_File_Details_InsertUpdate");
    }

    public DataSet GetEmployeePFDetailsByWhereClause(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Year", Data[0].ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetPFDetailsByWhereClause");
        return ds;
    }

    public DataSet GetEmployeePFDetailsListByWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeePFDetailsListByWhereClause");
        return ds;
    }

    public string EmployeePFDelete(string PF_File_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", PF_File_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_PF_File_Details_Delete");
        return str;
    }
    #endregion

    #region Procedure
    public string InsertProcedure(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@ProcedureContent", insertdata[0].ToString());
        mylist.Add("@FileName", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        mylist.Add("@Procedure_Id", insertdata[3].ToString());
        //mylist.Add("@FromDate", insertdata[4].ToString());
        //mylist.Add("@ToDate", insertdata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Procedure_File_InsertUpdate");
        return str;
    }
    public DataSet GetProcedureDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUploadProcedure_Details");
        return ds;
    }

    public string Procedure_Status(string Procedure_Ids, string Status)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Procedure_Ids.ToString());
        mylist.Add("@Status", Status);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Procedure_status_DeleteBlock");
        return str;
    }

    public DataSet GetUploadProcedureById(string Procedure_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Procedure_Id", Procedure_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUploadProcedureById");
        return ds;
    }
    #endregion

    #region Circular
    public string InsertCircular(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@CircularContent", insertdata[0].ToString());
        mylist.Add("@FileName", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        mylist.Add("@Circular_Id", insertdata[3].ToString());
        //mylist.Add("@FromDate", insertdata[4].ToString());
        //mylist.Add("@ToDate", insertdata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Circular_File_InsertUpdate");
        return str;
    }
    public DataSet GetCircularDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUploadCircular_Details");
        return ds;
    }

    public string Circular_Status(string Circular_Ids, string Status)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Circular_Ids.ToString());
        mylist.Add("@Status", Status);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Circular_status_DeleteBlock");
        return str;
    }

    public DataSet GetUploadCircularById(string Circular_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Circular_Id", Circular_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUploadCircularById");
        return ds;
    }
    #endregion

    #region Pension Details
    public DataSet Employee_Bind_PensionAgencyList()
    {
        ds = objDal.getDataSet("dbo_mdl.usp_Employee_GetPensionAgencyList");
        return ds;
    }

    public DataSet GetPensionAgencybyID(int Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetPensionAgencybyID");
        return ds;
    }

    public string UpdatePensionAgency(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", insertdata[0].ToString());
        mylist.Add("@Agency_name", insertdata[1].ToString());
        mylist.Add("@Added_by", insertdata[2].ToString());
        mylist.Add("@Added_IP", insertdata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_UpdatePensionAgency");
        return str;
    }

    public string Employee_UpdateAgency_AppBlkDel_Data(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", insertdata[0].ToString());
        mylist.Add("@Status", insertdata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_UpdateAgency_AppBlkDel_Data");
        return str;
    }

    public string InsertEmployeePensionDetails(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Emp_PNO", insertdata[0].ToString());
        mylist.Add("@Agency_Name", insertdata[1].ToString());
        mylist.Add("@Policy_number", insertdata[2].ToString());
        mylist.Add("@CustromerId", insertdata[3].ToString());
        mylist.Add("@JoiningDate", insertdata[4].ToString());
        mylist.Add("@OpeningBalance", insertdata[5].ToString());
        mylist.Add("@Contribution", insertdata[6].ToString());
        mylist.Add("@Interest", insertdata[7].ToString());
        mylist.Add("@Claims_Adj", insertdata[8].ToString());
        mylist.Add("@FMCharges", insertdata[9].ToString());
        mylist.Add("@GST", insertdata[10].ToString());
        mylist.Add("@ClosingBalance", insertdata[11].ToString());
        mylist.Add("@Added_Ip", insertdata[12].ToString());       

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Insert_PensionDetails");
        return str;
    }

    public string UpdateEmployeePensionDetails(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Emp_PNO", insertdata[0].ToString());
        mylist.Add("@Agency_Name", insertdata[1].ToString());
        mylist.Add("@Policy_number", insertdata[2].ToString());
        mylist.Add("@CustromerId", insertdata[3].ToString());
        mylist.Add("@JoiningDate", insertdata[4].ToString());
        mylist.Add("@OpeningBalance", insertdata[5].ToString());
        mylist.Add("@Contribution", insertdata[6].ToString());
        mylist.Add("@Interest", insertdata[7].ToString());
        mylist.Add("@Claims_Adj", insertdata[8].ToString());
        mylist.Add("@FMCharges", insertdata[9].ToString());
        mylist.Add("@GST", insertdata[10].ToString());
        mylist.Add("@ClosingBalance", insertdata[11].ToString());
        mylist.Add("@Added_Ip", insertdata[12].ToString());
        mylist.Add("@Id", insertdata[13].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Update_PensionDetails");
        return str;
    }

    public string Insert_Employee_PensionDetails_bulk_upload_excel(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Emp_PNO", insertdata[0].ToString());
        mylist.Add("@Agency_Name", insertdata[1].ToString());
        mylist.Add("@Policy_number", insertdata[2].ToString());
        mylist.Add("@CustromerId", insertdata[3].ToString());
        mylist.Add("@JoiningDate", insertdata[4].ToString());
        mylist.Add("@OpeningBalance", insertdata[5].ToString());
        mylist.Add("@Contribution", insertdata[6].ToString());
        mylist.Add("@Interest", insertdata[7].ToString());
        mylist.Add("@Claims_Adj", insertdata[8].ToString());
        mylist.Add("@FMCharges", insertdata[9].ToString());
        mylist.Add("@GST", insertdata[10].ToString());
        mylist.Add("@ClosingBalance", insertdata[11].ToString());
        mylist.Add("@Added_Ip", insertdata[12].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Employee_PensionDetails_bulk_upload_excel");
        return str;
    }

    public DataSet GetEmployeePensionDetailsByWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeePensionDetailsByWhereClause");
        return ds;
    }
    public string Employee_Delete_PensionDetails(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Delete_PensionDetails");
        return str;
    }

    #endregion

    #region Leave Balance
    public DataSet Employee_Bind_LeavetypeList()
    {
        ds = objDal.getDataSet("dbo_mdl.usp_Employee_GetLeavetypeList");
        return ds;
    }

    public string UpdateLeavetype(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", insertdata[0].ToString());
        mylist.Add("@Leave_type", insertdata[1].ToString());
        mylist.Add("@Added_by", insertdata[2].ToString());
        mylist.Add("@Added_IP", insertdata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_UpdateLeavetype");
        return str;
    }
    public DataSet GetLeavetypebyID(int Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetLeavetypebyID");
        return ds;
    }
    public string Employee_UpdateLeavetype_AppBlkDel_Data(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", insertdata[0].ToString());
        mylist.Add("@Status", insertdata[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "Employee_UpdateLeavetype_AppBlkDel_Data");
        return str;
    }

    public string InsertEmployeeLeaveBalance(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Emp_PNO", insertdata[0].ToString());
        mylist.Add("@Casual_FromDate", insertdata[1].ToString());
        mylist.Add("@Casual_ToDate", insertdata[2].ToString());
        mylist.Add("@Casual_Entitle", insertdata[3].ToString());
        mylist.Add("@Casual_Remainder", insertdata[4].ToString());
        mylist.Add("@HalfPay_FromDate", insertdata[5].ToString());
        mylist.Add("@HalfPay_ToDate", insertdata[6].ToString());
        mylist.Add("@HalfPay_Entitle", insertdata[7].ToString());
        mylist.Add("@HalfPay_Remainder", insertdata[8].ToString());
        mylist.Add("@Sick_FromDate", insertdata[9].ToString());
        mylist.Add("@Sick_ToDate", insertdata[10].ToString());
        mylist.Add("@Sick_Entitle", insertdata[11].ToString());
        mylist.Add("@Sick_Remainder", insertdata[12].ToString());
        mylist.Add("@Privelege_FromDate", insertdata[13].ToString());
        mylist.Add("@Privelege_ToDate", insertdata[14].ToString());
        mylist.Add("@Privelege_Entitle", insertdata[15].ToString());
        mylist.Add("@Privelege_Remainder", insertdata[16].ToString());
        mylist.Add("@Optional_FromDate", insertdata[17].ToString());
        mylist.Add("@Optional_ToDate", insertdata[18].ToString());
        mylist.Add("@Optional_Entitle", insertdata[19].ToString());
        mylist.Add("@Optional_Remainder", insertdata[20].ToString());
        mylist.Add("@Added_IP", insertdata[21].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Insert_LeaveBalance");
        return str;
    }

    public string UpdateEmployeeLeaveBalance(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Emp_PNO", insertdata[0].ToString());
        mylist.Add("@Casual_FromDate", insertdata[1].ToString());
        mylist.Add("@Casual_ToDate", insertdata[2].ToString());
        mylist.Add("@Casual_Entitle", insertdata[3].ToString());
        mylist.Add("@Casual_Remainder", insertdata[4].ToString());
        mylist.Add("@HalfPay_FromDate", insertdata[5].ToString());
        mylist.Add("@HalfPay_ToDate", insertdata[6].ToString());
        mylist.Add("@HalfPay_Entitle", insertdata[7].ToString());
        mylist.Add("@HalfPay_Remainder", insertdata[8].ToString());
        mylist.Add("@Sick_FromDate", insertdata[9].ToString());
        mylist.Add("@Sick_ToDate", insertdata[10].ToString());
        mylist.Add("@Sick_Entitle", insertdata[11].ToString());
        mylist.Add("@Sick_Remainder", insertdata[12].ToString());
        mylist.Add("@Privelege_FromDate", insertdata[13].ToString());
        mylist.Add("@Privelege_ToDate", insertdata[14].ToString());
        mylist.Add("@Privelege_Entitle", insertdata[15].ToString());
        mylist.Add("@Privelege_Remainder", insertdata[16].ToString());
        mylist.Add("@Optional_FromDate", insertdata[17].ToString());
        mylist.Add("@Optional_ToDate", insertdata[18].ToString());
        mylist.Add("@Optional_Entitle", insertdata[19].ToString());
        mylist.Add("@Optional_Remainder", insertdata[20].ToString());
        mylist.Add("@Added_IP", insertdata[21].ToString());
        mylist.Add("@ID", insertdata[22].ToString());        

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Update_LeaveBalance");
        return str;
    }

    public DataSet GetEmployeeLeaveBalanceByWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeeLeaveBalanceByWhereClause");
        return ds;
    }

    public string Insert_Employee_LeaveBalance_bulk_upload_excel(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();

        mylist.Add("@Emp_PNO", insertdata[0].ToString());
        mylist.Add("@Casual_FromDate", insertdata[1].ToString());
        mylist.Add("@Casual_ToDate", insertdata[2].ToString());
        mylist.Add("@Casual_Entitle", insertdata[3].ToString());
        mylist.Add("@Casual_Remainder", insertdata[4].ToString());
        mylist.Add("@HalfPay_FromDate", insertdata[5].ToString());
        mylist.Add("@HalfPay_ToDate", insertdata[6].ToString());
        mylist.Add("@HalfPay_Entitle", insertdata[7].ToString());
        mylist.Add("@HalfPay_Remainder", insertdata[8].ToString());
        mylist.Add("@Sick_FromDate", insertdata[9].ToString());
        mylist.Add("@Sick_ToDate", insertdata[10].ToString());
        mylist.Add("@Sick_Entitle", insertdata[11].ToString());
        mylist.Add("@Sick_Remainder", insertdata[12].ToString());
        mylist.Add("@Privelege_FromDate", insertdata[13].ToString());
        mylist.Add("@Privelege_ToDate", insertdata[14].ToString());
        mylist.Add("@Privelege_Entitle", insertdata[15].ToString());
        mylist.Add("@Privelege_Remainder", insertdata[16].ToString());
        mylist.Add("@Optional_FromDate", insertdata[17].ToString());
        mylist.Add("@Optional_ToDate", insertdata[18].ToString());
        mylist.Add("@Optional_Entitle", insertdata[19].ToString());
        mylist.Add("@Optional_Remainder", insertdata[20].ToString());
        mylist.Add("@Added_IP", insertdata[21].ToString());

        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Insert_Employee_LeaveBalance_bulk_upload_excel");
        return str;
    }

    public string Employee_Delete_LeaveBalance(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_Delete_LeaveBalance");
        return str;
    }

    #endregion

    #region Employee Notice Board
    public string InsertNoticeBoard(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NoticeBoardContent", insertdata[0].ToString());
        mylist.Add("@FileName", insertdata[1].ToString());
        mylist.Add("@Add_ip", insertdata[2].ToString());
        mylist.Add("@NoticeBoard_Id", insertdata[3].ToString());
        //mylist.Add("@FromDate", insertdata[4].ToString());
        //mylist.Add("@ToDate", insertdata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_NoticeBoard_File_InsertUpdate");
        return str;
    }
    public DataSet GetNoticeBoardDetails(string Where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUploadNoticeBoard_Details");
        return ds;
    }
    public string NoticeBoard_Status(string NoticeBoard_Ids, string Status)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", NoticeBoard_Ids.ToString());
        mylist.Add("@Status", Status);
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_NoticeBoard_status_DeleteBlock");
        return str;
    }
    public DataSet GetUploadNoticeBoardById(string NoticeBoard_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@NoticeBoard_Id", NoticeBoard_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetUploadNoticeBoardById");
        return ds;
    }
    #endregion

    #region Employee MyDocuments 
    public string EmployeemydocumentsInsertUpdate(DataTable dt)
    {
        Dictionary<string, object> mylist = new Dictionary<string, object>();
        mylist.Add("@mydocuments", dt);
        return objDal.ExcuteNonQueryProcwithParamForTable(mylist, "usp_Employee_mydocuments_File_Details_InsertUpdate");
    }

    public DataSet GetEmployeemydocumentsDetailsByWhereClause(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", Data[0].ToString());       
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_Employee_GetEmployeemydocumentsDetailsByWhereClause");
        return ds;
    }

    public DataSet GetEmployeemydocumentsDetailsListByWhereClause(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Where", where.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeemydocumentDetailsListByWhereClause");
        return ds;
    }

    public string EmployeemydocumentsDelete(string Mydocument_Ids)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Ids", Mydocument_Ids.ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_Employee_mydocuments_File_Details_Delete");
        return str;
    }
    #endregion

    //added by rohit
    //public DataSet GetEmployeeDetailsByWhereClausenew(string username, string tpwdhashed, string Where)
    //{
       // Dictionary<string, string> mylist = new Dictionary<string, string>();
       // mylist.Add("@Where1", username.ToString());
       // mylist.Add("@Where", Where.ToString());
       // mylist.Add("@TPwd", tpwdhashed.ToString());
       // ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_GetEmployeeDetailsByWhereClause");
     //   return ds;
   // }
}