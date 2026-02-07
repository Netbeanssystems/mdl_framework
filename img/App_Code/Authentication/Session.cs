using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;




/// <summary>
/// Summary description for Session
/// </summary>
public class Session : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

        //NOTE: Keep this Session and Auth Cookie check
        //condition in your Master Page Page_Load event
        if (Session["Login_id"] != null && Session["AuthToken"] != null
               && Request.Cookies["AuthToken"] != null)
        {
            if (!Session["AuthToken"].ToString().Equals(
                       Request.Cookies["AuthToken"].Value))
            {
                // redirect to the login page in real application
                Response.Redirect("../Control/Login.aspx", false);
            }
            else
            {
            }
        }
        else
        {
            // redirect to the login page in real application
            Response.Redirect("../Control/Login.aspx", false);
        }
    }
}
