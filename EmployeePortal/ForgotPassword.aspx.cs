using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.Collections.Generic;
//using System.Web.Mail;
using System.Net.Mail;
using System.Net;


public partial class EmployeePortal_ForgotPassword : System.Web.UI.Page
{
    IOnlinePortal_User obj_User1 = new OnlinePortal_User();
    jobportal objdal = new jobportal();
    IEmployeePortal_User obj_User = new EmployeePortal_User();
    IEmployee_AdminLogin obj_admin = new Employee_Admin();
    IJob_User obj_JobUser = new Job_User();
    SHA512Helper sHA512Helper = new SHA512Helper();
    // --------------------------------------------
    // Rate limitor for OTP

    private const int OTP_MAX_REQUESTS = 3;
    private const int OTP_WINDOW_MINUTES = 10;
    //  --------------------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    protected void btn_for_pass_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["captchahash"] != null)
            {
                // if (Session["captcha"].ToString() != txt_code.Text)
                if (Session["captchahash"].ToString() != HDcaptcha.Value)
                {
                    lbl_message.Visible = true;
                    lbl_message.Text = "Entered code does not match.Please Try Again.";
                }
                else if (Session["captchahash"].ToString() == HDcaptcha.Value)
                {
                    string tpwd = objdal.CreateRandomtext(8);
                    string Where1 = txt_username.Text.ToString();
                    int attempts = obj_User1.CheckAttempt(txt_username.Text.ToString(), "EmployeePortal-User", "22");

                    if (attempts < 5)
                    {
                        string tpwdhashed = sHA512Helper.sha512hash(tpwd);
                        string Where = "  dbo_mdl.tbl_Employee_Details.Emp_PNO ='" + txt_username.Text.ToString() + "' AND dbo_mdl.tbl_Employee_Details.Emp_Status='APP' and dbo_mdl.tbl_Employee_Details.Emp_Del_sts='N'";

                        DataSet ds = obj_admin.GetEmployeeDetailsByWhereClausesnew(Where1, tpwdhashed, Where);
                        string email = ds.Tables[0].Rows[0]["Emp_EmailID"].ToString();
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (ds.Tables[0].Rows[0]["Emp_EmailID"].ToString() != "")
                            {
                                string resp = obj_User1.UpdAttempt(txt_username.Text.ToString(), "EmployeePortal-User", "21");


                                // ----------------------------------------------------------------------------
                                // OTP rate limit
                                int otpCount = Session["OTP_COUNT"] == null ? 0 : (int)Session["OTP_COUNT"];
                                DateTime otpWindowStart = Session["OTP_WINDOW_START"] == null
                                    ? DateTime.Now
                                    : (DateTime)Session["OTP_WINDOW_START"];

                                if ((DateTime.Now - otpWindowStart).TotalMinutes > OTP_WINDOW_MINUTES)
                                {
                                    otpCount = 0;
                                    otpWindowStart = DateTime.Now;
                                }

                                if (otpCount >= OTP_MAX_REQUESTS)
                                {
                                    lbl_attempt.Text = "OTP request limit exceeded. Please try again later.";
                                    lbl_attempt.Visible = true;
                                    return;
                                }

                                Session["OTP_COUNT"] = otpCount + 1;
                                Session["OTP_WINDOW_START"] = otpWindowStart;


                                // ----------------------------------------------------------------------------
                                // Generate OTP
                                string otp = new Random().Next(100000, 999999).ToString();
                                Session["LOGIN_OTP"] = otp;
                                Session["OTP_Expire"] = DateTime.Now.AddMinutes(5);

                                // Send OTP (Email/SMS)
                                SendOtpToVendor(email, otp);

                                // Show OTP modal popup
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "openPopup", "document.getElementById('otpPopup').style.display='flex';", true);
                            }
                            else
                            {
                                lbl_message.Visible = true;
                                lbl_message.Text = "Please update your email id and mobile number on MDL Intranet Portal at ESS>>Requests>>HR>>Contact Info Update";
                            }
                        }
                        else
                        {
                            lbl_message.Visible = true;
                            lbl_message.Text = "P.No does not exist. Please enter valid P.No ";
                            FillCaptcha();
                        }

                    }

                    else
                    {
                        lbl_message.Visible = true;
                        lbl_message.Text = "You have exceeded the maximum allowed rate of requests. Please retry after 24 Hours.";
                        FillCaptcha();
                    }
                }
            }
            FillCaptcha();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SendOtpToVendor(string email, string otp)
    {

        string subject = "Your One-Time Password (OTP)";

        string strbody = "";
        strbody += "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td>";
        strbody += "<div style='font-family: Arial; font-size:14px; color:#333;'>";

        strbody += "Dear User,<br/><br/>";

        strbody += "This is your One-Time Password (OTP) for verification of the <b>Employee Portal</b>.<br/><br/>";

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
            // OTP rate limit
            Session.Remove("OTP_COUNT");
            Session.Remove("OTP_WINDOW_START");



            string tpwd = objdal.CreateRandomtext(8);
            string Where1 = txt_username.Text.ToString();
            string tpwdhashed = sHA512Helper.sha512hash(tpwd);
            string Where = "  dbo_mdl.tbl_Employee_Details.Emp_PNO ='" + txt_username.Text.ToString() + "' AND dbo_mdl.tbl_Employee_Details.Emp_Status='APP' and dbo_mdl.tbl_Employee_Details.Emp_Del_sts='N'";

            DataSet ds = obj_admin.GetEmployeeDetailsByWhereClausesnew(Where1, tpwdhashed, Where);
            generate_mail(ds, tpwd);
            txt_username.Text = "";
            lbl_message.Visible = true;
            lbl_message.Text = "<i class=\"fa fa-check-circle\"></i>" + " " + "Sucess : Password has been sent to your registered email address.";
            lbl_message.Attributes.Add("aria-live", "polite"); //Added for IAAP 24.11.25
            lbl_message.Attributes.Add("style", "color:Green"); //Added for IAAP 24.11.25
        }
        else
        {
            lblOtpError.Text = "Invalid OTP!";
            lblOtpError.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "ShowOtpModalAgain", "$('#otpModal').modal('show');", true);
        }
    }

    private void generate_mail(DataSet ds, string tpwd)
    {
        try
        {
            string from = ConfigurationManager.AppSettings["from_Employee_Portal"].ToString();

            string fullName =
                ds.Tables[0].Rows[0]["salutation"] + " " +
                ds.Tables[0].Rows[0]["Emp_Firstname"] + " " +
                ds.Tables[0].Rows[0]["Emp_Middlename"] + " " +
                ds.Tables[0].Rows[0]["Emp_Lastname"];

            string subject = "Employee Portal : Password Recovery";

            string strbody = "";
            strbody += "<table width='100%' cellpadding='0' cellspacing='0'>";
            strbody += "<tr><td>";
            strbody += "<div style='font-family:Verdana,Arial;font-size:13px;color:#00008A;'>";

            strbody += "<br/><br/>Dear " + fullName + ",<br/><br/>";
            strbody += "Your User ID and Password are as follows:<br/><br/>";
            strbody += "<b>Login ID :</b> " + ds.Tables[0].Rows[0]["Emp_PNO"] + "<br/><br/>";
            strbody += "<b>Password :</b> " + tpwd + "<br/><br/>";

            strbody += "<a href='" + ConfigurationManager.AppSettings["EMPLOYEEPORTAL"] + "login.aspx'>";
            strbody += "Click here to login</a><br/><br/>";

            strbody += "We recommend that you frequently change your password for security purposes.<br/><br/>";
            strbody += "Thanks & Regards,<br/><br/>";
            strbody += "Mazagon Dock Shipbuilders Limited<br/><br/>";
            strbody += "<i>* This is a system generated mail. Please do not reply.</i>";

            strbody += "</div></td></tr></table>";

            string to = ds.Tables[0].Rows[0]["Emp_EmailID"].ToString();

            //using (MailMessage msg = new MailMessage())
            //{
            //    msg.From = new MailAddress(from, "MDL - eConnect");
            //    msg.To.Add(to);
            //    msg.Subject = subject;
            //    msg.Body = strbody;
            //    msg.IsBodyHtml = true;

            //    using (SmtpClient smtp = new SmtpClient())
            //    {
            //        smtp.Host = "relay.nic.in";
            //        smtp.Port = 25;          // NIC relay usually works on 25
            //        smtp.EnableSsl = false; // NIC relay = no SSL
            //        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

            //        smtp.Send(msg);
            //    }
            //}

            from = "netbeans927@gmail.com";

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(from, "MAZAGON DOCK SHIPBUILDERS LIMITED");
                mail.To.Add(to);
                mail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Forgot Password";
                mail.Body = strbody;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient())
                {
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.EnableSsl = true;
                    //smtp.Credentials = new NetworkCredential(
                    //    "smtp@mx.ikf.co.in",
                    //    "smtp*4478"
                    //);
                    smtp.Credentials = new NetworkCredential("netbeans927@gmail.com",
                "rnnlweupujfawbqd");

                    //   smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                    smtp.Send(mail);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //private void generate_mail(DataSet ds, string tpwd)
    //{
    //    try
    //    {
    //        string strbody = "";
    //        //string cc = ConfigurationManager.AppSettings["CC"].ToString();
    //        //string from = ConfigurationManager.AppSettings["from"].ToString();
    //        //string from = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
    //        string from = ConfigurationManager.AppSettings["from_Employee_Portal"].ToString();

    //        string cc = "";
    //        string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["Emp_Firstname"].ToString() + " " + ds.Tables[0].Rows[0]["Emp_Middlename"].ToString() + " " + ds.Tables[0].Rows[0]["Emp_Lastname"].ToString();

    //        string subject = "Employee Portal : Password Recovery";
    //        strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
    //        strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
    //        strbody += "<br><br>Dear " + FullName + ",<br><br>Your User Id and Password are as follows : <br><br>";
    //        strbody += "LoginID : " + ds.Tables[0].Rows[0]["Emp_PNO"].ToString() + "<br><br>";
    //        // strbody += "Password : " + ds.Tables[0].Rows[0]["pwd"].ToString();
    //        strbody += "Password : " + tpwd;
    //        strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["EMPLOYEEPORTAL"].ToString() + "login.aspx'> Click here to login</a></p>";
    //        strbody += "<br><br>We recommend that you frequently change your password for security purposes.";
    //        strbody += "<br><br><br>Thanks & Regards,<br><br>Mazagon Dock Shipbuilders Limited<br>";
    //        strbody += "<br><br><strong><em>* This is system generated mail please do not reply back.</em></strong><br>";
    //        strbody += "</div></td></tr></table>";
    //        string to = ds.Tables[0].Rows[0]["Emp_EmailID"].ToString();

    //        MailMessage msg = new MailMessage();
    //        msg.From = @"\MDL - eConnect\ <" + from + ">";
    //        //msg.From = "mdlrec@mazdock.com";
    //        //msg.Cc = strCc;
    //        msg.To = to;
    //        //msg.To = "akankit1672@gmail.com";
    //        msg.BodyFormat = System.Web.Mail.MailFormat.Html;
    //        msg.Subject = subject;
    //        msg.Body = strbody;
    //        SmtpMail.SmtpServer = "relay.nic.in";
    //        SmtpMail.Send(msg);
    //        //objdal.sendMail_Employee(to, from, strbody, subject, cc);
    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write("<script>alert(" + ex.ToString() + ")</script>");
    //        showError(ex.ToString());
    //    }
    //}

    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }

    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
        txt_code.Text = "";
        txt_username.Text = "";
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
        Image1.ImageUrl = "../control/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }
}