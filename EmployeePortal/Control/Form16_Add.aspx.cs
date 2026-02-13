using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;
using DataProvider;
using System.Drawing;

public partial class EmployeePortal_Control_Form16_Add : EmployeePortalAdminSession
{
    IEmployee_AdminLogin objAdmin = new Employee_Admin();
    Validate objvalid = new Validate();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindDropdownData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDropdownData()
    {
        try
        {
            DataSet ds = objAdmin.Get_Employee_Form16_Folder_Name();
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_FinancialYear.Items.Clear();
                ddl_FinancialYear.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_FinancialYear.Items.Add(new ListItem(dr["Financial_Year_Folder_Name"].ToString(), dr["Form16_id"].ToString()));
                }
            }
            else
            {
                ddl_FinancialYear.Items.Add(new ListItem("Select", "0"));
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        string folderName = txt_Financial.Text.Trim().ToString();

        // To create a string that specifies the path to a subfolder under your 
        // top-level folder, add a name for the subfolder to folderName.
        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + folderName + "");

        // You can write out the path name directly instead of using the Combine
        // method. Combine just makes the process easier.
        // string pathString2 = @"c:\Top-Level Folder\SubFolder2";


        if (!Directory.Exists(pathString))
        {
            string str = objAdmin.Employee_Insert_Online_Form16(folderName);
            if (str == "1")
            {
                lblmsg1.Text = "Folder with '" + folderName + "' Name Already exists.";
                lblmsg1.ForeColor = Color.Red;
            }
            else
            {
                Directory.CreateDirectory(pathString);
                txt_Financial.Text = string.Empty;
                BindDropdownData();
                lblmsg1.Text = "Folder with '" + folderName + "' Name created successfully";
                lblmsg1.ForeColor = Color.Green;
            }
        }
        else
        {
            lblmsg1.Text = "Folder with '" + folderName + "' Name Already exists.";
            lblmsg1.ForeColor = Color.Red;
        }


    }

    //protected void btn_upload_file_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        List<string> incorrectfile = new List<string>();
    //        HttpFileCollection fileCollection = Request.Files;
    //        for (int i = 0; i < fileCollection.Count; i++)
    //        {
    //            HttpPostedFile uploadfile = fileCollection[i];
    //            string fileName = Path.GetFileName(uploadfile.FileName);
    //            var extension = objvalid.GetFileExtType(file_upload.FileBytes).ToUpper();
    //            var allowedExtensionsStr = "PDF";
    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            { 
    //                if (uploadfile.ContentLength > 0)
    //                {

    //                    if (fileName.ToLower().Contains("part_a.pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace("_part_a.pdf", "");

    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','A','" + employeeID + "',2) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }
    //                        uploadfile.SaveAs(pathString);
    //                    }
    //                    else if (fileName.ToLower().Contains("salary_breakup.pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace("_salary_breakup.pdf", "");

    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Salary Breakup','" + employeeID + "',5) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }
    //                        uploadfile.SaveAs(pathString);
    //                    }
    //                    else if (fileName.ToLower().Contains("form_12ba.pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace("_form_12ba.pdf", "");

    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Form 12BA','" + employeeID + "',4) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }
    //                        uploadfile.SaveAs(pathString);
    //                    }
    //                    //
    //                    else
    //                    {
    //                        string employeeID = fileName.ToLower().Replace(".pdf", "");

    //                        string pathstring2 = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";
    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','B','" + employeeID + "',3) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }

    //                        uploadfile.SaveAs(pathstring2);
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                incorrectfile.Add(fileName.ToString());
    //            }
    //        }

    //        string strmsg = "";
    //        if (incorrectfile.Count()==0)
    //        {
    //            strmsg = "File Saved Successfully";
    //            lblmsg1.ForeColor = Color.Green;
    //        }
    //        else
    //        {
    //            lblmsg1.ForeColor = Color.Red;
    //            strmsg = "Invalid File";
    //            //strmsg = "File Saved Successfully <br/> Except below file not saved <br/> " + string.Join(", ",incorrectfile);
    //        }

    //        ddl_FinancialYear.ClearSelection();
    //        lblmsg1.Text = strmsg;
    //        lblmsg1.Visible = true;


    //    }
    //    catch (Exception ex)
    //    {
    //        // throw ex;
    //        showError(ex.ToString());
    //    }
    //}

    protected void btn_upload_file_Click(object sender, EventArgs e)
    {
        try
        {
            List<string> incorrectfile = new List<string>();
            HttpFileCollection fileCollection = Request.Files;

            for (int i = 0; i < fileCollection.Count; i++)
            {
                HttpPostedFile uploadfile = fileCollection[i];
                string fileName = Path.GetFileName(uploadfile.FileName);

                if (uploadfile == null || uploadfile.ContentLength == 0)
                    continue;

                // 🔒 ONLY VALIDATION (NO LOGIC CHANGE)
                try
                {
                    SecureUploadHelper.SaveFile(
                        uploadfile,
                        Path.GetTempPath(),     // temp only, real SaveAs below
                        new[] { ".pdf" },
                        204800                 // 200 MB
                    );
                }
                catch (Exception ex)
                {
                    incorrectfile.Add(fileName);
                    continue;
                }

                // ===== EXISTING CODE (UNCHANGED) =====

                if (fileName.ToLower().Contains("part_a.pdf"))
                {
                    string employeeID = fileName.ToLower().Replace("_part_a.pdf", "");
                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["EmployeeForm16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/"
                    ) + fileName;

                    string CheckIfExist =
                        "SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                        "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                        ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedItem.Value + ", '" + fileName + "', '" +
                            IpAddress() + "','A','" + employeeID + "',2)";
                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathString);
                }
                else if (fileName.ToLower().Contains("salary_breakup.pdf"))
                {
                    string employeeID = fileName.ToLower().Replace("_salary_breakup.pdf", "");
                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["EmployeeForm16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/"
                    ) + fileName;

                    string CheckIfExist =
                        "SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                        "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                        ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedItem.Value + ", '" + fileName + "', '" +
                            IpAddress() + "','Salary Breakup','" + employeeID + "',5)";
                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathString);
                }
                else if (fileName.ToLower().Contains("form_12ba.pdf"))
                {
                    string employeeID = fileName.ToLower().Replace("_form_12ba.pdf", "");
                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["EmployeeForm16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/"
                    ) + fileName;

                    string CheckIfExist =
                        "SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                        "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                        ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedItem.Value + ", '" + fileName + "', '" +
                            IpAddress() + "','Form 12BA','" + employeeID + "',4)";
                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathString);
                }
                else
                {
                    string employeeID = fileName.ToLower().Replace(".pdf", "");
                    string pathstring2 = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["EmployeeForm16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/"
                    ) + fileName;

                    string CheckIfExist =
                        "SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                        "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                        ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details] " +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedItem.Value + ", '" + fileName + "', '" +
                            IpAddress() + "','B','" + employeeID + "',3)";
                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathstring2);
                }
            }

            // ===== EXISTING MESSAGE LOGIC =====
            if (incorrectfile.Count == 0)
            {
                lblmsg1.ForeColor = Color.Green;
                lblmsg1.Text = "File Saved Successfully";
            }
            else
            {
                lblmsg1.ForeColor = Color.Red;
                lblmsg1.Text = "Invalid File";
            }

            ddl_FinancialYear.ClearSelection();
            lblmsg1.Visible = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
}