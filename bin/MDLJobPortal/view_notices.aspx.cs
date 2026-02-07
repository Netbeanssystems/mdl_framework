using System;
using System.Configuration;
using System.Web.UI;
using System.Drawing;
using Com.MDL.Services;
using System.Web;
using System.Security.Cryptography;
using ClientsideEncryption;
using System.Data;
using ServiceProvider;
using DataProvider;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class MDLJobPortal2016_view_notices : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    biztbl_login obj_login = new biztbl_login();
    IJob_User objJobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }
        catch (Exception ex)
        {
            
        }
    }

    protected void BindData()
    {
        try
        {
            
                string NoticeFor = "";
                if (Request.QueryString["msg"] == "e")
                {
                    NoticeFor = "1";
                }
                else if (Request.QueryString["msg"] == "n")
                {
                    NoticeFor = "2";
                }
                else
                {
                    NoticeFor = "3";
                }
                DataSet ds = objAdmin.GetUploadNoticeApp(NoticeFor);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    dlNewsAdmin.DataSource = ds;
                    dlNewsAdmin.DataBind();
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
                hrefNoticeFile.HRef = "~/MDLJobPortal/writereaddata/UploadNotice/" + lbl_NoticeFileName.Text.ToString();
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