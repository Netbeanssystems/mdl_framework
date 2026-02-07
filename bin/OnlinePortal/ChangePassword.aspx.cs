using System;
using System.Data;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using Microsoft.Security.Application;

public partial class OnlinePortal_ChangePassword : System.Web.UI.Page
{
    IOnlinePortal_User obj_User = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                if (Session["reg_id"] == null)
                {
                    Response.Redirect("Logout.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
       
    }
    protected void btn_ChangePassword_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                string reg_id = Session["reg_id"].ToString();
                object[] UpdatePassword = new object[5];
                UpdatePassword[0] = reg_id;
                UpdatePassword[1] = txt_old_Password.Text.ToString();
                UpdatePassword[2] = txt_new_Password.Text.ToString();
                UpdatePassword[3] = IpAddress();

                string success = obj_User.UpdateUserPassword_by_Reg_Id(UpdatePassword);
                if (success == "1")
                {
                    

                    System.Web.UI.HtmlControls.HtmlContainerControl div_menu = (System.Web.UI.HtmlControls.HtmlContainerControl)this.Master.FindControl("div_menu");
                    System.Web.UI.HtmlControls.HtmlContainerControl div_menuforget = (System.Web.UI.HtmlControls.HtmlContainerControl)this.Master.FindControl("div_menuforget");
                    div_menu.Visible = true;
                    div_menuforget.Visible = false;

                    generate_mail(Session["reg_id"].ToString());
                    clear();
                    lbl_message.Text = "Password Changed Successfully And New Password Sent to Your Email Id";
                    lbl_message.ForeColor = Color.Red;
                    lbl_message.Visible = true;
                    if (Session["Is_password_change_sts"].ToString().Trim()=="N")
                    {
                        Session["Is_password_change_sts"] = "Y";
                        Response.Redirect("Dashboard.aspx");
                    }
                }
                else if (success == "2")
                {
                    lbl_message.Text = "Old Password Incorrect. please try again.";
                    lbl_message.ForeColor = Color.Red;
                    lbl_message.Visible = true;
                }
                else
                {
                    lbl_message.Text = "Password must be different than last five password";
                    lbl_message.ForeColor = Color.Red;
                    lbl_message.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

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
    private void clear()
    {
        try
        {
            txt_old_Password.Text = string.Empty;
            txt_confirm_Password.Text = string.Empty;
            txt_new_Password.Text = string.Empty;

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    private void generate_mail(string id)
    {
        try
        {

            DataSet ds = obj_User.GetUserData(Session["reg_id"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string Password = ds.Tables[0].Rows[0]["pwd"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["primary_email"].ToString()))
                {
                    string to = ds.Tables[0].Rows[0]["primary_email"].ToString();
                    string strbody = "";

                    //string cc = ConfigurationManager.AppSettings["CC"].ToString();
                    //string from = ConfigurationManager.AppSettings["from"].ToString();

                    string cc = "";
                    string from = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();

                    string subject = "Online Portal- Retired Employees : Change Password Mail";
                    strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                    strbody += "<b>Dear " + FullName + "</b><br /><br />This is in response to your request to send you change password. Your User name and password is as mentioned below:";
                    strbody += "<br><br>User Name: <strong>" + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString() + "</strong>";
                    strbody += "<br>Password :  <strong>" + Password + "</strong> <br />";
                    strbody += "<br>Warm regards,<br><b>Mazagon Dock Shipbuilders Limited.</b><br /><br />";
                    strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </font> </td></tr></table>";
                    objdal.sendMail_Online(to, from, strbody, subject, cc);
                }

               
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

}