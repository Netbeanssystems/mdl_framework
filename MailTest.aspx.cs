using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Web;
//using System.Web.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace work
{
    public partial class MailTest : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [Obsolete]
        protected void sub_btn_Click(object sender, EventArgs e)
        {
            string masgg = "Test Mail";

            //MailMessage mail = new MailMessage();
            //mail.From = "mdlrec@mazdock.com";
            //mail.To = "akumar@planetecomsolutions.com";
            //mail.BodyFormat = System.Web.Mail.MailFormat.Html;
            //mail.Subject = "Test Subject";
            //mail.Body = masgg;
            ////SmtpMail.SmtpServer = "164.100.14.95";
            //SmtpMail.SmtpServer = "relay.nic.in";
            //SmtpMail.Send(mail);

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("mdlrec@mazdock.com");
            mail.To.Add(new MailAddress("akumar@planetecomsolutions.com"));
            mail.IsBodyHtml = true;
            mail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Enquiry Form";
            mail.Body = masgg;
            SmtpClient smtp = new SmtpClient();
            //smtp.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
            smtp.Host = "164.100.14.95";
            smtp.Send(mail);










            //mail.To.Add(new MailAddress("akankit672@gmail.com"));
            //mail.From = new MailAddress("mdlrec@mazdock.com");
            //mail.Subject = "LCF Order Details";
            //mail.IsBodyHtml = true;
            //mail.Body = masgg;
            //SmtpClient smtp = new SmtpClient();
            ////smtp.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
            //smtp.Host = "164.100.14.95";
            //smtp.Send(msg);

            //smtp.Host = "164.100.14.95";
            //smtp.Port = 25;
            //smtp.UseDefaultCredentials = false;
            //smtp.Credentials = new System.Net.NetworkCredential("smtp@mx.ikf.co.in", "smtp*5578");
            //smtp.EnableSsl = false;
            //smtp.Send(mail);
            Response.Write("<script>alert('Sent')</script>");
        }
    }
}