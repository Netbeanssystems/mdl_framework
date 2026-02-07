using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Com.MDL.Database;

/// <summary>
/// Summary description for UserPage
/// </summary>
public class UserPage : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        // Checking admin authentication

        if (Session["UserID"] == null)
        {
            Response.Redirect("index.aspx", true);
        }
        else
        {

        }
    }
}
