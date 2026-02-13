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
using System.Drawing;
using System.Text;
using System.Linq;
using ClosedXML.Excel;

public partial class EmployeePortal_Control_PensionDetails : EmployeePortalAdminSession
{
    #region Object Declaration
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    jobportal objDal = new jobportal();
    Validate objvalid = new Validate();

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
                href_download.HRef = ConfigurationManager.AppSettings["EmployeePortal_Upload_Pension"].ToString() + "AddEmployeePensionSampleExcel.xlsx";
                GetYearList();
                BindDropdownAgency();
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
            ds = objEmp.GetEmployeePensionDetailsByWhereClause(Search());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbltitle.Text = "Edit Pension Details";
                txtEmployeeId.Enabled = false;
                txtEmployeeId.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Emp_PNO"].ToString());
                txt_Policy.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Policy_number"].ToString());
                txt_customer.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["CustromerId"].ToString());
                txt_opening_balance.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["OpeningBalance"].ToString());
                txt_Contribution.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Contribution"].ToString());
                txt_Interest.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Interest"].ToString());
                txt_claims.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Claims_Adj"].ToString());
                txt_fmcharges.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["FMCharges"].ToString());
                txt_GST.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["GST"].ToString());
                txt_Closingbalance.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["ClosingBalance"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["JoiningDate"].ToString()))
                {
                    string[] date = ds.Tables[0].Rows[0]["JoiningDate"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txt_joiningdt.Text = string.Empty;
                    }
                    else
                    {
                        txt_joiningdt.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["JoiningDate"].ToString());
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Agency_Name"].ToString()))
                {
                    ddl_Agency.Items.FindByText(ds.Tables[0].Rows[0]["Agency_Name"].ToString()).Selected = true;
                    ddl_Agency.Enabled = false;
                }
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
                where += "  dbo_mdl.tbl_Employee_PensionDetails.Id = " + SecureQueryString.PrimaryId.ToString() + " AND ";
            }
            where += " dbo_mdl.tbl_Employee_PensionDetails.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #endregion

    #region BindDropdownData
    private void GetYearList()
    {
        ddlYear.Items.Clear();
        int Year = DateTime.Now.Year;
        for (int i = Year; i > Year - 5; i--)
        {
            int j = 0;
            string s = (i - 1).ToString() + "-" + i.ToString();
            ListItem li = new ListItem(s.ToString(), j.ToString());
            ddlYear.Items.Add(li);
            j++;
        }
        ddlYear.Items.FindByValue("0").Selected = true;
    }
    private void BindDropdownAgency()
    {
        DataSet ds = new DataSet();
        ds = objEmp.Employee_Bind_PensionAgencyList();
        ddl_Agency.Items.Clear();
        ddl_Agency.Items.Add(new ListItem("Select", "Select"));
        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        {
            ddl_Agency.Items.Add(new ListItem(ds.Tables[0].Rows[i]["Agency_name"].ToString(), ds.Tables[0].Rows[i]["Id"].ToString()));
        }
    }
    #endregion

    #region Bulk Upload
    protected void btn_bulk_upload_Click(object sender, EventArgs e)
    {
        fileName = InsertFile();

        if (flagXls == "true" || string.IsNullOrEmpty(fileName))
            return;

        ImportData();
    }


    //public string InsertFile()
    //{
    //    string FileName = "";
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(fu_file.FileName))
    //        {
    //            string fileName = fu_file.FileName;  //Akash
    //            string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //            if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
    //            {
    //                string filepath = Server.MapPath(ConfigurationManager.AppSettings["EmployeePortal_Upload_Pension"].ToString());
    //                HttpFileCollection UploadFiles = Request.Files;
    //                for (int i = 0; i < UploadFiles.Count; i++)
    //                {
    //                    if (UploadFiles.GetKey(i).Contains("fu_file"))
    //                    {
    //                        HttpPostedFile UserPostedFile = UploadFiles[i];
    //                        var extension = objvalid.GetFileExtType(fu_file.FileBytes).ToUpper();
    //                        var allowedExtensionsStr = "XLSX,XLS";
    //                        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //                        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                        {
    //                            DateTime dt = DateTime.Now;
    //                            string date = dt.ToString();
    //                            date = date.ToString().Replace("/", "");
    //                            date = date.ToString().Replace(":", "");
    //                            date = date.ToString().Replace(" ", "");
    //                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
    //                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
    //                        }
    //                        else
    //                        {
    //                            flagXls = "true";
    //                            lblMessage.Visible = true;
    //                            lblMessage.Text = "Please select only xlsx file.";
    //                        }

    //                    }
    //                }
    //            }
    //        }
    //        else
    //        {
    //            FileName = hfflagXls.Value;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //    return FileName;
    //}

    public string InsertFile()
    {
        string FileName = "";

        try
        {
            if (fu_file == null || !fu_file.HasFile)
                return hfflagXls.Value;

            // 🔒 Block double extensions
            if (System.Text.RegularExpressions.Regex.IsMatch(fu_file.FileName, @".*\..*\..*"))
            {
                flagXls = "true";
                lblMessage.Visible = true;
                lblMessage.Text = "Invalid file name.";
                return "";
            }

            string uploadPath = Server.MapPath(
                ConfigurationManager.AppSettings["EmployeePortal_Upload_Pension"].ToString()
            );

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            try
            {
                // 🔒 CENTRAL SECURE VALIDATION
                string savedFile = SecureUploadHelper.SaveFile(
                    fu_file.PostedFile,
                    uploadPath,
                    new[] { ".xls", ".xlsx" },
                    2048 // 2 MB
                );

                FileName = savedFile;
            }
            catch (Exception ex)
            {
                flagXls = "true";
                lblMessage.Visible = true;
                lblMessage.Text = "Invalid or unsafe Excel file.";
                showError(ex.ToString());
                return "";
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
        DataSet ds = new DataSet();
        try
        {
            string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["EmployeePortal_Upload_Pension"].ToString()) + fileName;
            XLWorkbook workBook = new XLWorkbook(strNewPath);

            int sheetIndex = 1; // Use this if you have multiple sheets and want to keep track
            IXLWorksheet workSheet = workBook.Worksheet(1);

            DataTable dt = new DataTable("Sheet" + sheetIndex); // Create a new DataTable for each worksheet
            bool firstRow = true;

            foreach (IXLRow row in workSheet.Rows())
            {
                if (firstRow)
                {
                    foreach (IXLCell cell in row.Cells())
                    {
                        dt.Columns.Add(cell.Value.ToString());
                    }
                    firstRow = false;
                }
                else
                {
                    DataRow dataRow = dt.NewRow(); // Create a new DataRow
                    int i = 0;
                    foreach (IXLCell cell in row.Cells())
                    {
                        if (cell.Value.ToString() != "")
                        {
                            dataRow[i] = cell.Value.ToString(); // Assign cell values to the DataRow
                        }
                        i++;
                    }
                    dt.Rows.Add(dataRow); // Add the DataRow to the DataTable
                }
            }

            ds.Tables.Add(dt); // Add the DataTable to the DataSet

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    BulkInsert(ds.Tables[0]);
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
                if (dt.Rows[j][0].ToString() == "" || dt.Rows[j][1].ToString() == "" || dt.Rows[j][2].ToString() == "" || dt.Rows[j][3].ToString() == "" || dt.Rows[j][4].ToString() == "" || dt.Rows[j][5].ToString() == "" || dt.Rows[j][6].ToString() == "" || dt.Rows[j][7].ToString() == "" || dt.Rows[j][8].ToString() == "" || dt.Rows[j][9].ToString() == "" || dt.Rows[j][10].ToString() == ""
                    || dt.Rows[j][11].ToString() == "")
                {
                    IsvalidFormat = "1";
                    break;
                }
            }

            if (IsvalidFormat == "1")
            {
                lbl_dupmsg.Text = "Data is not in valid format. Please fill data in all coulumns in xls file, all columns are manditory.";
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
                inserdata[1] = dt.Rows[j][1].ToString();
                inserdata[2] = dt.Rows[j][2].ToString();
                inserdata[3] = dt.Rows[j][3].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][4].ToString()))
                {
                    inserdata[4] = objDal.DateConvert(dt.Rows[j][4].ToString());
                }
                inserdata[5] = dt.Rows[j][5].ToString();
                inserdata[6] = dt.Rows[j][6].ToString();
                inserdata[7] = dt.Rows[j][7].ToString();
                inserdata[8] = dt.Rows[j][8].ToString();
                inserdata[9] = dt.Rows[j][9].ToString();
                inserdata[10] = dt.Rows[j][10].ToString();
                inserdata[11] = dt.Rows[j][11].ToString();
                inserdata[12] = IpAddress();

                string str = objEmp.Insert_Employee_PensionDetails_bulk_upload_excel(inserdata);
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
            object[] insertdata = new object[15];
            if (!string.IsNullOrEmpty(txtEmployeeId.Text.ToString()))
            {
                insertdata[0] = txtEmployeeId.Text.ToString();
            }
            else
            {
                return;
            }
            if ((ddl_Agency.SelectedValue.ToString() != "Select") && (ddl_Agency.SelectedValue.ToString() != ""))
            {
                insertdata[1] = ddl_Agency.SelectedItem.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_Policy.Text.ToString()))
            {
                insertdata[2] = txt_Policy.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_customer.Text.ToString()))
            {
                insertdata[3] = txt_customer.Text;
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_joiningdt.Text.ToString()))
            {
                insertdata[4] = objDal.DateConvert(txt_joiningdt.Text.ToString());
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_opening_balance.Text.ToString()))
            {
                insertdata[5] = txt_opening_balance.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_Contribution.Text.ToString()))
            {
                insertdata[6] = txt_Contribution.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_Interest.Text.ToString()))
            {
                insertdata[7] = txt_Interest.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_claims.Text.ToString()))
            {
                insertdata[8] = txt_claims.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_fmcharges.Text.ToString()))
            {
                insertdata[9] = txt_fmcharges.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_GST.Text.ToString()))
            {
                insertdata[10] = txt_GST.Text.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_Closingbalance.Text.ToString()))
            {
                insertdata[11] = txt_Closingbalance.Text;
            }
            else
            {
                return;
            }
            insertdata[12] = IpAddress();

            if (string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                string str = objEmp.InsertEmployeePensionDetails(insertdata);
                if (str == "1")
                {
                    ClearData();
                    main_div.Visible = false;
                    div_success.Visible = true;
                    lbl_success.Visible = true;
                    lbl_success.Text = "Pension Details added successfully.";

                }
            }
            else
            {
                insertdata[13] = SecureQueryString.PrimaryId.ToString();
                string str = objEmp.UpdateEmployeePensionDetails(insertdata);
                if (str == "1")
                {
                    ClearData();
                    main_div.Visible = false;
                    div_success.Visible = true;
                    lbl_success.Visible = true;
                    lbl_success.Text = "Pension Details updated successfully.";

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
        txtEmployeeId.Text = string.Empty;
        ddl_Agency.Items.Clear();
        txt_Policy.Text = string.Empty;
        txt_customer.Text = string.Empty;
        txt_joiningdt.Text = string.Empty;
        txt_opening_balance.Text = string.Empty;
        txt_Contribution.Text = string.Empty;
        txt_Interest.Text = string.Empty;
        txt_claims.Text = string.Empty;
        txt_fmcharges.Text = string.Empty;
        txt_GST.Text = string.Empty;
        txt_Closingbalance.Text = string.Empty;
    }
    #endregion
}