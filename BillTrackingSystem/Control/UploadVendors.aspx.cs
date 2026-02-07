using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using Microsoft.Security.Application;
using ServiceProvider;
using System.Data.OleDb;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.IO;
using System.Diagnostics;

public partial class BillTrackingSystem_Control_UploadVendors : System.Web.UI.Page
{

    #region Object Initialization
    public static string connString = string.Empty;
    string query = string.Empty;
    string table = "dbo_mdl.tbl_Online_BTS_Vendor";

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
                string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
                bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
                if (pageurlsts == false)
                {
                    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                    return;
                }
                if (Request.QueryString != null)
                {
                    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
                    if (sts == false)
                    {
                        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                        return;
                    }
                }
                #endregion

                string strScript = "";
                if (!IsPostBack)
                {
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
            throw ex;
        }
    }



    private void bindgrid()
    {
        try
        {
            DataSet ds = objOnlineBTS.Online_BTS_GetVendorData();
            if (ds.Tables[0].Rows.Count > 0)
            {
                btn_delete.Visible = true;
                btn_delete1.Visible = true;
                btn_block1.Visible = true;
                btn_block.Visible = true;
                btn_approve.Visible = true;
                btn_approve1.Visible = true;
                details.Visible = true;
                lbl_count.Text = "Total Search Count" + " : " + ds.Tables[0].Rows.Count.ToString();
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
                btn_delete.Visible = false;
                btn_delete1.Visible = false;
                btn_block1.Visible = false;
                btn_block.Visible = false;
                btn_approve.Visible = false;
                btn_approve1.Visible = false;
                details.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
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
             
            if (fu_file.HasFile)
            {
                string excelfile;
                string strServerPath;
                lbl_msg.Text = "XLS File Getting Uploaded.<br/>";
                excelfile = fu_file.PostedFile.FileName;
                excelfile = Path.GetFileName(excelfile).ToLower();
                strServerPath = Server.MapPath(".");
                fileSavePath = strServerPath + "/uploadfiles/" + excelfile;
                filePath = "/uploadfiles/" + excelfile;
                string excelFileSaveAs = excelfile;
                fu_file.PostedFile.SaveAs(fileSavePath);
                lbl_msg.Text = lbl_msg.Text + "XLS file uploaded. Getting DB Connection Information<br/>";
                //string con_string = "Database=db_bcsilscm;UID=dbo_bcsilscm;PWD=B0$cH@#$#;Data Source='192.168.2.78';";
                string con_string = "Database=mdldb1;UID=sa;PWD=123_xyz;Data Source='192.168.2.230'";
                string dbPath = "";
                if (excelfile.Equals("bulk_vendor.xlsx"))
                {
                    dbPath = Server.MapPath("uploadfiles/bulk_vendor.xlsx");
                }
                
                // string ex_con_string = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + dbPath + "; Extended Properties='Excel 8.0;HDR=Yes";
                string ex_con_string = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + dbPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                // string ex_con_string = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbPath + ";Extended Properties=HTML Import;";

                sCon.ConnectionString = con_string;
                oCon.ConnectionString = ex_con_string;
                if (oCon.State == ConnectionState.Closed)
                {
                    oCon.Open();
                }

                if (excelfile.Equals("bulk_vendor.xlsx"))
                {
                    oCmd.CommandText = "select * from [Sheet1$]";
                }

                oCmd.Connection = oCon;
                oCmd.CommandTimeout = 3600000;
                cmd.Connection = sCon;
                lbl_msg.Text = lbl_msg.Text + "Start Data Uploading...<br/>";

                if (excelfile.Equals("bulk_vendor.xlsx"))
                {
                    oCmd.Connection = oCon;
                    OleDbDataAdapter da = new OleDbDataAdapter(oCmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            if (dt.Rows[j][1].ToString() != "")
                            {
                                string qry = objdal.ExecScal("select count(*) from dbo_mdl.tbl_Online_BTS_Vendor where Vendor_Code='" + dt.Rows[j][0].ToString() + "'");
                                if (Convert.ToInt32(qry) > 0)
                                {
                                    dup_co++;
                                    lbl_dupmsg.Text = dt.Rows[j][0].ToString() + " is Identifided as Duplicate and not inserted.";
                                    continue;
                                }
                                string insertqry = "insert into dbo_mdl.tbl_Online_BTS_Vendor(Vendor_Code,Vendor_Name,PAN_No,EmailID,Vendor_Password)values('";
                                insertqry += dt.Rows[j][0].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][1].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][2].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][3].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][2].ToString().Replace("'", "''").Trim() + "')";
                                int cntqc = objdal.ExecNonQuery(insertqry);
                                if (cntqc > 0)
                                {
                                    co++;
                                    lbl_msg.Text = lbl_msg.Text + co + " Records Added in Database<br/>";
                                }
                            }
                        }
                    }
                }

                GC.Collect();
                foreach (Process proc in Process.GetProcessesByName("EXCEL"))
                {
                    proc.Kill();
                }

                if (oCon.State == ConnectionState.Open)
                {
                    oCon.Close();
                }
                if (sCon.State == ConnectionState.Open)
                {
                    sCon.Close();
                }

                bindgrid();

                //string qcdata = "bulk_vendor.xlsx";
                //string strpath = Server.MapPath(".") + "/uploadfiles/" + qcdata;

                //if (File.Exists(strpath))
                //{
                //    FileInfo fs = new FileInfo(strpath);
                //    fs.Delete();
                //}
            }
            else
            {
                lbl_error.Text = "File not attached.";
                lbl_error.Visible = true;
            }
        }
        catch (Exception ex)
        {
            GC.Collect();
            foreach (Process proc in Process.GetProcessesByName("EXCEL"))
            {
                proc.Kill();
            }
            Response.Write(ex.ToString());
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
                string Success = objOnlineBTS.Online_BTS_updateVendor_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {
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
            bindgrid();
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
                string Success = objOnlineBTS.Online_BTS_updateVendor_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {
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
            bindgrid();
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
                string Success = objOnlineBTS.Online_BTS_updateVendor_AppBlkDelSts_ids(Data);
                if (Success == "1")
                {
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
            bindgrid();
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

    public string xssFilter(string str)
    {
        return AntiXss.HtmlEncode(str);
    }

    #endregion
}