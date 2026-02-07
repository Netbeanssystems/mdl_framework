using System;
using System.Data;
using System.Web.Security;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class Logout : AdminPage
{
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    ILoginStatus objlogin = new LoginStatus();

    DataSet ds = new DataSet();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //FormsAuthentication.SignOut();
            //Session.Abandon();
            //Session.Clear();
            //Response.Redirect("index.aspx", false);
            if (Session["login_vendor_id"] == null)
            {
                if (Request.Cookies["login_vendor_id"] != null)
                {

                    // new code by rohit 0218
                    UpdateLoginStatuslogin(Session["login_id"].ToString(), "OUT", "");
                    Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                    // new code by rohit 0218
                    //UpdateLoginStatuslogin(Server.HtmlEncode(Request.Cookies["login_vendor_id"].Value).ToString().Trim().Replace("'", "''"), "OUT");
                    //Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(-1);
                }

            }
            else
            {
                // new code by rohit 0218
                UpdateLoginStatuslogin(Session["login_id"].ToString(), "OUT", "");
                Response.Cookies["login_id"].Expires = DateTime.Now.AddDays(-1);
                // new code by rohit 0218

                //UpdateLoginStatuslogin(Session["login_vendor_id"].ToString(), "OUT");
                //Response.Cookies["login_vendor_id"].Expires = DateTime.Now.AddDays(-1);
            }
            Session.Clear();
            Session.Abandon();
            Response.Redirect("index.aspx", false);

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    // new code by rohit 0219
    private void UpdateLoginStatuslogin(string loginId, string loginstatus, string portal)
    {
        string loginStat = "";
        try
        {
            loginStat = objlogin.User_checklogin_JobPortal(loginId, "OUT", "", "", Session["portal"].ToString());
        }
        catch (Exception ex)
        {
          //  showError(ex.ToString());
        }
    }
    // new code by rohit 0219

    //private void UpdateLoginStatuslogin(string loginId, string loginstatus)
    //{
    //    string loginStat = "";
    //    try
    //    {
    //        loginStat = objlogin.User_checklogin_VendorPortal(loginId, "OUT");
    //    }
    //    catch (Exception ex)
    //    {
    //        vendor.ErrorLog(ex.Message, ex.StackTrace);
    //    }
    //}
}
