using System;
using System.Data;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class BalanceConfirmation_ChangePassword : System.Web.UI.Page
{
    
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    SHA512Helper sHA512Helper = new SHA512Helper(); //akash
    int rand; //akash
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Vendor_Id"]==null)
        {
            Response.Redirect("Logout.aspx");
        }
        if (!IsPostBack)
        {
            if (Session["rand"] == null)
            {
                rand = sHA512Helper.RandomNumber(999999999, 3567532);
                Session["rand"] = rand;
            }
        }
    }
    protected void btn_ChangePassword_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                object[] UpdatePassword = new object[80];
                UpdatePassword[0] = Session["Vendor_Id"].ToString();
                UpdatePassword[1] = txt_old_Password.Text.ToString();
                UpdatePassword[2] = txt_new_Password.Text.ToString();
                UpdatePassword[3] = IpAddress();

                string success = objBCS.Online_Vendor_ChangePassword(UpdatePassword);
                if (success == "1")
                {
                    generate_mail();
                    clear();
                    lbl_message.Text = "Password Changed Successfully And New Password Sent to Your Email Id";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                    Session.Abandon();
                    Session.Clear();
                  Response.Redirect("Login.aspx");

                }
                else if (success == "2")
                {
                    lbl_message.Text = "Old Password Incorrect. please try again.";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                }
                else
                {
                    lbl_message.Text = "Password must be different than last five password";
                    lbl_message.ForeColor = Color.Maroon;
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


    private void generate_mail()
    {
        try
        {
            string where = " Where Vendor_Id='" + Session["Vendor_Id"].ToString() + "' ";
            DataSet ds = objBCS.Online_BCS_Get_VendorDetail(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["Vendor_Name"].ToString();
                string Password = ds.Tables[0].Rows[0]["Vendor_Password"].ToString();
                string to = ds.Tables[0].Rows[0]["EmailID"].ToString();
                string strbody = "";
                string cc = "";// ConfigurationManager.AppSettings["CC"].ToString();
                string from = "";//ConfigurationManager.AppSettings["from"].ToString();

                string subject = "Balance Confirmation System Change Password Mail";
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<b>Dear " + FullName + ",</b><br /><br />This is in response to your request to send you change password. Your User name and password is as mentioned below:";
                strbody += "<br><br>User Name: <strong>" + ds.Tables[0].Rows[0]["Vendor_Code"].ToString() + "</strong>";
                strbody += "<br>Password :  <strong>" + Password + "</strong> <br />";
                strbody += "<br>Warm regards,<br><b>Balance Confirmation System</b><br /><br />";
                strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </font> </td></tr></table>";
                // string str = objdal.Decode(id);

                objdal.sendMail(to, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}