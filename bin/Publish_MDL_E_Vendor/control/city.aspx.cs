using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using DataProvider;
using ServiceProvider;
using MdlVendor;
public partial class control_state : VendorPortalAdminSession
{
    vendor vendor = new vendor();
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
                Get_Factory_Country();
                if (Request.QueryString["Cityid"] != null || Request.QueryString["flag"] != null)
                {
                    string flag = Request.QueryString["flag"].ToString();
                    if (flag == "U")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["Cityid"].ToString()));
                        ds = objmaster.Get_master_City_byid(id);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            ddl_country.SelectedValue = ds.Tables[0].Rows[0]["city_country_id"].ToString();
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["city_country_id"].ToString()))
                            {
                                Get_State_byid(Convert.ToInt32(ds.Tables[0].Rows[0]["city_country_id"].ToString()));
                                ddl_State.SelectedValue = ds.Tables[0].Rows[0]["city_state_id"].ToString();
                            }
                            txt_City.Text = ds.Tables[0].Rows[0]["city_name"].ToString();
                            btn_submit.Text = "Update";
                        }
                    }
                    if (flag == "D")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["Cityid"].ToString()));
                        object[] Delete = new object[1];
                        Delete[0] = id;
                        string msg = objmaster.Delete_master_City(Delete);
                        if (msg == "1")
                        {
                            success.Visible = true;
                            lbl_success.Text = MessageModel.City_Delete;
                            #region TransactionLog
                            object[] transaction = new object[10];
                            transaction[0] = "dbo.tbl_city";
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

    private void Get_Factory_Country()
    {
        try
        {
            ds = objuser.Get_County();
            ddl_country.Items.Clear();
            ddl_State.Items.Add(new ListItem("Select", "0"));
            ddl_country.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_country.Items.Add(new ListItem(dr1["country_name"].ToString(), dr1["country_id"].ToString()));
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
            ds = objmaster.Get_master_City(Txt_Row, row_count);
            if (ds.Tables[0].Rows.Count > 0)
            {             
                paging.Visible = true;
                Gd_city.DataSource = ds.Tables[0];
                Gd_city.DataBind();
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
            Response.Redirect("city.aspx?Cityid=" + vendor.Encode(id.ToString()) + "&flag=U", false);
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
            Response.Redirect("city.aspx?Cityid=" + vendor.Encode(id.ToString()) + "&flag=D", false);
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
                object[] Insert = new object[5];
                if (!string.IsNullOrEmpty(txt_City.Text.ToString()))
                {
                    Insert[0] = Server.HtmlEncode(txt_City.Text.ToString()).Replace("'", "''");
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
                if (ddl_State.SelectedIndex > 0)
                {
                    Insert[2] = ddl_State.SelectedValue;
                }
                else
                {
                    Insert[2] = DBNull.Value;
                }
                if (ddl_country.SelectedIndex > 0)
                {
                    Insert[3] = ddl_country.SelectedValue;
                }
                else
                {
                    Insert[3] = DBNull.Value;
                }
                Insert[4] = IpAddress();
                string msg = objmaster.Insert_master_City(Insert);
                if (msg == "1")
                {
                    error.Visible = false;
                    success.Visible = true;
                    lbl_success.Text = MessageModel.City_Insert;
                }
                else if (msg == "2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.City_Exits;
                }
            }
            else if (btn_submit.Text.ToString() == "Update")
            {
                if (Request.QueryString["Cityid"] != null)
                {
                    object[] Update = new object[6];
                    Update[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["Cityid"].ToString()));
                    if (!string.IsNullOrEmpty(txt_City.Text.ToString()))
                    {
                        Update[1] = Server.HtmlEncode(txt_City.Text.ToString()).Replace("'", "''");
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
                    if (ddl_State.SelectedIndex > 0)
                    {
                        Update[3] = ddl_State.SelectedValue;
                    }
                    else
                    {
                        Update[3] = DBNull.Value;
                    }
                    if (ddl_country.SelectedIndex > 0)
                    {
                        Update[4] = ddl_country.SelectedValue;
                    }
                    else
                    {
                        Update[4] = DBNull.Value;
                    }
                    Update[5] = IpAddress();
                    string msg = objmaster.Update_master_City(Update);
                    if (msg == "1")
                    {
                        error.Visible = false;
                        success.Visible = true;
                        lbl_success.Text = MessageModel.City_Update;
                    }
                    else if (msg == "2")
                    {
                        success.Visible = false;
                        error.Visible = true;
                        lbl_error.Text = MessageModel.City_Exits;
                    }
                    btn_submit.Text = "Add";
                }
                else
                {
                    Response.Redirect("city.aspx",false); 
                }
            }
            txt_City.Text = "";
            ddl_State.SelectedValue = "0";
            ddl_country.SelectedValue = "0";
            Bind_Gird();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_country_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_country.SelectedIndex > 0)
            {
                Get_State_byid(Convert.ToInt32(ddl_country.SelectedValue.ToString()));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_State_byid(int id)
    {
        try
        {
            DataSet dt = new DataSet();
            dt = objuser.Get_State(id);
            ddl_State.Items.Clear();
            ddl_State.Items.Add(new ListItem("Select", "0"));
            if (dt.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in dt.Tables[0].Rows)
                {
                    ddl_State.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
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
            GridViewExportUtil.Export("City.xls", Gd_city);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void Gd_city_RowDataBound(object sender, GridViewRowEventArgs e)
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
