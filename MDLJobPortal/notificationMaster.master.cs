using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using Com.MDL.Services;
using System.Web.Configuration;
using System.Configuration;

public partial class MDLJobPortal2016_notificationMaster : System.Web.UI.MasterPage
{
    IJob_User obj_JobUser = new Job_User();
    jobportal objdal = new jobportal();
    ILoginStatus objlogin = new LoginStatus();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                checkSession();
               
                if (Session["reg_id"] != null)
                {
                    DataSet ds = obj_JobUser.GetUserInfo_byRegId(Session["reg_id"].ToString());
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string Person_With_Disability = ds.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                        if (Person_With_Disability == "N")
                        {
                            divmenu.Visible = true;
                            divmenuPH.Visible = false;
                        }
                        else
                        {
                            divmenu.Visible = false;
                            divmenuPH.Visible = true;
                        }
                    }

                    int Counter = 0;
                    string str = "";

                    string Where = " Where ";
                    Where += "dbo_mdl.tbl_Job_Applicants.reg_Id ='" + Session["reg_id"].ToString() + "' AND ";
                    Where += "dbo_mdl.tbl_Job_Applicants.Del_Sts = 'N' AND dbo_mdl.tbl_post_job.IsPosted = 'Y' AND dbo_mdl.tbl_post_job.Job_del_sts = 'N' AND dbo_mdl.tbl_Job_Applicants.Status = 'APP' AND ";
                    //Where += " dbo_mdl.tbl_post_job.Last_date_apply <= GETDATE() and ";
                    Where += " (dbo_mdl.tbl_Job_Applicants.PI_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.WT_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.Joining_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.FinalSh_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.AppointmentLetter_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.TA_Notification='Y'  OR dbo_mdl.tbl_Job_Applicants.Fees_Notification='Y' OR dbo_mdl.tbl_Job_Applicants.Re_Invite_PEME_Notification='Y' )";
                    DataSet ds_JobApplied = obj_JobUser.JobGetAppliedJob_Notification(Where);
                    if (ds_JobApplied.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds_JobApplied.Tables[0].Rows.Count; i++)
                        {
                            // string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString());
                            string WT_Notification = ds_JobApplied.Tables[0].Rows[i]["WT_Notification"].ToString();
                            string PI_Notification = ds_JobApplied.Tables[0].Rows[i]["PI_Notification"].ToString();
                            string PEMENotification = ds_JobApplied.Tables[0].Rows[i]["Joining_Notification"].ToString();
                            string FinalSh_Notification = ds_JobApplied.Tables[0].Rows[i]["FinalSh_Notification"].ToString();
                            string TA_Notification = ds_JobApplied.Tables[0].Rows[i]["TA_Notification"].ToString();

                            string AppointmentLetter_Notification = ds_JobApplied.Tables[0].Rows[i]["AppointmentLetter_Notification"].ToString();
                            string PEME_SH_Sts = ds_JobApplied.Tables[0].Rows[i]["PEME_SH_Sts"].ToString();
                            string Appointment_Letter = ds_JobApplied.Tables[0].Rows[i]["Appointment_Letter"].ToString();
                            string TAFileName = ds_JobApplied.Tables[0].Rows[i]["TAFileName"].ToString();
                            string TAStatus = ds_JobApplied.Tables[0].Rows[i]["TAStatus"].ToString();
                            string Fees_Notification = ds_JobApplied.Tables[0].Rows[i]["Fees_Notification"].ToString();
                            string Last_date_apply = ds_JobApplied.Tables[0].Rows[i]["Last_date_apply"].ToString();
                            string Re_Invite_PEME_Notification = ds_JobApplied.Tables[0].Rows[i]["Re_Invite_PEME_Notification"].ToString();

                            DateTime Last_date = DateTime.ParseExact(Last_date_apply, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                            if (Last_date <= DateTime.Today)
                            {
                                #region NOTIFICATION
                                if (WT_Notification == "Y")
                                {
                                    Counter = Counter + 1;
                                    string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=WT";
                                    str += "<a href=\"" + notification + "\">" + "Download Written test call letter for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ")" + "</a> <br />";
                                }
                                if (PI_Notification == "Y")
                                {
                                    Counter = Counter + 1;
                                    string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=PI";
                                    str += "<a href=\"" + notification + "\">" + "Download Personal Interview call letter for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ")" + "</a>  <br />";
                                }
                                //
                                if (PEMENotification == "Y")
                                {
                                    Counter = Counter + 1;
                                    string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=PEME";
                                    str += "<a href=\"" + notification + "\">" + "Download PEME Form For " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ")" + "</a>  <br />";
                                }
                                //

                                if (FinalSh_Notification == "Y")
                                {
                                    string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=FS";

                                    if (PEME_SH_Sts == "F")
                                    {
                                        Counter = Counter + 1;
                                        str += "<a href=\"" + notification + "\">" + " Final Shortlisted for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                    }
                                    else if (PEME_SH_Sts == "U")
                                    {
                                        Counter = Counter + 1;
                                        str += "<a href=\"" + notification + "\">" + " PEME Exam Not Qualified for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                    }
                                    else if (PEME_SH_Sts == "H")
                                    {

                                    }
                                }
                                if (AppointmentLetter_Notification == "Y" && PEME_SH_Sts == "F" && Appointment_Letter != "")
                                {
                                    string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=AL";
                                    Counter = Counter + 1;
                                    str += "<a href=\"" + notification + "\">" + " Download Appointment Letter for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                }

                                //TA NOTIFICATION
                                if (TA_Notification == "Y" && PEME_SH_Sts == "F" && TAFileName != "")
                                {
                                    if (TAStatus == "Approved")
                                    {
                                        string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=TA_App";
                                        Counter = Counter + 1;
                                        str += "<a href=\"" + notification + "\">" + " Your Travelling Allowance Claims is Approved for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                    }
                                    else if (TAStatus == "Rejected")
                                    {
                                        string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=TA_Rej";
                                        Counter = Counter + 1;
                                        str += "<a href=\"" + notification + "\">" + " Your Travelling Allowance Claims is Rejected for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                    }
                                }
                                if (Re_Invite_PEME_Notification == "Y")
                                {
                                    string notification = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=REPEME";
                                    //string notification = "Dashboard.aspx";
                                    Counter = Counter + 1;
                                    str += "<a href=\"" + notification + "\">" + " Update Re-Invitation of PEME Exam for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                }

                                #endregion
                            }
                            if (Fees_Notification == "Y")
                            {

                                if (Last_date >= DateTime.Today)
                                {
                                    string notification = "PayNow.aspx?id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString());
                                    Counter = Counter + 1;
                                    str += "<a href=\"" + notification + "\">" + " Your  processing fees is Pending for " + ds_JobApplied.Tables[0].Rows[i]["Job_title"].ToString() + " (" + ds_JobApplied.Tables[0].Rows[i]["Advertisement_no"].ToString() + ") " + "</a><br /> ";
                                }
                            }
                            //
                            HrefSeeAllPH.HRef = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=VL";
                            HrefSeeAll.HRef = "notification.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ds_JobApplied.Tables[0].Rows[i]["Id"].ToString()) + "&Type=VL";
                        }
                        if (Counter != 0)
                        {
                            div1.Visible = true;
                            div2.Visible = true;

                            hfcounter.Value = Counter.ToString();
                            divnotification.InnerHtml = str;
                            divnotificationPH.InnerHtml = str;
                        }
                        else
                        {
                            div1.Visible = false;
                            div2.Visible = false;

                            str = "Notification Not Available";
                            divnotification.InnerHtml = str;
                            divnotificationPH.InnerHtml = str;
                            HrefSeeAllPH.Visible = false;
                            HrefSeeAll.Visible = false;
                        }
                    }
                    else
                    {
                        div1.Visible = false;
                        div2.Visible = false;

                        str = "Notification Not Available";
                        divnotification.InnerHtml = str;
                        divnotificationPH.InnerHtml = str;
                        HrefSeeAllPH.Visible = false;
                        HrefSeeAll.Visible = false;
                    }
                }
            }

            //By Ankit 09.02.2023
            checkcookie();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void checkcookie()
    {
        HttpBrowserCapabilities objBrwInfo = Request.Browser;

        //string key = Request.Cookies["Tax"].Values["keys"].ToString();
        string key = Session["Keys"].ToString();
        if (!string.IsNullOrEmpty(key))
        {
            DataSet ds = objlogin.checkcookie(objBrwInfo.Browser, key,Session["portal"].ToString());

            if (ds.Tables[0].Rows[0]["result"].ToString() == "0") {
                Session.Abandon();
                Response.Redirect("Login.aspx");
            }            
        }
    }

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    private void checkSession()
    {
        try
        {
            Session["Reset"] = true;
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~/Web.Config");
            SessionStateSection section = (SessionStateSection)config.GetSection("system.web/sessionState");
            int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SessionAlert", "SessionExpireAlert(" + timeout + ");", true);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #region DeleteKeyOnClose
    [System.Web.Services.WebMethod]
    public string DeleteKeyOnClose()
    {
        string key = Request.Cookies["Tax"].Values["keys"].ToString();
        //string returnValue = "8080808080808080";
        string returnValue = objlogin.DeleteKeyOnClose(key,Session["portal"].ToString());
        return returnValue;
    }
    #endregion

}
