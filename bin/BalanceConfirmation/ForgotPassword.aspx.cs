using System;
using System.Data;
using System.Text;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class BalanceConfirmation_ForgotPassword : System.Web.UI.Page
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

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
        catch
        {
            throw;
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
            if (SecureQueryString.IsQueryStringSecure(txt_username.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (SecureQueryString.IsQueryStringSecure(txt_code.Text.ToString()) == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (Session["captcha"].ToString() != txt_code.Text)
            {
                lblmsg.Text = "Entered code does not match.Please Try Again.";
                
                FillCapctha();
                txt_code.Text = "";
            }
            else
            {
                string where = " Where Vendor_Code='" + txt_username.Text.ToString() + "' and Status='APP' AND Del_Sts='N'";
                DataSet ds = objBCS.Online_BCS_Get_VendorDetail(where);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    generate_mail(ds);
                    lblmsg.Text = "Password has been sent to your registered email id "+ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
                    txt_username.Text = "";
                    FillCapctha();
                }
                else
                {
                    lblmsg.Text = "Vendor Code does not exist. Please enter valid Vendor Code.";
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
            string from = ConfigurationManager.AppSettings["from"].ToString();
            string subject = "Vendor Balanace Confirmation System : Forgot Password";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td align='left' valign='top' class='table_bg'>";
            strbody += "<div align='justify'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["Vendor_Name"].ToString()+ ",<br><br>Your Vendor Id and Password are as follows : <br><br>";
            strbody += "Vendor Id : " + ds.Tables[0].Rows[0]["Vendor_Code"].ToString() + "<br><br>";
            strbody += "Password : " + ds.Tables[0].Rows[0]["Vendor_Password"].ToString();
            strbody += "<br><p><a href='" + ConfigurationManager.AppSettings["VENDORBALANCE"].ToString() + "login.aspx'> Click here to login</a>";
            strbody += " or click on below link <br><br>" + ConfigurationManager.AppSettings["VENDORBALANCE"].ToString() + "login.aspx </p>";
            strbody += "<br>We recommend that you frequently change your password for security purposes.";
            strbody += "<br><br><br>Thanks & Regards,<br><br>VENDOR BALANCE CONFIRMATION SYSTEM";
            strbody += "</div></td></tr></table>";

            string VendorEmailID = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
            objdal.sendMail_Online(VendorEmailID, from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

}