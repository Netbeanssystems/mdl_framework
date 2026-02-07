using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;
using System.Web.Mail;

public partial class control_Forgot_Password : System.Web.UI.Page
{
    ILogin objlogin = new Login();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = objlogin.GetForgotPassword(txtUserName.Text.ToString().Trim());

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    SendMail(ds);
                    success.Visible = true;
                    lbl_success.Text = "Password send on your register Email ID";
                }
                else
                {
                    error.Visible = true;
                    lbl_error.Text = "Please Enter valid Email ID";
                }
            }
            else
            {
                error.Visible = true;
                lbl_error.Text = "Please Enter valid Email ID";
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void SendMail(DataSet ds)
    {
        string strbody = "";
        strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        strbody += "<tr><td align='left' valign='top'>Dear " + ds.Tables[0].Rows[0]["Login_Name"].ToString() + "</td></tr>";
        strbody += "<tr><td align='left' valign='top'>As per forgot password request your credentials are as follow <br/>User Name :- " + ds.Tables[0].Rows[0]["Login_EmailID"].ToString() + "<br/> Password :- " + ds.Tables[0].Rows[0]["Password"].ToString() + "<br/></td></tr>";
        strbody += "<br/><tr><td><p><a href='http://192.168.2.179/MDL_Tender/control/login.aspx'>Click here to login..</a></b> </p> </td></tr>";
        strbody += "</table>";
        strbody += "<br /><br /><table style='font-family: Verdana; font-size: 10pt;'><tbody>";
        strbody += "<tr><td>With Regards,<br /> <br /> <b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /></td></tr><tr><td><img height='39'";
        strbody += "src='http://localhost:50000/MDL_Tender/images/logo.jpg' v:shapes='_x0000_i1026' width='102' alt='' /></td></tr>";
        strbody += "</tbody></table>";

        string to = txtUserName.Text.ToString().Trim();
        string from = "ananta.patil@ikf.co.in";
        string smtpserver = "180.92.170.191";
        int smtpserverport = 25;
        string sendusername = "smtp@mx.ikf.co.in";
        string sendpassword = "smtp*4478";
        string CC = "";
        string BCC = "";
        int Add = 1;
        int sendusing = 2;
        MailMessage myMail = new MailMessage();
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserver", smtpserver);
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserverport", smtpserverport);
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusing", sendusing);
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", Add);
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusername", sendusername);
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendpassword", sendpassword);
        myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpusessl", "false");
        myMail.Cc = CC;
        myMail.Bcc = BCC;
        myMail.To = "" + to.ToString() + "";
        myMail.From = from;
        myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
        myMail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Forgot Password";
        myMail.Body = strbody.ToString();
        SmtpMail.Send(myMail);
    }

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}