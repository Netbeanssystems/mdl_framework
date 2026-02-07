using System;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;
using System.Security.Cryptography;
using ClientsideEncryption;
using System.Text;

public partial class control_login : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
    IJob_Admin objJob = new Job_Admin();
    ILoginStatus objlogin = new LoginStatus();
    string str = "";
    int attempts;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            FillCapctha();
            if (Request.QueryString["s"] != null)
            {
                if (Request.Cookies["Id"] != null)
                {
                    UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["Id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    Response.Cookies["Id"].Expires = DateTime.Now.AddDays(-1);
                }
            }
        }
    }

    public string CreateRandomtext(int passwordLength)
    {
        string allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }


    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {


                #region Security
                if (Session["captcha"] != null)
                {
                    if (Session["captcha"].ToString() != txt_login_verify.Text)
                    {
                        txt_username.Text = "";
                        txt_password.Text = "";
                        lbl_message.Text = "Invalid Captcha!";
                        lbl_message.Visible = true;
                        FillCapctha();
                        return;
                    }
                }

                #endregion

                var username = AESEncrytDecry.DecryptStringAES(HDusername.Value);

                var password = AESEncrytDecry.DecryptStringAES(HDPassword.Value);


                if (string.IsNullOrEmpty(HDusername.Value))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Username');", true);
                }
                else if (string.IsNullOrEmpty(HDPassword.Value))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Password !');", true);
                }
                else
                {

                    DataSet dsAdmin = objJob.Get_Admin_Login_Info(username.ToString(), password.ToString());
                    if (dsAdmin.Tables.Count > 0)
                    {
                        if (dsAdmin.Tables[0].Rows.Count > 0)
                        {
                            attempts = Convert.ToInt32(dsAdmin.Tables[0].Rows[0]["Attempt_Count"]);

                            if (dsAdmin.Tables[0].Rows[0]["islocked"].ToString() == "Y")
                            {
                                lbl_attempt.Text = "Your account is already locked";
                                lbl_attempt.ForeColor = Color.Red;
                                lbl_attempt.Visible = true;
                            }
                            else
                            {
                                DataSet ds = objJob.Get_Admin_Login_Detail(username.ToString(), password.ToString());
                                if (ds.Tables.Count > 0)
                                {

                                    if (ds.Tables[0].Rows.Count > 0)
                                    {
                                        UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["Id"].ToString(), "IN");
                                        Response.Cookies["Id"].Value = ds.Tables[0].Rows[0]["Id"].ToString();
                                        Response.Cookies["Id"].Expires = DateTime.Now.AddDays(30);

                                        Session["Id"] = ds.Tables[0].Rows[0]["Id"].ToString();
                                        Session["User_id"] = ds.Tables[0].Rows[0]["Username"].ToString();
                                        Session["Login_count"] = ds.Tables[0].Rows[0]["Login_count"].ToString();
                                        Session["IsExecutive"] = ds.Tables[0].Rows[0]["IsExecutive"].ToString();

                                        //New Code start
                                        Session["Login_cat"] = ds.Tables[0].Rows[0]["Login_cat"].ToString();
                                        //New code end
                                        int count = Convert.ToInt32(ds.Tables[0].Rows[0]["Login_count"]);
                                        count++;
                                        obj_login.Id = Session["Id"].ToString();
                                        obj_login.Mod_on = DateTime.Now.ToString();
                                        obj_login.Login_count = count.ToString();
                                        obj_login.Updatetbl_login();
                                        //lbl_message.Text = "Login successfully!";
                                        Session["Attempt_Count"] = "";

                                        string set = objJob.Initialise_Admin_Count(username.ToString());

                                        if (ds.Tables[0].Rows[0]["IsExecutive"].ToString().Trim() == "ADMINCSO")
                                        {
                                            Response.Redirect("verify_attestation_form.aspx", false);
                                        }
                                        else if (ds.Tables[0].Rows[0]["IsExecutive"].ToString().Trim() == "ADMINCMO")
                                        {
                                            Response.Redirect("final_merit_list.aspx", false);
                                        }
                                        else if(ds.Tables[0].Rows[0]["IsExecutive"].ToString() == "ADMINNE")
                                        {
                                            Response.Redirect("NE-Job_post_list.aspx", false);
                                        }
                                        else if (ds.Tables[0].Rows[0]["IsExecutive"].ToString() == "N")
                                        {
                                            Response.Redirect("NE-Job_post_list.aspx", false);
                                        }
                                        else
                                        {
                                            Response.Redirect("job_post_list.aspx", false);
                                        }
                                    }
                                    else
                                    {
                                        string strquery = string.Empty;
                                        if (attempts > 4)
                                        {
                                            strquery = objJob.Lock_Admin(attempts.ToString(), username.ToString(), password.ToString());
                                            lbl_attempt.Text = "You Reached Maximum Attempts. Your account has been locked";
                                        }
                                        else
                                        {
                                            attempts = attempts + 1;
                                            ViewState["attempts"] = attempts;
                                            strquery = objJob.SetCountOf_Admin_Attempt(attempts.ToString(), username.ToString());
                                            if (attempts == 5)
                                            {
                                                // islock='Y'
                                                strquery = objJob.Lock_Admin(attempts.ToString(), username.ToString(), password.ToString());
                                                lbl_attempt.Text = "Your Account Locked";
                                            }
                                            else
                                            {
                                                lbl_attempt.Text = "User Name or Password is wrong, " + (5 - attempts) + " attempts left.";
                                            }

                                        }
                                        // strquery = objAdmin.LockUser(attempts.ToString(), username.ToString(), Password.ToString());
                                        lbl_attempt.ForeColor = Color.Red;
                                        FillCapctha();
                                    }

                                }
                                else
                                {

                                }

                            }

                        }
                        else
                        {
                            FillCapctha();
                            lbl_attempt.Text = "Invalid Username Password";
                            lbl_attempt.ForeColor = Color.Red;
                            lbl_attempt.Visible = true;
                        }

                    }
                    else
                    {
                        FillCapctha();
                        lbl_attempt.Text = "Invalid Username Password";
                        lbl_attempt.ForeColor = Color.Red;
                        lbl_attempt.Visible = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }

    private void lock_mail(string email, int id)
    {
        try
        {
            string strbody = "";
            string alternate_email = ConfigurationManager.AppSettings["cc"].ToString();
            string en_id = objdal.Encode(Convert.ToString(id));

            string en_email = objdal.Encode(email);
            string cc = alternate_email;
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string link = "http://www.mazagondock.gov.in/newsite2010/MDL_Jobportal/control/Validate_attempt.aspx?id=" + en_id + "&email=" + en_email;
            string subject = "MAZAGON DOCK LIMITED JOB APPLICATION - ADMIN SECTION";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br/><br/>Dear Admin,<br/><br/>Your Account has been locked.</font><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += ". Kindly click on the following link to unlock your account.";
            strbody += "<br /><br /><a href='http://www.mazagondock.gov.in/newsite2010/MDL_Jobportal/control/Validate_attempt.aspx?id=" + en_id + "&email=" + en_email + "' target='_blank'><font color='#375480' size='2' face='Tahoma'>CLICK HERE TO UNLOCK</font></a>";
            strbody += "<br /> <br />Or Copy Paste the link given below into your browser address bar to unlock you account and complete the process.!!";
            strbody += "<br /><br />" + link;
            strbody += "<br/><br/><br/>Thanks & Regards,<br/><br/>MAZAGON DOCK LIMITED - ADMIN SECTION. <br/></div></td></tr></table>";
            //Response.Write(strbody);
            //objdal.MailSend(email, from, strbody, subject, cc);
            objdal.sendMail(email, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.Admin_checklogin_JobPortal(loginId, loginstatus);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string CheckLoginStatuslogin(string username, string password)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.Admin_GetloginStatus_JobPortal(username, password);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return loginStat;
    }

    #region Get Key
    [System.Web.Services.WebMethod]
    public static string GetKey_data()
    {
        string returnValue = ConfigurationManager.AppSettings["AES_Key"].ToString();
        return returnValue;
    }
    #endregion

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }

    void FillCapctha()
    {
        try
        {
            txt_login_verify.Text = string.Empty;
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
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

}
