using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class control_nature_of_business : AdminPage
{
    DataSet ds = new DataSet();
    IUserModel objuser = new UserModel();
    IMasters objmaster = new Masters_Model();
    IMethods objmethod = new Methods_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                Bind_Gird();
                Get_vendor_list();
                if (Request.QueryString["NBid"] != null)
                {
                    string flag = Request.QueryString["flag"].ToString();
                    if (flag == "U")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["NBid"].ToString()));
                        ds = objmaster.Get_master_Nature_Of_Business_byid(id);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["NB_name"].ToString()))
                            {
                                txt_nateute_business.Text = ds.Tables[0].Rows[0]["NB_name"].ToString();
                            }
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendors_IND"].ToString()))
                            {
                                if (ds.Tables[0].Rows[0]["Vendors_IND"].ToString() == "Y")
                                {
                                    chk_vendor_list.Items[0].Selected = true;
                                }
                            }
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendors_FOR"].ToString()))
                            {
                                if (ds.Tables[0].Rows[0]["Vendors_FOR"].ToString() == "Y")
                                {
                                    chk_vendor_list.Items[1].Selected = true;
                                }
                            }
                            btn_submit.Text = "Update";
                        }
                    }
                }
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

    private void Get_vendor_list()
    {
        try
        {
            ds = objmethod.Vendor_Type();
            chk_vendor_list.Items.Clear();
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    chk_vendor_list.Items.Add(new ListItem(dr1["Vendor_type"].ToString(), dr1["Vendor_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Bind_Gird()
    {
        try
        {
            if (txt_row_start.Text == "")
            {
                txt_row_start.Text = "1";
            }
            int Txt_Row = Convert.ToInt32(txt_row_start.Text.ToString());
            int row_count = Convert.ToInt32(ddl_show_rows.SelectedValue);
            ds = objmaster.Get_master_Nature_Of_Business(Txt_Row, row_count);
            if (ds.Tables[0].Rows.Count > 0)
            { 
                paging.Visible = true;
                Gd_Nature_of_Business.DataSource = ds.Tables[0];
                Gd_Nature_of_Business.DataBind();
                lbl_total_records.Text = " of " + ds.Tables[0].Compute("Max(RecordCount)", "").ToString();
                lbl_pagesize.Text = ddl_show_rows.SelectedValue;
                lbl_pageindex.Text = txt_row_start.Text;
            }
            else
            {
                paging.Visible = false;
                error.Visible = false;
                lbl_error.Text = MessageModel.No_record_found;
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
            Bind_Gird();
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
            if (txt_row_start.Text != "1")
            {
                txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
                Bind_Gird();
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
            Bind_Gird();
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

            txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) + 1).ToString();
            Bind_Gird();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ibtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            Response.Redirect("nature_of_business.aspx?NBid=" + vendor.Encode(id.ToString()) + "&flag=U", false);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (btn_submit.Text.ToString() == "Add")
            {
                object[] Insert = new object[5];
                if (chk_vendor_list.Items[0].Selected == true)
                {
                    Insert[0] = "Y";
                }
                else
                {
                    Insert[0] = "N";
                }
                if (chk_vendor_list.Items[1].Selected == true)
                {
                    Insert[1] = "Y";
                }
                else
                {
                    Insert[1] = "N";
                }
                if (!string.IsNullOrEmpty(txt_nateute_business.Text.ToString()))
                {
                    Insert[2] = Server.HtmlEncode(txt_nateute_business.Text.ToString()).Replace("'", "''");
                }
                else
                {
                    Insert[2] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(Session["Admin_id"].ToString()))
                {
                    Insert[3] = Convert.ToInt32(Session["Admin_id"].ToString());
                }
                else
                {
                    Insert[3] = DBNull.Value;
                }
                Insert[4] = IpAddress();
                string msg = objmaster.Insert_master_Nature_Of_Business(Insert);
                if (msg == "1")
                {
                    success.Visible = true;
                    error.Visible = false;
                    lbl_success.Text = MessageModel.Nature_of_Business_Insert;
                }
                else if (msg == "2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Nature_of_Business_Exits;
                }
            }
            else if (btn_submit.Text.ToString() == "Update")
            {
                if (Request.QueryString["NBid"] != null)
                {
                    object[] Update = new object[6];
                    Update[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["NBid"].ToString()));
                    if (chk_vendor_list.Items[0].Selected == true)
                    {
                        Update[1] = "Y";
                    }
                    else
                    {
                        Update[1] = "N";
                    }
                    if (chk_vendor_list.Items[1].Selected == true)
                    {
                        Update[2] = "Y";
                    }
                    else
                    {
                        Update[2] = "N";
                    }
                    if (!string.IsNullOrEmpty(txt_nateute_business.Text.ToString()))
                    {
                        Update[3] = Server.HtmlEncode(txt_nateute_business.Text.ToString()).Replace("'", "''");
                    }
                    else
                    {
                        Update[3] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(Session["Admin_id"].ToString()))
                    {
                        Update[4] = Convert.ToInt32(Session["Admin_id"].ToString());
                    }
                    else
                    {
                        Update[4] = DBNull.Value;
                    }
                    Update[5] = IpAddress();
                    string msg = objmaster.Update_master_Nature_Of_Business(Update);
                    if (msg == "1")
                    {
                        success.Visible = true;
                        error.Visible = false;
                        lbl_success.Text = MessageModel.Nature_of_Business_Update;
                    }
                    else if (msg == "2")
                    {
                        success.Visible = false;
                        error.Visible = true;
                        lbl_error.Text = MessageModel.Nature_of_Business_Exits;
                    }
                    btn_submit.Text = "Add";
                }
                else
                {
                    Response.Redirect("nature_of_business.aspx", false);
                }
            }
            txt_nateute_business.Text = "";
            chk_vendor_list.Items[0].Selected = false;
            chk_vendor_list.Items[1].Selected = false;
            Bind_Gird();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewExportUtil.Export("Nature_of_Business_List.xls", Gd_Nature_of_Business);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void Gd_Nature_of_Business_RowDataBound(object sender, GridViewRowEventArgs e)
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
}
