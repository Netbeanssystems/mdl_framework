using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using DataProvider;
using System.Linq;

public partial class OnlinePortal_Control_Last_Month_Salary_Add : System.Web.UI.Page
{
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
    jobportal objdal = new jobportal();
    Validate objvalid = new Validate();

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
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    //protected void btn_upload_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string fileName1 = file_upload.FileName;  //Akash
    //        string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

    //        if (!System.Text.RegularExpressions.Regex.IsMatch(fileName1, pattern)) //Akash
    //        {

    //            HttpFileCollection fileCollection = Request.Files;
    //            for (int i = 0; i < fileCollection.Count; i++)
    //            {
    //                HttpPostedFile uploadfile = fileCollection[i];
    //                string fileName = Path.GetFileName(uploadfile.FileName);

    //                byte[] fileData = null;
    //                using (var binaryReader = new BinaryReader(uploadfile.InputStream))
    //                {
    //                    fileData = binaryReader.ReadBytes(uploadfile.ContentLength);
    //                }

    //                var extension = objvalid.GetFileExtType(fileData).ToUpper();

    //                var allowedExtensionsStr = "PDF,JPEG,JPG";

    //                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                {
    //                    // if (uploadfile.ContentLength > 0)
    //                    //{
    //                    if (fileName.ToLower().Contains(".pdf"))
    //                    {
    //                        string employeeID = fileName.ToLower().Replace(".pdf", "");
    //                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Last_Month_Salary"].ToString()) + fileName;
    //                        string CheckIfExist = "  SELECT * FROM [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] where Employee_id='" + employeeID + "' ";
    //                        DataSet result = DAL.ExecDataSet(CheckIfExist);

    //                        if (result.Tables[0].Rows.Count > 0)
    //                        {
    //                            File.Delete(pathString);
    //                            string s_queryDelete = " Delete from [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] where Employee_id='" + employeeID + "' ";
    //                            DAL.ExecNonQuery(s_queryDelete);
    //                        }

    //                        string s_query = " insert into [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details](Employee_id,Salary_File_Name,Added_Ip) values ('" + employeeID + "', '" + fileName + "', '" + IpAddress() + "') ";
    //                        DAL.ExecNonQuery(s_query);
    //                        // uploadfile.SaveAs(pathString);
    //                        File.WriteAllBytes(pathString, fileData.ToArray());
    //                    }
    //                    // }
    //                }
    //                else
    //                {
    //                    lblmsg1.ForeColor = System.Drawing.Color.Red;
    //                    lblmsg1.Text = "Please upload a valid file";
    //                    lblmsg1.Visible = true;
    //                    return;
    //                }
    //            }
    //            string strmsg = "File Saved Successfully";
    //            lblmsg1.ForeColor = System.Drawing.Color.Green;
    //            lblmsg1.Text = strmsg;
    //            lblmsg1.Visible = true;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}

    protected void btn_upload_Click(object sender, EventArgs e)
    {
        try
        {
            if (!file_upload.HasFile)
            {
                lblmsg1.Text = "Please select a file";
                lblmsg1.ForeColor = System.Drawing.Color.Red;
                lblmsg1.Visible = true;
                return;
            }

            // BUSINESS RULE: filename = EmployeeID.pdf
            string originalFileName = Path.GetFileName(file_upload.FileName);

            if (!originalFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                lblmsg1.Text = "Only PDF files are allowed";
                lblmsg1.ForeColor = System.Drawing.Color.Red;
                lblmsg1.Visible = true;
                return;
            }

            string employeeID = Path.GetFileNameWithoutExtension(originalFileName);

            string savePath = Server.MapPath(
                ConfigurationManager.AppSettings["Last_Month_Salary"].ToString()
            );

            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            // 🔒 CENTRALIZED SECURE UPLOAD
            string storedFileName = SecureUploadHelper.SaveFile(
                file_upload.PostedFile,
                savePath,
                new string[] { ".pdf" },
                5120 // 5 MB
            );

            string fullPath = Path.Combine(savePath, storedFileName);

            // 🔁 Remove existing record if any
            string checkQuery =
                "SELECT * FROM [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] " +
                "WHERE Employee_id='" + employeeID + "'";

            DataSet ds = DAL.ExecDataSet(checkQuery);

            if (ds.Tables[0].Rows.Count > 0)
            {
                string deleteQuery =
                    "DELETE FROM [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] " +
                    "WHERE Employee_id='" + employeeID + "'";
                DAL.ExecNonQuery(deleteQuery);
            }

            // 🧾 Insert new record
            string insertQuery =
                "INSERT INTO [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] " +
                "(Employee_id, Salary_File_Name, Added_Ip) VALUES " +
                "('" + employeeID + "', '" + storedFileName + "', '" + IpAddress() + "')";

            DAL.ExecNonQuery(insertQuery);

            lblmsg1.Text = "File Saved Successfully";
            lblmsg1.ForeColor = System.Drawing.Color.Green;
            lblmsg1.Visible = true;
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

}