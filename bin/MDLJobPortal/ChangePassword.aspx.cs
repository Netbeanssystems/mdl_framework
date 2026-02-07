using System;
using System.Data;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using static System.Collections.Specialized.BitVector32;

public partial class MDLJobPortal2016_ChangePassword : JobPortalUserSession
{
    IJob_User obj_JobUser = new Job_User();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["reg_id"] == null)
            {
                Response.Redirect("Logout.aspx", false);
            }
        }
    }
    protected void btn_ChangePassword_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                string reg_id = Session["reg_id"].ToString();
                object[] UpdatePassword = new object[80];
                UpdatePassword[0] = reg_id;
                UpdatePassword[1] = txt_old_Password.Text.ToString();
                UpdatePassword[2] = txt_new_Password.Text.ToString();
                UpdatePassword[3] = IpAddress();

                string success = obj_JobUser.UpdateUserPassword_by_Reg_Id(UpdatePassword);
                if (success == "1")
                {
                //    generate_mail(Session["reg_id"].ToString());
                //    generate_mail(Session["reg_id"].ToString());
                    clear();
                    lbl_message.Text = "Password Changed Successfully And New Password Sent to Your Email Id";
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Visible = true;
                    Session.Clear();
                    Session.Abandon();
                    Session.Remove("reg_id");
                    Response.Redirect("login.aspx");
                    //if(Session["reg_id"].ToString() == null || Session["reg_id"].ToString() =="")
                    //{
                    //    Response.Redirect("login.aspx", false);
                    //}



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


    private void generate_mail(string id)
    {
        try
        {

            DataSet ds = obj_JobUser.GetUserInfo_byRegId(Session["reg_id"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();
                string Password = ds.Tables[0].Rows[0]["pwd"].ToString();
                string to = ds.Tables[0].Rows[0]["primary_email"].ToString();
                string strbody = "";

                //string cc = ConfigurationManager.AppSettings["CC"].ToString();
                //string from = ConfigurationManager.AppSettings["from"].ToString();

                string from = ConfigurationManager.AppSettings["noreply"].ToString();
                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Change Password Mail";
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<b>Dear " + FullName + "</b><br /><br />This is in response to your request to send you change password. Your User name and password is as mentioned below:";
                strbody += "<br><br>User Name: <strong>" + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString() + "</strong>";
                strbody += "<br>Password :  <strong>" + Password + "</strong> <br />";
                strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
                strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </font> </td></tr></table>";
                // string str = objdal.Decode(id);

                //objdal.sendMail(to, from, strbody, subject, cc);
                objdal.sendMail_Online(to, from, strbody, subject, "");
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}