using System;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class forgot_password : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    DAL objdal = new DAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                txt_login_verify_code.Text = CreateRandomtext(4);
                Session["captcha"] = txt_login_verify_code.Text;
                Check_SQL_Injection();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public string CreateRandomtext(int passwordLength)
    {
        string allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            #region Security

            if (Session["captcha"].ToString() != txt_login_verify.Text)
            {
                txt_email.Text = "";
                txt_login_verify_code.Text = "";

                error.Visible = true;
                lbl_error.Text = "Invalid Captcha!";

                txt_login_verify_code.Text = CreateRandomtext(4);
                Session["captcha"] = txt_login_verify_code.Text;
                return;
            }

            #endregion

            string email_id = Server.HtmlEncode(txt_email.Text.ToString()).Replace("'", "''");
            ds = objmethod.Forgot_Password(email_id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                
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
               // objEmail.SendActivationMailWithAttachment(user_name, "Mazagon Dock Limited", body, "Forgot Password", "", "");
                objdal.sendMail(user_name, "srr@mazdock.com", body, "Forgot Password", "");

                btn_submit.Enabled = false;
                msg.Visible = false;
                btn.Visible = false;
                Email.Visible = false;
                success.Visible = true;
                lbl_success.Text = MessageModel.Success_msg;
                trVerification.Visible = false;

            }
            else
            {
                error.Visible = true;
                lbl_error.Text = MessageModel.Error_msg;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}
