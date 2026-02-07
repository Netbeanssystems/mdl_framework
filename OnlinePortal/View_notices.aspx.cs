using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class OnlinePortal_View_notices : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                BindData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void BindData()
    {
        try
        {

            string Where = " where Status='APP' AND Del_sts='N' and NoticeFor='2' and  ToDate >=GETDATE() ";
            DataSet ds = objJob.GetUploadNoticeDetails(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                dlNewsAdmin.DataSource = ds;
                dlNewsAdmin.DataBind();
            }
            else
            {
                div_nonews.Visible = true;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    protected void dlNewsAdmin_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {

            Label lbl_Notice_Id = (Label)e.Item.FindControl("lbl_Notice_Id");
            Label lbl_NoticeFileName = (Label)e.Item.FindControl("lbl_NoticeFileName");
            HiddenField hfNewimg = (HiddenField)e.Item.FindControl("hfNewimg");
            ImageButton imgbtnNew = (ImageButton)e.Item.FindControl("imgbtnNew");
            if (hfNewimg.Value.Trim() == "1")
            {
                imgbtnNew.Visible = true;
            }
            else
            {
                imgbtnNew.Visible = false;
            }
            if (!string.IsNullOrEmpty(lbl_NoticeFileName.Text.ToString()))
            {
                HtmlAnchor hrefNoticeFile = (HtmlAnchor)e.Item.FindControl("hrefNoticeFile");
                hrefNoticeFile.HRef = ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"] + lbl_NoticeFileName.Text.ToString();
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
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

}