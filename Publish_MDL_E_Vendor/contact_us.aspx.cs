using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.Configuration;
using System.Configuration;
using System.Text;

public partial class contact_us : VendorPortalUserSession
{
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    IEnquiry objenquiry = new EnquiryModel();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            checkSession();

            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
                FillCapctha();
            }
            if (Session["login_vendor_id"] == null || Session.Count == 0)
            {
                Response.Redirect("Logout.aspx", false);
                return;
            }
            else
            {
                Check_SQL_Injection();
                if (Session["menubar"] != null)
                {
                    if (Session["menubar"].ToString() == "R")
                    {
                        menu.Visible = false;
                        Renew_menu.Visible = true;
                    }
                }
              //  Showdata();
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                DataSet ds = objuser.Get_userdetails_after_login(id);
                if (ds.Tables[0].Rows.Count > 0)
                {

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString()))
                    {
                        lbl_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                    }
                    else
                    {
                        lbl_name.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_user_name"].ToString()))
                    {
                        lbl_emailid.Text = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                    }
                    else
                    {
                        lbl_emailid.Text = "NA";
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
            Label lbl_vendor_name = (Label)header.FindControl("lbl_vendor_name");
            int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            DataSet ds = objuser.Get_userdetails_after_login(id);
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
                    lbl_vendor_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                }
                else
                {
                    lbl_vendor_name.Text = "NA";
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
            #region Security
            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    FillCapctha();
                    txt_login_verify.Text = string.Empty;
                    lbl_error.Text = "Invalid Captcha!";
                    diverror.Visible = true;
                    return;
                }
            }

            #endregion

            if (Session["login_vendor_id"].ToString() != null)
            {
                object[] InsertData = new object[10];
                InsertData[0] = Session["login_vendor_id"].ToString();
                InsertData[1] = Server.HtmlEncode(txt_query.Text).Replace("'", "''");
                string msg = objenquiry.Insert_Enquiry(InsertData);
                if (msg.Equals("1"))
                {
                    divsuccess.Visible = true;
                    diverror.Visible = false;
                    lbl_message.Text = MessageModel.Contact_us;
                }
                else
                {
                    divsuccess.Visible = false;
                    diverror.Visible = true;
                    lbl_error.Text = MessageModel.Reg_Error;
                }
                txt_query.Text = string.Empty;
                txt_login_verify.Text = string.Empty;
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

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }

    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numeric_combination = "0123456789";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 3; i++)
            {
                captcha.Append(combination[random.Next(combination.Length)]);
                captcha.Append(numeric_combination[random.Next(numeric_combination.Length)]);
            }
            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

    }
}
