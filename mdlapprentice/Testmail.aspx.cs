
using System;
using System.Data;
using System.Configuration;
using System.Web.Mail;


public partial class control_Testmail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        sendMail();
    }


    public void sendMail()
    {
        try
        {

            string from = ConfigurationManager.AppSettings["from"].ToString();
            string smtpserver = ConfigurationManager.AppSettings["smtpserver"].ToString();
            string smtpserverport = ConfigurationManager.AppSettings["smtpserverport"].ToString();
            string sendusername = ConfigurationManager.AppSettings["sendusername"].ToString();
            string sendpassword = ConfigurationManager.AppSettings["sendpassword"].ToString();
            string CC = ConfigurationManager.AppSettings["CC"].ToString();
            string BCC = ConfigurationManager.AppSettings["BCC"].ToString();
            string Add = ConfigurationManager.AppSettings["Add"].ToString();
            string sendusing = ConfigurationManager.AppSettings["sendusing"].ToString();
            MailMessage myMail = new MailMessage();
            myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpserver",
                             "180.92.170.191");
            myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpserverport",
                              "25");
            myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendusing",
                              "2");
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", "1");
            //Use 0 for anonymous
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/sendusername",
                "smtp@mx.ikf.co.in");
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/sendpassword",
                "smtp*4478");
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/smtpusessl",
                 "false");

            //MailMessage myMail = new MailMessage();.From = strFrom;
            myMail.Cc = CC;
            myMail.Bcc = BCC;
            myMail.To = "sgrbhople.ikf@gmail.com";
            myMail.From = @"\Mazagon Dock Shipbuilders Limited\ <" + from + ">";
            myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
            myMail.Headers.Add("Content-Type", "content=text/html; charset=\"UTF-8\"");
            myMail.Subject = "Test Subject";
            myMail.Body = "Test Mail body";
            SmtpMail.Send(myMail);

            lblmsg.Visible = true;
            lblmsg.Text = "Mail sent successfully";



        }
        catch (Exception ex)
        {
            lblmsg.Visible = true;
            lblmsg.Text = ex.ToString();
        }
    }
}