using System;
using System.Data;
using DataProvider;
using ServiceProvider;
using MdlVendor;
public partial class control_change_password : VendorPortalAdminSession
{
    vendor vendor = new vendor();
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    ITransactionLog objtransaction = new TransactionLogModel();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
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
            if (Session["Admin_id"] != null)
            {
                string Old_Password = Server.HtmlEncode(txt_old_pass.Text.ToString()).Replace("'", "''");
                string Password = Server.HtmlEncode(txt_new_pass.Text.ToString()).Replace("'", "''");
                int id = Convert.ToInt32(Session["Admin_id"].ToString());
                string str = objmethod.Change_Password(Password, id, Old_Password);
                if (str == "1")
                {
                    error.Visible = false;
                    success.Visible = true;
                    lbl_success.Text = MessageModel.Change_Password_Success;
                    #region TransactionLog
                    object[] transaction = new object[10];
                    transaction[0] = "dbo.tbl_login";
                    transaction[1] = id;
                    transaction[2] = "Change Password";
                    transaction[3] = DateTime.Now.ToString();
                    transaction[4] = id;
                    transaction[5] = IpAddress();
                    string log = objtransaction.Insert_transaction_log(transaction);


                    #endregion
                }
                else if (str == "2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Change_Password_error;
                }
            }
            else
            {
                Response.Redirect("index.aspx", false);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}
