using Com.MDL.Services;
using DataProvider;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Control_Form16_Update : System.Web.UI.Page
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
                ddl_FinancialYear.Items.Add(new System.Web.UI.WebControls.ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_FinancialYear.Items.Add(new System.Web.UI.WebControls.ListItem(dr["Financial_Year_Folder_Name"].ToString(), dr["Form16_id"].ToString()));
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    protected void btn_upload_file_Click(object sender, EventArgs e)
    {
        try
        {
            string incorrectfile = "";
            int correctfile = 0;

            HttpFileCollection fileCollection = Request.Files;

            for (int i = 0; i < fileCollection.Count; i++)
            {
                HttpPostedFile uploadfile = fileCollection[i];

                if (uploadfile == null || uploadfile.ContentLength == 0)
                    continue;

                string fileName = Path.GetFileName(uploadfile.FileName);
                string fileExtension = Path.GetExtension(fileName).ToLower();
                string contentType = uploadfile.ContentType;

                //// ================= ONLY PDF VALIDATION =================
                //if (fileExtension != ".pdf" || contentType != "application/pdf")
                //{
                //    incorrectfile += fileName + ",";
                //    continue;
                //}

                //byte[] fileData;
                //using (var binaryReader = new BinaryReader(uploadfile.InputStream))
                //{
                //    fileData = binaryReader.ReadBytes(uploadfile.ContentLength);
                //}

                //// PDF signature check (%PDF)
                //string pdfHeader = System.Text.Encoding.ASCII.GetString(fileData.Take(4).ToArray());
                //if (pdfHeader != "%PDF")
                //{
                //    incorrectfile += fileName + ",";
                //    continue;
                //}
                //// =======================================================
                ///
                // ================= ONLY PDF VALIDATION =================

                // Extension check
                if (fileExtension != ".pdf")
                {
                    incorrectfile += fileName + ",";
                    continue;
                }

                // Double-extension block
                if (fileName.Count(c => c == '.') > 1)
                {
                    incorrectfile += fileName + ",";
                    continue;
                }

                // Read file bytes
                byte[] fileData;
                using (var binaryReader = new BinaryReader(uploadfile.InputStream))
                {
                    fileData = binaryReader.ReadBytes(uploadfile.ContentLength);
                }

                // Magic-byte validation (%PDF-)
                string pdfHeader = Encoding.ASCII.GetString(fileData.Take(5).ToArray());
                if (!pdfHeader.StartsWith("%PDF-"))
                {
                    incorrectfile += fileName + ",";
                    continue;
                }

                // Block PDF JavaScript payloads
                string pdfText = Encoding.ASCII.GetString(fileData);
                string[] dangerousKeywords =
                {
                    "/JavaScript",
                    "/JS",
                    "/OpenAction",
                    "/AA",
                    "/Launch",
                    "/SubmitForm",
                    "/GoToR"
                };

                if (dangerousKeywords.Any(k =>
                    pdfText.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    incorrectfile += fileName + ",";
                    continue;
                }

                // =======================================================



                // ---------------- YOUR EXISTING LOGIC ------------------

                if (fileName.ToLower().Contains("part_a.pdf"))
                {
                    string employeeID = fileName.ToLower().Replace("_part_a.pdf", "");

                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["Form16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/") + fileName;

                    string CheckIfExist = "SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] " +
                                          "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                                          ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details]" +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedValue + ",'" + fileName + "','" + IpAddress() +
                            "','A','" + employeeID + "',2)";

                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathString);
                    correctfile++;
                }
                else if (fileName.ToLower().Contains("form_12ba.pdf"))
                {
                    string employeeID = fileName.ToLower().Replace("_form_12ba.pdf", "");

                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["Form16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/") + fileName;

                    string CheckIfExist = "SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] " +
                                          "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                                          ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details]" +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedValue + ",'" + fileName + "','" + IpAddress() +
                            "','Form 12BA','" + employeeID + "',4)";

                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathString);
                    correctfile++;
                }
                else if (fileName.ToLower().Contains("sal_breakup.pdf"))
                {
                    string employeeID = fileName.ToLower().Replace("_sal_breakup.pdf", "");

                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["Form16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/") + fileName;

                    string CheckIfExist = "SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] " +
                                          "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                                          ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details]" +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedValue + ",'" + fileName + "','" + IpAddress() +
                            "','Salary Breakup','" + employeeID + "',1)";

                        DAL.ExecNonQuery(s_query);
                    }

                    uploadfile.SaveAs(pathString);
                    correctfile++;
                }
                else
                {
                    string employeeID = fileName.ToLower().Replace(".pdf", "");

                    string pathString = HttpContext.Current.Server.MapPath(
                        ConfigurationManager.AppSettings["Form16"].ToString() +
                        ddl_FinancialYear.SelectedItem.Text + "/") + fileName;

                    string CheckIfExist = "SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] " +
                                          "WHERE File_Name='" + fileName + "' AND Form16_id=" +
                                          ddl_FinancialYear.SelectedValue;

                    DataSet result = DAL.ExecDataSet(CheckIfExist);

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        string s_query =
                            "INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details]" +
                            "(Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" +
                            ddl_FinancialYear.SelectedValue + ",'" + fileName + "','" + IpAddress() +
                            "','B','" + employeeID + "',3)";

                        DAL.ExecNonQuery(s_query);
                    }

                    File.WriteAllBytes(pathString, fileData);
                    correctfile++;
                }
            }

            // ================= FINAL MESSAGE =================
            if (incorrectfile == "")
            {
                lblmsg1.ForeColor = System.Drawing.Color.Green;
                lblmsg1.Text = "File Saved Successfully";
            }
            else
            {
                lblmsg1.ForeColor = System.Drawing.Color.Red;
                lblmsg1.Text = "Only PDF files are allowed.<br/>Rejected files:<br/>" +
                               incorrectfile.TrimEnd(',');
            }

            ddl_FinancialYear.ClearSelection();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //protected void btn_upload_file_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        int length1 = file_upload.PostedFile.ContentLength;
    //        string incorrectfile = "";
    //        int correctfile = 0;
    //        HttpFileCollection fileCollection = Request.Files;
    //        for (int i = 0; i < fileCollection.Count; i++)
    //        {
    //            HttpPostedFile uploadfile = fileCollection[i];
    //            string fileName = Path.GetFileName(uploadfile.FileName);
    //            byte[] fileData = null;
    //            using (var binaryReader = new BinaryReader(uploadfile.InputStream))
    //            {
    //                fileData = binaryReader.ReadBytes(uploadfile.ContentLength);
    //            }

    //            var extension = objvalid.GetFileExtType(fileData).ToUpper();

    //            //var allowedExtensionsStr = "JPG,JPEG,PNG,BMP,PDF";
    //            var allowedExtensionsStr = "PDF";

    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            {
    //               // if (uploadfile.ContentLength > 0)
    //                //{

    //                    if (fileName.ToLower().Contains("part_a.pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace("_part_a.pdf", "");

    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','A','" + employeeID + "',2) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }
    //                        uploadfile.SaveAs(pathString);
    //                    correctfile++;
    //                }
    //                    else if (fileName.ToLower().Contains("form_12ba.pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace("_form_12ba.pdf", "");

    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Form 12BA','" + employeeID + "',4) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }
    //                        uploadfile.SaveAs(pathString);
    //                    correctfile++;
    //                }
    //                    else if (fileName.ToLower().Contains("sal_breakup.pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace("_sal_breakup.pdf", "");

    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";

    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','Salary Breakup','" + employeeID + "',1) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }
    //                        uploadfile.SaveAs(pathString);
    //                    correctfile++;
    //                }
    //                    else
    //                    {
    //                        string employeeID = fileName.ToLower().Replace(".pdf", "");

    //                        string pathstring2 = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Form16"].ToString() + ddl_FinancialYear.SelectedItem.Text.ToString() + "/") + fileName;

    //                        string CheckIfExist = "  SELECT File_Id FROM [dbo_mdl].[tbl_Online_Form_16_File_Details] where File_Name='" + fileName + "' and Form16_id = " + ddl_FinancialYear.SelectedValue.ToString() + " ";
    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count == 0)
    //                        {
    //                            string s_query = " INSERT INTO [dbo_mdl].[tbl_Online_Form_16_File_Details](Form16_id,File_Name,Added_Ip,PartType,Employee_id,Sequence) VALUES (" + ddl_FinancialYear.SelectedItem.Value.ToString() + ", '" + fileName + "', '" + IpAddress() + "','B','" + employeeID + "',3) ";
    //                            DAL.ExecNonQuery(s_query);
    //                        }

    //                        //uploadfile.SaveAs(pathstring2);
    //                    File.WriteAllBytes(pathstring2, fileData.ToArray());
    //                    correctfile++;
    //                }
    //                }
    //           // }
    //            //else
    //           // {
    //           //     lblmsg1.ForeColor = System.Drawing.Color.Red;
    //           //     lblmsg1.Text = "Please upload a valid file";
    //           //     return;
    //           // }
    //        }
    //        string strmsg = "";
    //        if (incorrectfile == "")
    //        {
    //            lblmsg1.ForeColor = System.Drawing.Color.Green;
    //            strmsg = "File Saved Successfully";
    //        }
    //        else
    //        {
    //            lblmsg1.ForeColor = System.Drawing.Color.Red;
    //            strmsg = "File Saved Successfully <br/> Except below file not saved <br/> " + incorrectfile.TrimEnd(',');
    //        }

    //        lblmsg1.Text = strmsg;

    //        ddl_FinancialYear.ClearSelection();
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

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