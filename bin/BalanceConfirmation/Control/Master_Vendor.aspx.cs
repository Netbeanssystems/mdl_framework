using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using Microsoft.Security.Application;
using ServiceProvider;

public partial class BalanceConfirmation_Control_Master_Vendor : System.Web.UI.Page
{
    #region Object Initialization

    jobportal objdal = new jobportal();
    IApp_AdminMasters objMst = new App_AdminMasters();
    IOnline_BTS_AdminLogin objOnlineBTS = new Online_BTS_AdminLogin();
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();


    #endregion

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            //if (Session["User_id"] == null)
            //{
            //    Response.Redirect("Login.aspx", false);
            //}

            #region check sql injection
            string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
            bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
                  //if (pageurlsts == false)
            //{
            //    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //    return;
            //}
            //if (Request.QueryString != null)
            //{
            //    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
            //    if (sts == false)
            //    {
            //        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
            //        return;
            //    }
            //}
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
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void bindgrid()
    {
        try
        {
            //DataSet ds = objOnlineBTS.Online_BTS_GetVendorData();

            string Where = " Where  Del_Sts='N' ";
            DataSet ds = objBCS.Online_BCS_Get_VendorDetail(Where);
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {

            if (Page.IsValid)
            {
                object[] InsertData = new object[6];
                InsertData[0] = txtVendorCode.Text.ToString();
                InsertData[1] = txt_VendorName.Text.Trim();
                InsertData[2] = txtPanNumber.Text.ToString();
                InsertData[3] = txtEmailID.Text.ToString();
                InsertData[4] = objdal.CreateRandomtext(6);
                InsertData[5] = IpAddress();
                string msg = objOnlineBTS.Online_BTS_InsertVendorDetails(InsertData);
                if (msg == "1")
                {
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Vendor Added Successfully!";
                }
                else if (msg == "2")
                {
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Vendor Already Exists";
                }
                clearData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clearData()
    {
        throw new NotImplementedException();
    }

    protected void btn_update_Click(object sender, EventArgs e)
    {
        try
        {
            bool IsInoutSecure = SecureQueryString.IsQueryStringSecure(txtVendorCode.Text.ToString());
            if (IsInoutSecure == false)
            {
                HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                return;
            }

            if (Page.IsValid)
            {
                string user = Session["User_id"].ToString();

                object[] InsertData = new object[7];
                InsertData[0] = txtVendorCode.Text.ToString();
                InsertData[1] = txt_VendorName.Text.Trim();
                InsertData[2] = txtPanNumber.Text.ToString();
                InsertData[3] = txtEmailID.Text.ToString();
                InsertData[4] = objdal.CreateRandomtext(6);
                InsertData[5] = IpAddress();
                InsertData[6] = hf_VendorId.Value.ToString();

                string msg = objOnlineBTS.Online_BTS_UpdateVendorDetails(InsertData);

                if (msg == "1")
                {
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Trade Name Updated Successfully!";
                }
                else if (msg == "2")
                {
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Maroon;
                    lblMessage.Text = "Trade Name Already Exists";
                }
                btn_update.Visible = false;
                btn_submit.Visible = true;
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

    protected void gd_trade_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("Modify"))
            {
                string trade_id = e.CommandArgument.ToString();
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lbl_Vendor_Code = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Vendor_Code");
                Label lbl_Vendor_Name = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Vendor_Name");
                Label lbl_PAN_No = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_PAN_No");
                Label lbl_EmailID = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_EmailID");

                hf_VendorId.Value = trade_id.ToString();

                txtVendorCode.Text = lbl_Vendor_Code.Text;
                txt_VendorName.Text = lbl_Vendor_Name.Text;
                txtPanNumber.Text = lbl_PAN_No.Text;
                txtEmailID.Text = lbl_EmailID.Text;

                btn_submit.Visible = false;
                btn_update.Visible = true;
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