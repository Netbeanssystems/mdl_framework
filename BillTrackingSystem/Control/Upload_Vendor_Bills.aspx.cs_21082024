using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using System.Windows.Forms;
using Label = System.Web.UI.WebControls.Label;
using CheckBox = System.Web.UI.WebControls.CheckBox;


public partial class BillTrackingSystem_Control_Upload_Vendor_Bills : System.Web.UI.Page
{
    #region Object Initialization
    public static string connString = string.Empty;
    string query = string.Empty;
    //string table = "dbo_mdl.tbl_Online_BTS_Vendor";
    string flagXls = "";
    string fileName = "";
    Validate objvalid = new Validate();

    jobportal objdal = new jobportal();
    IApp_AdminMasters objMst = new App_AdminMasters();
    IOnline_BTS_AdminLogin objOnlineBTS = new Online_BTS_AdminLogin();

    #endregion

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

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
                    href_download.HRef = ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString() + "VendorBill_Sample.xls";
                    bindgrid();
                }
            }
        }
        catch (Exception ex)
        {
           // throw ex;
        }
    }
    private void bindgrid()
    {
        try
        {
            #region SQl Injection Input
            if (SecureQueryString.IsQueryStringSecure(txt_Vendor_Code.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_InvoiceNumber.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txtFromDate.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txtToDate.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            DataSet ds = objOnlineBTS.Online_BTS_GetVendorBillData_WhereClause(Search());
            if (ds.Tables[0].Rows.Count > 0)
            {
                div_empty.Visible = false;
                div_grid.Visible = true;
                lblMessage.Visible = false;

                lbl_count.InnerText = ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gd_trade_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gd_trade_list.DataSource = _PageDataSource;
                gd_trade_list.DataBind();
                gd_trade_list.Visible = true;
                doPaging();
                if (_PageDataSource.PageCount == 1)
                {
                    dlPaging.Visible = false;
                }
            }
            else
            {

                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;

                div_grid.Visible = false;
                div_empty.Visible = true;
            }

            lbl_SuccessCount.Visible = false;
            lbl_not_insert_Count.Visible = false;
            lbl_Successmsg.Visible = false;
            lbl_errormsg.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Button Click Event

    private void clearData()
    {
        throw new NotImplementedException();
    }


    #region File Import & Bulk Insert Code

    //protected void ImportData()
    //{
    //    string connString = "";
    //    string query = "";
    //    string table = "";
    //    OleDbConnection conn = new OleDbConnection();
    //    OleDbCommand cmd = new OleDbCommand();
    //    OleDbDataAdapter da = new OleDbDataAdapter();
    //    DataSet ds = new DataSet();
	//
    //    string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString()) + fileName;
    //    string FileExten = fileName;
    //    try
    //    {
    //        string[] Exten = FileExten.Split('.');
    //        if (!string.IsNullOrEmpty(strNewPath))
    //        {
    //            if (Exten[1].Trim() == "xls")
    //            {
    //                connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
    //            }
    //            else if (Exten[1].Trim() == "xlsx")
    //            {
    //                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
    //            }
    //            else
    //            {
    //                lblMessage.Text = "Invalid file formats. Please upload file which having " + Exten[1].Trim() + " extension";
    //                lblMessage.ForeColor = Color.Red;
    //                return;
    //            }
    //            query = "SELECT * FROM [Sheet1$]";
    //            using (conn = new OleDbConnection(connString))
    //            {
    //                if (conn.State == ConnectionState.Closed)
    //                {
    //                    conn.Open();
    //                }
    //                cmd = new OleDbCommand(query, conn);
    //                da = new OleDbDataAdapter(cmd);
    //                ds = new DataSet();
    //                da.Fill(ds);
    //                if (ds.Tables.Count > 0)
    //                {
    //                    if (ds.Tables[0].Rows.Count > 0)
    //                    {
    //                        string conString = ConfigurationManager.ConnectionStrings["db_MDLConnectionString"].ToString();
    //                        BulkInsert(ds.Tables[0], conString);
    //                    }
    //                }
    //            }
	//
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //        lblMessage.Text = ex.Message.ToString();
    //        lblMessage.ForeColor = Color.Red;
    //        lblMessage.Visible = true;
    //    }
    //    finally
    //    {
    //        conn.Dispose();
    //        conn.Close();
    //        cmd.Dispose();
    //        ds.Dispose();
    //        ds = null;
    //    }
    //}

    protected void ImportData()
	{
		DataSet ds = new DataSet();
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			string filePath = Server.MapPath(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString()) + fileName;
			XLWorkbook workBook = new XLWorkbook(filePath);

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

    #endregion


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if(count== 0)
        {
            fileName = InsertFile();
            if (flagXls == "true")
            {
                return;
            }
            ImportData();
        }

      
    }

    #endregion

    #region Gridview Events

    protected void gd_trade_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                if (lbl_status.Text == "BLK")
                {
                    lbl_status.CssClass = "Block";
                }
                if (lbl_status.Text == "APP")
                {
                    lbl_status.CssClass = "Approve";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Approve/Block/Delete

    private string strCheckBoxId(GridView gd_trade_list)
    {
        string id = "";
        try
        {
            int Count = gd_trade_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gd_trade_list.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("chk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblid");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lblid");
                        string p_id = lbl_id.Text;

                        id = id + "," + p_id + "";
                    }
                }
            }
            if (ch == Count)
            {
                if (gd_trade_list.PageIndex != 0)
                {
                    gd_trade_list.PageIndex = gd_trade_list.PageIndex - 1;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return id;


    }

    protected void btn_approve_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_trade_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "APP";
                string Success = objOnlineBTS.Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Approved Successfully!";
                    bindgrid();
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Approved.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_block_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_trade_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "BLK";
                string Success = objOnlineBTS.Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Blocked Successfully!";
                    bindgrid();
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Blocked.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        try
        {
            string ids = strCheckBoxId(gd_trade_list);
            if (ids != "")
            {
                object[] Data = new object[2];
                Data[0] = ids.ToString();
                Data[1] = "DEL";
                string Success = objOnlineBTS.Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                    bindgrid();
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not deleted.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Please select atleast one record');", true);
            }

            CurrentPage = CurrentPage - 1;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Pagination

    #region Private Properties
    private int CurrentPage
    {
        get
        {
            object objPage = ViewState["_CurrentPage"];
            int _CurrentPage = 0;
            if (objPage == null)
            {
                _CurrentPage = 0;
            }
            else
            {
                _CurrentPage = (int)objPage;
            }
            return _CurrentPage;
        }
        set { ViewState["_CurrentPage"] = value; }
    }
    private int fistIndex
    {
        get
        {

            int _FirstIndex = 0;
            if (ViewState["_FirstIndex"] == null)
            {
                _FirstIndex = 0;
            }
            else
            {
                _FirstIndex = Convert.ToInt32(ViewState["_FirstIndex"]);
            }
            return _FirstIndex;
        }
        set { ViewState["_FirstIndex"] = value; }
    }
    private int lastIndex
    {
        get
        {

            int _LastIndex = 0;
            if (ViewState["_LastIndex"] == null)
            {
                _LastIndex = 0;
            }
            else
            {
                _LastIndex = Convert.ToInt32(ViewState["_LastIndex"]);
            }
            return _LastIndex;
        }
        set { ViewState["_LastIndex"] = value; }
    }
    #endregion

    #region PagedDataSource
    PagedDataSource _PageDataSource = new PagedDataSource();
    #endregion

    private void doPaging()
    {

        DataTable dt = new DataTable();
        try
        {
            dt.Columns.Add("PageIndex");
            dt.Columns.Add("PageText");

            fistIndex = CurrentPage - 5;


            if (CurrentPage > 5)
            {
                lastIndex = CurrentPage + 5;
            }
            else
            {
                lastIndex = 10;
            }
            if (lastIndex > Convert.ToInt32(ViewState["TotalPages"]))
            {
                lastIndex = Convert.ToInt32(ViewState["TotalPages"]);
                fistIndex = lastIndex - 10;
            }

            if (fistIndex < 0)
            {
                fistIndex = 0;
            }

            for (int i = fistIndex; i < lastIndex; i++)
            {
                DataRow dr = dt.NewRow();
                dr[0] = i;
                dr[1] = i + 1;
                dt.Rows.Add(dr);
            }

            this.dlPaging.DataSource = dt;
            this.dlPaging.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }
    protected void lbtnFirst_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = 0;//
            this.bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }

    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage -= 1;
            CurrentPage -= 1;//
            this.bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }

    protected void lbtnNext_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage += 1;
            CurrentPage += 1;//
            this.bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return;
        }
        finally
        {

        }
    }

    protected void lbtnLast_Click(object sender, EventArgs e)
    {
        try
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            this.bindgrid();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            return;
        }
        finally
        {

        }
    }

    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                this.bindgrid();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void dlPaging_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {
            LinkButton lnkbtnPage = (LinkButton)e.Item.FindControl("lnkbtnPaging");
            if (lnkbtnPage.CommandArgument.ToString() == CurrentPage.ToString())
            {
                lnkbtnPage.Enabled = false;
                lnkbtnPage.Style.Add("fone-size", "25px");
                lnkbtnPage.Style.Add("fone-color", "Red");
                lnkbtnPage.ForeColor = System.Drawing.Color.Red;
                lnkbtnPage.Font.Bold = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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

    #endregion
    int count = 0;
    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_file.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString());
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    // var extension = objvalid.GetFileExtType(fu_file.FileBytes).ToUpper();

                    // var allowedExtensionsStr = "PDF";

                    // var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                    // if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                    // {




                        if (UploadFiles.GetKey(i).Contains("fu_file"))
                        {
                            HttpPostedFile UserPostedFile = UploadFiles[i];
                            string Extension = Path.GetExtension(UserPostedFile.FileName);

                            if (Extension == ".xlsx" || Extension == ".XLSX" || Extension == ".xls" || Extension == ".XLS")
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
                    // }
                    // else
                    // {
                        // count++;
                        // lbl_msg.ForeColor = Color.Maroon;
                        // lbl_msg.Text = "Invalid File Format";
                    // }
                }
            }
            else
            {

                FileName = hfflagXls.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string Search()
    {
        string Where = " Where  Del_Sts='N' ";
        if (!string.IsNullOrEmpty(xssFilter(txt_Vendor_Code.Text.ToString())))
        {
            Where += " AND  Vendor_Code like '%" + xssFilter(txt_Vendor_Code.Text.ToString()).Trim() + "%' ";
        }
        if (!string.IsNullOrEmpty(txt_InvoiceNumber.Text.ToString()))
        {
            Where += " AND  Invoice_Number like '%" + xssFilter(txt_InvoiceNumber.Text.ToString()).Trim() + "%' ";
        }
        #region From & To Date

        if (!string.IsNullOrEmpty(txtFromDate.Text) && string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),Receipt_Date,103),103)>=convert(datetime,convert(varchar(50),'" + xssFilter(txtFromDate.Text.ToString()) + "',103),103)   ";
        }
        if (string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),Receipt_Date,103),103)<=convert(datetime,convert(varchar(50),'" + xssFilter(txtToDate.Text.ToString()) + "',103),103)   ";
        }
        if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),Receipt_Date,103),103)>= convert(datetime,convert(varchar(50),'" + xssFilter(txtFromDate.Text.ToString()) + "',103),103) and convert(datetime,convert(varchar(50),Receipt_Date,103),103)<= convert(datetime,convert(varchar(50),'" + xssFilter(txtToDate.Text.ToString()) + "',103),103)   ";
        }

        #endregion

        return Where;
    }

    #region Download Excel
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            string Where = Search();
            DataSet ds = objOnlineBTS.Online_BTS_GetVendorBillData_WhereClause(Search());
            string path = Server.MapPath(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString()) + "Vendor_Bill_List.xls";

            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("Vendor_Bill_List.xls", "Vendor Bill List", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString()) + "Vendor_Bill_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString() + "Vendor_Bill_List.xls", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string DownloadToExcelData(string StrFileName, string StrFileHeader, DataSet ds)
    {
        try
        {
            int Index;
            int colspan = ds.Tables[0].Rows.Count;
            string sTableStart = @"<HTML><BODY><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            //Vendor Code Vendor Name PAN No  Email ID
            sTHead += @"<TH vAlign=middle align=left> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=left> Vendor Code</TH>";
            sTHead += @"<TH vAlign=middle align=left> Discipline</TH>";
            sTHead += @"<TH vAlign=middle align=left>Invoice Number</TH>";
            sTHead += @"<TH vAlign=middle align=left>Invoice Date </TH>";
            sTHead += @"<TH vAlign=middle align=left>Purchase Order Number</TH>";
            sTHead += @"<TH vAlign=middle align=left>SAP Invoice Number</TH>";
            sTHead += @"<TH vAlign=middle align=left>Receipt Date</TH>";
            sTHead += @"<TH vAlign=middle align=left>Payment Document Number</TH>";
            sTHead += @"<TH vAlign=middle align=left>Paid Amount</TH>";
            sTHead += @"<TH vAlign=middle align=left>Payment Date</TH>";
            sTHead += @"<TH vAlign=middle align=left>Paid Status</TH>";
            sTHead += @"<TH vAlign=middle align=left>Status</TH>";
            sTHead += @"</TR>";

            for (Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["rn"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Vendor_Code"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Discipline"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Invoice_Number"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Invoice_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["PurchaseOrderNumber"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["SAP_InvoiceNumber"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Receipt_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["payment_Document_Number"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Paid_Amount"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Payment_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Paid_Status"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Status"].ToString() + "</TD>");
                sTableData.Append(@"</TR>");
            }
            if (System.IO.File.Exists(StrFileName))
            {
                System.IO.File.Delete(StrFileName);
            }
            string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            return sTable;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            return "0";
        }
    }
    #endregion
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

    #region New Bulk copy code
    private void BulkInsert(DataTable dt, string conString)
    {
        Server.ScriptTimeout = 3600000;
        try
        {
            objdal.ExecNonQuery("Truncate Table dbo_mdl.tbl_Online_BTS_Vendor_Bill");

            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                {
                    //Set the database table name
                    sqlBulkCopy.DestinationTableName = "dbo_mdl.tbl_Online_BTS_Vendor_Bill";
                    //[OPTIONAL]: Map the Excel columns with that of the database table
                    sqlBulkCopy.ColumnMappings.Add("Vendor_Code", "Vendor_Code");
                    sqlBulkCopy.ColumnMappings.Add("Discipline", "Discipline");
                    sqlBulkCopy.ColumnMappings.Add("Invoice_Number", "Invoice_Number");
                    sqlBulkCopy.ColumnMappings.Add("Invoice_Date", "Invoice_Date");
                    sqlBulkCopy.ColumnMappings.Add("PurchaseOrderNumber", "PurchaseOrderNumber");
                    sqlBulkCopy.ColumnMappings.Add("SAP_InvoiceNumber", "SAP_InvoiceNumber");
                    sqlBulkCopy.ColumnMappings.Add("Receipt_Date", "Receipt_Date");
                    sqlBulkCopy.ColumnMappings.Add("payment_Document_Number", "payment_Document_Number");
                    sqlBulkCopy.ColumnMappings.Add("Payment_Date", "Payment_Date");
                    sqlBulkCopy.ColumnMappings.Add("Paid_Amount", "Paid_Amount");
                    sqlBulkCopy.ColumnMappings.Add("Paid_Status", "Paid_Status");
                    con.Open();
                    sqlBulkCopy.WriteToServer(dt);
                    con.Close();

                }
                bindgrid();

                lbl_Successmsg.Text = "<br/> Records Added in Database<br/>";
                lbl_Successmsg.Visible = true;


            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
            lblMessage.ForeColor = Color.Red;
            lblMessage.Visible = true;
        }
        finally
        {
            dt.Dispose();
        }
    }

   
    #endregion

}