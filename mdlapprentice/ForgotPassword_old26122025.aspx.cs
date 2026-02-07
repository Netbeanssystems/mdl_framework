using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web;
using System.Web.UI.WebControls;

public partial class MDLJobPortal2016_ForgotPassword : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objapp = new App_User();
    SHA512Helper sHA512Helper = new SHA512Helper();
    IOnlinePortal_User obj_User = new OnlinePortal_User();


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
                FillCaptcha();
				AddAriaRolesToValidators(Page); //Added for IAAP
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
	
	private void AddAriaRolesToValidators(Control parent)
	{
        foreach (Control ctrl in parent.Controls)
        {
            // Cast to BaseValidator (ALL validators inherit from this)
            var validator = ctrl as BaseValidator;
            if (validator != null)
            {
                validator.Attributes["role"] = "alert";
            }

            if (ctrl.HasControls())
                AddAriaRolesToValidators(ctrl);
        }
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

        //new change 
        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
		
		litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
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
            if (Session["captchahash"] != null)
            {
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
                {
                    lblmsg.Text = "<i class=\"fa fa-exclamation-circle\"></i>" + " " + "Error : Entered code does not match.Please Try Again.";
					lblmsg.Attributes.Add("role","alert"); //Added for IAAP 23.12.25
                    FillCaptcha();
                }
                else
                {
                    string tpwd = objdal.CreateRandomtext(8);

                    string tpwdhashed = sHA512Helper.sha512hash(tpwd);

                    int attempts = obj_User.CheckAttempt(txt_username.Text.ToString(), "App-User", "22");

                    if (attempts < 5)
                    {

                        DataSet ds = objapp.App_GetpasswordDetailsnew(txt_username.Text.ToString(), tpwdhashed);
                    //   DataSet ds = objapp.App_GetpasswordDetails(txt_username.Text.ToString());
                    //   DataSet ds1 = objapp.App_GetpasswordDetails(txt_username.Text.ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                            string resp = obj_User.UpdAttempt(txt_username.Text.ToString(), "App-User", "21");
                            generate_mail(ds, tpwd);
                        lblmsg.Text = "Password has been sent to your personal email address." + resp;
						lblmsg.Attributes.Add("role","status"); //Added for IAAP 23.12.25
                        txt_username.Text = "";
                       // Response.Redirect("login.aspx");
                        FillCaptcha();
                    }
                    else
                    {
                        lblmsg.Text = "<i class=\"fa fa-exclamation-circle\"></i>" + " " + "Error : Email address does not exist. Please enter valid email address.";
						lblmsg.Attributes.Add("role","alert"); //Added for IAAP 23.12.25
                        FillCaptcha();
                    }
                        //lblmsg.Text = "Success, SMTP will work on production";

                    }
                    else
                    {
                        lblmsg.Text = "<i class=\"fa fa-exclamation-circle\"></i>" + " " + "Error : You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
						lblmsg.Attributes.Add("role","alert"); //Added for IAAP 23.12.25
                        FillCaptcha();
                    }
                }
            }
            else
            {
                lblmsg.Text = "<i class=\"fa fa-exclamation-circle\"></i>" + " " + "Error : Incorrect Captcha.";
				lblmsg.Attributes.Add("role","alert"); //Added for IAAP 23.12.25
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void generate_mail(DataSet ds, string tpwd)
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
            strbody += "Password : " + tpwd;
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