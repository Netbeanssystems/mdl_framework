using System;
using System.Data;
using System.Web.Mail;
using System.Configuration;
using ServiceProvider;

/// <summary>
/// Summary description for EmailTemplateModel
/// </summary>
public class EmailTemplateModel : IEmailTemplates
{
    private static DataSet ds;  
    public EmailTemplateModel()
    {
        //
        // TODO: Add constructor logic here
        //

    }
    void IEmailTemplates.SendActivationMailWithAttachment(string strTo, string strFrom, string strBody, string strSub, string strCc, string strFileName)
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
                             smtpserver);
            myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpserverport",
                              smtpserverport);
            myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendusing",
                              sendusing);
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", Add);
            //Use 0 for anonymous
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/sendusername",
                sendusername);
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/sendpassword",
                sendpassword);
            myMail.Fields.Add
            ("http://schemas.microsoft.com/cdo/configuration/smtpusessl",
                 "true");

            //MailMessage myMail = new MailMessage();.From = strFrom;
            myMail.Cc = CC;
            myMail.Bcc = BCC;
            myMail.To = strTo;
            myMail.From = @"\Mazagon Dock Limited\ <" + from + ">";
            myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
            myMail.Subject = strSub;
            myMail.Body = strBody;
            if (strFileName != "")
            {
                //MailAttachment attach = new MailAttachment(HttpContext.Current.Server.MapPath("../contents/" + strFileName));
                //myMail.Attachments.Add(attach);
            }
            SmtpMail.Send(myMail);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

}
