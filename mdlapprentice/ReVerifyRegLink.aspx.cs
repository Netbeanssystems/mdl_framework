using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class MDLJobPortal2016_ReVerifyRegLink : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
	    int rand; //akash

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
                FillCaptcha();
                Session["CheckCode"] = CreateRandomCode(4);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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

    protected void btnReSent_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_code.Text.ToLower().Equals(Session["captcha"].ToString().ToLower()))
            {
                lblmsg.Text = "";
                DataSet ds = obj_JobUser.GetRegistrationDetailsByEmailID(txt_username.Text.ToString().Trim());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    generate_mail(ds);
                    lblmsg.ForeColor = System.Drawing.ColorTranslator.FromHtml("#219607");
                    lblmsg.Text = "Verification link successfully sent on your Email ID";
                }
                else
                {
                    lblmsg.Text = "Invalid Email ID. Please enter valid email id";
                }
            }
            else
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                //Session["captcha"] = CreateRandomCode(4);
                txt_code.Text = "";
                FillCaptcha();
            }
            FillCaptcha();
			 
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
            //string cc = "mdlrec@mazagaondock.gov.in";
            string cc = ConfigurationManager.AppSettings["CC"].ToString();
            string from = ConfigurationManager.AppSettings["from"].ToString();

            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = ConfigurationManager.AppSettings["MDLAPPRENTICE"].ToString() + "ValidationLink.aspx?id=" + objdal.Encode(ds.Tables[0].Rows[0]["reg_Id"].ToString().Trim());
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + ds.Tables[0].Rows[0]["first_name"].ToString().Trim() + " " + ds.Tables[0].Rows[0]["last_name"].ToString().Trim() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>";

            objdal.sendMail(txt_username.Text.ToString().Trim(), from, strbody, subject, cc);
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

    public void FillCaptcha()
    {
        txt_username.Text = "";
        txt_code.Text = "";
        Random res = new Random();
        String ran = "";
        string str = "ABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
		
 string captcha = Session["captcha"].ToString();

		 litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
		
	
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }
}