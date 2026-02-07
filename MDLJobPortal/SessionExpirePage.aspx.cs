using System;
using System.Web.UI;
using Com.MDL.Services;
using System.Drawing;

public partial class SessionExpirePage : System.Web.UI.Page
{
	jobportal objdal = new jobportal();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["aspxerrorpath"] != null)
            {
                lbl_message.Text = "Unknown Error Occured. Please try after sometime.";
                lbl_message.ForeColor = Color.Maroon;
                lbl_message.Visible = true;
            }
            else
            {
                lbl_message.Text = "This Session has expired. Close the Browser and Restart the process again.";
                lbl_message.ForeColor = Color.Maroon;
                lbl_message.Visible = true;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}
