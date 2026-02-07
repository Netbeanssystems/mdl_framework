using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.IO;
using System.Data.OleDb;
using System.Drawing;
using System.Text;

public partial class EmployeePortal_Control_LeaveBalance_Add : EmployeePortalAdminSession
{

    #region Object Declaration
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    jobportal objDal = new jobportal();

    string succcess = "";
    string resume = "";
    public static string connString = string.Empty;
    string query = string.Empty;
    string flagXls = "";
    string fileName = "";
    #endregion

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                href_download.HRef = ConfigurationManager.AppSettings["EmployeePortal_Upload_Leave"].ToString() + "AddEmployeeLeaveBalanceSampleExcel.xlsx";
                
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    BindData();
                }
            }
        }
        catch (Exception Ex)
        {
            showError(Ex.ToString());
        }
    }
    #endregion

    #region BindData
    private void BindData()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objEmp.GetEmployeeLeaveBalanceByWhereClause(Search());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbltitle.Text = "Edit Leave Balance";
                txtEmployeeId.Enabled = false;
                txtEmployeeId.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Emp_PNO"].ToString());
                txtCasual_fromDate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_FromDate"].ToString());
                txtCasual_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_ToDate"].ToString());
                txtCasual_entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_Entitle"].ToString());
                txtCasual_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Casual_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["HalfPay_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["HalfPay_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txthalf_fromdate.Text = string.Empty;
                    }
                    else
                    {
                        txthalf_fromdate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["HalfPay_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["HalfPay_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txthalf_todate.Text = string.Empty;
                    }
                    else
                    {
                        txthalf_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_ToDate"].ToString());
                    }
                }               
                txthalf_Entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_Entitle"].ToString());
                txthalf_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["HalfPay_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sick_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Sick_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtSick_Fromdate.Text = string.Empty;
                    }
                    else
                    {
                        txtSick_Fromdate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sick_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Sick_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtSick_todate.Text = string.Empty;
                    }
                    else
                    {
                        txtSick_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_ToDate"].ToString());
                    }
                }                
                txtSick_Entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_Entitle"].ToString());
                txtSick_remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Sick_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Privelege_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Privelege_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtPriv_fromdate.Text = string.Empty;
                    }
                    else
                    {
                        txtPriv_fromdate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Privelege_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Privelege_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtPriv_todate.Text = string.Empty;
                    }
                    else
                    {
                        txtPriv_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_ToDate"].ToString());
                    }
                }                
                txtPriv_Entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_Entitle"].ToString());
                txtPriv_Remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Privelege_Remainder"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Optional_FromDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Optional_FromDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtOpt_fromdate.Text = string.Empty;
                    }
                    else
                    {
                        txtOpt_fromdate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_FromDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Optional_ToDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["Optional_ToDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtOpt_todate.Text = string.Empty;
                    }
                    else
                    {
                        txtOpt_todate.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_ToDate"].ToString());
                    }
                }                
                txtOpt_Entitle.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_Entitle"].ToString());
                txtOpt_Remainder.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Optional_Remainder"].ToString());
              
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string Search()
    {
        string where = "";
        try
        {
            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                where += "  dbo_mdl.tbl_Employee_LeaveBalance.Id = " + SecureQueryString.PrimaryId.ToString() + " AND ";
            }
            where += " dbo_mdl.tbl_Employee_LeaveBalance.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #endregion   

    #region Bulk Upload
    protected void btn_bulk_upload_Click(object sender, EventArgs e)
    {
        fileName = InsertFile();
        if (flagXls == "true")
        {
            return;
        }
        ImportData();
    }

    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_file.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["EmployeePortal_Upload_Leave"].ToString());
                HttpFileCollection UploadFiles = Request.Files;
                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_file"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".xlsx" || Extension == ".XLSX")
                        {
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                        }
                        else
                        {
                            flagXls = "true";
                            lblMessage.Visible = true;
                            lblMessage.Text = "Please select only xlsx file.";
                        }

                    }
                }
            }
            else
            {
                FileName = hfflagXls.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }

    protected void ImportData()
    {
        string connString = "";
        string query = "";
        string table = "";
        OleDbConnection conn = new OleDbConnection();
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataAdapter da = new OleDbDataAdapter();
        DataSet ds = new DataSet();

        string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["EmployeePortal_Upload_Leave"].ToString()) + fileName;
        string FileExten = fileName;
        try
        {
            string[] Exten = FileExten.Split('.');
            if (!string.IsNullOrEmpty(strNewPath))
            {
                if (Exten[1].Trim() == "xls")
                {
                    connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (Exten[1].Trim() == "xlsx")
                {
                    connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                }
                else
                {
                    lblMessage.Text = "Invalid file formats. Please upload file which having " + Exten[1].Trim() + " extension";
                    lblMessage.ForeColor = Color.Red;
                    return;
                }
                query = "SELECT * FROM [Sheet1$]";
                using (conn = new OleDbConnection(connString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    cmd = new OleDbCommand(query, conn);
                    da = new OleDbDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            BulkInsert(ds.Tables[0]);
                        }
                    }
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            lblMessage.Text = ex.Message.ToString();
            lblMessage.ForeColor = Color.Red;
            lblMessage.Visible = true;
        }
        finally
        {
            conn.Dispose();
            conn.Close();
            cmd.Dispose();
            ds.Dispose();
            ds = null;
        }
    }

    private void BulkInsert(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            string IsvalidFormat = "0";
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (dt.Rows[j][0].ToString() == "" || dt.Rows[j][1].ToString() == "" || dt.Rows[j][2].ToString() == "" || dt.Rows[j][3].ToString() == "" || dt.Rows[j][4].ToString() == "")
                {
                    IsvalidFormat = "1";
                    break;
                }
            }

            if (IsvalidFormat == "1")
            {
                lbl_dupmsg.Text = "Data is not in valid format. Please check Employee_ID and Casual Leave data in xls file, it might be empty";
                lbl_dupmsg.Visible = true;
                lbl_msg.Visible = false;
                return;
            }
            string EmployeId = "";
            string not_insert_Employee = "";
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                object[] inserdata = new object[26];
                inserdata[0] = dt.Rows[j][0].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][1].ToString()))
                {
                    inserdata[1] = objDal.DateConvert(dt.Rows[j][1].ToString());
                }
                if (!string.IsNullOrEmpty(dt.Rows[j][2].ToString()))
                {
                    inserdata[2] = objDal.DateConvert(dt.Rows[j][2].ToString());
                }
                inserdata[3] = string.IsNullOrEmpty(dt.Rows[j][3].ToString()) ? "0.00" : dt.Rows[j][3].ToString();                
                inserdata[4] = string.IsNullOrEmpty(dt.Rows[j][4].ToString()) ? "0.00" : dt.Rows[j][4].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][5].ToString()))
                {
                    inserdata[5] = objDal.DateConvert(dt.Rows[j][5].ToString());
                }
                else
                {
                    inserdata[5] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(dt.Rows[j][6].ToString()))
                {
                    inserdata[6] = objDal.DateConvert(dt.Rows[j][6].ToString());
                }
                else
                {
                    inserdata[6] = DBNull.Value;
                }
                inserdata[7] = string.IsNullOrEmpty(dt.Rows[j][7].ToString()) ? "0.00" : dt.Rows[j][7].ToString();
                inserdata[8] = string.IsNullOrEmpty(dt.Rows[j][8].ToString()) ? "0.00" : dt.Rows[j][8].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][9].ToString()))
                {
                    inserdata[9] = objDal.DateConvert(dt.Rows[j][9].ToString());
                }
                else
                {
                    inserdata[9] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(dt.Rows[j][10].ToString()))
                {
                    inserdata[10] = objDal.DateConvert(dt.Rows[j][10].ToString());
                }
                else
                {
                    inserdata[10] = DBNull.Value;
                }
                inserdata[11] = string.IsNullOrEmpty(dt.Rows[j][11].ToString()) ? "0.00" : dt.Rows[j][11].ToString();
                inserdata[12] = string.IsNullOrEmpty(dt.Rows[j][12].ToString()) ? "0.00" : dt.Rows[j][12].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][13].ToString()))
                {
                    inserdata[13] = objDal.DateConvert(dt.Rows[j][13].ToString());
                }
                else
                {
                    inserdata[13] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(dt.Rows[j][14].ToString()))
                {
                    inserdata[14] = objDal.DateConvert(dt.Rows[j][14].ToString());
                }
                else
                {
                    inserdata[14] = DBNull.Value;
                }
                inserdata[15] = string.IsNullOrEmpty(dt.Rows[j][15].ToString()) ? "0.00" : dt.Rows[j][15].ToString();
                inserdata[16] = string.IsNullOrEmpty(dt.Rows[j][16].ToString()) ? "0.00" : dt.Rows[j][16].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][17].ToString()))
                {
                    inserdata[17] = objDal.DateConvert(dt.Rows[j][17].ToString());
                }
                else
                {
                    inserdata[17] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(dt.Rows[j][18].ToString()))
                {
                    inserdata[18] = objDal.DateConvert(dt.Rows[j][18].ToString());
                }
                else
                {
                    inserdata[18] = DBNull.Value;
                }
                inserdata[19] = string.IsNullOrEmpty(dt.Rows[j][19].ToString()) ? "0.00" : dt.Rows[j][19].ToString();
                inserdata[20] = string.IsNullOrEmpty(dt.Rows[j][20].ToString()) ? "0.00" : dt.Rows[j][20].ToString();
                inserdata[21] = IpAddress();

                string str = objEmp.Insert_Employee_LeaveBalance_bulk_upload_excel(inserdata);
                if (str == "1")
                {
                    EmployeId += dt.Rows[j][0].ToString() + ",";
                }
                else
                {
                    not_insert_Employee += str + ",";
                }
            }
            if (!string.IsNullOrEmpty(EmployeId))
            {
                EmployeId = EmployeId.TrimEnd(',');
                lbl_msg.Text = "Employee Id : " + EmployeId + " Records Added in Database<br/>";
                lbl_msg.Visible = true;
            }
            else
            {
                lbl_msg.Text = "Records Not Inserted in to  Database<br/>";
                lbl_msg.Visible = true;
            }
            if (!string.IsNullOrEmpty(not_insert_Employee))
            {
                not_insert_Employee = not_insert_Employee.TrimEnd(',');
                lbl_dupmsg.Text = "<br/>Employee Id	 " + not_insert_Employee + " is seen to duplicate. Not inserted in to database.";
                lbl_dupmsg.Visible = true;
            }
            else
            {
                lbl_dupmsg.Visible = false;
            }
        }
    }

    #endregion

    #region Submit
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[23];
            if (!string.IsNullOrEmpty(txtEmployeeId.Text.ToString()))
            {
                insertdata[0] = txtEmployeeId.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txtCasual_fromDate.Text.ToString()))
            {
                insertdata[1] = objDal.DateConvert(txtCasual_fromDate.Text);
            }
            else
            {
                insertdata[1] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtCasual_todate.Text.ToString()))
            {
                insertdata[2] = objDal.DateConvert(txtCasual_todate.Text.ToString());
            }
            else
            {
                insertdata[2] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtCasual_entitle.Text.ToString()))
            {
                insertdata[3] = txtCasual_entitle.Text.ToString();
            }
            else
            {
                insertdata[3] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtCasual_remainder.Text.ToString()))
            {
                insertdata[4] = txtCasual_remainder.Text.ToString();
            }
            else
            {
                insertdata[4] = DBNull.Value; ;
            }
            if (!string.IsNullOrEmpty(txthalf_fromdate.Text.ToString()))
            {
                insertdata[5] = objDal.DateConvert(txthalf_fromdate.Text);
            }
            else
            {
                insertdata[5] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txthalf_todate.Text.ToString()))
            {
                insertdata[6] = objDal.DateConvert(txthalf_todate.Text.ToString());
            }
            else
            {
                insertdata[6] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txthalf_Entitle.Text.ToString()))
            {
                insertdata[7] = txthalf_Entitle.Text.ToString();
            }
            else
            {
                insertdata[7] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txthalf_remainder.Text.ToString()))
            {
                insertdata[8] = txthalf_remainder.Text.ToString();
            }
            else
            {
                insertdata[8] = DBNull.Value; ;
            }
            if (!string.IsNullOrEmpty(txtSick_Fromdate.Text.ToString()))
            {
                insertdata[9] = objDal.DateConvert(txtSick_Fromdate.Text);
            }
            else
            {
                insertdata[9] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtSick_todate.Text.ToString()))
            {
                insertdata[10] = objDal.DateConvert(txtSick_todate.Text.ToString());
            }
            else
            {
                insertdata[10] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtSick_Entitle.Text.ToString()))
            {
                insertdata[11] = txtSick_Entitle.Text.ToString();
            }
            else
            {
                insertdata[11] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtSick_remainder.Text.ToString()))
            {
                insertdata[12] = txtSick_remainder.Text.ToString();
            }
            else
            {
                insertdata[12] = DBNull.Value; ;
            }
            if (!string.IsNullOrEmpty(txtPriv_fromdate.Text.ToString()))
            {
                insertdata[13] = objDal.DateConvert(txtPriv_fromdate.Text);
            }
            else
            {
                insertdata[13] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtPriv_todate.Text.ToString()))
            {
                insertdata[14] = objDal.DateConvert(txtPriv_todate.Text.ToString());
            }
            else
            {
                insertdata[14] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtPriv_Entitle.Text.ToString()))
            {
                insertdata[15] = txtPriv_Entitle.Text.ToString();
            }
            else
            {
                insertdata[15] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtPriv_Remainder.Text.ToString()))
            {
                insertdata[16] = txtPriv_Remainder.Text.ToString();
            }
            else
            {
                insertdata[16] = DBNull.Value; ;
            }
            if (!string.IsNullOrEmpty(txtOpt_fromdate.Text.ToString()))
            {
                insertdata[17] = objDal.DateConvert(txtOpt_fromdate.Text);
            }
            else
            {
                insertdata[17] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtOpt_todate.Text.ToString()))
            {
                insertdata[18] = objDal.DateConvert(txtOpt_todate.Text.ToString());
            }
            else
            {
                insertdata[18] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtOpt_Entitle.Text.ToString()))
            {
                insertdata[19] = txtOpt_Entitle.Text.ToString();
            }
            else
            {
                insertdata[19] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtOpt_Remainder.Text.ToString()))
            {
                insertdata[20] = txtOpt_Remainder.Text.ToString();
            }
            else
            {
                insertdata[20] = DBNull.Value; ;
            }
            insertdata[21] = IpAddress();

            if (string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                string str = objEmp.InsertEmployeeLeaveBalance(insertdata);
                if (str == "1")
                {
                    ClearData();
                    main_div.Visible = false;
                    div_success.Visible = true;
                    lbl_success.Visible = true;
                    lbl_success.Text = "Leave Balance added successfully.";

                }
            }
            else
            {
                insertdata[22] = SecureQueryString.PrimaryId.ToString();
                string str = objEmp.UpdateEmployeeLeaveBalance(insertdata);
                if (str == "1")
                {
                    ClearData();
                    main_div.Visible = false;
                    div_success.Visible = true;
                    lbl_success.Visible = true;
                    lbl_success.Text = "Leave Balance updated successfully.";

                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Common Functions
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    public string CheckTStringIsNullOrEmptyFunction(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()))
        {
            return CommonModel.Strings.HtmlDecode(value.ToString());
        }
        else
        {
            return DBNull.Value.ToString();
        }
    }
    private void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;

    }
    #endregion

    #region Clear data
    private void ClearData()
    {
        //txtEmployeeId.Text = string.Empty;
        //ddl_leavetype.Items.Clear();
        //txt_fromDate.Text = string.Empty;
        //txt_todate.Text = string.Empty;
        //txt_entitle.Text = string.Empty;
        //txt_remainder.Text = string.Empty;        
    }
    #endregion
       
}