using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Configuration;
using System.Text;
using Microsoft.Security.Application;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
 

public partial class BalanceConfirmation_Control_balance_confirmation_List : Online_BCSAdminSession
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    string flagXls = "";
    string fileName = "";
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

            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            string strScript = "";
            if (!IsPostBack)
            {
                href_download.HRef = ConfigurationManager.AppSettings["uploadfiles"].ToString() + "BalanceConfirmationSampleExcel.xls";
                Bindgrid();
            }

            strScript += "<script type='text/javascript'>";
            strScript += "{";
            strScript += "	var frm = document.aspnetForm;";
            strScript += "	var chkSts = checkAllBox.checked;";
            strScript += "	for(i=0;i<frm.length;i++)";
            strScript += "	{  ";
            strScript += "		e=frm.elements[i];";
            strScript += "		if(e.type=='checkbox' && e.name.indexOf('Id') != -1)";
            strScript += "		alert(e.type);";
            strScript += "			e.checked =  chkSts;";
            strScript += "	}";
            strScript += "}";
            strScript += "</script>";
            if (!this.IsClientScriptBlockRegistered("clientScriptCheckAll"))
            {
                this.RegisterClientScriptBlock("clientScrieptCheckAll", strScript);
            }
        }
        catch (Exception ex)
        {

            showError(ex.ToString());
        }
    }
    private void Bindgrid()
    {
        try
        {
            #region Sql Injection Input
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
            if (SecureQueryString.IsQueryStringSecure(txtSearch.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            string where = Search();

            DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                div_empty.Visible = false;
                div_grid.Visible = true;
                lblMessage.Visible = false;

                lbl_count.Text = ds.Tables[0].Rows.Count.ToString();
                _PageDataSource.DataSource = ds.Tables[0].DefaultView;
                _PageDataSource.AllowPaging = true;
                _PageDataSource.PageSize = gv_list.PageSize;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                _PageDataSource.CurrentPageIndex = CurrentPage;
                ViewState["TotalPages"] = _PageDataSource.PageCount;

                this.lblPageInfo.Text = "Page " + (CurrentPage + 1) + " of " + _PageDataSource.PageCount;
                this.lbtnPrevious.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnNext.Visible = !_PageDataSource.IsLastPage;
                this.lbtnFirst.Visible = !_PageDataSource.IsFirstPage;
                this.lbtnLast.Visible = !_PageDataSource.IsLastPage;
                gv_list.DataSource = _PageDataSource;
                gv_list.DataBind();
                gv_list.Visible = true;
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
            lbl_errormsg.Visible = false;
            lbl_Successmsg.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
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
            this.Bindgrid();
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
            this.Bindgrid();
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
            this.Bindgrid();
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
    protected void lbtnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            //CurrentPage -= 1;
            CurrentPage -= 1;//
            this.Bindgrid();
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
    protected void dlPaging_ItemCommand(object source, DataListCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Paging"))
            {
                CurrentPage = Convert.ToInt16(e.CommandArgument.ToString());
                this.Bindgrid();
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
    private string strCheckBoxId(GridView gv_list)
    {
        string id = "";
        try
        {
            int Count = gv_list.Rows.Count;
            int ch = 0;
            foreach (GridViewRow gvrow in gv_list.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("selectchk");
                if (chk.Checked)
                {
                    ch++;
                    if (id.Equals(""))
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lbl_Balance_Id");
                        string p_id = lbl_id.Text;
                        id = "" + p_id + "";
                    }
                    else
                    {
                        Label lbl_id = (Label)gvrow.FindControl("lbl_Balance_Id");
                        string p_id = lbl_id.Text;

                        id = id + "," + p_id + "";
                    }
                }
            }
            if (ch == Count)
            {
                if (gv_list.PageIndex != 0)
                {
                    gv_list.PageIndex = gv_list.PageIndex - 1;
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
            string Ids = strCheckBoxId(gv_list);
            if (Ids != "")
            {
                string success = objBCS.Online_BCS_Balance_Confirmation_AppBlkDelSts_ids(Ids, "APP");
                if (success == "1")
                {
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Approved Successfully!";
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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Approve Record');", true);
            }
            Bindgrid();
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
            string Ids = strCheckBoxId(gv_list);
            if (Ids != "")
            {
                string success = objBCS.Online_BCS_Balance_Confirmation_AppBlkDelSts_ids(Ids, "BLK");
                if (success == "1")
                {
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Blocked Successfully!";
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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Block Record');", true);
            }
            Bindgrid();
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
            string Ids = strCheckBoxId(gv_list);
            if (Ids != "")
            {
                string success = objBCS.Online_BCS_Balance_Confirmation_AppBlkDelSts_ids(Ids, "DEL");
                if (success == "1")
                {
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Deleted.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Delete Record');", true);
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    protected void gv_list_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_Balance_Id = (Label)e.Row.FindControl("lbl_Balance_Id");
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                HtmlAnchor hrefViewE = (HtmlAnchor)e.Row.FindControl("hrefViewE");
                HtmlAnchor hrefViewH = (HtmlAnchor)e.Row.FindControl("hrefViewH");
                hrefViewE.HRef = "Vendor_Balance_confirmationEn.aspx?ID=" + objdal.Encode(lbl_Balance_Id.Text.ToString());
                hrefViewH.HRef = "Vendor_Balance_confirmationHn.aspx?ID=" + objdal.Encode(lbl_Balance_Id.Text.ToString());

                Label lbl_EnableDisableSts = (Label)e.Row.FindControl("lbl_EnableDisableSts");
                CheckBox chk_on_off = (CheckBox)e.Row.FindControl("chk_on_off");
                if (lbl_EnableDisableSts.Text == "Y")
                {
                    chk_on_off.Checked = true;
                }
                else
                {
                    chk_on_off.Checked = false;
                }

                if (lbl_status.Text.ToString() == "BLK")
                {
                    lbl_status.CssClass = "Block";
                }
                if (lbl_status.Text.ToString() == "APP")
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
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            Bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string Search()
    {
        string Where = " Where  Del_Sts='N' ";
        if (!string.IsNullOrEmpty(txtSearch.Text.ToString()))
        {
            Where += " AND  Vendor_Code like '%" + xssFilter(txtSearch.Text.ToString().Trim()) + "%' ";
        }

        #region From & To Date

        if (!string.IsNullOrEmpty(txtFromDate.Text) && string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),As_On_Date,103),103)>=convert(datetime,convert(varchar(50),'" + xssFilter(txtFromDate.Text.ToString()) + "',103),103)   ";
        }
        if (string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),As_On_Date,103),103)<=convert(datetime,convert(varchar(50),'" + xssFilter(txtToDate.Text.ToString()) + "',103),103)   ";
        }
        if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),As_On_Date,103),103)>= convert(datetime,convert(varchar(50),'" + xssFilter(txtFromDate.Text.ToString()) + "',103),103) and convert(datetime,convert(varchar(50),As_On_Date,103),103)<= convert(datetime,convert(varchar(50),'" + xssFilter(txtToDate.Text.ToString()) + "',103),103)   ";
        }

        #endregion
        return Where;
    }
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    protected void gv_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                Response.Redirect("Add_balance_confirmation.aspx?ID=" + objdal.Encode(e.CommandArgument.ToString()), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    //Download  Excel
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {

            string Where = Search();
            DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["BalanceConfirmation"].ToString()) + "Balance_Confirmation_List.xls";

            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("Balance_Confirmation_List.xls", "Balance Confirmation List", "", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["BalanceConfirmation"].ToString()) + "Balance_Confirmation_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["BalanceConfirmation"].ToString() + "Balance_Confirmation_List.xls", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string DownloadToExcelData(string StrFileName, string StrFileHeader, string p_3, DataSet ds)
    {
        try
        {
            int Index;
            int colspan = ds.Tables[0].Rows.Count;
            string sTableStart = @"<HTML><BODY><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            sTHead += @"<TH vAlign=middle align=center> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=center> Vendor Code</TH>";
            sTHead += @"<TH vAlign=middle align=center> As On Date ((DD.MM.YYYY)</TH>";
            sTHead += @"<TH vAlign=middle align=center> Balance Amount in Rs </TH>";
            sTHead += @"<TH vAlign=middle align=center> Credit / Debit</TH>";
            sTHead += @"<TH vAlign=middle align=center> Run Date (DD.MM.YYYY)</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 01</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 02</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 03</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 04</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 05</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 06</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 07</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 08</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 09</TH>";
            sTHead += @"<TH vAlign=middle align=center> Address 10</TH>";
            sTHead += @"<TH vAlign=middle align=center>Status</TH>";
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Vendor_Code"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["As_On_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Balance_Amount"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Credit_Debit"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Run_Date"].ToString() + "</TD>");


                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address01"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address02"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address03"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address04"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address05"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address06"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address07"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address08"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address09"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Address10"].ToString() + "</TD>");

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


    //Upload data with excel
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {

            fileName = InsertFile();
            if (flagXls == "true")
            {
                return;
            }
            ImportData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_file.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["uploadfiles"].ToString());
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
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

    protected void ImportData()
    {
        string connString = "";
        string query = "";
        string table = "";
        OleDbConnection conn = new OleDbConnection();
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataAdapter da = new OleDbDataAdapter();
        DataSet ds = new DataSet();

        string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["uploadfiles"].ToString()) + fileName;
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
                query = "SELECT * FROM [Sheet1$] where [Vendor_Code] IS NOT NULL ";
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
    //
    private void BulkInsert(DataTable dt, string conString)
    {
        try
        {
            //string str = objBCS.Online_BCS_InsertBalance_Confirmation(insertdata);
            using (SqlConnection con = new SqlConnection(conString))
            {

                //objdal.ExecNonQuery("Truncate Table dbo_mdl.tbl_Online_BCS_Balance_Confirmation ");

                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                {
                    //Set the database table name
                    sqlBulkCopy.DestinationTableName = "dbo_mdl.tbl_Online_BCS_Balance_Confirmation";
                    //[OPTIONAL]: Map the Excel columns with that of the database table
                    sqlBulkCopy.ColumnMappings.Add("Vendor_Code", "Vendor_Code");
                    sqlBulkCopy.ColumnMappings.Add("As_On_Date", "As_On_Date");
                    sqlBulkCopy.ColumnMappings.Add("Balance_Amount", "Balance_Amount");
                    sqlBulkCopy.ColumnMappings.Add("Credit_Debit", "Credit_Debit");
                    sqlBulkCopy.ColumnMappings.Add("Run_Date", "Run_Date");

                    //sqlBulkCopy.ColumnMappings.Add("Address01", "Address_01");
                    //sqlBulkCopy.ColumnMappings.Add("Address02", "Address_02");
                    //sqlBulkCopy.ColumnMappings.Add("Address03", "Address_03");
                    //sqlBulkCopy.ColumnMappings.Add("Address04", "Address_04");
                    //sqlBulkCopy.ColumnMappings.Add("Address05", "Address_05");
                    //sqlBulkCopy.ColumnMappings.Add("Address06", "Address_06");
                    //sqlBulkCopy.ColumnMappings.Add("Address07", "Address_07");
                    //sqlBulkCopy.ColumnMappings.Add("Address08", "Address_08");
                    //sqlBulkCopy.ColumnMappings.Add("Address09", "Address_09");
                    //sqlBulkCopy.ColumnMappings.Add("Address10", "Address_10");

                    sqlBulkCopy.ColumnMappings.Add("Address01", "Address01");
                    sqlBulkCopy.ColumnMappings.Add("Address02", "Address02");
                    sqlBulkCopy.ColumnMappings.Add("Address03", "Address03");
                    sqlBulkCopy.ColumnMappings.Add("Address04", "Address04");
                    sqlBulkCopy.ColumnMappings.Add("Address05", "Address05");
                    sqlBulkCopy.ColumnMappings.Add("Address06", "Address06");
                    sqlBulkCopy.ColumnMappings.Add("Address07", "Address07");
                    sqlBulkCopy.ColumnMappings.Add("Address08", "Address08");
                    sqlBulkCopy.ColumnMappings.Add("Address09", "Address09");
                    sqlBulkCopy.ColumnMappings.Add("Address10", "Address10");

                    con.Open();
                    sqlBulkCopy.WriteToServer(dt);
                    con.Close();

                }
                Bindgrid();

                lbl_Successmsg.Text = "<br/> Records Added in Database<br/>";
                lbl_Successmsg.Visible = true;
            }


           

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


    protected void chk_on_off_CheckedChanged(object sender, EventArgs e)
    {

        int selRowIndex = ((GridViewRow)(((CheckBox)sender).Parent.Parent)).RowIndex;
        CheckBox chk_on_off = (CheckBox)gv_list.Rows[selRowIndex].FindControl("chk_on_off");
        Label lbl_Balance_Id = (Label)gv_list.Rows[selRowIndex].FindControl("lbl_Balance_Id");
        object[] data = new object[5];
        data[0] = lbl_Balance_Id.Text.ToString();
        if (chk_on_off.Checked)
        {
            data[1] = "Y";
        }
        else
        {
            data[1] = "N";
        }
        data[2] = IpAddress();
        string str = objBCS.Online_BCS_UpdateEnableDisableStatus(data);
        if (str == "1")
        {
            Bindgrid();
        }
    }

    protected void btn_disable_Click(object sender, EventArgs e)
    {
        try
        {
            string Ids = strCheckBoxId(gv_list);
            if (Ids != "")
            {
                object[] data = new object[5];
                data[0] = Ids;
                data[1] = "N";
                data[2] = IpAddress();
                string str = objBCS.Online_BCS_UpdateEnableDisableStatus(data);
                if (str == "1")
                {
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Selected Record(s) Off Successfully!";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not Off.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For Off Record');", true);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_enable_Click(object sender, EventArgs e)
    {
        try
        {
            string Ids = strCheckBoxId(gv_list);
            if (Ids != "")
            {
                object[] data = new object[5];
                data[0] = Ids;
                data[1] = "Y";
                data[2] = IpAddress();
                string str = objBCS.Online_BCS_UpdateEnableDisableStatus(data);
                if (str == "1")
                {
                    Bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Selected Record(s) On Successfully!";
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Records not On.";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "confirm('Please Select Check Box For On Record');", true);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gv_list_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox selectchk = (CheckBox)e.Row.Cells[1].FindControl("selectchk");
            CheckBox chkAll = (CheckBox)this.gv_list.HeaderRow.FindControl("chkAll");
            selectchk.Attributes["onclick"] = string.Format("javascript:ChildClick(this,'{0}');", chkAll.ClientID);
        }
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
}