using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class control_enquiry_list : VendorPortalAdminSession
{

    IEnquiry objenquiry = new EnquiryModel();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                Get_all_List();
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
            BindGrid_Search();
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
            dv = objenquiry.Get_Enquiry_List(SearchParas);
            Grid_excel.DataSource = dv;
            Grid_excel.DataBind();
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
                success.Visible = false;
                error.Visible = true;             
                GridView1.Visible = false;
                lbl_error.Text = MessageModel.No_record_found;
                dv_paging.Visible = false;
                Download.Visible = false;
            }
            else
            {
                success.Visible = false;
                error.Visible = false;            
                GridView1.Visible = true;
                dv_paging.Visible = true;
                Download.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void txt_row_start_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedValue == "Select")
            {
                Get_all_List();
            }
            else
            {
                BindGrid_Search();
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
            if (ddl_search_by.SelectedValue == "Select")
            {
                Get_all_List();
            }
            else
            {
                BindGrid_Search();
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
            if (ddl_search_by.SelectedValue == "Select")
            {
                if (txt_row_start.Text != "1")
                {
                    txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
                    Get_all_List();
                }
            }
            else
            {
                if (txt_row_start.Text != "1")
                {
                    txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
                    BindGrid_Search();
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
            if (ddl_search_by.SelectedValue == "Select")
            {
                txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) + 1).ToString();
                Get_all_List();
            }
            else
            {
                txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) + 1).ToString();
                BindGrid_Search();
            }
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
            if (e.Row.RowIndex < 0)
                return;
            Label lbl_SRNo = (Label)e.Row.FindControl("lbl_SRNo");
            Label SRL = (Label)e.Row.FindControl("SRL");
            int no = Convert.ToInt32(SRL.Text);
            int SR = no + (Convert.ToInt32(ddl_show_rows.SelectedValue) * (Convert.ToInt32(txt_row_start.Text) - 1));
            lbl_SRNo.Text = Convert.ToString(SR);
            Label lbl_del_sts = (Label)e.Row.FindControl("lbl_del_sts");
            Label lbl_ans_sts = (Label)e.Row.FindControl("lbl_ans_sts");
            ImageButton ibtn_answer = (ImageButton)e.Row.FindControl("ibtn_answer");
            if (lbl_ans_sts.Text == "N")
            {
                ibtn_answer.ImageUrl = "images/icon_unanswered.png";
                ibtn_answer.ToolTip = "unanswer";
            }
            else
            {
                ibtn_answer.ImageUrl = "images/icon_answered.png";
                ibtn_answer.ToolTip = "answer";
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);

        }
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Answer")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                object[] insertData = new object[2];
                insertData[0] = id;
                objenquiry.Update_Enquiry_Ans_sts(insertData);
                GridViewRow row;
                row = (GridViewRow)((ImageButton)e.CommandSource).Parent.Parent;
                ImageButton ibtn_answer = (ImageButton)row.FindControl("ibtn_answer");
                ibtn_answer.ImageUrl = "images/icon_answered.png";
            }
            Get_all_List();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void BindGrid_Search()
    {
        try
        {
            string path = Page.AppRelativeVirtualPath;
            string pagename = path.Replace("~/", "");
            object[] SearchParas = new object[5];
            object[] SearchParas1 = new object[4];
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
            SearchParas1[0] = Convert.ToInt32("1");
            string count = lbl_total_records.Text.Substring(lbl_total_records.Text.IndexOf("of") + 3, lbl_total_records.Text.Length - (lbl_total_records.Text.IndexOf("of") + 3));
            SearchParas1[1] = Convert.ToInt32(count);
            SearchParas1[2] = SearchCriteria();
            ds = objenquiry.Get_Enquiry_Search(SearchParas);
            ds1 = objenquiry.Get_Enquiry_Search(SearchParas);
            Grid_excel.DataSource = ds1.Tables[0];
            Grid_excel.DataBind();
            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();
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
                success.Visible = false;
                error.Visible = false;              
                GridView1.Visible = true;
                dv_paging.Visible = true;
                Download.Visible = true;
            }
            else
            {  
                dv_paging.Visible = false;
                success.Visible = false;
                error.Visible = true;
                GridView1.Visible = false;               
                lbl_error.Text = MessageModel.No_record_found;              
                Download.Visible = false;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public string SearchCriteria()
    {

        string criteria = " and ";
        if (ddl_search_by.SelectedItem.Text == "Name")
        {
            criteria += "login_vendor_company_name LIKE '%" + txt_search_by.Text + "%' and ";
        }
        if (ddl_search_by.SelectedItem.Text == "Email")
        {
            criteria += "login_user_name LIKE '%" + txt_search_by.Text + "%' and ";
        }
        if (ddl_search_by.SelectedItem.Text == "Enquiry Date")
        {
            criteria += "Convert(varchar(50),Enquiry_date,103) LIKE '%" + txt_search_by.Text + "%' and ";
        }
        if (!criteria.Trim().Equals(""))
            criteria = criteria.Substring(0, criteria.Length - 5);
        if (criteria.Trim().Equals("and"))
            criteria = "";
        return criteria;

    }

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewExportUtil.Export("Enquiry_List.xls", Grid_excel);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ibtn_delete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int id1 = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            object[] insertData = new object[2];
            insertData[0] = id1;
            objenquiry.Update_Enquiry_Del_sts(insertData);
            Get_all_List();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ibtn_answer_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void ddl_search_by_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_search_by.SelectedValue == "Select")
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
}
