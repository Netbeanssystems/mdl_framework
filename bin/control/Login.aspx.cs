using System;
using System.Web;
using System.Web.UI;
using ServiceProvider;
using System.Data;
using DataProvider;
using System.Text;
using System.Security.Cryptography;
using ClientsideEncryption; 

public partial class control_Login : System.Web.UI.Page
{
    ILogin objlogin = new Login();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            txtUserName.Attributes.Add("autocomplete", "off");
            txtPassword.Attributes.Add("autocomplete", "off");

            if (!IsPostBack)
            {
                btn_c_code.Text = DAL.CreateRandomtext(4);

            }
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            //NOTE: Keep this Session and Auth Cookie check
            //condition in your Master Page Page_Load event
            if (Session["Login_id"] != null && Session["AuthToken"] != null
                   && Request.Cookies["AuthToken"] != null)
            {
                if (!Session["AuthToken"].ToString().Equals(
                           Request.Cookies["AuthToken"].Value))
                {
                    Response.Write("Sorry..You can not login");
                }
                else
                {
                    //lblMessage.Text = "Congratulations !, you are logged in.";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            //string MD5UserName = getMD5(txtUserName.Text.ToString().Trim());
            //string MD5Password = getMD5(txtPassword.Text.ToString().Trim());
            if (btn_c_code.Text.ToString() == txtcapcode.Text.ToString())
            {

                // var username = AESEncrytDecry.DecryptStringAES(HDusername.Value);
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
                    //  DataSet ds = objlogin.GetLoginDetails(HDusername.Value.ToString(), HDPassword.Value.ToString());
                    DataSet ds = objlogin.GetLoginDetails(username.ToString(), password.ToString());
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('I am in !');", true);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + ds.Tables[0].Rows[0]["Login_Category"].ToString() + "');", true);

                            if (ds.Tables[0].Rows[0]["Login_Category"].ToString().Trim() == "ADM")
                            {
                                Session["Login_id"] = ds.Tables[0].Rows[0]["Login_id"].ToString();
                                Session["Login_Name"] = ds.Tables[0].Rows[0]["Login_Name"].ToString();
                                Session["Login_Category"] = ds.Tables[0].Rows[0]["Login_Category"].ToString();

                                string guid = Guid.NewGuid().ToString();
                                Session["AuthToken"] = guid;
                                // now create a new cookie with this guid value
                                Response.Cookies.Add(new HttpCookie("AuthToken", guid));

                                if (Request.QueryString["url"] != null)
                                {
                                    Response.Redirect(Request.QueryString["url"].ToString(), false);
                                    return;
                                }
                                else
                                {
                                    Response.Redirect("notification.aspx", false);
                                    return;
                                }
                            }
                        }
                        else
                        {
                            error.Visible = true;
                            lbl_error.Text = "Invalid Credentials";
                        }
                    }
                    else
                    {
                        error.Visible = true;
                        lbl_error.Text = "table not found";
                    }
                }
            }
            else
            {
                lbl_error.Text = "Please Enter Valid Verification Code.";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }


    public string getMD5(string text)
    {
        MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
        md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));
        byte[] result = md5.Hash;
        StringBuilder str = new StringBuilder();
        for (int i = 0; i < result.Length; i++)
        {
            str.Append(result[i].ToString("X2"));
        }
        return str.ToString();
    }

    //private string encryptpassword(string pass)
    //{
    //    byte[] bytes =  System.Text.Encoding.Unicode.GetBytes(pass);
    //    string encryptedPassword = Convert.ToBase64String(bytes);
    //    return encryptedPassword;

    //}

    //private string decryptPassword(string Encryptedpass)
    //{
    //    byte[] bytes = Convert.FromBase64String(Encryptedpass);
    //    string DecryptedPassword = System.Text.Encoding.Unicode.GetString(bytes);
    //    return DecryptedPassword;
    //}
}