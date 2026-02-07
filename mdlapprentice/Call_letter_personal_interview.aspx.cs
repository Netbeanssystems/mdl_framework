using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
public partial class Call_letter_personal_interview : ApprenticePortalUserSession
{
    
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
                {
                    BindData();
                }
                else
                {
                    Response.Redirect("Logout.aspx");
                }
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

    private void BindData()
    {
        try
        {
            string PI_venueAddress1 = "";
            string PI_venueAddress2 = "";

            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString().Trim());
            string id = objdal.Decode(Request.QueryString["id"].ToString().Trim());
            string Where = "  Where ";
            Where += " tbl_App_Job_Applicants.reg_id='" + reg_id + "' And ";
            Where += " tbl_App_Job_Applicants.id='" + id + "' And ";
            Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
            Where += " tbl_App_Job_Applicants.Del_Sts='N'   ";
            
            DataSet ds= objApp.App_GetApplicantFeesDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["first_name"].ToString()))
                {
                    string middle_name = "";
                    string last_name = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["middle_name"].ToString()))
                    {
                        middle_name = ds.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["last_name"].ToString()))
                    {
                        last_name = ds.Tables[0].Rows[0]["last_name"].ToString().Trim();
                    }

                    lbl_CandidateName.Text = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + middle_name + " " + last_name;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString()))
                {
                    lbl_Job_title_Hindi2.Text = lbl_Job_title_Hindi1.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();

                }
                else
                {
                    lbl_Job_title_Hindi2.Text = lbl_Job_title_Hindi1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                }

                lbl_Job_title2.Text = lbl_Job_title1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                lbl_Advertisement_no1.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                lbl_Advertisement_no2.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                lbl_Job_reg_No.Text = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
                lbl_PI_date1.Text = ds.Tables[0].Rows[0]["PI_date"].ToString();
                lbl_PI_time1.Text = ds.Tables[0].Rows[0]["PI_time"].ToString();

                lbl_PI_Call_Letter_Issue_Date.Text = ds.Tables[0].Rows[0]["PI_Call_Letter_Issue_Date"].ToString();
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_venue"].ToString()))
                {
                    PI_venueAddress1 += ds.Tables[0].Rows[0]["PI_venue"].ToString() +" ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_City"].ToString()))
                {
                    PI_venueAddress1 += ds.Tables[0].Rows[0]["PI_City"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street1"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street1"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street2"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street2"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street3"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street3"].ToString() + " ,";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PI_street4"].ToString()))
                {
                    PI_venueAddress2 += ds.Tables[0].Rows[0]["PI_street4"].ToString() + " ,";
                }
                PI_venueAddress2 = PI_venueAddress2.TrimEnd(',');

                lbl_PI_venueAddress1.Text = PI_venueAddress1;
                lbl_PI_venueAddress2.Text = PI_venueAddress2;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}
