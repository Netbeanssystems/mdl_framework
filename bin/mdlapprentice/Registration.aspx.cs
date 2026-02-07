using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web.Mail;

public partial class MDLJobPortal2016_Registration : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();

    IJob_User obj_JobUser = new Job_User();
    IApp_User obj_AppUser = new App_User();    
    string resume = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[50];

            insertdata[0] = ddl_salutation.SelectedItem.ToString();
            insertdata[1] = txt_first_name.Text.ToString();
            insertdata[2] = txt_middle_name.Text.ToString();
            insertdata[3] = txt_last_name.Text.ToString();
            insertdata[4] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            insertdata[5] = ddl_gender.SelectedItem.ToString();
            insertdata[6] = txt_primary_email.Text.ToString().Trim();

            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {
                    insertdata[7] = txt_alternate_email.Text.ToString().Trim();
                    insertdata[8] = txt_mobile_no.Text.ToString();
                    insertdata[9] = txt_alternate_mobile_no.Text.ToString();

                    insertdata[10] = IpAddress();
                    insertdata[11] = objdal.CreateRandomtext(6);
                    insertdata[12] = rbtnPhysicalDisable.SelectedValue.ToString();
                    string succcess = obj_AppUser.App_User_InsertRegistration(insertdata);
                    if (succcess != "0")
                    {
                        ShowMsg.InnerHtml = "Registration Successful. Validation link is Sent to Your Registered Email Id.";
                        generate_mail(succcess);
                        msg_alt_email.Visible = false;
                        msg_alt_mob.Visible = false;
                        RegForm.Visible = false; 
                    }
                    else
                    {
                        ShowMsg.InnerHtml = "You have already registered with same email Id. <a href='" + ConfigurationManager.AppSettings["MDLAPPRENTICE"].ToString() + "ForgotPassword.aspx'>Click here</a> to get password.";
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Alternate Email Id must be different than primary Email Id');", true);
                return;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    private void generate_mail(string id)
    {
        try
        {
            string strbody = "";
            string cc = "";
            //string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
            string from = "rmahato@planetecomsolutions.com";

            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = ConfigurationManager.AppSettings["MDLAPPRENTICE"].ToString() + "ValidationLink.aspx?id=" + objdal.Encode(id);

            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_first_name.Text.ToString() + " " + txt_last_name.Text.ToString() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>";
             
            objdal.sendMail_Apprentice(txt_primary_email.Text.ToString().Trim(), from, strbody, subject, cc);

            //MailMessage msg = new MailMessage();
            //msg.From = from;
            //msg.Cc = cc;
            //msg.To = txt_primary_email.Text.ToString();
            //msg.Bcc = "";
            //msg.BodyFormat = System.Web.Mail.MailFormat.Html;
            //msg.Subject = subject;
            //msg.Body = strbody;
            //SmtpMail.SmtpServer = "164.100.14.95";
            //SmtpMail.Send(msg);

            ShowMsg.InnerHtml = "Registration Successful. Validation link is Sent to Your Registered Email Id.";

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}