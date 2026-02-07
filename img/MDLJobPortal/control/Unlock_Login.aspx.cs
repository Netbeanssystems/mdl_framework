using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_control_Unlock_Login : JobPortalAdminSession
{
    IJob_User objJobUser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] data = new object[5];
            data[0] = txt_Username.Text.ToString();
            data[1] = IpAddress();
            string str = objJobUser.Unlock_Login_User(data);
            txt_Username.Text = string.Empty;
            if (str=="1")
            {
                lblMsg.Text = "Candidate Login Unlocked Succesfully";
            }
            else if (str == "2")
            {
                lblMsg.Text = "Candidate Already Unlocked";
            }
            else if (str == "3")
            {
                lblMsg.Text = "Candidate Login Not Exist";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
      
    }

    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}