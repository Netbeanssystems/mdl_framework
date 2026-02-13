using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.IO;
using ClosedXML.Excel;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using Microsoft.Security.Application;
using System.Linq;
using ClosedXML.Excel;

public partial class OnlinePortal_Control_Upload_Family_Details : System.Web.UI.Page
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    Validate objvalid = new Validate();

    string flagXls = "";
    string fileName = "";

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void imgbtnShortlisted_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = objJob.Online_Get_EmployeeData();
            if (ds.Tables[0].Rows.Count > 0)
            {
                #region Logic

                string path = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString()) + "Family_Member_Details.xlsx";
                File.Delete(path);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Sheet1");
                var cols = worksheet.Columns();
                cols.Width = 18;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 2).Style.Font.Bold = true;

                worksheet.Cell(1, 1).Value = "Employee Id";
                worksheet.Cell(1, 2).Value = "Family Member Details";

                int iRowCnt = 2;

                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Employee_Id"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["FamillyMembers"].ToString().Trim();
                    iRowCnt = iRowCnt + 1;
                }

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=Family_Member_Details.xlsx");
                workbook.SaveAs(path);
                Response.TransmitFile(path);
                Response.End();

                #endregion
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' No Data Found.');", true);
                return;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        fileName = InsertFile();
        if (flagXls == "true")
        {
            return;
        }
        ImportData();
    }

    #region File Import & Bulk Insert Code

    protected void ImportData()
    {
        DataSet ds = new DataSet();
        try
        {
            string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString()) + fileName;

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
                        dataRow[i] = cell.Value.ToString(); // Assign cell values to the DataRow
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
                    string conString = ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString();
                    BulkInsert(ds.Tables[0], conString);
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

    //public string InsertFile()
    //{
    //    string FileName = "";
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(fu_PensionDetails.FileName))
    //        {
    //            var extension = objvalid.GetFileExtType(fu_PensionDetails.FileBytes).ToUpper();

    //            var allowedExtensionsStr = "XLSX,XLS";

    //            var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //            if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //            {
    //                string filepath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString());
    //                HttpFileCollection UploadFiles = Request.Files;

    //                for (int i = 0; i < UploadFiles.Count; i++)
    //                {
    //                    if (UploadFiles.GetKey(i).Contains("fu_PensionDetails"))
    //                    {
    //                        HttpPostedFile UserPostedFile = UploadFiles[i];
    //                        string Extension = Path.GetExtension(UserPostedFile.FileName);

    //                        if (Extension == ".xlsx" || Extension == ".XLSX")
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
    //            else
    //            {
    //                flagXls = "true";
    //                lblMessage.Visible = true;
    //                lblMessage.Text = "Please select only xlsx file.";
    //            }
    //        }
    //        else
    //        {
    //            FileName = string.Empty;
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
        try
        {
            if (!fu_PensionDetails.HasFile)
                return "";

            string savePath = Server.MapPath(
                ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString()
            );

            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            string storedFileName = SecureUploadHelper.SaveFile(
                fu_PensionDetails.PostedFile,
                savePath,
                new string[] { ".xls", ".xlsx" }, // allowed Excel types
                5120 // 5 MB limit (adjust if needed)
            );

            return storedFileName;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "ExcelUploadError",
                "alert('Invalid or unsafe Excel file. Upload blocked.');",
                true
            );

            return "";
        }
    }

    private void BulkInsert(DataTable dt, string conString)
    {
        try
        {
            string connString = conString;
            using (SqlConnection connection = new SqlConnection(connString))
            {
                foreach (DataRow r in dt.Rows)
                {
                    if (SecureQueryString.IsQueryStringSecure(r[0].ToString()) == false || SecureQueryString.IsQueryStringSecure(r[1].ToString()) == false)
                    {
                        Response.Redirect("../error.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }


                string sql = " update  dbo_mdl.tbl_Online_user_registration SET FamillyMembers=@FamillyMembers where Employee_Id=@Employee_Id ";
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    foreach (DataRow r in dt.Rows)
                    {
                        if (r[0].ToString() != "" && r[1].ToString() != "")
                        {

                            SqlCommand cmd = conn.CreateCommand();
                            cmd.CommandText = sql;

                            cmd.Parameters.AddWithValue("@Employee_Id", r[0].ToString().Trim());
                            cmd.Parameters.AddWithValue("@FamillyMembers", r[1].ToString().Trim());
                            cmd.ExecuteNonQuery();

                        }
                    }
                    connection.Dispose();
                    connection.Close();

                    lbl_msg.Text = "Data transferred successfully to destination table.";
                    lbl_msg.ForeColor = Color.Green;
                }
            }
        }
        catch (Exception ex)
        {
            lbl_msg.Text = ex.Message.ToString();
            lbl_msg.ForeColor = Color.Red;
        }
        finally
        {
            dt.Dispose();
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
        return Encoder.HtmlEncode(str);
    }

    #endregion
}