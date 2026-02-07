using System;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using DataProvider;
using System.Web.UI;
using MdlVendor;
public partial class control_bank_ac_type : VendorPortalAdminSession
{
    DataSet ds = new DataSet();
    IMasters objmaster = new Masters_Model();
    ITransactionLog objtransaction = new TransactionLogModel();
    IUserModel objuser = new UserModel();
    IAdmin objadmin = new AdminModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                Bind_Gird();
                if (Request.QueryString["bank_ac_typeid"] != null || Request.QueryString["flag"] != null)
                {
                    string flag = Request.QueryString["flag"].ToString();
                    if (flag == "U")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["bank_ac_typeid"].ToString()));
                        ds = objmaster.Get_master_Bank_Type_byid(id);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            txt_ba_typenk_acc.Text = ds.Tables[0].Rows[0]["bank_ac_type_name"].ToString();
                            btn_submit.Text = "Update";
                        }
                    }
                    if (flag == "D")
                    {
                        int id = Convert.ToInt32(vendor.Decode(Request.QueryString["bank_ac_typeid"].ToString()));
                        object[] Delete = new object[1];
                        Delete[0] = id;
                        string msg = objmaster.Delete_master_Bank_Type(Delete);
                        if (msg == "1")
                        {
                            success.Visible = true;
                            lbl_success.Text = MessageModel.bank_ac_type_Delete;
                            #region TransactionLog
                            object[] transaction = new object[10];
                            transaction[0] = "dbo.tbl_bank_ac_type";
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
            ds = objmaster.Get_master_Bank_Type(Txt_Row, row_count);
            if (ds.Tables[0].Rows.Count > 0)
            {
                paging.Visible = true;
                Gd_bank_ac_type.DataSource = ds.Tables[0];
                Gd_bank_ac_type.DataBind();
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
            txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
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
            txt_row_start.Text = (Convert.ToInt32(txt_row_start.Text) - 1).ToString();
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
            Response.Redirect("bank_ac_type.aspx?bank_ac_typeid=" + vendor.Encode(id.ToString()) + "&flag=U", false);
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
            Response.Redirect("bank_ac_type.aspx?bank_ac_typeid=" + vendor.Encode(id.ToString()) + "&flag=D", false);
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
            GridViewExportUtil.Export("Bank Type.xls", Gd_bank_ac_type);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void Gd_bank_ac_type_RowDataBound(object sender, GridViewRowEventArgs e)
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (btn_submit.Text.ToString() == "Add")
            {
                object[] Insert = new object[3];
                if (!string.IsNullOrEmpty(txt_ba_typenk_acc.Text.ToString()))
                {
                    Insert[0] = Server.HtmlEncode(txt_ba_typenk_acc.Text.ToString()).Replace("'", "''");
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
                string msg = objmaster.Insert_master_Bank_Type(Insert);
                if (msg == "1")
                {
                    error.Visible = false;
                    success.Visible = true;
                    lbl_success.Text = MessageModel.bank_ac_type_Insert;
                }
                else if (msg == "2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.bank_ac_type_Exits;
                }

            }
            else if (btn_submit.Text.ToString() == "Update")
            {
                if (Request.QueryString["bank_ac_typeid"] != null)
                {
                    object[] Update = new object[4];
                    Update[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["bank_ac_typeid"].ToString()));
                    if (!string.IsNullOrEmpty(txt_ba_typenk_acc.Text.ToString()))
                    {
                        Update[1] = Server.HtmlEncode(txt_ba_typenk_acc.Text.ToString()).Replace("'", "''");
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
                    string msg = objmaster.Update_master_Bank_Type(Update);
                    if (msg == "1")
                    {
                        error.Visible = false;
                        success.Visible = true;
                        lbl_success.Text = MessageModel.bank_ac_type_Delete;
                    }
                    else if (msg == "2")
                    {
                        success.Visible = false;
                        error.Visible = true;
                        lbl_error.Text = MessageModel.bank_ac_type_Exits;
                    }
                    btn_submit.Text = "Add";
                }
                else
                {
                    Response.Redirect("bank_ac_type.aspx", false);
                }
            }
            txt_ba_typenk_acc.Text = "";
            Bind_Gird();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}
