using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataProvider;
using ServiceProvider;
using MdlVendor;
public partial class control_bill_status_list : VendorPortalAdminSession
{
    ITrackBill objtrack = new TrackBills();
    
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                Get_all_List();
                Bind_Gird_Excel();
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
        try
        {
            txt_row_start.Text = "1";
            Get_List();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);

        }
    }

    private void Get_all_List()
    {
        try
        {
            if (txt_row_start.Text == "")
            {
                txt_row_start.Text = "1";
            }
            object[] SearchParas = new object[4];
            DataView dv = new DataView();
            SearchParas[0] = Convert.ToInt32(txt_row_start.Text);
            SearchParas[1] = Convert.ToInt32(ddl_show_rows.SelectedValue);
            dv = objtrack.Get_Track_Bill_for_admin(SearchParas);
            GridView1.DataSource = dv;
            GridView1.DataBind();
            string totalRecords = "";
            if (dv.Table.Rows.Count > 0)
            {
                totalRecords = dv.Table.Compute("Max(RecordCount)", "").ToString();
            }
            else
            {
                totalRecords = "0";
            }
            lbl_total_records.Text = " of " + dv.Table.Compute("Max(RecordCount)", "").ToString();
            if (GridView1.Rows.Count < Convert.ToInt32(ddl_show_rows.SelectedValue) || GridView1.Rows.Count == Convert.ToInt32(totalRecords))
                ibtn_next.Visible = false;
            else
                ibtn_next.Visible = true;
            if (txt_row_start.Text != "1")
            {
                lbl_pageindex.Text = (Convert.ToInt32(txt_row_start.Text) * Convert.ToInt32(ddl_show_rows.SelectedValue) - (Convert.ToInt32(ddl_show_rows.SelectedValue)) + 1).ToString();
                lbl_pagesize.Text = (Convert.ToInt32(ddl_show_rows.SelectedValue) * Convert.ToInt32(txt_row_start.Text)).ToString();
            }
            else
            {
                lbl_pagesize.Text = ddl_show_rows.SelectedValue;
                lbl_pageindex.Text = txt_row_start.Text;
            }
            if (Convert.ToInt32(lbl_pagesize.Text) > Convert.ToInt32(totalRecords))
            {
                lbl_pagesize.Text = totalRecords;
            }
            if (dv.Table.Rows.Count == 0)
            {
                error.Visible = true;
                lbl_error.Text = MessageModel.No_record_found;
                lbtn_downloadExcel.Visible = false;
                dv_paging.Visible = false;
                LNK_ALL.Visible = false;
            }
            else
            {
                error.Visible = false;
                lbtn_downloadExcel.Visible = true;
                dv_paging.Visible = true;
                LNK_ALL.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_List()
    {
        try
        {
            if (txt_row_start.Text == "")
            {
                txt_row_start.Text = "1";
            }
            object[] SearchParas = new object[4];
            object[] SearchParas1 = new object[4];
            DataView dv = new DataView();
            DataSet ds = new DataSet();
            DataSet ds1 = new DataSet();
            SearchParas[0] = Convert.ToInt32(txt_row_start.Text);
            SearchParas[1] = Convert.ToInt32(ddl_show_rows.SelectedValue);
            if (txt_row_start.Text != "1")
            {
                SearchParas[0] = Convert.ToInt32(txt_row_start.Text) * Convert.ToInt32(ddl_show_rows.SelectedValue) - (Convert.ToInt32(ddl_show_rows.SelectedValue)) + 1;
                SearchParas[1] = Convert.ToInt32(ddl_show_rows.SelectedValue) * Convert.ToInt32(txt_row_start.Text);
            }
            SearchParas[2] = SearchCriteria();
            //download to excel
            SearchParas1[0] = Convert.ToInt32("1");
            string count = lbl_total_records.Text.Substring(lbl_total_records.Text.IndexOf("of") + 3, lbl_total_records.Text.Length - (lbl_total_records.Text.IndexOf("of") + 3));
            SearchParas1[1] = Convert.ToInt32(count);
            SearchParas1[2] = SearchCriteria();
            ds1 = objtrack.Get_Track_Bill_Search_for_admin(SearchParas1);
            ds = objtrack.Get_Track_Bill_Search_for_admin(SearchParas);
            Grid_Excel.DataSource = ds1.Tables[0];
            Grid_Excel.DataBind();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();
                error.Visible = false;
                GridView1.Visible = true;
                LNK_ALL.Visible = true;
                lbtn_downloadExcel.Visible = true;
                dv_paging.Visible = true;
                td_download_to_excel.Visible = true;
            }
            else
            {
                td_download_to_excel.Visible = false;
                dv_paging.Visible = false;
                GridView1.Visible = false;
                LNK_ALL.Visible = false;
                lbtn_downloadExcel.Visible = false;
                error.Visible = true;
                success.Visible = false;
                lbl_error.Text = MessageModel.No_record_found;
            }
            string totalRecords = ds.Tables[1].Rows[0]["recordsCount"].ToString();
            lbl_total_records.Text = " of " + ds.Tables[1].Rows[0]["recordsCount"].ToString();
            if (GridView1.Rows.Count < Convert.ToInt32(ddl_show_rows.SelectedValue) || GridView1.Rows.Count == Convert.ToInt32(totalRecords))
                ibtn_next.Visible = false;
            else
                ibtn_next.Visible = true;
            if (txt_row_start.Text != "1")
            {
                lbl_pageindex.Text = (Convert.ToInt32(txt_row_start.Text) * Convert.ToInt32(ddl_show_rows.SelectedValue) - (Convert.ToInt32(ddl_show_rows.SelectedValue)) + 1).ToString();
                lbl_pagesize.Text = (Convert.ToInt32(ddl_show_rows.SelectedValue) * Convert.ToInt32(txt_row_start.Text)).ToString();
            }
            else
            {
                lbl_pagesize.Text = ddl_show_rows.SelectedValue;
                lbl_pageindex.Text = txt_row_start.Text;
            }
            if (Convert.ToInt32(lbl_pagesize.Text) > Convert.ToInt32(totalRecords))
            {
                lbl_pagesize.Text = totalRecords;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public string SearchCriteria()
    {
        string criteria = " where ";
        if (ddl_search_by.SelectedItem.Text == "Vendor Code")
        {
            criteria += "Excel_vendor_code LIKE '%" + Server.HtmlEncode(txt_search_by.Text).Replace("'", "''") + "%' and ";
        }
        if (ddl_search_by.SelectedItem.Text == "Vendor Invoice No")
        {
            criteria += "Excel_vendor_invoice_no LIKE '" + Server.HtmlEncode(txt_search_by.Text).Replace("'", "''") + "%' and ";
        }
        else if (ddl_search_by.SelectedItem.Text == "Purchase Order No")
        {
            criteria += "Excel_P_O_No LIKE '%" + Server.HtmlEncode(txt_search_by.Text).Replace("'", "''") + "%' and ";
        }
        else if (ddl_search_by.SelectedItem.Text == "SAP Invoice No")
        {
            criteria += "Excel_sap_invoice_no LIKE '" + Server.HtmlEncode(txt_search_by.Text).Replace("'", "''") + "%' and ";
        }
        else if (ddl_search_by.SelectedItem.Text == "Clearing Document No")
        {
            criteria += "Excel_clrng_doc_no LIKE '" + Server.HtmlEncode(txt_search_by.Text).Replace("'", "''") + "%' and ";
        }
        if (!criteria.Trim().Equals(""))
            criteria = criteria.Substring(0, criteria.Length - 5);
        if (criteria.Trim().Equals("where"))
            criteria = "";
        return criteria;
    }

    protected void txt_row_start_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedItem.Text == "Select")
            {
                Get_all_List();
            }
            else
            {
                Get_List();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_show_rows_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedItem.Text == "Select")
            {
                Get_all_List();
            }
            else
            {
                Get_List();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ibtn_previous_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedItem.Text == "Select")
            {
                if (txt_row_start.Text != "1")
                {
                    txt_search_by.Text = "";
                    txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
                    Get_all_List();
                }
            }
            else
            {
                if (txt_row_start.Text != "1")
                {
                    txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
                    Get_List();
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ibtn_next_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedItem.Text == "Select")
            {
                txt_search_by.Text = "";
                txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) + 1).ToString();
                Get_all_List();
            }
            else
            {
                txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) + 1).ToString();
                Get_List();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void lbtn_downloadExcel_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewExportUtil.Export("Bill status list.xls", Grid_Excel);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lbl_SRNo = (Label)e.Row.FindControl("lbl_SRNo");
                Label SRL = (Label)e.Row.FindControl("SRL");
                int no = Convert.ToInt32(SRL.Text);
                int SR = no + (Convert.ToInt32(ddl_show_rows.SelectedValue) * (Convert.ToInt32(txt_row_start.Text) - 1));
                lbl_SRNo.Text = Convert.ToString(SR);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Bind_Gird_Excel()
    {
        try
        {
            DataView dv = new DataView();
            object[] SearchParas = new object[4];
            SearchParas[0] = Convert.ToInt32("1");
            string count = lbl_total_records.Text.Substring(lbl_total_records.Text.IndexOf("of") + 3, lbl_total_records.Text.Length - (lbl_total_records.Text.IndexOf("of") + 3));
            SearchParas[1] = Convert.ToInt32(count);
            dv = objtrack.Get_Track_Bill_for_admin(SearchParas);
            Grid_Excel.DataSource = dv;
            Grid_Excel.DataBind();
            lbl_total_records.Text = " of " + dv.Table.Compute("Max(RecordCount)", "").ToString();
            lbl_pagesize.Text = ddl_show_rows.SelectedValue;
            lbl_pageindex.Text = txt_row_start.Text;
            if (dv.Table.Rows.Count == 0)
            {
                error.Visible = true;
                lbl_error.Text = MessageModel.No_record_found;
                lbtn_downloadExcel.Visible = false;
                dv_paging.Visible = false;
                LNK_ALL.Visible = false;
            }
            else
            {
                error.Visible = false;
                lbtn_downloadExcel.Visible = true;
                dv_paging.Visible = true;
                LNK_ALL.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_search_by_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedItem.Text == "Select")
            {
                txt_search_by.Text = "";
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            txt_row_start.Text = "";
            Get_all_List();
            ddl_search_by.SelectedIndex = 0;
            txt_search_by.Text = "";
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;

            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        try
        {
            if (txt_row_start.Text == "")
            {
                txt_row_start.Text = "1";
            }
            object[] SearchParas = new object[4];
            DataView dv = new DataView();
            SearchParas[0] = Convert.ToInt32(txt_row_start.Text);
            SearchParas[1] = Convert.ToInt32(ddl_show_rows.SelectedValue);
            dv = objtrack.Get_Track_Bill_for_admin(SearchParas);
            GridView1.DataSource = dv;
            GridView1.DataBind();
            string totalRecords = "";
            if (dv.Table.Rows.Count > 0)
            {
                totalRecords = dv.Table.Compute("Max(RecordCount)", "").ToString();
            }
            else
            {
                totalRecords = "0";
            }
            lbl_total_records.Text = " of " + dv.Table.Compute("Max(RecordCount)", "").ToString();
            if (GridView1.Rows.Count < Convert.ToInt32(ddl_show_rows.SelectedValue) || GridView1.Rows.Count == Convert.ToInt32(totalRecords))
                ibtn_next.Visible = false;
            else
                ibtn_next.Visible = true;
            if (txt_row_start.Text != "1")
            {
                lbl_pageindex.Text = (Convert.ToInt32(txt_row_start.Text) * Convert.ToInt32(ddl_show_rows.SelectedValue) - (Convert.ToInt32(ddl_show_rows.SelectedValue)) + 1).ToString();
                lbl_pagesize.Text = (Convert.ToInt32(ddl_show_rows.SelectedValue) * Convert.ToInt32(txt_row_start.Text)).ToString();
            }
            else
            {
                lbl_pagesize.Text = ddl_show_rows.SelectedValue;
                lbl_pageindex.Text = txt_row_start.Text;
            }
            if (Convert.ToInt32(lbl_pagesize.Text) > Convert.ToInt32(totalRecords))
            {
                lbl_pagesize.Text = totalRecords;
            }
            if (dv.Table.Rows.Count == 0)
            {
                error.Visible = true;
                lbl_error.Text = MessageModel.No_record_found;
                lbtn_downloadExcel.Visible = false;
                dv_paging.Visible = false;
                LNK_ALL.Visible = false;
            }
            else
            {
                error.Visible = false;
                lbtn_downloadExcel.Visible = true;
                dv_paging.Visible = true;
                LNK_ALL.Visible = true;
            }
            dv.Sort = sortExpression + direction;
            GridView1.DataSource = dv;
            GridView1.DataBind();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}
