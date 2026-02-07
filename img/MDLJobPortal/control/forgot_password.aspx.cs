using System;
using System.Web.UI;
using Com.MDL.Services;
using System.Configuration;
using System.Text;
public partial class control_forgot_password : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {            
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
    
            if (!IsPostBack)
            {
                 FillCapctha();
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

    void FillCapctha()
    {
        try
        {

            Random random = new Random();
            string combination = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numeric_combination = "0123456789";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 3; i++)
            {
                captcha.Append(combination[random.Next(combination.Length)]);
                captcha.Append(numeric_combination[random.Next(numeric_combination.Length)]);
            }
            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "../GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }

        catch

        {
            throw;
        }

    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_code.Text.ToString().Equals(Session["captcha"].ToString()))
            {
                biztbl_login obj_login = new biztbl_login();
                obj_login.Email = txt_username.Text;
                obj_login.Searchtbl_loginEmailId();
                if (obj_login.Dstbl_login.Tables[0].Rows.Count > 0)
                {
                    string password = obj_login.Dstbl_login.Tables[0].Rows[0]["Password_login"].ToString();
                    string Employee_name = obj_login.Dstbl_login.Tables[0].Rows[0]["Employee_name"].ToString();
                    string Username = obj_login.Dstbl_login.Tables[0].Rows[0]["Username"].ToString();
                   generate_mail(password, Employee_name, Username);
                    lblmsg.Text = "Password has been sent to your personal email address.";
                    txt_username.Text = "";
                    txt_code.Text = "";
                    FillCapctha();
                }
                else
                {
                    lblmsg.Text = "Email address does not exist. Please enter valid email address.";
                    FillCapctha();
                    txt_code.Text = "";
                }
            }
            else
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                 FillCapctha();
                txt_code.Text = "";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void generate_mail(string password,string Employee_name, string Username)
    {
        try
        {
            string strbody = "";
            string cc = ConfigurationManager.AppSettings["CC"].ToString();
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string subject = "MAZAGON DOCK LIMITED PASSWORD RECOVERY";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear "+ Employee_name + ",<br><br>Password you had requested for Username :" + Username + ", is : " + password ;
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "control/login.aspx'> Click here to login</a></p>";
            strbody += "<br><br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>MAZAGON DOCK LIMITED<br>";
            strbody += "</div></td></tr></table>";
            //objdal.MailSend(txt_username.Text, from, strbody, subject, cc);
            objdal.sendMail(txt_username.Text, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }

}
