using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using Microsoft.Security.Application;
using ServiceProvider;
public partial class BillTrackingSystem_Control_AddVendorBill : System.Web.UI.Page
{
    #region Object Initialization

    jobportal objdal = new jobportal();
    IApp_AdminMasters objMst = new App_AdminMasters();
    IOnline_BTS_AdminLogin objOnlineBTS = new Online_BTS_AdminLogin();

    #endregion

    #region Page Load

    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                bindgrid();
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

                #region SQl Injection Input
                if (SecureQueryString.IsQueryStringSecure(txtVendorCode.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txtdiscipline.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txtInvoiceNumber.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txtInvoiceDate.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtPONumber.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtSAPInvoiceNumber.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtReceiptDate.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtPaymentDocNumber.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtPaymentDate.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtPaidAmount.Text.ToString()) == false)
                {
                    Response.Redirect("../Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                #endregion

                object[] InsertData = new object[13];
                InsertData[0] = xssFilter(txtVendorCode.Text.ToString()).Trim();
                InsertData[1] = xssFilter(txtdiscipline.Text.ToString()).Trim();
                InsertData[2] = xssFilter(txtInvoiceNumber.Text.ToString());
                if (!string.IsNullOrEmpty(txtInvoiceDate.Text.ToString()))
                {
                    InsertData[3] =  txtInvoiceDate.Text.ToString().Replace('/', '.'); 
                }
                else
                {
                    InsertData[3] = string.Empty;
                }
               
                InsertData[4] = xssFilter(txtPONumber.Text.ToString());
                InsertData[5] = xssFilter(txtSAPInvoiceNumber.Text.ToString());
                if (!string.IsNullOrEmpty(txtReceiptDate.Text.ToString()))
                {
                    InsertData[6] = txtReceiptDate.Text.ToString().Replace('/', '.');
                }
                else
                {
                    InsertData[6] = string.Empty;
                }
            
                InsertData[7] = xssFilter(txtPaymentDocNumber.Text.ToString());
                if (!string.IsNullOrEmpty(txtPaymentDate.Text.ToString()))
                {
                    InsertData[8] = txtPaymentDate.Text.ToString().Replace('/', '.'); 
                }
                else
                {
                    InsertData[8] = string.Empty;
                }
                InsertData[9] = xssFilter(txtPaidAmount.Text.ToString());
                InsertData[10] = ddlPaidStatus.SelectedItem.Text.ToString();
                InsertData[11] = IpAddress();
                if (!String.IsNullOrEmpty(hf_BillId.Value.ToString()))
                {
                    InsertData[12] = hf_BillId.Value.ToString();
                }
                else
                {
                    InsertData[12] = DBNull.Value;
                }
                string msg = objOnlineBTS.Online_BTS_InsertVendorBills(InsertData);
                if (msg == "1")
                {
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Vendor Bill Added Successfully!";
                    clearData();
                }
                else if (msg == "2")
                {
                    btn_submit.Text = "Add";
                    bindgrid();
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Vendor Bill Updated Successfully!";
                    clearData();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clearData()
    {
        txtdiscipline.Text = String.Empty;
        txtInvoiceDate.Text = String.Empty;
        txtInvoiceNumber.Text = String.Empty;
        txtPaidAmount.Text = String.Empty;
        txtPaymentDate.Text = String.Empty;
        txtPaymentDocNumber.Text = String.Empty;
        txtPONumber.Text = String.Empty;
        txtReceiptDate.Text = String.Empty;
        txtSAPInvoiceNumber.Text = String.Empty;
        txtVendorCode.Text = String.Empty;
        hf_BillId.Value = String.Empty;
        ddlPaidStatus.ClearSelection();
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
                lblMessage.Visible = false;
                string Bill_Id = e.CommandArgument.ToString();
                GridViewRow row;
                row = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
                Label lbl_Vendor_Code = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Vendor_Code");
                Label lbl_Discipline = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Discipline");
                Label lbl_Invoice_Number = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Invoice_Number");
                Label lbl_Invoice_Date = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Invoice_Date");
                Label lbl_PurchaseOrderNumber = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_PurchaseOrderNumber");
                Label lbl_SAP_InvoiceNumber = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_SAP_InvoiceNumber");
                Label lbl_Receipt_Date = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Receipt_Date");
                Label lbl_payment_Document_Number = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_payment_Document_Number");
                Label lbl_Payment_Date = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Payment_Date");
                Label lbl_Paid_Status = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Paid_Status");
                Label lbl_Paid_Amount = (Label)gd_trade_list.Rows[row.RowIndex].FindControl("lbl_Paid_Amount");
               
                hf_BillId.Value = Bill_Id.ToString();
                txtdiscipline.Text = lbl_Discipline.Text.ToString();
                txtInvoiceDate.Text = lbl_Invoice_Date.Text.Replace('.', '/');
                txtInvoiceNumber.Text = lbl_Invoice_Number.Text;
                txtPaidAmount.Text = lbl_Paid_Amount.Text;

                
                txtPaymentDate.Text = lbl_Payment_Date.Text.Replace('.', '/');
                txtPaymentDocNumber.Text = lbl_payment_Document_Number.Text;
                txtPONumber.Text = lbl_PurchaseOrderNumber.Text;
                txtReceiptDate.Text = lbl_Receipt_Date.Text.Replace('.', '/');
                txtSAPInvoiceNumber.Text = lbl_SAP_InvoiceNumber.Text;
                txtVendorCode.Text = lbl_Vendor_Code.Text;
                ddlPaidStatus.SelectedValue = lbl_Paid_Status.Text.ToUpper().ToString();
                btn_submit.Text = "Update";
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
                string Success = objOnlineBTS.Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(Data);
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
                string Success = objOnlineBTS.Online_BTS_Online_BTS_Vendor_Bill_AppBlkDelSts_ids(Data);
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
        if (!string.IsNullOrEmpty(txt_Vendor_Code.Text.ToString()))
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

    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
}