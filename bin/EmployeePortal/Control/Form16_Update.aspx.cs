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


public partial class EmployeePortal_Control_Form16_Update : EmployeePortalAdminSession
{
    IEmployee_AdminLogin objAdmin = new Employee_Admin();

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

    protected void btn_upload_file_Click(object sender, EventArgs e)
    {
        try
        {
            string incorrectfile = "";
            HttpFileCollection fileCollection = Request.Files;
            for (int i = 0; i < fileCollection.Count; i++)
            {
                HttpPostedFile uploadfile = fileCollection[i];
                string fileName = Path.GetFileName(uploadfile.FileName);
                if (uploadfile.ContentLength > 0)
                {

                    if (fileName.ToLower().Contains("part_a.pdf"))
                    {
                        string employeeID = fileName.ToLower().Replace("_part_a.pdf", "");

                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

                        DataSet result = DAL.ExecDataSet(CheckIfExist);

                        if (result.Tables[0].Rows.Count == 0)
                        {
                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','A','" + employeeID + "',2) ";
                            DAL.ExecNonQuery(s_query);
                        }
                        uploadfile.SaveAs(pathString);
                    }
                    else if (fileName.ToLower().Contains("form_12ba.pdf"))
                    {
                        string employeeID = fileName.ToLower().Replace("_form_12ba.pdf", "");

                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

                        DataSet result = DAL.ExecDataSet(CheckIfExist);

                        if (result.Tables[0].Rows.Count == 0)
                        {
                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Form 12BA','" + employeeID + "',4) ";
                            DAL.ExecNonQuery(s_query);
                        }
                        uploadfile.SaveAs(pathString);
                    }
                    //
                    else if (fileName.ToLower().Contains("sal_breakup.pdf"))
                    {
                        string employeeID = fileName.ToLower().Replace("_sal_breakup.pdf", "");

                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

                        DataSet result = DAL.ExecDataSet(CheckIfExist);

                        if (result.Tables[0].Rows.Count == 0)
                        {
                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Salary Breakup','" + employeeID + "',1) ";
                            DAL.ExecNonQuery(s_query);
                        }
                        uploadfile.SaveAs(pathString);
                    }
                    //
                    else
                    {
                        string employeeID = fileName.ToLower().Replace(".pdf", "");

                        string pathstring2 = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["EmployeeForm16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Employee_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";
                        DataSet result = DAL.ExecDataSet(CheckIfExist);

                        if (result.Tables[0].Rows.Count == 0)
                        {
                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Employee_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','B','" + employeeID + "',3) ";
                            DAL.ExecNonQuery(s_query);
                        }

                        uploadfile.SaveAs(pathstring2);
                    }
                }
            }
            string strmsg = "";
            if (incorrectfile == "")
            {
                lblmsg1.ForeColor = Color.Green;
                strmsg = "File Saved Successfully";
            }
            else
            {
                lblmsg1.ForeColor = Color.Red;
                strmsg = "File Saved Successfully <br/> Except below file not saved <br/> " + incorrectfile.TrimEnd(',');
            }

            lblmsg1.Text = strmsg;

            ddl_FinancialYear.ClearSelection();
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