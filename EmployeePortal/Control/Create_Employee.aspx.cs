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

public partial class EmployeePortal_Control_Create_Employee : EmployeePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IEmployee_AdminLogin objEmp = new Employee_Admin();
    Validate objvalid = new Validate();
    //IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();

    string succcess = "";
    string resume = "";
    public static string connString = string.Empty;
    string query = string.Empty;
    string flagXls = "";
    string fileName = "";
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                href_download.HRef = ConfigurationManager.AppSettings["EmployeePortal_Upload"].ToString() + "AddEmployeeSampleExcel.xlsx";

                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    BindData();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindData()
    {
        try
        {
            DataSet dsUserDetails = objEmp.GetEmployeeDetailsByWhereClause(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                lbltitle.Text = "Edit Profile";
                txt_first_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_Firstname"].ToString());
                txt_middle_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_Middlename"].ToString());
                txt_last_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_Lastname"].ToString());               
                txt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_Mobile_no"].ToString());
                txt_alternate_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_AltMobile_no"].ToString());
                txt_primary_email.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_EmailID"].ToString());
                txt_alternate_email.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_AltEmailID"].ToString());

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Emp_DOB"].ToString()))
                {
                    string[] date = dsUserDetails.Tables[0].Rows[0]["Emp_DOB"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txt_date_of_birth.Text = string.Empty;
                    }
                    else
                    {
                        txt_date_of_birth.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_DOB"].ToString());
                    }
                }
                else
                {
                    txt_date_of_birth.Text = string.Empty;
                }

                txtDateOfRetirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_DORetirement"].ToString());              
                txtEmployeeID.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Emp_PNO"].ToString());
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["pwd"].ToString()))
                {
                    //btn_password.Visible = false;
                    txtPassword.Visible = true;
                    //txtPassword.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["pwd"].ToString());
                    hdn_pwd.Value = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["pwd"].ToString());
                }
                else
                {
                    //btn_password.Visible = true;
                    //txtPassword.Visible = false;
                    txtPassword.Visible = true;

                }
                
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["salutation"].ToString()))
                {
                    ddl_salutation.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["salutation"].ToString()).Selected = true;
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
                where += "  dbo_mdl.tbl_Employee_Details.Id = " + SecureQueryString.PrimaryId.ToString() + " AND ";
            }

            where += " dbo_mdl.tbl_Employee_Details.Emp_Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    #region Bulk Employee Upload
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
            string fileName = fu_file.FileName;  //Akash
            string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

            if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
            {
                if (!string.IsNullOrEmpty(fu_file.FileName))
                {
                    string filepath = Server.MapPath(ConfigurationManager.AppSettings["EmployeePortal_Upload"].ToString());
                    HttpFileCollection UploadFiles = Request.Files;
                    for (int i = 0; i < UploadFiles.Count; i++)
                    {
                        if (UploadFiles.GetKey(i).Contains("fu_file"))
                        {
                            var extension = objvalid.GetFileExtType(fu_file.FileBytes).ToUpper();
                            var allowedExtensionsStr = "XLS,XLSX";
                            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                            {
                                HttpPostedFile UserPostedFile = UploadFiles[i];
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
			string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["EmployeePortal_Upload"].ToString()) + fileName;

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
                if (dt.Rows[j][1].ToString() == "" || dt.Rows[j][10].ToString() == "" || dt.Rows[j][11].ToString() == "")
                {
                    IsvalidFormat = "1";
                    break;
                }
            }

            if (IsvalidFormat == "1")
            {
                lbl_dupmsg.Text = "Data is not in valid format. Please check First_Name, Employee_ID , Password coulumn in xls file, it might be empty";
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
                inserdata[4] = dt.Rows[j][4].ToString();                 
                inserdata[5] = dt.Rows[j][5].ToString();
                inserdata[6] = dt.Rows[j][6].ToString();
                inserdata[7] = dt.Rows[j][7].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[j][8].ToString()))
                {
                    inserdata[8] = objdal.DateConvert(dt.Rows[j][8].ToString());
                }
                else
                {
                    inserdata[8] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(dt.Rows[j][9].ToString()))
                {
                    inserdata[9] = objdal.DateConvert(dt.Rows[j][9].ToString());
                }
                else
                {
                    inserdata[9] = DBNull.Value;
                }
                inserdata[10] = dt.Rows[j][10].ToString();
                inserdata[11] = dt.Rows[j][11].ToString();
                inserdata[12] = IpAddress();

                string str = objEmp.Insert_Employee_Details_bulk_upload_excel(inserdata);
                if (str == "1")
                {
                    EmployeId += dt.Rows[j][10].ToString() + ",";
                }
                else
                {
                    not_insert_Employee += dt.Rows[j][10].ToString() + ",";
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
    

    #region Common Functions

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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }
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
    #endregion

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[20];
            if (ddl_salutation.SelectedValue.ToString() != "0")
            {
                insertdata[0] = ddl_salutation.SelectedItem.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_first_name.Text.ToString()))
            {
                insertdata[1] = xssFilter(txt_first_name.Text.ToString());
            }
            else
            {
                return;
            }

            insertdata[2] = xssFilter(txt_middle_name.Text.ToString());

            if (!string.IsNullOrEmpty(txt_last_name.Text.ToString()))
            {
                insertdata[3] = xssFilter(txt_last_name.Text.ToString());
            }
            else
            {
                return;
            }
            if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
            {
                insertdata[4] = xssFilter(txt_mobile_no.Text.ToString());
                insertdata[5] = xssFilter(txt_alternate_mobile_no.Text.ToString());
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                return;
                
            }
            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                insertdata[6] = xssFilter(txt_primary_email.Text.ToString().Trim());
                insertdata[7] = xssFilter(txt_alternate_email.Text.ToString());
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Alternate Email Id must be different than primary Email Id');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txt_date_of_birth.Text.ToString()))
            {
                insertdata[8] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txtDateOfRetirement.Text))
            {
                insertdata[9] = objdal.DateConvert(xssFilter(txtDateOfRetirement.Text.ToString()));
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txtEmployeeID.Text))
            {
                insertdata[10] = xssFilter(txtEmployeeID.Text.ToString());
            }
            else
            {
                return;
            }
            //if (!string.IsNullOrEmpty(txtPassword.Text))
            //{
            //    insertdata[11] = xssFilter(txtPassword.Text.ToString());
            //}
            //else
            //{
            //    return;
            //}
            if (!string.IsNullOrEmpty(hdn_pwd.Value))
            {
                insertdata[11] = xssFilter(hdn_pwd.Value.ToString());
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                insertdata[12] = SecureQueryString.PrimaryId.ToString();
            }
            else
            {
                insertdata[12] = "0";
            }
            insertdata[13] = IpAddress();               

            succcess = objEmp.InsertEmployeeDetails(insertdata);

            if (succcess != "0")
            {                
                if (succcess == "R")
                {
                    ShowMsg.InnerHtml = "Employee ID is duplicate.";
                    ShowMsg.Style.Add("color", "red");
                }
                else
                {
                    msg_alt_email.Visible = false;
                    RegForm.Visible = false;

                    if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                    {
                        ShowMsg.InnerHtml = "Employee details updated Successfully.";
                    }
                    else
                    {
                        Generate_mail(succcess);
                        ShowMsg.InnerHtml = "Employee Login is created Successfully.";
                    }
                    ShowMsg.Style.Add("color", "green");
                }
            }
            else
            {
                ShowMsg.InnerHtml = "Error!";
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
            showError(ex.ToString());
        }
    }

    protected void btn_password_Click(object sender, EventArgs e)
    {
        try
        {
            btn_password.Visible = false;
            txtPassword.Visible = true;
            txtPassword.Text = objdal.CreateRandomtext(6);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Generate_mail(string id)
    {
        try
        {
            string strbody = "";
            //string cc = ConfigurationManager.AppSettings["CC"].ToString();
            //string from = ConfigurationManager.AppSettings["from"].ToString();

            string cc = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
            string from = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();


            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = ConfigurationManager.AppSettings["EmployeePortal"].ToString() + "ValidationLink.aspx?id=" + objdal.Encode(id);
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_first_name.Text.ToString() + " " + txt_last_name.Text.ToString() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>";
            objdal.sendMail_Employee(txt_primary_email.Text.ToString(), from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}