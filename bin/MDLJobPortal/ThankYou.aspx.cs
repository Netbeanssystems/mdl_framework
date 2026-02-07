using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Data;
using ServiceProvider;
public partial class MDLJobPortal2016_ThankYou : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null && Request.QueryString["id"]!=null && Request.QueryString["reg_id"]!=null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                string Where = "  Where  ";
                Where += " tbl_Job_Applicants.Status='APP' AND  ";
                Where += " tbl_Job_Applicants.Del_Sts='N'  AND ";
                Where += " tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "' AND ";
                Where += " tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'  ";
                DataSet ds = objAdmin.GetApplicantFeesDetails(Where);
                //    DataSet ds = obj_JobUser.GetUserInfo_byRegId(Session["reg_id"].ToString());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string Person_With_Disability = ds.Tables[0].Rows[0]["Person_With_Disability"].ToString();
                    string IsCompleted = ds.Tables[0].Rows[0]["IsCompleted"].ToString();
                    lbl_Job_title.Text= lbl_Job_title1.Text= lbl_Job_title2.Text  = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lbl_Job_titleHindi.Text= lbl_Job_titleHindi1.Text = lbl_Job_titleHindi2.Text = ds.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                    if (Person_With_Disability == "Y" || IsCompleted == "C")
                    {
                        if (IsCompleted=="C" && ds.Tables[0].Rows[0]["ProcessingFees_Id"].ToString()!="" && ds.Tables[0].Rows[0]["Transaction_Amount"].ToString() != "")
                        {
                            divSuccessPH.Visible = false;
                            divSuccess.Visible = false;
                            div_PaymentSuccess.Visible = true;
                        }
                        else
                        {
                            divSuccessPH.Visible = true;
                            divSuccess.Visible = false;
                        }
                       
                        //if (ds.Tables[0].Rows[0]["IsExecutive"].ToString() == "Y")
                        //{
                        //    hrefPrintApplication.HRef = "preview.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"];
                        //}
                        //else
                        //{
                        //    hrefPrintApplication.HRef = "PreviewNE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"];
                        //}
                    }
                    else
                    {
                        href_downloadchallan1.HRef= href_downloadchallan.HRef = "Download_Challan.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"];
                        href_PayNow1.HRef =href_PayNow.HRef = "PayNow.aspx?id=" + Request.QueryString["id"] + "&reg_id=" + Request.QueryString["reg_id"];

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