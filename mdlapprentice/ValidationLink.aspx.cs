using System;
using System.Data;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class MDLJobPortal2016_ValidationLink : System.Web.UI.Page
{
    IJob_User objJobUser = new Job_User();
    jobportal objdal = new jobportal();
    IApp_User objapp = new App_User();
    SHA512Helper sHA512Helper = new SHA512Helper();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    generate_mail();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }     
    }

    private void generate_mail()
    {
        try
        {
            string tpwd = objdal.CreateRandomtext(8);
            string tpwdhashed = sHA512Helper.sha512hash(tpwd);

            //DataSet ds = objapp.App_User_GetUserData(objdal.Decode(Request.QueryString["id"]));
			//lbl_msg.Text = objdal.Decode(Request.QueryString["id"]);
            DataSet ds = objapp.App_User_GetUserDataNew(objdal.Decode(Request.QueryString["id"]), tpwdhashed);
            string strbody = "";
            //string cc = "mdlrec@mazagaondock.gov.in";

            string cc = "";
            string from = ConfigurationManager.AppSettings["MDLApprenticeFrom"].ToString();
            string subject = "MAZAGON DOCK LIMITED Registration Mail";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString() + ",<br><br> Your User Name is : " + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString() + " and Password you had requested for, is : " + tpwd;
			//strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString() + ",<br><br> Your User Name is : " + ds.Tables[0].Rows[0]["Unique_Reg_Id"].ToString();
            strbody += "<br><br>We recommend that you frequently change your password for security purposes. <br><br>Please <a href='" + ConfigurationManager.AppSettings["MDLAPPRENTICE"].ToString() + "Login.aspx'><font color='#990000'>Click here</font></a> to apply for a Job.</font><br><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </td></tr></table>";

            string msg = objapp.App_User_ValidateUser(objdal.Decode(Request.QueryString["id"]));
            if (msg == "1")
            {
                divValidation.InnerHtml = strbody.ToString();
                objdal.sendMail_Apprentice(ds.Tables[0].Rows[0]["primary_email"].ToString(), from, strbody, subject, cc);
            }
            else
            {
                lbl_msg.Text = "Oops.. Something went wrong.";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
			//lbl_msg.Text = ex.ToString();
        }
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }


}