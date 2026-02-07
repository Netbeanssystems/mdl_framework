using System;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class Activatation : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (Session.Count == 0)
        {
            Response.Redirect("Logout.aspx", false);
            return;
        }

    }

    protected void btn_activate_Click(object sender, EventArgs e)
    {
        btn_activate.Enabled = false;
        try
        {
            string Search_code = txt_activate_code.Text.ToString().Replace("'", "''");
            ds = objuser.Acivation_Check(Search_code.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                tr_act.Visible = false;
                lbl_message.Visible = true;
                lbl_message.Text = MessageModel.Valid_code;
                string company_name = string.Empty;
                string user_name = string.Empty;
                string Password = string.Empty;
                user_name = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                Password = ds.Tables[0].Rows[0]["login_password"].ToString();
                string body = EmailFormat.Login_Details();
                body = body.Replace("@user_name@", user_name);
                body = body.Replace("@Password@", Password);
                objEmail.SendActivationMailWithAttachment(user_name, "Mazagon Dock Limited", body, "Login Details", "", "");
            }
            else
            {
                lbl_message.Visible = true;
                lbl_message.Text = MessageModel.Invalid_code;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}
