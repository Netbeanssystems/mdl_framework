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
using System.Data.OleDb;
using System.Web;
using System.Data.SqlClient;
using Microsoft.Security.Application;

public partial class OnlinePortal_Control_Upload_Pension_Details : OnlinePortalAdminSession
{
    #region Object Declaration
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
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

                string path = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString()) + "Pension_Details.xlsx";
                File.Delete(path);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Sheet1");
                var cols = worksheet.Columns();
                cols.Width = 18;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 2).Style.Font.Bold = true;
                worksheet.Cell(1, 3).Style.Font.Bold = true;
                worksheet.Cell(1, 4).Style.Font.Bold = true;
                worksheet.Cell(1, 5).Style.Font.Bold = true;

                worksheet.Cell(1, 1).Value = "Employee Id";
                worksheet.Cell(1, 2).Value = "Pension ID";
                worksheet.Cell(1, 3).Value = "Corpus amount";
                worksheet.Cell(1, 4).Value = "Annuioty amount";
                worksheet.Cell(1, 5).Value = "ROI";

                int iRowCnt = 2;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    worksheet.Cell(iRowCnt, 1).Value = ds.Tables[0].Rows[j]["Employee_Id"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 2).Value = ds.Tables[0].Rows[j]["PensionID"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 3).Value = ds.Tables[0].Rows[j]["CorpusAmount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 4).Value = ds.Tables[0].Rows[j]["AnnuityAmount"].ToString().Trim();
                    worksheet.Cell(iRowCnt, 5).Value = ds.Tables[0].Rows[j]["CurrentRateOfInterest"].ToString().Trim();
                    iRowCnt = iRowCnt + 1;
                }

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=Pension_Details.xlsx");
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
        string connString = "";
        string query = "";
        string table = "";
        OleDbConnection conn = new OleDbConnection();
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataAdapter da = new OleDbDataAdapter();
        DataSet ds = new DataSet();

        string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString()) + fileName;
        string FileExten = fileName;
        try
        {
            string[] Exten = FileExten.Split('.');
            if (!string.IsNullOrEmpty(strNewPath))
            {
                if (Exten[1].Trim() == "xls")
                {
                    connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
                }
                else if (Exten[1].Trim() == "xlsx")
                {
                    connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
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
                            string conString = ConfigurationManager.ConnectionStrings["db_MDLConnectionString"].ToString();
                            BulkInsert(ds.Tables[0], conString);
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

    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_PensionDetails.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePension"].ToString());
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_PensionDetails"))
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
                FileName = string.Empty;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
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
                    if (SecureQueryString.IsQueryStringSecure(r[0].ToString()) == false || SecureQueryString.IsQueryStringSecure(r[1].ToString()) == false || SecureQueryString.IsQueryStringSecure(r[2].ToString()) == false || SecureQueryString.IsQueryStringSecure(r[3].ToString()) == false)
                    {
                        Response.Redirect("../error.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }


                string sql = " update  dbo_mdl.tbl_Online_user_registration SET PensionID=@PensionID,CorpusAmount=@CorpusAmount,AnnuityAmount=@AnnuityAmount,CurrentRateOfInterest=@CurrentRateOfInterest where Employee_Id=@Employee_Id ";
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    foreach (DataRow r in dt.Rows)
                    {
                        if (r[0].ToString() != "" && r[1].ToString() != "" && r[2].ToString() != "" && r[3].ToString() != "")
                        {

                            SqlCommand cmd = conn.CreateCommand();
                            cmd.CommandText = sql;

                   
                            cmd.Parameters.AddWithValue("@Employee_Id", r[0].ToString().Trim());
                            cmd.Parameters.AddWithValue("@PensionID", r[1].ToString().Trim());
                            cmd.Parameters.AddWithValue("@CorpusAmount", r[2].ToString().Trim());
                            cmd.Parameters.AddWithValue("@AnnuityAmount", r[3].ToString().Trim());
                            cmd.Parameters.AddWithValue("@CurrentRateOfInterest", r[4].ToString().Trim());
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