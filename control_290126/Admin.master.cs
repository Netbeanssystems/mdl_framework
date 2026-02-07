using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class control_Admin : System.Web.UI.MasterPage
{
    LoginStatus objlogin = new LoginStatus();

    protected void Page_Load(object sender, EventArgs e)
    { 
        //checkcookie();
		//Page.ClientScript.RegisterStartupScript(
		 //this.GetType(),
		// "SessionExpireAlert",
		// "setSessionTimeout(" + (Session.Timeout * 60) + ");",
		// true
		//);
        // new code by rohit 0219

    }
    // new code by rohit 0219
    public void checkcookie()
    {
        try
        {
			HttpBrowserCapabilities objBrwInfo = Request.Browser;
             string key = Request.Cookies["Tax"].Values["keys"].ToString();
           // string key = Session["keys"].ToString();
            string portal = Session["portal"].ToString();
          if (!string.IsNullOrEmpty(key) || portal != "")
                if (!string.IsNullOrEmpty(key))
                {
                DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key, portal);
                //DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key, Session["portal"].ToString());

                if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
                {
                    Session.Abandon();
                    Response.Redirect("Login.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
        catch
        {
            Response.Redirect("Login.aspx");
        }
    }
    // new code by rohit 0219
}
