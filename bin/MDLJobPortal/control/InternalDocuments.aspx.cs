using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Web.UI.HtmlControls;
using System.Web;
using FredCK.FCKeditorV2;
using System.Text.RegularExpressions;

public partial class MDLJobPortal2016_control_InternalDocuments : JobPortalAdminSession
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    biztbl_email_template obj_email_template = new biztbl_email_template();
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();

    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string where = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }
            string strScript = "";
            if (!IsPostBack)
            {
                if (objdal.Decode(Request.QueryString["id"]) != null && (Request.QueryString["title"]) != null)
                {
                    string de_id = objdal.Decode(Request.QueryString["id"]);
                    string job_title = (Request.QueryString["title"].ToString());
                    string mess_title = objdal.Decode(Request.QueryString["title"].ToString());
                    BindData();
                }
                else
                {
                    Response.Redirect("", false);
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
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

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
  
    
  
    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    private void BindData()
    {
        try
        {
            DataSet ds = new DataSet();

            ds = objJob.GetNotificationData(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));

            if (ds.Tables[0].Rows.Count > 0)
            {
                GvBindDocuments.Visible = true;
                GvBindDocuments.DataSource = ds.Tables[0];
                GvBindDocuments.DataBind();
                lblMessage.Visible = false;

                //  lblGvBindDocuments.Visible = true;
            }
            else
            {
                GvBindDocuments.Visible = false;
                //lblGvBindDocuments.Visible = false;
                lblMessage.ForeColor = Color.Maroon;
                lblMessage.Text = "No Record(s) Found.";
                lblMessage.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void GvBindDocuments_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //((CheckBox)e.Row.FindControl("allchk")).Attributes.Add("onclick", "javascript:SelectAll('" + ((CheckBox)e.Row.FindControl("allchk")).ClientID + "')");
            }

            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
             
               Label lblInternalDocumentPdf = (Label)e.Row.FindControl("lblInternalDocumentPdf");
                HtmlAnchor hrefFile = (HtmlAnchor)e.Row.FindControl("hrefFile");
                hrefFile.InnerText = lblInternalDocumentPdf.Text.ToString();
                if (!string.IsNullOrEmpty(lblInternalDocumentPdf.Text))
                {
                    hrefFile.HRef = "~/writereaddata/Job_Post/" + lblInternalDocumentPdf.Text;
                }
                
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}