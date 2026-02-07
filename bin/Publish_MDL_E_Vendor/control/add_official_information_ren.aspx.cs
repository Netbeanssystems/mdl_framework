using System;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using DataProvider;
using MdlVendor;
public partial class Publish_MDL_E_Vendor_control_add_official_information_ren : VendorPortalAdminSession
{
    DataSet ds = new DataSet();
    IUserModel objuser = new UserModel();
    IAdmin objadmin = new AdminModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    ITransactionLog objtransaction = new TransactionLogModel();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    Check_SQL_Injection();
                    Get_vendor_status();
                    Get_vendor_size();
                    Get_contract_type();
                    int id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
                    Show_data(id);
                }
                else
                {
                    Response.Redirect("Vendor_list.aspx", false);
                    return;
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

    private void Show_data(int id)
    {
        try
        {
            ds = objuser.Get_userdetails_after_login(id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                hfd_vendor_id.Value = ds.Tables[0].Rows[0]["login_vendor_type"].ToString();
                Nature_of_Business();
                string expectedu = ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                string[] file = expectedu.Split(',');
                if (file.Length > 0)
                {
                    for (int i = 0; i < file.Length; i++)
                    {
                        foreach (ListItem li in chkb_nature_of_Business.Items)
                        {
                            if (li.Value == file[i].ToString())
                            {
                                li.Selected = true;
                            }
                        }
                    }
                }
                else
                {
                    chkb_nature_of_Business.SelectedValue = "Select";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_after_reg_date"].ToString()))
                {
                    txt_reg_date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["login_after_reg_date"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                {
                    txt_exp_date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_code"].ToString()))
                {
                    txt_vendor_code.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_QUA_Accredance"].ToString()))
                {
                    txt_QUA_Accredance.Text = ds.Tables[0].Rows[0]["vendor_QUA_Accredance"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_DGSD_rate_contract"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["vendor_DGSD_rate_contract"].ToString() == "Y")
                    {
                        RadioButtonList1.Items.FindByValue("Y").Selected = true;
                    }
                    else if (ds.Tables[0].Rows[0]["vendor_DGSD_rate_contract"].ToString() == "N")
                    {
                        RadioButtonList1.Items.FindByValue("N").Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_app_for_contract"].ToString()))
                {
                    ddl_contract_type.SelectedValue = ds.Tables[0].Rows[0]["vendor_app_for_contract"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_reg_status"].ToString()))
                {
                    ddl_vendor_status.SelectedValue = ds.Tables[0].Rows[0]["vendor_reg_status"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_size"].ToString()))
                {
                    ddl_vendor_size.SelectedValue = ds.Tables[0].Rows[0]["vendor_size"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_off_rejection_remark"].ToString()))
                {
                    tr_reject_remarks.Visible = true;
                    txt_reject_remarks.Text = ds.Tables[0].Rows[0]["Vendor_off_rejection_remark"].ToString();
                }
                else
                {
                    tr_reject_remarks.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

    }

    private void Get_contract_type()
    {
        try
        {
            ds = objadmin.Get_contract_type();
            ddl_contract_type.Items.Clear();
            ddl_contract_type.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_contract_type.Items.Add(new ListItem(dr1["contract_type_name"].ToString(), dr1["contract_type_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_vendor_size()
    {
        try
        {
            ds = objadmin.Get_vendor_size();
            ddl_vendor_size.Items.Clear();
            ddl_vendor_size.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_vendor_size.Items.Add(new ListItem(dr1["vendor_size_name"].ToString(), dr1["vendor_size_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_vendor_status()
    {
        try
        {
            ds = objadmin.Get_Vendor_Status();
            ddl_vendor_status.Items.Clear();
            ddl_vendor_status.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_vendor_status.Items.Add(new ListItem(dr1["vendor_status_name"].ToString(), dr1["vendor_status_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Nature_of_Business()
    {
        try
        {
            DataSet dt = new DataSet();
            dt = objmethod.Nature_of_Business(Convert.ToInt32(hfd_vendor_id.Value.ToString()));
            chkb_nature_of_Business.Items.Add(new ListItem("--NA--", "0"));
            chkb_nature_of_Business.Items.Clear();
            if (dt.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in dt.Tables[0].Rows)
                {
                    chkb_nature_of_Business.Items.Add(new ListItem(dr1["NB_name"].ToString(), dr1["NB_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    [System.Web.Services.WebMethod]
    public static string DateCheck(string sel_date, string follow_up_date)
    {
        string[] tempdate = sel_date.Split('/');
        string date1 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date1 = mm + "/" + dd + "/" + yy;
        }
        tempdate = follow_up_date.Split('/');
        string date2 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date2 = mm + "/" + dd + "/" + yy;
        }
        string msg = "";
        DateTime selDate = Convert.ToDateTime(date1);
        DateTime followUpDate = Convert.ToDateTime(date2);
        if (selDate < followUpDate)
        {
            msg = "Invalid date";

        }
        return msg;

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        string chklist_id = "";
        object[] Update_info = new object[11];
        try
        {
            if (Request.QueryString["id"] != null)
            {
                int id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
                Update_info[0] = id.ToString();
                if (!string.IsNullOrEmpty(txt_vendor_code.Text.ToString()))
                {
                    Update_info[1] = Server.HtmlEncode(txt_vendor_code.Text.ToString()).Replace("'", "''");
                }
                else
                {
                    Update_info[1] = DBNull.Value;
                }
                foreach (ListItem a in chkb_nature_of_Business.Items)
                {
                    if (a.Selected)
                    {
                        chklist_id += a.Value + ",";
                    }
                }
                chklist_id = chklist_id.Trim(',');
                if (!string.IsNullOrEmpty(chklist_id.ToString()))
                {
                    Update_info[2] = chklist_id.ToString();
                }
                else
                {
                    Update_info[2] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_reg_date.Text.ToString()))
                {
                    Update_info[3] = vendor.DateConvertmmddyyyy(txt_reg_date.Text.ToString());
                }
                else
                {
                    Update_info[3] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_exp_date.Text.ToString()))
                {
                    Update_info[4] = vendor.DateConvertmmddyyyy(txt_exp_date.Text.ToString());
                }
                else
                {
                    Update_info[4] = DBNull.Value;
                }
                if (ddl_vendor_status.SelectedValue.ToString() != "0")
                {
                    Update_info[5] = ddl_vendor_status.SelectedValue;
                }
                else
                {
                    Update_info[5] = DBNull.Value;
                }
                if (ddl_vendor_size.SelectedValue.ToString() != "0")
                {
                    Update_info[6] = ddl_vendor_size.SelectedValue;
                }
                else
                {
                    Update_info[6] = DBNull.Value;
                }
                if (ddl_contract_type.SelectedValue != "0")
                {
                    Update_info[7] = ddl_contract_type.SelectedValue;
                }
                else
                {
                    Update_info[7] = DBNull.Value;
                }
                if (RadioButtonList1.SelectedValue.ToString() == "Y")
                {
                    Update_info[8] = "Y";
                }
                else if (RadioButtonList1.SelectedValue == "N")
                {
                    Update_info[8] = "N";
                }
                if (!string.IsNullOrEmpty(txt_QUA_Accredance.Text.ToString()))
                {
                    Update_info[9] = Server.HtmlEncode(txt_QUA_Accredance.Text.ToString()).Replace("'", "''");
                }
                else
                {
                    Update_info[9] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_reject_remarks.Text.ToString()))
                {
                    Update_info[10] = Server.HtmlEncode(txt_reject_remarks.Text.ToString()).Replace("'", "''");
                }
                else
                {
                    Update_info[10] = DBNull.Value;
                }
                string str = objadmin.Update_information(Update_info);
                if (str == "1")
                {
                    if (ddl_vendor_status.SelectedItem.ToString() == "Rejected")
                    {
                        Send_Rejected_Mail();
                    }
                    if (ddl_vendor_status.SelectedItem.ToString() == "Approved")
                    {
                        Send_Approve_Mail();
                    }
                    if (Session["Admin_id"] != null)
                    {
                        #region TransactionLog
                        object[] transaction = new object[10];
                        transaction[0] = "dbo.tbl_vendor_official_info";
                        transaction[1] = id;
                        transaction[2] = "Update";
                        transaction[3] = DateTime.Now.ToString();
                        if (!string.IsNullOrEmpty(Session["Admin_id"].ToString()))
                        {
                            transaction[4] = Convert.ToInt32(Session["Admin_id"].ToString());
                        }
                        transaction[5] = IpAddress();
                        string log = objtransaction.Insert_transaction_log(transaction);
                        #endregion
                        Response.Redirect("renew_vendor_list.aspx", false);
                    }
                    else
                    {
                        Response.Redirect("renew_vendor_list.aspx", false);
                    }
                }
            }
            else
            {
                Response.Redirect("renew_vendor_list.aspx", false);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Send_Rejected_Mail()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                string company_name = string.Empty;
                string vendor_code = string.Empty;
                string rejection = string.Empty;
                string umail = string.Empty;
                int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
                DataSet ds_detail = objuser.Get_userdetails_after_login(vendor_id);
                if (ds_detail.Tables[0].Rows.Count > 0)
                {
                    string str = objadmin.Update_rejection_sts(vendor_id);
                    if (str == "1")
                    {
                        company_name = ds_detail.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                        rejection = ds_detail.Tables[0].Rows[0]["Vendor_off_rejection_remark"].ToString();
                        umail = ds_detail.Tables[0].Rows[0]["login_user_name"].ToString();
                        string body = EmailFormat.Reject_Mail();
                        body = body.Replace("@company_name@", company_name);
                        body = body.Replace("@rejection@", rejection);
                        objEmail.SendActivationMailWithAttachment(umail, "Mazagon Dock Limited", body, "MDL - Vendor Registration Rejection", "", "");
                    }
                }
            }
            else
            {
                Response.Redirect("Vendor_list.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Send_Approve_Mail()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                string company_name = string.Empty;
                string vendor_code = string.Empty;
                string exp_date = string.Empty;
                string umail = string.Empty;
                int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
                DataSet ds_detail = objuser.Get_userdetails_after_login(vendor_id);
                if (ds_detail.Tables[0].Rows.Count > 0)
                {
                    company_name = ds_detail.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                    vendor_code = ds_detail.Tables[0].Rows[0]["vendor_code"].ToString();
                    exp_date = Convert.ToDateTime(ds_detail.Tables[0].Rows[0]["vendor_exp_date"]).ToString("dd-MMM-yyyy");
                    umail = ds_detail.Tables[0].Rows[0]["login_user_name"].ToString();
                    string body = EmailFormat.ApprovalMail();
                    body = body.Replace("@company_name@", company_name);
                    body = body.Replace("@vendor_code@", vendor_code);
                    body = body.Replace("@exp_date@", exp_date);
                    objEmail.SendActivationMailWithAttachment(umail, "Mazagon Dock Limited", body, "MDL - Vendor Registration Approval", "", "");
                }
            }
            else
            {
                Response.Redirect("Vendor_list.aspx", false);
                return;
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

    protected void ddl_vendor_status_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_vendor_status.SelectedIndex > 0)
            {
                if (ddl_vendor_status.SelectedItem.ToString() == "Approved")
                {
                    txt_reg_date.Text = vendor.DateConvert_to_ddmmyyyy(DateTime.Now.ToString());
                    DateTime reg_date = new DateTime();
                    reg_date = Convert.ToDateTime(vendor.DateConvert_to_ddmmyyyy(txt_reg_date.Text));
                    txt_exp_date.Text = vendor.DateConvert_to_ddmmyyyy(reg_date.AddYears(3).AddDays(-1).ToString());
                }
                if (ddl_vendor_status.SelectedItem.ToString() == "Rejected")
                {
                    txt_vendor_code.Enabled = false;
                    tr_reject_remarks.Visible = true;
                    txt_vendor_code.Text = "NA";
                }
                else
                {
                    txt_vendor_code.Enabled = true;
                    tr_reject_remarks.Visible = false;
                }
            }
            else
            {
                txt_reject_remarks.Visible = false;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void txt_reg_date_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DateTime reg_date = new DateTime();
            reg_date = Convert.ToDateTime(vendor.DateConvert_to_ddmmyyyy(txt_reg_date.Text));
            txt_exp_date.Text = vendor.DateConvert_to_ddmmyyyy(reg_date.AddYears(3).AddDays(-1).ToString());
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}