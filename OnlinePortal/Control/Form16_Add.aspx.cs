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
public partial class OnlinePortal_Control_Form16_Add : System.Web.UI.Page
{
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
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
            DataSet ds = objAdmin.Get_Online_Form16_Folder_Name();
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        string folderName = txt_Financial.Text.Trim().ToString();
        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + folderName + "");

        if (!Directory.Exists(pathString))
        {
            string str = objAdmin.Online_Insert_Online_Form16(folderName);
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
    // {
    //     // try
    //     // {
    //     string fileName1 = file_upload.FileName;  //Akash
    //     string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //     if (!System.Text.RegularExpressions.Regex.IsMatch(fileName1, pattern)) //Akash
    //     {
    //         int length1 = file_upload.PostedFile.ContentLength;
    //         string incorrectfile = "";
    //         int correctfile = 0;
    //         HttpFileCollection fileCollection = Request.Files;
    //         for (int i = 0; i < fileCollection.Count; i++)
    //         {
    //             HttpPostedFile uploadfile = fileCollection[i];
    //             string fileName = Path.GetFileName(uploadfile.FileName);
    //             byte[] fileData = null;
    //             using (var binaryReader = new BinaryReader(uploadfile.InputStream))
    //             {
    //                 fileData = binaryReader.ReadBytes(uploadfile.ContentLength);
    //             }
    //             //nt a = fileData.Length;
    //             //if (uploadfile.ContentLength > 0)
    //             //{
    //             var extension = objvalid.GetFileExtType(fileData).ToUpper();

    //             var allowedExtensionsStr = "PDF";

    //             var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //             if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //             {
    //                 if (fileName.ToLower().Contains("part_a.pdf"))
    //                 {
    //                     string employeeID = fileName.ToLower().Replace("_part_a.pdf", "");

    //                     string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                     string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                     DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                     if (result.Tables[0].Rows.Count == 0)
    //                     {
    //                         string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','A','" + employeeID + "',2) ";
    //                         DAL.ExecNonQuery(s_query);
    //                     }
    //                     uploadfile.SaveAs(pathString);
    //                     correctfile++;
    //                 }
    //                 else if (fileName.ToLower().Contains("form_12ba.pdf"))
    //                 {
    //                     string employeeID = fileName.ToLower().Replace("_form_12ba.pdf", "");

    //                     string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                     string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                     DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                     if (result.Tables[0].Rows.Count == 0)
    //                     {
    //                         string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Form 12BA','" + employeeID + "',4) ";
    //                         DAL.ExecNonQuery(s_query);
    //                     }
    //                     uploadfile.SaveAs(pathString);
    //                     correctfile++;
    //                 }
    //                 else if (fileName.ToLower().Contains("sal_breakup.pdf"))
    //                 {
    //                     string employeeID = fileName.ToLower().Replace("_sal_breakup.pdf", "");

    //                     string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                     string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                     DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                     if (result.Tables[0].Rows.Count == 0)
    //                     {
    //                         string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Salary Breakup','" + employeeID + "',1) ";
    //                         DAL.ExecNonQuery(s_query);
    //                     }
    //                     uploadfile.SaveAs(pathString);
    //                     correctfile++;
    //                 }
    //                 else
    //                 {
    //                     string employeeID = fileName.ToLower().Replace(".pdf", "");
    //                     string pathstring2 = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                     string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";
    //                     DataSet result = DAL.ExecDataSet(CheckIfExist);
    //                     if (result.Tables[0].Rows.Count == 0)
    //                     {
    //                         string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','B','" + employeeID + "',3) ";
    //                         DAL.ExecNonQuery(s_query);
    //                     }
    //                     // HttpPostedFile uploadfile2 = fileCollection[i];
    //                     //fileData.SaveAs(pathstring2);
    //                     File.WriteAllBytes(pathstring2, fileData.ToArray());
    //                     correctfile++;
    //                 }
    //             }
    //             //}
    //         }
    //         string strmsg = "";
    //         if (correctfile != 0)
    //         {
    //             strmsg = "File Saved Successfully";
    //             lblmsg1.ForeColor = Color.Green;
    //         }
    //         else
    //         {
    //             lblmsg1.ForeColor = Color.Red;
    //             strmsg = "File not Saved Successfully <br/> Except below file not saved <br/> " + incorrectfile.TrimEnd(',');
    //         }
    //         ddl_FinancialYear.ClearSelection();
    //         lblmsg1.Text = strmsg;
    //         lblmsg1.Visible = true;
    //     }


    //     // }
    //     // catch (Exception ex)
    //     // {
    //     // showError(ex.ToString());
    //     // }
    // }

    protected void btn_upload_file_Click(object sender, EventArgs e)
    {
        try
        {
            if (!file_upload.HasFile)
            {
                lblmsg1.Text = "Please select a PDF file";
                lblmsg1.ForeColor = Color.Red;
                lblmsg1.Visible = true;
                return;
            }

            string originalFileName = Path.GetFileName(file_upload.FileName);

            //  Business rule: must be PDF
            if (!originalFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                lblmsg1.Text = "Only PDF files are allowed";
                lblmsg1.ForeColor = Color.Red;
                lblmsg1.Visible = true;
                return;
            }

            string basePath = Server.MapPath(
                ConfigurationManager.AppSettings["Form16"].ToString()
                + ddl_FinancialYear.SelectedItem.Text + "/"
            );

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            //  Secure upload (ALL validation inside helper)
            string storedFileName = SecureUploadHelper.SaveFile(
                file_upload.PostedFile,
                basePath,
                new string[] { ".pdf" },
                5120 // 5 MB
            );

            string lowerName = originalFileName.ToLower();
            string employeeID = Path.GetFileNameWithoutExtension(originalFileName);

            string partType = "B";
            int sequence = 3;

            if (lowerName.Contains("_part_a.pdf"))
            {
                employeeID = lowerName.Replace("_part_a.pdf", "");
                partType = "A";
                sequence = 2;
            }
            else if (lowerName.Contains("_form_12ba.pdf"))
            {
                employeeID = lowerName.Replace("_form_12ba.pdf", "");
                partType = "Form 12BA";
                sequence = 4;
            }
            else if (lowerName.Contains("_sal_breakup.pdf"))
            {
                employeeID = lowerName.Replace("_sal_breakup.pdf", "");
                partType = "Salary Breakup";
                sequence = 1;
            }

            // 🔁 Prevent duplicate DB entries
            string checkQuery =
                "SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] " +
                "WHERE File_Name='" + storedFileName + "' " +
                "AND Form16_id=" + ddl_FinancialYear.SelectedValue;

            DataSet ds = DAL.ExecDataSet(checkQuery);

            if (ds.Tables[0].Rows.Count == 0)
            {
                string insertQuery =
                    "INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details] " +
                    "(Form16_id, File_Name, Added_Ip, PartType, Employee_id, Sequence) VALUES (" +
                    ddl_FinancialYear.SelectedValue + ", '" +
                    storedFileName + "', '" +
                    IpAddress() + "', '" +
                    partType + "', '" +
                    employeeID + "', " +
                    sequence + ")";

                DAL.ExecNonQuery(insertQuery);
            }

            lblmsg1.Text = "File Saved Successfully";
            lblmsg1.ForeColor = Color.Green;
            lblmsg1.Visible = true;

            ddl_FinancialYear.ClearSelection();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('Invalid or unsafe PDF file. Upload blocked.');",
                true
            );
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