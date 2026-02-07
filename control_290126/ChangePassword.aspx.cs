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
using System.IO;
using System.Web.Mail;
using ClientsideEncryption;
public partial class control_ChangePassword : Session
{
    ILogin objlogin = new Login();
    SHA512Helper sHA512Helper = new SHA512Helper();
    int rand;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["rand"] == null)
                {
                    rand = sHA512Helper.RandomNumber(999999999, 3567532);
                    Session["rand"] = rand;
                }
            }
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
            DataSet ds = objlogin.GetLoginDetailsByLogin_id(Session["Login_id"].ToString());

            var oldpass = HDOldPassword.Value;
            var newpass = HDNewPassword.Value;
            var confirmpass = HDNewPassword.Value;
            divError.Visible = false;
            divSuccess.Visible = false;

            if (ds.Tables[0].Rows.Count > 0)
            {
                //if (sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["Password"].ToString()) == oldpass.ToString())
                //{
                    if (ds.Tables[0].Rows[0]["Password"].ToString() == newpass.ToString())
                    {
                        divError.Visible = true;
                        divError.InnerText = "New password must be different with previous password";
                    }
                    else
                    {
                        if (newpass.ToString() == confirmpass.ToString())
                        {
                            object[] InsertData = new object[5];
                            InsertData[0] = Session["Login_id"].ToString();
                            InsertData[1] = newpass;

                            string str = objlogin.UpdatePassword(InsertData);
                            if (str == "1")
                            {
                                divSuccess.Visible = true;
                                divSuccess.InnerText = "Password Change successfully.";
                                SendMail();
                                Clear();
                            }
                            if (str == "3")
                            {
                                divSuccess.Visible = true;
                                divSuccess.InnerText = "Password must be different than last 3 passwords";
                                Clear();
                            }
                            else
                            {
                                divError.Visible = true;
                                divError.InnerText = "Password can't change.";
                            }
                        }
                        else
                        {
                            divError.Visible = true;
                            divError.InnerText = "New Password not match with confirm password";
                        }
                    }
                //}
                //else
                //{
                //    divError.Visible = true;
                //    divError.InnerText = "Old Password is incorrect";
                //}
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void SendMail()
    {
        DataSet dsLogin = objlogin.GetLoginDetailsByLogin_id(Session["Login_id"].ToString());
        string strbody = "";
        strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        strbody += "<tr><td align='left' valign='top'>Dear " + dsLogin.Tables[0].Rows[0]["Login_Name"].ToString() + "</td></tr>";
        strbody += "<tr><td align='left' valign='top'>Your password change recently and the credentials are as follow <br/>User Name :- " + dsLogin.Tables[0].Rows[0]["Login_EmailID"].ToString() + "<br/> Password :- " + dsLogin.Tables[0].Rows[0]["Password"].ToString() + "<br/></td></tr>";
        strbody += "<br/><tr><td><p><a href='http://192.168.2.179/MDL_Tender/control/login.aspx'>Click here to login..</a></b> </p> </td></tr>";
        strbody += "</table>";
        strbody += "<br /><br /><table style='font-family: Verdana; font-size: 10pt;'><tbody>";
        strbody += "<tr><td>With Regards,<br /> <br /> <b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /></td></tr><tr><td><img height='39'";
        strbody += "src='http://192.168.2.179/MDL_Tender/images/logo.jpg' v:shapes='_x0000_i1026' width='102' alt='' /></td></tr>";
        strbody += "</tbody></table>";

        string to = dsLogin.Tables[0].Rows[0]["Login_EmailID"].ToString();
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
        myMail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Change Password";
        myMail.Body = strbody.ToString();
        SmtpMail.Send(myMail);
    }

    private void Clear()
    {
        txtOldPassword.Text = "";
        txtNewPassword.Text = "";
        txtConfirmPassword.Text = "";
    }

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}