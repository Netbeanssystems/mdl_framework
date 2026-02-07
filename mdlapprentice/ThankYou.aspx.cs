using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;

public partial class MDLJobPortal2016_ThankYou : ApprenticePortalUserSession
{
    jobportal objdal = new jobportal();
    IApp_User objUser = new App_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {
            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            //if (!IsPostBack)
            //{

            //DataTable dt = new DataTable();
            //dt.Columns.Add("SRNO"); 
            //dt.Rows.Add("1");
            //dt.Rows.Add("2"); 
            //var string1 = dt.AsEnumerable().Skip(0).Take(10); 
            //DataTable newdatatable = string1.CopyToDataTable();

            //}


            if (!IsPostBack)
            {
                string Where = "  Where  ";
                Where += " tbl_App_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_App_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_App_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "' AND ";
                Where += " tbl_App_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'  ";
                DataSet ds = objUser.App_GetApplicantFeesDetails(Where);
                //    DataSet ds = obj_JobUser.GetUserInfo_byRegId(Session["reg_id"].ToString());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Person_With_Disability = ds.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                    string IsCompleted = ds.Tables[0].Rows[0]["IsCompleted"].ToString();
                    lbl_Job_title.Text = lbl_Job_title1.Text = lbl_Job_title2.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lbl_Job_titleHindi.Text = lbl_Job_titleHindi1.Text = lbl_Job_titleHindi2.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                    if (Person_With_Disability == "Y" || IsCompleted == "C")
                    {
                        if (ds.Tables[0].Rows[0]["IsPaid"].ToString()=="Y")
                        {
                            divSuccessPH.Visible = true;
                            divSuccess.Visible = false;
                            div_PaymentSuccess.Visible = false;
                        }
                        else
                        {
                            divSuccess.Visible = true;
                            divSuccessPH.Visible = false;
                            div_PaymentSuccess.Visible = false;
                        }
                    }
                    else
                    {
                        href_downloadchallan1.HRef = href_downloadchallan.HRef = "Download_Challan.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"];
                        href_PayNow1.HRef = href_PayNow.HRef = "PayNow.aspx?id=" + Request.QueryString["id"] + "&reg_id=" + Request.QueryString["reg_id"];

                        //href_ProcessingFees.HRef = "ProcessingFees.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + Request.QueryString["id"];
                        divSuccessPH.Visible = false;
                        divSuccess.Visible = true;
                    }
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
}