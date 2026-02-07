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

public partial class OnlinePortal_Login : System.Web.UI.Page
{
    IOnlinePortal_User objonlineportal = new OnlinePortal_User();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    string str = "";
    int attempts;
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
                BindData();
                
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
    protected void BindData()
    {
        try
        {
            string Where = " where Status='APP' AND Del_sts='N' and NoticeFor='1' and  ToDate >=GETDATE() ";
            DataSet ds = objJob.GetUploadNoticeDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                dlNewsAdmin.DataSource = ds;
                dlNewsAdmin.DataBind();
            }
            else
            {
                div_nonews.Visible = true;
                hrefViewAllNews.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void dlNewsAdmin_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {

            Label lbl_Notice_Id = (Label)e.Item.FindControl("lbl_Notice_Id");
            Label lbl_NoticeFileName = (Label)e.Item.FindControl("lbl_NoticeFileName");
            HiddenField hfNewimg = (HiddenField)e.Item.FindControl("hfNewimg");
            ImageButton imgbtnNew = (ImageButton)e.Item.FindControl("imgbtnNew");
            if (hfNewimg.Value.Trim() == "1")
            {
                imgbtnNew.Visible = true;
            }
            else
            {
                imgbtnNew.Visible = false;
            }
            if (!string.IsNullOrEmpty(lbl_NoticeFileName.Text.ToString()))
            {
                HtmlAnchor hrefNoticeFile = (HtmlAnchor)e.Item.FindControl("hrefNoticeFile");
                hrefNoticeFile.HRef = ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"] + lbl_NoticeFileName.Text.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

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
                DataSet dsuser = objonlineportal.GetLogin_Info(username.ToString(), password.ToString());
                if (dsuser.Tables[0].Rows.Count > 0)
                {
                        
                    //Response.Cookies["login_id"].Value = dsuser.Tables[0].Rows[0]["login_id"].ToString();
                    //Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(30);

                    Session["Is_password_change_sts"] = dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString();
                    Session["reg_id"] = dsuser.Tables[0].Rows[0]["reg_id"].ToString();
                    Session["Employee_Id"] = dsuser.Tables[0].Rows[0]["Employee_Id"].ToString();
                    string guid = Guid.NewGuid().ToString();
                    //Session["AuthToken"] = guid;
                    // now create a new cookie with this guid value 
                    //Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                    //
                    jobportal objDal = new jobportal();
                    string str = "  UPDATE [dbo_mdl].[tbl_Online_login_user] SET flag='1' WHERE reg_id='" + dsuser.Tables[0].Rows[0]["reg_id"].ToString() + "' ";
                    objDal.ExecQuery(str);
                    //
                    if (dsuser.Tables[0].Rows[0]["Is_password_change_sts"].ToString()=="Y")
                    {
                        Response.Redirect("Dashboard.aspx", false);
                    }
                    else
                    {
                        Response.Redirect("ChangePassword.aspx", false);
                    }
                    return;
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


    void FillCapctha()
    {
        try
        {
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

    protected void ImgbtnRefresh_Click(object sender, EventArgs e)
    {
        FillCapctha();
    }

    private void ClearSession()
    {
        Session.Remove("reg_id");
        Session.Remove("Employee_Id");
        Session.Remove("AuthToken");
    }
}