using System;
using System.Web;
using System.Web.UI;
using Com.MDL.Services;

public partial class AfterRegistrationPage : System.Web.UI.Page
{
	jobportal objdal = new jobportal();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["ref"] != null)
            {
                if (Session["Advid"] != null || Session["Jobtitle"] != null)
                {
                    Session["Flags"] = "1";
                    string str = "";
                    string adv_no = Session["Advid"].ToString();
                    string job_title = Session["Jobtitle"].ToString();
                    string en_ref_no = objdal.Decode(Request.QueryString["ref"].ToString());
                    string ref_no = en_ref_no;
                    string last_Date = Session["Last_job_date"].ToString();
                    if (Session["full_name"] != null)
                    {
                        str = Session["full_name"].ToString();
                        str = "Dear " + str;
                    }
                    else
                    {
                        str = "Dear Candidate";
                    }
                    string body = "<font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>" + str.ToString();
                    body += ",</br></br>Your application has been submitted.<br/><br /> Only after validation your Job application will be considered.Your registration number is <font Color='Maroon' size='2' face='Verdana, Arial, Helvetica, sans-serif'>" + ref_no + "</font>. Keep it for further reference.";
                    body += "<br /><br/> We have sent an email to your registered Email- ID.<br /><br /></font>";
                    body += "<font Color='Maroon' size='2' face='Verdana, Arial, Helvetica, sans-serif'> Kindly check your Registered Email inbox to Validate this Job application.<br/> <br />It is mandatory to validate this application for further processing. Before " + last_Date + "</font>";
                    lbl_message.Text = body.ToString();
                    Page.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Session.Clear();
                }
            }
            else
            {
                Response.Redirect("job.aspx");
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
