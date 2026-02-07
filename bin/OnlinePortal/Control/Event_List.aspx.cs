using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using ServiceProvider;
using System.Data.OleDb;
using System.IO;
using System.Configuration;
using System.Text;

public partial class OnlinePortal_Control_Event_List : OnlinePortalAdminSession
{
    #region Object Initialization
    public static string connString = string.Empty;
    string query = string.Empty;
    string flagXls = "";
    string fileName = "";

    jobportal objdal = new jobportal();
    //IApp_AdminMasters objMst = new App_AdminMasters();
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
    #endregion

    #region Page Load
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
                Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
                string strScript = "";
                if (!IsPostBack)
                {
                    href_download.HRef = ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString() + "EventSampleExcel.xlsx";
                    bindgrid();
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
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void bindgrid()
    {
        try
        {
            #region Sql Injection for Input Field
            if (SecureQueryString.IsQueryStringSecure(txt_Employee_Id.Text.ToString()) == false)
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

            string where = Search();
            DataSet ds = objAdmin.Online_Get_Event(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                div_empty.Visible = false;
                div_grid.Visible = true;
                lblMessage.Visible = false;
                lbl_count.Text = ds.Tables[0].Rows.Count.ToString();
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
            bindgrid();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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
                string Success = objAdmin.Online_UpdateEventStatus(Data);
                if (Success == "1")
                {
                    bindgrid();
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
                string Success = objAdmin.Online_UpdateEventStatus(Data);
                if (Success == "1")
                {
                    bindgrid();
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
                string Success = objAdmin.Online_UpdateEventStatus(Data);
                if (Success == "1")
                {
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = " Record(s) Deleted Successfully!";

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
    public string Search()
    {
        string Where = " Where  Del_Sts='N' ";
        if (!string.IsNullOrEmpty(txt_Employee_Id.Text.ToString()))
        {
            Where += " AND  Employee_Id like '%" + txt_Employee_Id.Text.ToString().Trim() + "%' ";
        }
        #region From & To Date

        if (!string.IsNullOrEmpty(txtFromDate.Text) && string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),Event_Date,103),103)>=convert(datetime,convert(varchar(50),'" + txtFromDate.Text.ToString() + "',103),103)  ";
        }
        if (string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),Event_Date,103),103)<=convert(datetime,convert(varchar(50),'" + txtToDate.Text.ToString() + "',103),103)  ";
        }
        if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
        {
            Where += " and convert(datetime,convert(varchar(50),Event_Date,103),103)>= convert(datetime,convert(varchar(50),'" + txtFromDate.Text.ToString() + "',103),103) and convert(datetime,convert(varchar(50),Event_Date,103),103)<= convert(datetime,convert(varchar(50),'" + txtToDate.Text.ToString() + "',103),103)  ";
        }
        Where += " order by Added_On desc";

        #endregion
        return Where;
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
    protected void gd_trade_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Modify"))
        {
            Response.Redirect("Event_Add.aspx?ID=" + objdal.Encode(e.CommandArgument.ToString()), false);
        }
    }
    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_file.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString());
                HttpFileCollection UploadFiles = Request.Files;
                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_file"))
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

        string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + fileName;
        string FileExten = fileName;
        try
        {
            string[] Exten = FileExten.Split('.');
            if (!string.IsNullOrEmpty(strNewPath))
            {
                if (Exten[1].Trim() == "xls")
                {
                    connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (Exten[1].Trim() == "xlsx")
                {
                    connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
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
                            BulkInsert(ds.Tables[0]);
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
    private void BulkInsert(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (SecureQueryString.IsQueryStringSecure(dt.Rows[j][0].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][1].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][2].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][3].ToString()) == false)
                {
                    Response.Redirect("../error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }
            string EmployeId = "";
            string not_insert_Employee = "";
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (dt.Rows[j][1].ToString() != "")
                    {
                        string insertqry = " Insert into dbo_mdl.tbl_Online_Event( Employee_Id, Event_Name, Event_Date, Event_Time, Added_IP )values('";
                        insertqry += dt.Rows[j][0].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][1].ToString().Replace("'", "''").Trim() + "','" + objdal.DateConvert(dt.Rows[j][2].ToString().Replace("'", "''").Trim()) + "','" + dt.Rows[j][3].ToString().Replace("'", "''").Trim() + "','" + IpAddress() + "')";
                        int cntqc = objdal.ExecNonQuery(insertqry);
                        if (cntqc > 0)
                        {
                            EmployeId += dt.Rows[j][0].ToString() + ", ";
                        }
                    }
            }

            if (!string.IsNullOrEmpty(EmployeId))
            {
                EmployeId = EmployeId.TrimEnd(',');
                lbl_msg.Text = "Employee Id : " + EmployeId + " Records Added in Database<br/>";
                lbl_msg.Visible = true;
            }
            else
            {
                lbl_msg.Text = "Records Not Inserted in Database<br/>";
                lbl_msg.Visible = true;
            }

            if (!string.IsNullOrEmpty(not_insert_Employee))
            {
                not_insert_Employee = not_insert_Employee.TrimEnd(',');
                lbl_dupmsg.Text = "<br/>Employee Id	 " + not_insert_Employee + " is not inserted in to database.";
                lbl_dupmsg.Visible = true;
            }
            else
            {
                lbl_dupmsg.Visible = false;
            }
        }
    }
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            string Where = Search();
            DataSet ds = objAdmin.Online_Get_Event(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + "Event_List.xls";
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("Event_List.xls", "Event List", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString()) + "Event_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["OnlinePortal_Uploadfiles"].ToString() + "Event_List.xls", false);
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
            string sTableStart = @"<HTML><BODY><strong> Event Details </strong><br/><br/><table cellpadding='3' border='1' cellspacing='3' width='100%'>";
            string sTableEnd = @"</table></BODY></HTML>";
            string sTHead = "<TR>";
            StringBuilder sTableData = new StringBuilder();

            //Vendor Code Vendor Name PAN No  Email ID
            sTHead += @"<TH vAlign=middle align=left> Sr.No</TH>";
            sTHead += @"<TH vAlign=middle align=left> Employee Id</TH>";
            sTHead += @"<TH vAlign=middle align=left> Event Date</TH>";
            sTHead += @"<TH vAlign=middle align=left>Event Time</TH>";
            sTHead += @"<TH vAlign=middle align=left> Event Name</TH>";
            sTHead += @"<TH vAlign=middle align=left> Status</TH>";
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Sr_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Employee_Id"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Event_Date"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Event_Time"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Event_Name"].ToString() + "</TD>");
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