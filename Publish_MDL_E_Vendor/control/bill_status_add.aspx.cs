using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.IO;
using System.Diagnostics;
using DataProvider;
using MdlVendor;
public partial class control_bill_status_add : VendorPortalAdminSession
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("../Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {

        Server.ScriptTimeout = 3600000;
        int co = 0;
        int dup_co = 0;
        SqlConnection sCon;
        OleDbConnection oCon;
        SqlCommand cmd;
        OleDbCommand oCmd;
        cmd = new SqlCommand();
        oCmd = new OleDbCommand();
        sCon = new SqlConnection();
        oCon = new OleDbConnection();
        try
        {
            string fileSavePath = null;
            string filePath = "";
            if (!File_Upload.FileName.ToString().Equals(""))
            {

                string excelfile;
                string strServerPath;
                int cnt = 0;                
                excelfile = File_Upload.PostedFile.FileName;
                excelfile = Path.GetFileName(excelfile).ToLower();
                string extenssion = System.IO.Path.GetExtension(excelfile);
                if (!extenssion.Equals(".xls"))
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = "Invalid File Format";
                    return;
                }
                if (!excelfile.Equals("vendormaster.xls"))
                {
                    error.Visible = true;
                    lbl_error.Text = "Invalid File";
                    return;
                }  
                strServerPath = Server.MapPath("../");
                fileSavePath = strServerPath + "writedata\\" + excelfile;
                // filePath = "/writedata/" + excelfile;
                string excelFileSaveAs = excelfile;
                File_Upload.PostedFile.SaveAs(fileSavePath);
                //success.Visible = true;
                //lbl_success.Text = lbl_success.Text + "XLS file uploaded. Getting DB Connection Information<br/>";
                string con_string = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ToString();
               // string con_string = "Data Source=192.168.2.100;Initial Catalog=db_MDLEVendor;User Id=dbo_mdlevendor;Password=Mgfdgert";
                string dbPath = "";
                if (excelfile.Equals("vendormaster.xls"))
                {
                    dbPath = Server.MapPath("../writedata/vendormaster.xls");
                }
                string ex_con_string = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbPath + ";Extended Properties=Excel 8.0;";
                sCon.ConnectionString = con_string;
                oCon.ConnectionString = ex_con_string;
                if (oCon.State == ConnectionState.Closed)
                {
                    oCon.Open();
                }
                if (excelfile.Equals("vendormaster.xls"))
                {
                    oCmd.CommandText = "select * from [vendormaster$]";
                }                              
                oCmd.Connection = oCon;
                oCmd.CommandTimeout = 3600000;
                cmd.Connection = sCon;                
                if (excelfile.Equals("vendormaster.xls"))
                {
                    string truncateTable = "truncate table dbo.tbl_Excel";
                    int check = vendor.ExecNonQuery(truncateTable);
                    oCmd.Connection = oCon;
                    OleDbDataAdapter da = new OleDbDataAdapter(oCmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            if (dt.Rows[j][0].ToString() != "")
                            {                                
                                string insertqry = "INSERT INTO [dbo].[tbl_Excel](Excel_vendor_code,Excel_sec_code,Excel_discipline,Excel_vendor_invoice_no,Excel_invoice_date,Excel_P_O_No ,Excel_sap_invoice_no,Excel_receipt_date,Excel_clrng_doc_no,Excel_clrng_doc_date,Excel_amount,Excel_status)values('";
                                insertqry += dt.Rows[j][0].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][1].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][2].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][3].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][4].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][5].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][6].ToString().Replace("'", "''").Replace(",", "").Replace(" ", "").Trim();
                                insertqry += "','" + dt.Rows[j][7].ToString().Replace("'", "''").Replace(",", "").Replace(",", "").Replace(" ", "").Trim() + "','" + dt.Rows[j][8].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][9].ToString().Replace("'", "''").Replace(",", "").Replace(" ", "").Trim() + "','" + dt.Rows[j][10].ToString().Replace("'", "''").Replace(",", "").Replace(" ", "").Trim() + "','" + dt.Rows[j][11].ToString().Replace("'", "''").Replace(",", "").Replace(" ", "").Trim() + "')";                               
                                int cntqc = vendor.ExecNonQuery(insertqry);
                                if (cntqc > 0)
                                {
                                    co++;
                                }
                            }
                        }
                    }
                }
                error.Visible = false;
                success.Visible = true;
                lbl_success.Text = MessageModel.File_upload_suc;
            }
            else
            {
                success.Visible = false;
                error.Visible = true;
                lbl_error.Text = MessageModel.File_attached;
            }
        }
        catch (Exception ex)
        {
            GC.Collect();
            foreach (Process proc in Process.GetProcessesByName("EXCEL"))
            {
                proc.Kill();
            }
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}
