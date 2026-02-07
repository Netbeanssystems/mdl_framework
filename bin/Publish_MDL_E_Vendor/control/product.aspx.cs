using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class control_product : VendorPortalAdminSession
{
     
    DataSet ds = new DataSet();
    IUserModel objuser = new UserModel();
    IMasters objmaster = new Masters_Model();
    ITransactionLog objtransaction = new TransactionLogModel();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {            
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                Bind_Gird();
                if (Request.QueryString["Productid"] != null || Request.QueryString["flag"] != null)
                {
                    string flag = Request.QueryString["flag"].ToString();
                    if (flag == "U")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["Productid"].ToString()));
                        ds = objmaster.Get_master_Product_byid(id);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            txt_product.Text = ds.Tables[0].Rows[0]["product_name"].ToString();
                            btn_submit.Text = "Update";
                        }
                    }
                    if (flag == "D")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["Productid"].ToString()));
                        object[] Delete = new object[1];
                        Delete[0] = id;
                        string msg = objmaster.Delete_master_Product(Delete);
                        if (msg == "1")
                        {
                            error.Visible = false;
                            lbl_error.Text = MessageModel.Product_Delete;
                            #region TransactionLog
                            object[] transaction = new object[10];
                            transaction[0] = "dbo.tbl_product";
                            transaction[1] = id;
                            transaction[2] = "Delete";
                            transaction[3] = DateTime.Now.ToString();
                            if (!string.IsNullOrEmpty(Session["Admin_id"].ToString()))
                            {
                                transaction[4] = Convert.ToInt32(Session["Admin_id"].ToString());
                            }

                            transaction[5] = IpAddress();
                            string log = objtransaction.Insert_transaction_log(transaction);


                            #endregion
                        }
                        Bind_Gird();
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
            ds = objmaster.Get_master_Product(Txt_Row, row_count);
            if (ds.Tables[0].Rows.Count > 0)
            {             
                paging.Visible = true;
                Gd_Product.DataSource = ds.Tables[0];
                Gd_Product.DataBind();
                lbl_total_records.Text = " of " + ds.Tables[0].Compute("Max(RecordCount)", "").ToString();
                lbl_pagesize.Text = ddl_show_rows.SelectedValue;
                lbl_pageindex.Text = txt_row_start.Text;
            }
            else
            {
                paging.Visible = false;
                error.Visible = true;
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
            Bind_Gird();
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
            Response.Redirect("product.aspx?Productid=" + vendor.Encode(id.ToString()) + "&flag=U", false);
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
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            Response.Redirect("product.aspx?Productid=" + vendor.Encode(id.ToString()) + "&flag=D", false);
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
            if (btn_submit.Text.ToString() == "Add")
            {
                object[] Insert = new object[3];
                if (!string.IsNullOrEmpty(txt_product.Text.ToString()))
                {
                    Insert[0] = Server.HtmlEncode(txt_product.Text.ToString()).Replace("'", "''");
                }
                else
                {
                    Insert[0] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(Session["Admin_id"].ToString()))
                {
                    Insert[1] = Convert.ToInt32(Session["Admin_id"].ToString());
                }
                else
                {
                    Insert[1] = DBNull.Value;
                }
                Insert[2] = IpAddress();
                string msg = objmaster.Insert_master_Product(Insert);
                if (msg == "1")
                {
                    success.Visible = true;
                    error.Visible = false;
                    lbl_success.Text = MessageModel.Product_Insert;
                }
                else if (msg == "2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Product_Exits;
                }

            }
            else if (btn_submit.Text.ToString() == "Update")
            {
                if (Request.QueryString["Productid"] != null)
                {
                    object[] Update = new object[4];
                    Update[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["Productid"].ToString()));
                    if (!string.IsNullOrEmpty(txt_product.Text.ToString()))
                    {
                        Update[1] = Server.HtmlEncode(txt_product.Text.ToString()).Replace("'", "''");
                    }
                    else
                    {
                        Update[1] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(Session["Admin_id"].ToString()))
                    {
                        Update[2] = Convert.ToInt32(Session["Admin_id"].ToString());
                    }
                    else
                    {
                        Update[2] = DBNull.Value;
                    }
                    Update[3] = IpAddress();
                    string msg = objmaster.Update_master_Product(Update);
                    if (msg == "1")
                    {
                        success.Visible = true;
                        error.Visible = false;
                        lbl_success.Text = MessageModel.Product_Update;
                    }
                    else if (msg == "2")
                    {
                        success.Visible = false;
                        error.Visible = true;
                        lbl_error.Text = MessageModel.Product_Exits;
                    }
                    btn_submit.Text = "Add";
                }
                else
                {
                    Response.Redirect("product.aspx",false);
                }
            }
            txt_product.Text = "";
            Bind_Gird();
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
    protected void lbtn_download_excel_Click(object sender, EventArgs e)
    {
        try
        {
            GridViewExportUtil.Export("Product_List.xls", Gd_Product);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void Gd_Product_RowDataBound(object sender, GridViewRowEventArgs e)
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
