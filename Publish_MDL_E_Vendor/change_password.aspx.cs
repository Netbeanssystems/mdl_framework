using System;
using System.Data;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.Configuration;
using System.Configuration;

public partial class control_change_password : VendorPortalUserSession
{
     
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    SHA512Helper sHA512Helper = new SHA512Helper();
    int rand;
    protected void Page_Load(object sender, EventArgs e)
     {
        try
        {
            checkSession();
            Check_SQL_Injection();
            if (Session["login_vendor_id"] != null)
            {
                if (Session["menubar"] != null)
                {
                    if (Session["menubar"].ToString() == "R")
                    {
                        menu.Visible = false;
                        Renew_menu.Visible = true;
                    }
                     
                }
               // Showdata();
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

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("./Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Showdata()
    {
        try
        {
            Label lbl_vendor_code = (Label)header.FindControl("lbl_vendor_code");
            Label lbl_vendor_name1 = (Label)header.FindControl("lbl_vendor_name");
            int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            ds = objuser.Get_userdetails_after_login(id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_code"].ToString()))
                {
                    lbl_vendor_code.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();
                }
                else
                {
                    lbl_vendor_code.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString()))
                {
                    lbl_vendor_name1.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                }
                else
                {
                    lbl_vendor_name1.Text = "NA";
                }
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
            if (Session["login_vendor_id"] != null)
            {
                string Old_Password = Server.HtmlEncode(txt_old_pass.Text.ToString()).Replace("'", "''");
                string Password = Server.HtmlEncode(txt_new_pass.Text.ToString()).Replace("'", "''");
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());

                string str = objmethod.Change_Password(Password, id, Old_Password);
                if (str == "1")
                {
                    error.Visible = false;
                    success.Visible = true;
                    lbl_success.Text = MessageModel.Change_Password_Success;
                }
                else if (str=="2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Change_Password_error;
                }
                else
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Password_History_msg;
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

    private void checkSession()
    {
        try
        {
            Session["Reset"] = true;
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~/Web.Config");
            SessionStateSection section = (SessionStateSection)config.GetSection("system.web/sessionState");
            int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SessionAlert", "SessionExpireAlert(" + timeout + ");", true);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

}
