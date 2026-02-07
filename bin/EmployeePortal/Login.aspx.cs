using System;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using ClientsideEncryption;
using System.Data;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using sendSMS;

public partial class EmployeePortal_Login : System.Web.UI.Page
{
    #region Object Declaration

   
    IEmployee_AdminLogin objAdmin = new Employee_Admin();
    IEmployeePortal_User objUser = new EmployeePortal_User();

    string str = "";
    int attempts;
    #endregion

    #region Page Loag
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

            txtUserName.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (!IsPostBack)
            {
                ClearSession();


                //if (Request.QueryString["s"] != null)
                //{
                //    if (Request.Cookies["login_id"] != null)
                //    {
                //        Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                //    }
                //}

                FillCapctha();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Captcha and OTP Generation
    public string CreateRandomtext(int passwordLength)
    {
        string allowedChars = "0123456789ABCDEFGHJKLMNOPQRSTUVWXYZ";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }

    public string CreateRandomOTP(int passwordLength)
    {
        string allowedChars = "0123456789";
        char[] chars = new char[passwordLength];
        Random rd = new Random();

        for (int i = 0; i < passwordLength; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }
    #endregion

    #region Send SMS
    public void SendSMS(string mobile, string OTP)
    {
        string username = "mdlweb.sms";
        string pin = "r64o8ktg";
        string message = OTP.ToString() + " is the OTP for MDL Employee Portal.The OTP is valid for 30 minutes. ;";
        string mnumber =mobile; 
        string signature = "MDLMBI";
        string dlt_entity_id = "1001830420000011072";
        string dlt_template_id = "1007163933222879306";
        string sURL;
        sURL = "https://smsgw.sms.gov.in/failsafe/HttpLink?username=" + username + "&pin=" + pin + "&message=" + message + "&mnumber=" + mnumber + "&signature=" + signature + "&dlt_entity_id=" + dlt_entity_id + "&dlt_template_id=" + dlt_template_id;
        try
        {
            using (WebClient client = new WebClient())
            {		                
		string s = client.DownloadString(sURL);
                var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<TextSMS.RootObject>(s);
                //int n = responseObject.Status;
                //if (n == 3)
                //{
                //    lblMessage.Text = "Something went wrong with your credentials";
                //}
                //else
                //{
                //    lblMessage.Text = "Message Send Successfully";
                //}

                lbl_message.Text = responseObject.Status.ToString();
            }

        }
        catch (Exception ex)
        {
            lbl_message.Text = ex.ToString();
            showError(ex.ToString());
        }
    }
    #endregion

    #region Login Click
    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsValid)
            {
                return;
            }

            #region Security
            if (Session["captcha"] != null)
            {
                if (Session["captcha"].ToString().Trim() != txt_login_verify.Text.ToString().Trim())
                {
                    lbl_attempt.Text = "Invalid Captcha!";
                    lbl_attempt.Visible = true;
                    txt_login_verify.Text = string.Empty;
                    return;
                }
            }
            #endregion
            var username = AESEncrytDecry.DecryptStringAES(HDusername.Value);
            var password = AESEncrytDecry.DecryptStringAES(HDPassword.Value);

            if (string.IsNullOrEmpty(HDusername.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter P.No.');", true);
            }
            else if (string.IsNullOrEmpty(HDPassword.Value))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Password !');", true);
            }
            else
            {
                DataSet dsuser = objUser.GetEmployeeLogin_Info(username.ToString(), password.ToString()); 
                if (dsuser.Tables[0].Rows.Count > 0)
                {                    
                    string OTP = CreateRandomOTP(4);
                    string user_mobile = dsuser.Tables[0].Rows[0]["Emp_Mobile_no"].ToString();
                    Session["Employee_Id"] = dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString();
                    Session["Mobile"]= dsuser.Tables[0].Rows[0]["Emp_Mobile_no"].ToString();
                    object[] insertdata = new object[2];
                    insertdata[0]= dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString();
                    insertdata[1] = OTP.ToString();
                    string str = objUser.InsertOTP(insertdata);
                    if (str == "1")
                    {
			//ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // .NET 4.0		
                        //SendSMS(user_mobile, OTP);
                        //divlogin.Visible = false;
                        //divOTP.Visible = true;
                        if (dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString() == "Y")
                        {
                        Response.Redirect("Dashboard.aspx", false);
                        }
                        else
                        {
                        Response.Redirect("Change_Password.aspx", false);
                        }                        
                    }
                }
                else
                {
                    FillCapctha();
                    lbl_attempt.Text = "Invalid Username or Password";
                    txt_login_verify.Text = string.Empty;
                    lbl_attempt.ForeColor = Color.Red;
                    lbl_attempt.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Common Functions
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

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

    #region Get Key
    [System.Web.Services.WebMethod]
    public static string GetKey_data()
    {
        //string returnValue = "8080808080808080";
        string returnValue = ConfigurationManager.AppSettings["AES_Key"].ToString();
        return returnValue;
    }
    #endregion

    private void ClearSession()
    {
        Session.Remove("reg_id");
        Session.Remove("Employee_Id");
        Session.Remove("AuthToken");
        Session.Remove("Mobile");
    }

    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {
            throw;
        }

    }
    #endregion

    #region Refresh
    protected void ImgbtnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }
    #endregion

    #region Validate OTP
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            
            object[] insertdata = new object[2];
            insertdata[0]= Session["Employee_Id"].ToString();
            insertdata[1] = xssFilter(txtOTP.Text.ToString());
            DataSet dsuser = objUser.ValidateOTP(insertdata);
            if (dsuser.Tables.Count > 0)
            {
                Session["Is_password_change_sts"] = dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString();

                string guid = Guid.NewGuid().ToString();
                //Session["AuthToken"] = guid;
                // now create a new cookie with this guid value 
                //Response.Cookies.Add(new HttpCookie("AuthToken", guid));

                jobportal objDal = new jobportal();
                string str = "  UPDATE [dbo_mdl].[tbl_Employee_login_user] SET flag='1' WHERE Emp_PNO='" + dsuser.Tables[0].Rows[0]["Emp_PNO"].ToString() + "' ";
                objDal.ExecQuery(str);

                if (dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString() == "Y")
                {
                    Response.Redirect("Dashboard.aspx", false);
                }
                else
                {
                    Response.Redirect("Change_Password.aspx", false);
                }
            }
            else
            {                
                lbl_attempt.Text = "OTP is Inccorrect or Expired.";
                txtOTP.Text = string.Empty;
                lbl_attempt.ForeColor = Color.Red;
                lbl_attempt.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Resend OTP
    protected void btn_resend_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_attempt.Visible = false;
            string OTP = CreateRandomOTP(4);
            string user_mobile = Session["Mobile"].ToString();            
            object[] insertdata = new object[2];
            insertdata[0] = Session["Employee_Id"].ToString();
            insertdata[1] = OTP.ToString();
            string str = objUser.InsertOTP(insertdata);
            if (str == "1")
            {
                SendSMS(user_mobile, OTP);
                divlogin.Visible = false;
                divOTP.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion
}