using System;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.UI;
using Com.MDL.Services;

public partial class forgot_password : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();

    jobportal objdal = new jobportal();
    SHA512Helper sHA512Helper = new SHA512Helper();

    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                FillCaptcha();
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
            if (Session["captcha"].ToString() != txt_login_verify.Text)
            {
                txt_email.Text = "";
                error.Visible = true;
                lbl_error.Text = "Invalid Captcha!";
                FillCaptcha();
                Response.Redirect("Forgot_Password.aspx");
            }

            string tpwd = objdal.CreateRandomtext(8);
            string tpwdhashed = sHA512Helper.sha512hash(tpwd);

            string email_id = Server.HtmlEncode(txt_email.Text.ToString()).Replace("'", "''");
            ds = objmethod.Forgot_Password(email_id, tpwdhashed);

            int attempts = objonlineportal.CheckAttempt(txt_email.Text.ToString(), "Publish-Admin", "22");

            if (attempts < 5)
            {

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //btn_submit.Enabled = false;
                    //msg.Visible = false;
                    //btn.Visible = false;
                    //Email.Visible = false;
                    //success.Visible = true;
                    //lbl_success.Text = MessageModel.Success_msg;
                    string company_name = string.Empty;
                    string user_name = string.Empty;
                    string Password = string.Empty;
                    string comp_name = string.Empty;
                    user_name = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                    Password = ds.Tables[0].Rows[0]["login_password"].ToString();
                    comp_name = ds.Tables[0].Rows[0]["company_name"].ToString();
                    string body = EmailFormat.ForgotPassword();
                    body = body.Replace("@comp_name@", comp_name);
                    body = body.Replace("@user_name@", user_name);
                    body = body.Replace("@Password@", Password);
                    string resp = objonlineportal.UpdAttempt(txt_email.Text.ToString(), "Publish-Admin", "21");
                    objEmail.SendActivationMailWithAttachment(user_name, "Mazagon Dock Limited", body, "Forgot Password", "", "");
                    lbl_success.Text = "Password has been sent to your registered email address." + resp;
                    txt_email.Text = "";
                    txt_login_verify.Text = "";
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = MessageModel.Error_msg;
                    FillCaptcha();
                }
            }
            else
            {
                lbl_error.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txt_email.Text = "";
        txt_login_verify.Text = "";
        Random res = new Random();
        String ran = "";
        string str = "abcdefghpqrstuvwxyzABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
        Image1.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }
}
