using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web.Mail;
using System.Text;
using System.Web.UI.WebControls;

public partial class MDLJobPortal2016_Registration : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();

    IJob_User obj_JobUser = new Job_User();
    IValidate obj_validate = new Validate();
    SHA512Helper hlp = new SHA512Helper();

    string succcess = "";
    string resume = "";
    int rand; //akash
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            //new code by rohit 0218
            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString() != txt_login_verify.Text)
                {
                    lbl_attempt.Text = "Invalid Captcha!";
                    lbl_attempt.Visible = true;
                    FillCaptcha();
                    return;
                }
            }

            object[] insertdata = new object[50];

            insertdata[0] = obj_validate.OnlyValid(ddl_salutation.SelectedItem.ToString());
            insertdata[1] = obj_validate.OnlyValid(txt_first_name.Text.ToString());
            insertdata[2] = obj_validate.OnlyValid(txt_middle_name.Text.ToString());
            insertdata[3] = obj_validate.OnlyValid(txt_last_name.Text.ToString());
            insertdata[4] = obj_validate.OnlyValid(objdal.DateConvert(txt_date_of_birth.Text.ToString()));
            insertdata[5] = obj_validate.OnlyValid(ddl_gender.SelectedItem.ToString());
            insertdata[6] = txt_primary_email.Text.ToString();

            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {
                    insertdata[7] = txt_alternate_email.Text.ToString();
                    insertdata[8] = obj_validate.OnlyValid(txt_mobile_no.Text.ToString());
                    insertdata[9] = obj_validate.OnlyValid(txt_alternate_mobile_no.Text.ToString());

                    insertdata[10] = IpAddress();
                    insertdata[11] = hlp.sha512hash(objdal.CreateRandomtext(8));
                    insertdata[12] = rbtnPhysicalDisable.SelectedValue.ToString();
                    succcess = obj_JobUser.Insert_user_registration(insertdata);
                    if (succcess != "0")
                    {
                        generate_mail(succcess);
                        msg_alt_email.Visible = false;
                        msg_alt_mob.Visible = false;
                        RegForm.Visible = false;
                    }
                    else
                    {
                        ShowMsg.InnerHtml = "You have already registered with same email Id. <a href='" + ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "ForgotPassword.aspx'>Click here</a> to get password.";
                        FillCaptcha();
                    }
                }
                else
                {
                    FillCaptcha();
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                    return;
                }
            }
            else
            {
                FillCaptcha();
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    private void generate_mail(string id)
    {
        try
        {
            string strbody = "";
            string from = ConfigurationManager.AppSettings["noreply"].ToString();
            string to = txt_primary_email.Text.ToString().Trim();

            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "ValidationLink.aspx?id=" + objdal.Encode(id);
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_first_name.Text.ToString() + " " + txt_last_name.Text.ToString() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>";

            objdal.sendMail_Online(to, from, strbody, subject, "");

            ShowMsg.InnerHtml = "Registration Successful. Validation link is Sent to Your Registered Email Id.";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }
	
	protected void imgrefress_Click1(object sender, EventArgs e)
    {
        FillCaptcha();
    }

    protected void imgrefress_Click2(object sender, EventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        //txt_login_verify.Text = "";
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
}