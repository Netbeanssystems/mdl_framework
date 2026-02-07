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
        checkcookie();
        // new code by rohit 0219

    }
    // new code by rohit 0219
    public void checkcookie()
    {
        try
        {
            string key = Request.Cookies["Tax"].Values["keys"].ToString();
            string portal = Session["portal"].ToString();
            if (!string.IsNullOrEmpty(key) || portal != "")
            {
                DataSet ds = objlogin.checkcookie("", key, portal);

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
