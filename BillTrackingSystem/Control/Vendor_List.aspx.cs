using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using ServiceProvider;
using Microsoft.Security.Application;
using ClosedXML.Excel;
using System.IO;
using System.Configuration;
using System.Text;
using System.Linq;

public partial class BillTrackingSystem_Control_Vendor_List : System.Web.UI.Page
{
    #region Object Initialization
    public static string connString = string.Empty;
    string query = string.Empty;
    string table = "dbo_mdl.tbl_Online_BTS_Vendor";

    string flagXls = "";
    string fileName = "";

    Validate objvalid = new Validate();
    jobportal objdal = new jobportal();
    //IApp_AdminMasters objMst = new App_AdminMasters();
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();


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
                    href_download.HRef = ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString() + "VendorSampleExcel.xls";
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
            if (SecureQueryString.IsQueryStringSecure(txt_Vendor_Name.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            //if (SecureQueryString.IsQueryStringSecure(txt_PAN_No.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            if (SecureQueryString.IsQueryStringSecure(txt_MobileNo.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure2(txt_MDL_VendorEmailID.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure2(txt_EmailID.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            string where = Search();
            DataSet ds = objBCS.Online_BCS_Get_VendorDetail(where);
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
            lbl_dup_Count.Visible = false;
            lbl_msg.Visible = false;
            lbl_dupmsg.Visible = false;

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
            if(count == 0)
            {
                fileName = InsertFile();
                if (flagXls == "true")
                {
                    return;
                }
                ImportData();
            }

          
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
                string Success = objBCS.Online_BTS_updateVendor_AppBlkDelSts_ids(Data);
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
                string Success = objBCS.Online_BTS_updateVendor_AppBlkDelSts_ids(Data);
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
                string Success = objBCS.Online_BTS_updateVendor_AppBlkDelSts_ids(Data);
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

    #endregion
    public string Search()
    {
        string Where = " Where  Del_Sts='N' ";
        if (!string.IsNullOrEmpty(txt_Vendor_Code.Text.ToString()))
        {
            Where += " AND  Vendor_Code like '%" + xssFilter(txt_Vendor_Code.Text.ToString().Trim()) + "%' ";
        }
        if (!string.IsNullOrEmpty(txt_Vendor_Name.Text.ToString()))
        {
            Where += " AND  Vendor_Name like '%" + xssFilter(txt_Vendor_Name.Text.ToString().Trim()) + "%' ";
        }
        //if (!string.IsNullOrEmpty(txt_PAN_No.Text.ToString()))
        //{
        //    Where += " AND  PAN_No like '%" + xssFilter(txt_PAN_No.Text.ToString().Trim()) + "%' ";
        //}
        if (!string.IsNullOrEmpty(txt_EmailID.Text.ToString()))
        {
            Where += " AND  EmailID like '%" + xssFilter(txt_EmailID.Text.ToString().Trim()) + "%' ";
        }
        if (!string.IsNullOrEmpty(txt_MDL_VendorEmailID.Text.ToString()))
        {
            Where += " AND  Mdl_VendorEmailID like '%" + xssFilter(txt_MDL_VendorEmailID.Text.ToString().Trim()) + "%' ";
        }
        if (!string.IsNullOrEmpty(txt_MobileNo.Text.ToString()))
        {
            Where += " AND  Mobile_no like '%" + xssFilter(txt_MobileNo.Text.ToString().Trim()) + "%' ";
        }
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
            Response.Redirect("Add_Vendor.aspx?ID=" + objdal.Encode(e.CommandArgument.ToString()), false);
        }
    }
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
                    var extension = objvalid.GetFileExtType(fu_file.FileBytes).ToUpper();
                        //  var allowedExtensionsStr = ConfigurationManager.AppSettings["AllowedFileExtensions"].ToString();

                        var allowedExtensionsStr = "XLS,XLSX";

                        var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                        if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                        {
                            HttpPostedFile UserPostedFile = UploadFiles[i];
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                        }
                        // if (UploadFiles.GetKey(i).Contains("fu_file"))
                        // {
                            // HttpPostedFile UserPostedFile = UploadFiles[i];
                            // string Extension = Path.GetExtension(UserPostedFile.FileName);

                            // if (Extension == ".xlsx" || Extension == ".XLSX" || Extension == ".xls" || Extension == ".XLS")
                            // {
                                // DateTime dt = DateTime.Now;
                                // string date = dt.ToString();
                                // date = date.ToString().Replace("/", "");
                                // date = date.ToString().Replace(":", "");
                                // date = date.ToString().Replace(" ", "");
                                // FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                                // UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                            // }
							
                            else
                            {
                                flagXls = "true";
                                lblMessage.Visible = true;
                                lblMessage.Text = "Please select only xlsx file.";
                            }

                       // }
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

    protected void ImportData()
	{
		DataSet ds = new DataSet();
		try
		{
			string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["BTS_Uploadfiles"].ToString()) + fileName;
			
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
						if (cell.Value.ToString() != "")
						{
							dataRow[i] = cell.Value.ToString(); // Assign cell values to the DataRow
						}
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
					BulkInsert(ds.Tables[0]);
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

    private void BulkInsert(DataTable dt)
    {
        int co = 0;
        int dup_co = 0;

        if (dt.Rows.Count > 0)
        {
            string unique_VendorCode = "";
            string duplicate_VendorCode = "";

            /*
            //Check Cross site Scripting 
            #region Check Cross site Scripting
            for (int j = 0; j < dt.Rows.Count; j++)
            {

                //if (SecureQueryString.IsQueryStringSecure(dt.Rows[j][0].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][1].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][2].ToString()) == false || SecureQueryString.IsQueryStringSecure2(dt.Rows[j][3].ToString()) == false || SecureQueryString.IsQueryStringSecure2(dt.Rows[j][4].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][5].ToString()) == false)
                if (SecureQueryString.IsQueryStringSecure(dt.Rows[j][0].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][2].ToString()) == false || SecureQueryString.IsQueryStringSecure2(dt.Rows[j][3].ToString()) == false || SecureQueryString.IsQueryStringSecure2(dt.Rows[j][4].ToString()) == false || SecureQueryString.IsQueryStringSecure(dt.Rows[j][5].ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }
            #endregion
            */

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (dt.Rows[j][1].ToString() != "")
                    {
                        string qry = objdal.ExecScal("select count(*) from dbo_mdl.tbl_Online_BTS_Vendor where Vendor_Code='" + dt.Rows[j][0].ToString() + "'");
                        if (Convert.ToInt32(qry) > 0)
                        {
                            duplicate_VendorCode += dt.Rows[j][0].ToString() + ",";
                            dup_co++;
                        }
                        else
                        {
                            string insertqry = "insert into dbo_mdl.tbl_Online_BTS_Vendor(Vendor_Code,Vendor_Name,PAN_No,Mdl_VendorEmailID,EmailID,Mobile_no,Vendor_Password)values('";
                            insertqry += dt.Rows[j][0].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][1].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][2].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][3].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][4].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][5].ToString().Replace("'", "''").Trim() + "','" + dt.Rows[j][2].ToString().Replace("'", "''").Trim() + "')";
                            int cntqc = objdal.ExecNonQuery(insertqry);
                            if (cntqc > 0)
                            {
                                unique_VendorCode += dt.Rows[j][0].ToString() + ",";
                                co++;
                            }
                        }
                    }
              
            }

            bindgrid();

            lbl_SuccessCount.Text = "Number of rows uploaded count :" + co + "<br/>";
            lbl_dup_Count.Text = "Number of rows not uploaded count :" + dup_co + "<br/>";

            lbl_SuccessCount.Visible = true;
            lbl_dup_Count.Visible = true;

            if (!string.IsNullOrEmpty(unique_VendorCode))
            {
                unique_VendorCode = unique_VendorCode.TrimEnd(',');
                lbl_msg.Text = "<br/><br/>Vendor Code " + unique_VendorCode + " Records Added in Database<br/>";
                lbl_msg.Visible = true;
            }
            else
            {
                lbl_msg.Visible = false;
            }
            if (!string.IsNullOrEmpty(duplicate_VendorCode))
            {
                duplicate_VendorCode = duplicate_VendorCode.TrimEnd(',');
                lbl_dupmsg.Text = "<br/>Vendor Code " + duplicate_VendorCode + " is Identifided as Duplicate and not inserted.";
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
            //DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(Where);
            DataSet ds = objBCS.Online_BCS_Get_VendorDetail(Where);
            string path = Server.MapPath(ConfigurationManager.AppSettings["BalanceConfirmation"].ToString()) + "Vendor_List.xls";

            if (Directory.Exists(path))
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
            }
            string str = DownloadToExcelData("Vendor_List.xls", "Vendor List", ds);
            System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(Server.MapPath(ConfigurationManager.AppSettings["BalanceConfirmation"].ToString()) + "Vendor_List.xls");
            oExcelWriter.WriteLine(str);
            oExcelWriter.Close();
            Response.Redirect(ConfigurationManager.AppSettings["BalanceConfirmation"].ToString() + "Vendor_List.xls", false);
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
            sTHead += @"<TH vAlign=middle align=left> Vendor Name</TH>";
            sTHead += @"<TH vAlign=middle align=left> PAN No</TH>";
            sTHead += @"<TH vAlign=middle align=left>MDL Vendor Email ID</TH>";
            sTHead += @"<TH vAlign=middle align=left>Vendor Email ID</TH>";
            sTHead += @"<TH vAlign=middle align=left>Vendor Mobile Number</TH>";
            sTHead += @"<TH vAlign=middle align=left> Status</TH>";
            sTHead += @"</TR>";
            for (Index = 0; Index <= ds.Tables[0].Rows.Count - 1; Index++)
            {
                int Index1 = Index + 1;
                sTableData.Append(@"<TR style='background:#FFFFFF'>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + Index1 + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Vendor_Code"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Vendor_Name"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["PAN_No"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Mdl_VendorEmailID"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["EmailID"].ToString() + "</TD>");
                sTableData.Append(@"<TD vAlign=middle align=left>" + ds.Tables[0].Rows[Index]["Mobile_no"].ToString() + "</TD>");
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