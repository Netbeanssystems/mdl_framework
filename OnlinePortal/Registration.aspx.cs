using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class OnlinePortal_Registration : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();

    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    SHA512Helper sHA512Helper = new SHA512Helper();
    string succcess = "";
    string resume = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                FillCaptcha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["CheckCode"] != null)
            {
                if (Session["CheckCode"].ToString().Trim() != txt_login_verify.Text.ToString().Trim())
                {
                    ShowMsg.InnerHtml = "Invalid Captcha!"; 
                    txt_login_verify.Text = string.Empty;
                    return;
                }
            }

            object[] insertdata = new object[23];

            insertdata[0] = ddl_salutation.SelectedItem.ToString();
            insertdata[1] = txt_first_name.Text.ToString();
            insertdata[2] = txt_middle_name.Text.ToString();
            insertdata[3] = txt_last_name.Text.ToString();
            insertdata[4] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            insertdata[5] = ddl_gender.SelectedItem.ToString();
            insertdata[6] = txt_primary_email.Text.ToString();

            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {
                    insertdata[7] = txt_alternate_email.Text.ToString();
                    insertdata[8] = txt_mobile_no.Text.ToString();
                    insertdata[9] = txt_alternate_mobile_no.Text.ToString();

                    insertdata[10] = IpAddress();
                    insertdata[11] = sHA512Helper.sha512hash(objdal.CreateRandomtext(8));
                    insertdata[12] = rbtnPhysicalDisable.SelectedValue.ToString();

                    insertdata[13] = txtPAddress.Text.ToString();
                    if (!string.IsNullOrEmpty(txtCAddress.Text))
                    {
                        insertdata[14] = txtCAddress.Text.ToString();
                    }
                    else
                    {
                        insertdata[14] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtLandlineNo.Text))
                    {
                        insertdata[15] = txtLandlineNo.Text.ToString();
                    }
                    else
                    {
                        insertdata[15] = DBNull.Value;
                    }

                    insertdata[16] = objdal.DateConvert(txtDateOfRetirement.Text.ToString()); 

                    if (!string.IsNullOrEmpty(txtFamillyMembers.Text))
                    {
                        insertdata[17] = txtFamillyMembers.Text.ToString();
                    }
                    else
                    {
                        insertdata[17] = DBNull.Value;
                    }

                    insertdata[18] = txtPensionID.Text.ToString();

                    if (!string.IsNullOrEmpty(txtCorpusAmount.Text))
                    {
                        insertdata[19] = txtCorpusAmount.Text.ToString();
                    }
                    else
                    {
                        insertdata[19] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtAnnuityAmount.Text))
                    {
                        insertdata[20] = txtAnnuityAmount.Text.ToString();
                    }
                    else
                    {
                        insertdata[20] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtCurrentRateOfInterest.Text))
                    {
                        insertdata[21] = txtCurrentRateOfInterest.Text.ToString();
                    }
                    else
                    {
                        insertdata[21] = DBNull.Value;
                    }

                    insertdata[22] = rbtnCategory.SelectedValue.ToString();


                    succcess = objOnlinePortal.Insert_user_registration(insertdata);
                    if (succcess != "0")
                    {
                        generate_mail(succcess);
                        msg_alt_email.Visible = false;
                        msg_alt_mob.Visible = false;
                        RegForm.Visible = false;
                        ShowMsg.InnerHtml = "Registration Successful. Validation link is Sent to Your Registered Email Id.";
                    }
                    else
                    {
                        ShowMsg.InnerHtml = "You have already registered with same email Id. <a href='" + ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "ForgotPassword.aspx'>Click here</a> to get password.";
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                    return;
                }
            }
            else
            {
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
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    private void generate_mail(string id)
    {
        try
        {
            string strbody = "";
            string cc = ConfigurationManager.AppSettings["CC"].ToString();
            string from = ConfigurationManager.AppSettings["from"].ToString();

            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = ConfigurationManager.AppSettings["MDLOnlineRetiredExecutive"].ToString() + "ValidationLink.aspx?id=" + objdal.Encode(id);
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_first_name.Text.ToString() + " " + txt_last_name.Text.ToString() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>";
            objdal.sendMail(txt_primary_email.Text.ToString(), from, strbody, subject, cc);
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
    public void FillCaptcha()
    {
        
        
        txt_login_verify.Text = "";
        Random res = new Random();
        String ran = "";
        string str = "abcdefghpqrstuvwxyzABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
        Image1.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
    }
}