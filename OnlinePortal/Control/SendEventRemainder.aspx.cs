using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Control_SendEventRemainder : System.Web.UI.Page
{
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            SendRemainder();
        }
    }

    public void SendRemainder()
    {
        try
        {
            string Where = "Where  Del_Sts='N'   and convert(datetime,convert(varchar(50),Event_Date,103),103)=convert(datetime,convert(varchar(50),getdate(),103),103) ";
            DataSet ds = objAdmin.Online_Get_Event(Where);
            if (ds.Tables[0].Rows.Count>0)
            {
                string WhereAdmin = " where Id='1' and Login_sts='APP' and 	Login_del_sts='N'";
                DataSet dsAdmin = objAdmin.Online_GetOnline_mst_login(WhereAdmin);
                if (dsAdmin.Tables[0].Rows.Count > 0)
                {
                    string strto = dsAdmin.Tables[0].Rows[0]["Email_Id"].ToString();
                    string strfrom = "";
                    string strSub = "Online Portal- Retired Executives : Event Reminders";
                    string strCC = "";
                    StringBuilder strbody = new StringBuilder(50);
                    strbody.Append("Dear Admin,<br/><br/>");
                    strbody.Append("Please find below todays event details.<br/><br/>");
                    strbody.Append("<table width='70%' cellspacing='0' cellpadding='2' border='1' style='border: solid 1px navy'>");
                    strbody.Append("<tr><td><strong>Employee ID</strong></td><td><strong>Event Date</strong></td><td><strong>Event Time</strong></td><td><strong>Event Name</strong></td></tr>");
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        strbody.Append("<tr><td>" + ds.Tables[0].Rows[i]["Employee_Id"] + "</td><td>" + ds.Tables[0].Rows[i]["Event_Date"] + "</td><td>" + ds.Tables[0].Rows[i]["Event_Time"] + "</td><td>" + ds.Tables[0].Rows[i]["Event_Name"] + "</td></tr>");
                    }
                    strbody.Append("</table>");
                    strbody.Append("<br /><br />Regards<br/> Online Portal- Retired Executive Team");
                    strbody.Append("<br/><br/><br/>");
                    strbody.Append("Note: This is a system generated email. Please do not reply.");
                    objdal.sendMail(strto, strfrom, strbody.ToString(), strSub, strCC);
                    lblMessage.Text = "Todays Event Remainder has been sent to Admin.";
                }
                else
                {
                    lblMessage.Text = "Admin Email Id not available in database.";
                }
               
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
            showError(ex.ToString());
        }
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}