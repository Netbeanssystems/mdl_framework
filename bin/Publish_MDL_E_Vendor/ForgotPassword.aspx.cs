using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using DataProvider;
using MdlVendor;

public partial class Publish_MDL_E_Vendor_ForgotPassword : System.Web.UI.Page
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
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (!IsPostBack)
            {
                FillCapctha();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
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
        catch
        {
            throw;
        }

    }
    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }


    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captcha"].ToString() != txt_code.Text)
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                FillCapctha();
                txt_code.Text = "";
            }
            else
            {
                string email_id = Server.HtmlEncode(txt_username.Text.ToString()).Replace("'", "''");
                ds = objmethod.Forgot_Password(email_id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    generate_mail(ds);
                    lblmsg.Text = MessageModel.Success_msg;
                    txt_username.Text = "";
                    txt_code.Text = "";
                    FillCapctha();
                }
                else
                {
                    lblmsg.Text = MessageModel.Error_msg;
                    FillCapctha();
                    txt_code.Text = "";
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    private void generate_mail(DataSet ds)
    {
        try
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
            objdal.sendMail(user_name, "srr@mazdock.com", body, "Forgot Password", "");
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}