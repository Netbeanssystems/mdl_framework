using System;
using System.Data;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;

public partial class EmployeePortal_ValidationLink : System.Web.UI.Page
{
    IEmployeePortal_User objUser = new EmployeePortal_User();
    jobportal objdal = new jobportal();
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
            DataSet ds = objUser.GetUserData(objdal.Decode(Request.QueryString["id"]));            
            string strbody = "";
            //string cc = "mdlrec@mazagaondock.gov.in";

            string cc = ConfigurationManager.AppSettings["CC"].ToString();
            string from = ConfigurationManager.AppSettings["CC"].ToString();
            string subject = "MAZAGON DOCK LIMITED Registration Mail";
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<br><br>Dear " + ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["Emp_Firstname"].ToString() + " " + ds.Tables[0].Rows[0]["Emp_Lastname"].ToString() + ",<br><br> Your User Name is : " + ds.Tables[0].Rows[0]["Emp_PNO"].ToString() + " and Password you had requested for, is : " + ds.Tables[0].Rows[0]["Password"].ToString();
            strbody += "<br><br>We recommend that you frequently change your password for security purposes. <br><br>Please <a href='" + ConfigurationManager.AppSettings["EmployeePortal"].ToString() + "Login.aspx'><font color='#990000'>Click here</font></a> for Login to portal.</font><br><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </td></tr></table>";

            string msg = objUser.ValidateUser(objdal.Decode(Request.QueryString["id"]));           
            if (msg == "1")
            {
                divValidation.InnerHtml = strbody.ToString();
                objdal.sendMail_Employee(ds.Tables[0].Rows[0]["Emp_EmailID"].ToString(), from, strbody, subject, cc);                
            }
            else
            {
                lbl_msg.Text = "Oops.. Something went wrong.";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}