using System;
using System.Data;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Text;

public partial class control_change_password : JobPortalAdminSession
{
    biztbl_login obj_login = new biztbl_login();
    IJob_Admin objJob = new Job_Admin();
    SHA512Helper sHA512Helper = new SHA512Helper();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {         
                object[] UpdatePassword = new object[5];
                UpdatePassword[0] = Session["Id"].ToString();
                UpdatePassword[1] = HDOldPassword.Value.ToString();
                UpdatePassword[2] = HDNewPassword.Value.ToString();
                UpdatePassword[3] = IpAddress();
                string Success = objJob.Updatetbl_login_chage_password(UpdatePassword);
                if (Success == "1")
                {                 
                    clear();
                    lbl_message.Text = "Password Changed Successfully";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                }
                else if (Success == "2")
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
            else
                return;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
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
            txt_old_pass.Text = string.Empty;
            txt_con_pass.Text = string.Empty;
            txt_new_pass.Text = string.Empty;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}