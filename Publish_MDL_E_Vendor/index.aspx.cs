using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Text;
using ClientsideEncryption;
using System.Configuration;
using System.Web;
using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System.Net.Mail;
using System.Net;

public partial class index : System.Web.UI.Page
{
    IUserModel objuser = new UserModel();
    IMethods objmethod = new Methods_Model();
    IEmailTemplates objEmail = new EmailTemplateModel();
    ILoginStatus objlogin = new LoginStatus();
    DataSet ds = new DataSet();
    DAL objdal = new DAL();
    IVendorDocuments objVendor = new Vendor_Documents();
    IValidate obj_validate = new Validate();
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    SHA512Helper sHA512Helper = new SHA512Helper();
    HttpCookie myCookie;
    int rand;

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
        if (!IsPostBack)
        {
            if (Session["rand"] == null)
            {
                rand = sHA512Helper.RandomNumber(999999999, 3567532);
                Session["rand"] = rand;
            }
            else
            {
                rand = sHA512Helper.RandomNumber(999999999, 3567532);
                Session["rand"] = rand;
            }
            try
            {
                if (Request.QueryString["s"] != null)
                {
                    if (Request.Cookies["login_vendor_id"] != null)
                    {
                        //new code by rohit 0218
                        //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_vendor_id"].Value).ToString().Trim().Replace("'", "''"), "OUT", "", "", "");
                        //new code by rohit 0218
                    }
                }

                Check_SQL_Injection();
                if (Request.QueryString["acc_code"] != null)
                {
                    Activate_Account();
                }
                if (Request.QueryString["msg"] != null)
                {
                    if (Request.QueryString["msg"].ToString() == "N")
                    {
                        div_new.Visible = true;
                        div_renew.Visible = false;
                        div_existing.Visible = false;
                    }
                    else if (Request.QueryString["msg"].ToString() == "R")
                    {
                        div_new.Visible = false;
                        div_renew.Visible = true;
                        div_existing.Visible = false;
                    }
                    else if (Request.QueryString["msg"].ToString() == "E")
                    {
                        div_new.Visible = false;
                        div_renew.Visible = false;
                        div_existing.Visible = true;
                    }
                    else
                    {
                        Response.Redirect("welcome.aspx");
                    }
                }
                else
                {
                    Response.Redirect("welcome.aspx");
                }
                Get_Vendor_Type();
                Nature_of_Business();

                ddl_Industry_type.Items.Add(new ListItem("Select", "0"));
                FillCaptcha();
            }
            catch (Exception ex)
            {
                vendor.ErrorLog(ex.Message, ex.StackTrace);
            }
        }
    }

    protected void imgrefressN_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    protected void imgrefressR_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    protected void imgrefressE_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txtcapcode.Text = "";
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
		 string captcha = Session["captcha"].ToString();
        Image2N.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        ImageR.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        ImageE.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
		litCaptchaText.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
		 litCaptchaText1.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
		 litCaptchaText2.Text = $"<span id='captchaText' data-captcha='{captcha}' style='display:none'></span>";
		
    }

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("./Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Activate_Account()
    {
        try
        {
            string Search_code = vendor.Decode(Request.QueryString["acc_code"].ToString());
            ds = objuser.Acivation_Check(Search_code.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                success_log.Visible = true;
                lbl_success_log.Text = MessageModel.Valid_code;
                string company_name = string.Empty;
                string user_name = string.Empty;
                string Password = string.Empty;
                company_name = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                user_name = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                Password = ds.Tables[0].Rows[0]["login_password"].ToString();
                string body = EmailFormat.Login_Details();
                body = body.Replace("@user_name@", user_name);
                body = body.Replace("@Password@", Password);
                body = body.Replace("@login_vendor_company_name@", company_name);
                objdal.sendMail(user_name, "srr@mazdock.com", body, "Login Details", "");
            }
            else
            {
                error_log.Visible = true;
                lbl_error_log.Text = MessageModel.Invalid_code;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Industry_Type()
    {
        try
        {
            ds = objmethod.Industry_Type(Convert.ToInt32(ddl_Vendor_Type.SelectedValue.ToString()));
            ddl_Industry_type.Items.Clear();
            ddl_Industry_type.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Industry_type.Items.Add(new ListItem(dr1["industry_type_name"].ToString(), dr1["industry_type_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Vendor_Type()
    {
        try
        {
            ds = objmethod.Vendor_Type();
            ddl_Vendor_Type.Items.Clear();
            ddl_Vendor_Type.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Vendor_Type.Items.Add(new ListItem(dr1["Vendor_type"].ToString(), dr1["Vendor_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Nature_of_Business()
    {
        try
        {
            ds = objmethod.Get_Nature_of_Business();
            ddl_nature_of_Business.Items.Clear();
            ddl_nature_of_Business.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_nature_of_Business.Items.Add(new ListItem(dr1["NB_name"].ToString(), dr1["NB_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (rfv_rbtn_DPSU_Vendor.IsValid && rfv_txt_company_name.IsValid && Req_ddl_Vendor_Type.IsValid && rfv_ddl_nature_of_Business.IsValid
                && Requiredddl_Industry_type.IsValid && Req_txt_emailid.IsValid && RegularExpressiontxt_emailid.IsValid && Requiredtxt_Password.IsValid
                && Requiredtxt_Confirm_Password.IsValid && CompareValidator2.IsValid)
            {
                if (Session["captcha"] != null)
                {
                    if (Session["captcha"].ToString() != txtcapcode.Text)
                    {
                        error.Visible = true;
                        lbl_error.Text = "Invalid Captcha Code";
                        FillCaptcha();
                    }
                    else
                    {
                        var Password = HD_encryptedtxt_Password.Value;
                        var Confirm_Password = HD_encryptedptxt_Confirm_Password.Value;

                        if (Password.ToString() == "")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Password');", true);
                            return;
                        }
                        else if (Confirm_Password.ToString() == "")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Confirm Password');", true);
                            return;
                        }

                        object[] Insertdata = new object[12];
                        Insertdata[0] = obj_validate.OnlyValid(Server.HtmlEncode(txt_company_name.Text).Replace("'", "''"));
                        Insertdata[1] = obj_validate.OnlyValid(ddl_nature_of_Business.SelectedValue);
                        Insertdata[2] = obj_validate.OnlyValid(ddl_Vendor_Type.SelectedValue);
                        Insertdata[3] = obj_validate.OnlyValid(ddl_Industry_type.SelectedValue);
                        Insertdata[4] = vendor.CreateRandomtext(10);
                        Insertdata[5] = txt_emailid.Text;
                        Insertdata[6] = Password.ToString();
                        if (ddl_Vendor_Type.SelectedValue == "1")
                        {
                            Insertdata[7] = "IND";
                        }
                        else if (ddl_Vendor_Type.SelectedValue == "2")
                        {
                            Insertdata[7] = "FOR";
                        }
                        Insertdata[8] = DateTime.Now.ToString("yyyy/MM/dd");
                        Insertdata[9] = DateTime.Now.AddYears(3).ToString("yyyy/MM/dd");
                        Insertdata[10] = obj_validate.OnlyValid(rbtn_DPSU_Vendor.SelectedValue.ToString());

                        string msg = objuser.Registration_insert(Insertdata);
                        if (!string.IsNullOrEmpty(msg))
                        {
                            if (msg == "2")
                            {
                                error.Visible = true;
                                success.Visible = false;
                                lbl_error.Text = MessageModel.Reg_Email_sts;
                            }
                            else if (msg == "0")
                            {
                                error.Visible = true;
                                success.Visible = false;
                                lbl_error.Text = MessageModel.Reg_Error;
                            }
                            else
                            {
                                int id = Convert.ToInt32(msg.ToString());
                                Sendmail(id);
                                Response.Redirect("Registration_Confirmation.aspx", false);
                            }
                        }
                        FillCaptcha();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        FillCaptcha();
    }

    private void Sendmail(int id)
    {
        //   try
        //  {
        ds = objuser.Send_activationcode(id);
        string company_name = string.Empty;
        string verification_code = string.Empty;
        string upass = string.Empty;
        string umail = string.Empty;
        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            company_name = dr["login_vendor_company_name"].ToString();
            verification_code = dr["login_vendor_verification_code"].ToString();
            umail = dr["login_user_name"].ToString();
        }
        string body = EmailFormat.ActivationMail();
        body = body.Replace("@login_vendor_company_name@", company_name);
        body = body.Replace("@login_vendor_verification_code@", vendor.Encode(verification_code.ToString()));
        objdal.sendMail(umail, "srr@mazdock.com", body, "User Enrolment Confirmation", "");
        //  }
        // catch (Exception ex)
        //{
        //  vendor.ErrorLog(ex.Message, ex.StackTrace);
        // }
    }

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            otpPopup.Visible = false;
            otpPopup1.Visible = true;
            if (Session["captcha"] != null)
            {
                //new code by rohit 0218
                HttpBrowserCapabilities objBrwInfo = Request.Browser;
                //cookie
                Guid obj = Guid.NewGuid();
                string userip = Request.UserHostAddress;
                myCookie = new HttpCookie("Tax");
                myCookie.Values["brower"] = lblbrower.Text.ToString();
                myCookie.Values["IP"] = userip;
                myCookie.Values["Keys"] = obj.ToString();



                // 🔐 Force secure settings
                myCookie.HttpOnly = true;
                myCookie.Secure = Request.IsSecureConnection;
                myCookie.SameSite = SameSiteMode.Strict;

                // ✅ THIS IS THE IMPORTANT LINE
                myCookie.Path = "/app";   // <-- force /app here

                // Optional but good
                myCookie.Domain = Request.Url.Host;

                Response.Cookies.Add(myCookie);
                //cookie
                string brower = lblbrower.Text.ToString();
                Session["brower"] = brower;
                Session["portal"] = "VENDOR";

                Session["ip"] = userip;
                //new code by rohit 0218
                if (Session["captcha"].ToString() != txtloginVerification.Text)
                {
                    lbl_error_log.Visible = true;
                    lbl_error_log.Text = "Invalid Captcha Code";
                    FillCaptcha();
                }
                else
                {
                    var username = HD_encryptedtxt_username.Value;
                    var Password = HD_encryptedtxt_log_password.Value;

                    if (username.ToString() != "" && Password.ToString() != "")
                    {
                        DataSet dsVendor = objuser.Getlogin_Vendor_Info(username.ToString(), Password.ToString());
                        string email = dsVendor.Tables[0].Rows[0]["login_user_name"].ToString();
                        if (dsVendor.Tables.Count > 0)
                        {
                            if (dsVendor.Tables[0].Rows.Count > 0)
                            {
                                #region
                                ds = objuser.Getlogin(username.ToString(), Password.ToString());
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["login_password"].ToString());
                                    if (text == Password)
                                    {
                                        int attempts = objonlineportal.CheckAttempt(username.ToString(), "PublishE-User", "12");

                                        if (attempts < 5)
                                        {

                                            if (ds.Tables[0].Rows[0]["login_user_Isauthorized"].ToString() != "Y")
                                            {
                                                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Your Account not activated.');", true);
                                                return;
                                            }

                                            if (ds.Tables[0].Rows[0]["vendor_code"].ToString() != "NA")
                                            {
                                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString()))
                                                {
                                                    DateTime vendor_exp_date = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                                    if (vendor_exp_date <= DateTime.Today)
                                                    {
                                                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please renew Your vendor registration because registration expired on date " + ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString() + ".');", true);
                                                        return;
                                                    }
                                                }
                                            }

                                            DataSet dsGetVendorRegistrationStatus = objVendor.GetVendorRegistrationStatus(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["msg"].ToString() != "completed")
                                            {

                                            }
                                            else if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "Y")
                                            {
                                                if (Convert.ToInt32(ds.Tables[0].Rows[0]["DiscrepancyRaiseDays"].ToString()) > 90)
                                                {
                                                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('You have not replied to discrepancy within 90 days. Your Discrepancy raise date is " + ds.Tables[0].Rows[0]["DiscrepancyRaiseDate"].ToString() + "');", true);
                                                    return;
                                                }
                                            }

                                            if (ds.Tables[0].Rows[0]["login_del_sts"].ToString() == "N")
                                            {
                                                if (ds.Tables[0].Rows[0]["login_sts"].ToString() == "APP")
                                                {


                                                    string strlogin = CheckLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                    if (strlogin == "Y")
                                                    {
                                                        FillCaptcha();
                                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                                        return;
                                                    }
                                                    else
                                                    {


                                                        //UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString(), "IN");
                                                        //Response.Cookies["login_vendor_id"].Value = ds.Tables[0].Rows[0]["login_vendor_id"].ToString();
                                                        // Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(30);

                                                        Session["login_vendor_id"] = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                        Session["login_user_cat"] = ds.Tables[0].Rows[0]["login_user_cat"].ToString();
                                                        int count = Convert.ToInt32(ds.Tables[0].Rows[0]["login_count"].ToString());
                                                        Session["login_vendor_type"] = ds.Tables[0].Rows[0]["login_vendor_type"].ToString();
                                                        count++;
                                                        object[] update = new object[3];
                                                        update[0] = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                        update[1] = DateTime.Now.ToString();
                                                        update[2] = count;
                                                        //string msg = objuser.Update_login(update);

                                                        string otp = new Random().Next(100000, 999999).ToString();
                                                        Session["LOGIN_OTP"] = otp;
                                                        Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                                                        // Send OTP (Email/SMS)
                                                        SendOtpToVendor(email, otp);

                                                        // Show OTP modal popup
                                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "otpPopup1", "document.getElementById('otpPopup1').style.display='flex';", true);
                                                    }
                                                }
                                                else
                                                {
                                                    empty_text_box();
                                                    error_log.Visible = true;
                                                    lbl_error_log.Text = MessageModel.Login_sts;
                                                }
                                            }
                                            else
                                            {
                                                empty_text_box();
                                                HiddenField1.Value = HiddenField1.Value + 1;
                                                error_log.Visible = true;
                                                lbl_error_log.Text = MessageModel.Login_delsts;
                                            }
                                        }
                                        else
                                        {
                                            lbl_error_log.Text = "Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.";
                                            lbl_error_log.ForeColor = System.Drawing.Color.Red;
                                            //ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.');", true);
                                            FillCaptcha();
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        string resp = objonlineportal.UpdAttempt(username.ToString(), "PublishE-User", "11");
                                        lbl_error_log.Text = "Please enter valid credentials.";
                                        lbl_error_log.ForeColor = System.Drawing.Color.Red;
                                        //ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert("+ resp + ");", true);
                                        FillCaptcha();
                                    }
                                }
                                else
                                {
                                    empty_text_box();
                                    FillCaptcha();
                                }
                                #endregion
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please enter valid credentials');", true);
                                FillCaptcha();
                                return;

                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please enter valid credentials');", true);
                            FillCaptcha();
                            return;

                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Enter Email Id OR Password.');", true);
                        FillCaptcha();
                        return;

                    }
                }
                txt_username.Text = "";
                txt_log_password.Text = "";
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        FillCaptcha();
        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;

    }

    protected void ddl_Vendor_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Vendor_Type.SelectedIndex > 0)
            {
                tr_Industry_Type.Visible = true;
                Industry_Type();
                if (ddl_Vendor_Type.SelectedValue.ToString() == "1")
                {
                    div_Dpsu.Visible = true;
                    rbtn_DPSU_Vendor.ClearSelection();
                }
                else
                {
                    div_Dpsu.Visible = false;
                    rbtn_DPSU_Vendor.SelectedValue = "N";
                }
            }
            else
            {
                tr_Industry_Type.Visible = false;

            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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

    private void empty_text_box()
    {
        txt_log_password.Text = "";
    }

    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    protected void btn_renew_Click(object sender, EventArgs e)
    {
        try
        {
            otpPopup.Visible = true;
            otpPopup1.Visible = false;
            if (rfv_txt_re_username.IsValid && rfv_txt_re_password.IsValid && rfv_txt_username.IsValid)
            {
                if (Session["captcha"] != null)
                {
                    //new code by rohit 0218
                    HttpBrowserCapabilities objBrwInfo = Request.Browser;
                    //cookie
                    Guid obj = Guid.NewGuid();
                    string userip = Request.UserHostAddress;
                    myCookie = new HttpCookie("Tax");
                    myCookie.Values["brower"] = objBrwInfo.Browser;
                    myCookie.Values["IP"] = userip;
                    myCookie.Values["Keys"] = obj.ToString();
                    Response.Cookies.Add(myCookie);
                    //cookie
                    string brower = lblbrower.Text.ToString();
                    Session["brower"] = objBrwInfo.Browser;
                    Session["portal"] = "VENDOR";

                    Session["ip"] = userip;
                    //new code by rohit 0218

                    if (Session["captcha"].ToString() != txtRenewalVerificationCode.Text)
                    {
                        error.Visible = true;
                        lbl_error.Text = "Invalid Captcha Code";
                        FillCaptcha();
                    }
                    else
                    {
                        var username = HD_encryptedtxt_re_username.Value;
                        var password = HD_encryptedtxt_re_password.Value;

                        if (txt_vendor_code.Text.ToString().Trim() == "NA" || txt_vendor_code.Text.ToString().Trim() == "")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Vendor Code.');", true);
                            return;
                        }
                        if (username.ToString() == "")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Email Id.');", true);
                            return;
                        }
                        else if (password.ToString() == "")
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Please Enter Password.');", true);
                            return;
                        }
                        ds = objuser.GetloginForRenewal(txt_vendor_code.Text.ToString().Trim(), username.ToString(), password.ToString());
                        string email = ds.Tables[0].Rows[0]["login_user_name"].ToString();
                        if (ds.Tables.Count > 0)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                string text = sHA512Helper.sha512hash(Session["rand"].ToString() + ds.Tables[0].Rows[0]["login_password"].ToString());
                                if (text == password)
                                {
                                    int attempts = objonlineportal.CheckAttempt(username.ToString(), "PublishR-User", "12");

                                    if (attempts < 5)
                                    {

                                        if (ds.Tables[0].Rows[0]["login_del_sts"].ToString() == "N")
                                        {
                                            if (ds.Tables[0].Rows[0]["login_sts"].ToString() == "APP")
                                            {
                                                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                                                {
                                                    DateTime vendor_exp_date = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                                    DateTime vendor_exp_date_beforeSixMonth = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date_beforeSixMonth"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                                    DateTime vendor_exp_date_AfterSixMonth = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date_AfterSixMonth"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                                    //Logic
                                                    if (vendor_exp_date_beforeSixMonth > DateTime.Today)
                                                    {
                                                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Your are not applicable for Renewal.');", true);
                                                        return;
                                                    }
                                                    else if (vendor_exp_date_beforeSixMonth <= DateTime.Today && vendor_exp_date_AfterSixMonth >= DateTime.Today)
                                                    {
                                                        string strlogin = CheckLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                        if (strlogin == "Y")
                                                        {
                                                            FillCaptcha();
                                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Already Login!');", true);
                                                            return;
                                                        }
                                                        else
                                                        {
                                                            //new code by rohit 0218
                                                            UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString(), "IN", obj.ToString(), objBrwInfo.Browser, "VENDOR");
                                                            //new code by rohit 0218
                                                            //UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString(), "IN");
                                                            // Response.Cookies["login_vendor_id"].Value = ds.Tables[0].Rows[0]["login_vendor_id"].ToString();
                                                            // Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(30);

                                                            Session["login_vendor_id"] = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                            Session["login_user_cat"] = ds.Tables[0].Rows[0]["login_user_cat"].ToString();
                                                            int count = Convert.ToInt32(ds.Tables[0].Rows[0]["login_count"].ToString());
                                                            Session["login_vendor_type"] = ds.Tables[0].Rows[0]["login_vendor_type"].ToString();
                                                            count++;
                                                            object[] update = new object[3];
                                                            update[0] = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                                                            update[1] = DateTime.Now.ToString();
                                                            update[2] = count;
                                                            string otp = new Random().Next(100000, 999999).ToString();
                                                            Session["LOGIN_OTP"] = otp;
                                                            Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                                                            // Send OTP (Email/SMS)
                                                            SendOtpToVendor(email, otp);

                                                            // Show OTP modal popup
                                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Your Vendor Renewal Process block. because renewal allow 180 day before and  after till 3 year of your vendor expiry date');", true);
                                                        txt_vendor_code.Text = "";
                                                        txt_re_username.Text = "";
                                                        txt_re_password.Text = "";
                                                        return;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' " + MessageModel.Login_sts + "');", true);
                                                txt_vendor_code.Text = "";
                                                txt_re_username.Text = "";
                                                txt_re_password.Text = "";
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' " + MessageModel.Login_delsts + "');", true);
                                            txt_vendor_code.Text = "";
                                            txt_re_username.Text = "";
                                            txt_re_password.Text = "";
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Maximum Login Attempts exceeded.  Your account has been temporarily locked due to multiple failed login attempts. Please retry after 24 Hours.');", true);
                                        txt_vendor_code.Text = "";
                                        txt_re_username.Text = "";
                                        txt_re_password.Text = "";
                                        FillCaptcha();
                                        return;
                                    }
                                }
                                else
                                {
                                    string resp = objonlineportal.UpdAttempt(username.ToString(), "PublishR-User", "11");
                                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Invalid Vendor Code or Email Id or Password');", true);
                                    txt_vendor_code.Text = "";
                                    txt_re_username.Text = "";
                                    txt_re_password.Text = "";
                                    FillCaptcha();
                                    return;
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Invalid Vendor Code or Email Id or Password');", true);
                                txt_vendor_code.Text = "";
                                txt_re_username.Text = "";
                                txt_re_password.Text = "";
                                FillCaptcha();
                                return;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Invalid Vendor Code or Email Id or Password');", true);
                            txt_vendor_code.Text = "";
                            txt_re_username.Text = "";
                            txt_re_password.Text = "";
                            FillCaptcha();
                            return;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        FillCaptcha();
        rand = sHA512Helper.RandomNumber(999999999, 3567532);
        Session["rand"] = rand;

        txt_vendor_code.Text = "";
        txt_re_username.Text = "";
        txt_re_password.Text = "";
    }
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Publishe-vendor</b>.<br/><br/>";

        strbody += "Please use the OTP below to complete the verification process:<br/><br/>";

        strbody += "<b style='font-size:18px; color:#000;'>" + otp + "</b><br/><br/>";

        strbody += "Please do not share it with anyone.<br/><br/>";

        strbody += "Regards,<br/>";
        strbody += "Mazagon Dock Shipbuilders Limited<br/>";


        strbody += "</div></td></tr></table>";


        try
        {
            MailMessage msg = new MailMessage();

            // FROM
            msg.From = new MailAddress("netbeans927@gmail.com", "MAZAGON DOCK SHIPBUILDERS LIMITED");

            msg.To.Add(new MailAddress(email));



            msg.Subject = subject;
            msg.Body = strbody;
            msg.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;

            smtp.Credentials = new NetworkCredential("netbeans927@gmail.com",
                "rnnlweupujfawbqd");

            smtp.Send(msg);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    protected void btnVerifyOtp_Click(object sender, EventArgs e)
    {
        HttpBrowserCapabilities objBrwInfo = Request.Browser;
        var username = HD_encryptedtxt_re_username.Value;
        string enteredOtp = Request.Form["txtOtp"];
        string sessionOtp = Session["LOGIN_OTP"]?.ToString();
        DateTime expire = Convert.ToDateTime(Session["OTP_Expire"]);

        if (DateTime.Now > expire)
        {
            lblOtpError.Text = "OTP expired. Please login again.";
            lblOtpError.Visible = true;
            return;
        }
        if (enteredOtp == sessionOtp)
        {


            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            string msg = "1";
            //string msg = objuser.Update_login(update);
            if (msg == "1")
            {
                if (Session["login_user_cat"].ToString() == "FOR" || Session["login_user_cat"].ToString() == "IND")
                {
                    if (ds.Tables[0].Rows[0]["Renewal_Status"].ToString() != "Y")
                    {
                        int id = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                        string msg2 = objuser.Update_Renewal_Status_Null(id);
                    }
                    else if (ds.Tables[0].Rows[0]["FormSubmitted"].ToString() == "Y" && ds.Tables[0].Rows[0]["Renewal_Status"].ToString() == "Y")
                    {
                        int id = Convert.ToInt32(ds.Tables[0].Rows[0]["login_vendor_id"].ToString());
                        string msg2 = objuser.Update_Renewal_Status_Null(id);
                    }
                    Response.Redirect("dashboard.aspx", false);
                }
            }
        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }
    private void Renew_empty_text_box()
    {
        txt_re_username.Text = string.Empty;
        txt_re_password.Text = string.Empty;
    }

    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string keys, string browser, string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, loginstatus, keys, browser, portal);

        }
        catch (Exception ex)
        {
            //   showError(ex.ToString());
        }
    }

    //new Code by rohit 0218
    private string CheckLoginStatuslogin(string login_vendor_id)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_GetloginStatus_VendorPortal(login_vendor_id);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return loginStat;
    }
    protected void btnVerifyOtp1_Click(object sender, EventArgs e)
    {
        HttpBrowserCapabilities objBrwInfo = Request.Browser;
        var username = HD_encryptedtxt_username.Value;

        var Password = HD_encryptedtxt_log_password.Value;
        string enteredOtp = Request.Form["txtOtp1"];
        string sessionOtp = Session["LOGIN_OTP"]?.ToString();
        DateTime expire = Convert.ToDateTime(Session["OTP_Expire"]);

        if (DateTime.Now > expire)
        {
            lblOtpError.Text = "OTP expired. Please login again.";
            lblOtpError.Visible = true;
            return;
        }
        if (enteredOtp == sessionOtp)
        {            // Clear OTP temp data
            Session.Remove("LOGIN_OTP");
            Session.Remove("OTP_Expire");
            ds = objuser.Getlogin(username.ToString(), Password.ToString());
            string msg = "1";

            string set = objuser.Initialise_Vendor_Count(username.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (msg == "1")
                {
                    if (Session["login_user_cat"].ToString() == "FOR" || Session["login_user_cat"].ToString() == "IND")
                    {
                        //new code by rohit 0218
                        UpdateLoginStatuslogin(ds.Tables[0].Rows[0]["login_vendor_id"].ToString(), "IN", myCookie?.Values["Keys"] ?? "", objBrwInfo.Browser, "VENDOR");
                        //new code by rohit 0218

                        Response.Redirect("dashboard.aspx", false);
                    }
                }
            }

        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }
    #region Get Key
    [System.Web.Services.WebMethod]
    public static string GetKey_data()
    {
        //string returnValue = "8080808080808080";
        string returnValue = ConfigurationManager.AppSettings["AES_Key"].ToString();
        return returnValue;
    }
    #endregion
}