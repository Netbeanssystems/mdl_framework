using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class MDLJobPortal2016_ForgotPassword : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objapp = new App_User();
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

    void FillCapctha()
    {
        try
        {
            txt_code.Text = string.Empty;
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
            imgCaptcha.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string CreateRandomCode(int codeCount)
    {
        string allChar = "0,1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
        string[] allCharArray = allChar.Split(',');
        string randomCode = "";
        int temp = -1;

        Random rand = new Random();
        for (int i = 0; i < codeCount; i++)
        {
            if (temp != -1)
            {
                rand = new Random(i * temp * ((int)DateTime.Now.Ticks));
            }
            int t = rand.Next(36);
            if (temp != -1 && temp == t)
            {
                return CreateRandomCode(codeCount);
            }
            temp = t;
            randomCode += allCharArray[t];
        }
        return randomCode;
    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captcha"].ToString() != txt_code.Text)
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                FillCapctha();
            }
            else
            {
                DataSet ds = objapp.App_GetpasswordDetails(txt_username.Text.ToString());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    generate_mail(ds);
                    lblmsg.Text = "Password has been sent to your personal email address.";
                    txt_username.Text = "";
                    FillCapctha();
                }
                else
                {
                    lblmsg.Text = "Email address does not exist. Please enter valid email address.";
                    FillCapctha();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void generate_mail(DataSet ds)
    {
        try
        {
            string strbody = "";
            string cc = "";
            string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED PASSWORD RECOVERY";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + ",<br><br>Your User Id and Password are as follows : <br><br>";
            strbody += "LoginID : " + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString() + "<br><br>";
            strbody += "Password : " + ds.Tables[0].Rows[0]["pwd"].ToString();
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["MDLAPPRENTICE"].ToString() + "login.aspx'> Click here to login</a></p>";
            strbody += "<br><br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>MAZAGON DOCK SHIPBUILDERS LIMITED<br>";
            strbody += "</div></td></tr></table>";
            //objdal.MailSend(txt_username.Text, from, strbody, subject, cc);
            objdal.sendMail_Apprentice(txt_username.Text, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}