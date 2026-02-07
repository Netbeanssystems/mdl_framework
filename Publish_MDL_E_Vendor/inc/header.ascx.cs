using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using DataProvider;
using ServiceProvider;
using MdlVendor;

public partial class inc_header : System.Web.UI.UserControl
{
    ILoginStatus objlogin = new LoginStatus();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {         
            if (Session["login_vendor_id"].ToString() != null || Session["login_vendor_id"].ToString() != "")
            {
          //      checkcookie();
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }
        catch
        {
            Response.Redirect("index.aspx");
        }
    }


    // new code by rohit 0219
    public void checkcookie()
    {
        try
        {
            HttpBrowserCapabilities objBrwInfo = Request.Browser;

            string key = Request.Cookies["Tax"].Values["keys"].ToString();
            string portal = Session["portal"].ToString();
            if (!string.IsNullOrEmpty(key) || portal != "")
            {
                DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key, portal);

                if (ds.Tables[0].Rows[0]["result"].ToString() == "0")
                {
                    Session.Abandon();
                    Response.Redirect("index.aspx");
                }
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }
        catch
        {
            Response.Redirect("index.aspx");
        }


    }
    // new code by rohit 0219

}
